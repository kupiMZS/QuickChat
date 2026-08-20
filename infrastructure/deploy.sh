#!/usr/bin/env bash

# Deploy QuickChat's free portfolio topology from a developer machine.
# The Azure SQL server and free database must already exist.

set -euo pipefail

REPOSITORY_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
RESOURCE_GROUP="${RESOURCE_GROUP:-rg-quickchat}"
LOCATION="${LOCATION:-southeastasia}"
APP_SERVICE_PLAN="${APP_SERVICE_PLAN:-plan-quickchat-free}"
WEB_APP="${WEB_APP:-app-quickchat-kabbo-2026}"
SQL_SERVER_NAME="${SQL_SERVER_NAME:-sql-quickchat-kabbo-2026}"
SQL_DATABASE_NAME="${SQL_DATABASE_NAME:-QuickChatDbFree}"
SQL_ADMIN_USER="${SQL_ADMIN_USER:-sqladmin}"

: "${SQL_ADMIN_PASSWORD:?Export SQL_ADMIN_PASSWORD before running this script.}"
: "${JWT_SECRET:?Export JWT_SECRET (at least 32 characters) before running this script.}"

if (("${#JWT_SECRET}" < 32)); then
  echo "JWT_SECRET must contain at least 32 characters." >&2
  exit 1
fi

for command in az dotnet zip; do
  if ! command -v "$command" >/dev/null 2>&1; then
    echo "Required command not found: $command" >&2
    exit 1
  fi
done

if ! az account show >/dev/null 2>&1; then
  az login --use-device-code
fi

if ! az sql db show \
  --resource-group "$RESOURCE_GROUP" \
  --server "$SQL_SERVER_NAME" \
  --name "$SQL_DATABASE_NAME" \
  --output none; then
  echo "The existing SQL database could not be found; nothing was deployed." >&2
  exit 1
fi

DEPLOY_DIRECTORY="$(mktemp -d)"
trap 'rm -rf "$DEPLOY_DIRECTORY"' EXIT

echo "Publishing QuickChat..."
dotnet publish "$REPOSITORY_ROOT/QuickChat.Api/QuickChat.Api.csproj" \
  --configuration Release \
  --output "$DEPLOY_DIRECTORY/publish"

(
  cd "$DEPLOY_DIRECTORY/publish"
  zip -qr "$DEPLOY_DIRECTORY/quickchat.zip" .
)

echo "Deploying the F1 App Service configuration..."
az deployment group create \
  --name "quickchat-$(date -u +%Y%m%d%H%M%S)" \
  --resource-group "$RESOURCE_GROUP" \
  --template-file "$REPOSITORY_ROOT/infrastructure/main.bicep" \
  --parameters \
    location="$LOCATION" \
    appServicePlanName="$APP_SERVICE_PLAN" \
    webAppName="$WEB_APP" \
    sqlServerFqdn="$SQL_SERVER_NAME.database.windows.net" \
    sqlDatabaseName="$SQL_DATABASE_NAME" \
    sqlAdminUser="$SQL_ADMIN_USER" \
    sqlAdminPassword="$SQL_ADMIN_PASSWORD" \
    jwtSecret="$JWT_SECRET" \
  --output none

echo "Restricting SQL access to the web app's possible outbound IPs..."
APP_IPS="$(az webapp show \
  --resource-group "$RESOURCE_GROUP" \
  --name "$WEB_APP" \
  --query possibleOutboundIpAddresses \
  --output tsv)"

if [[ -z "$APP_IPS" ]]; then
  echo "Azure returned no possible outbound IP addresses." >&2
  exit 1
fi

IFS=',' read -ra QUICKCHAT_IPS <<< "$APP_IPS"
EXPECTED_RULES=()
for index in "${!QUICKCHAT_IPS[@]}"; do
  RULE_NAME="AllowQuickChatApp$index"
  EXPECTED_RULES+=("$RULE_NAME")
  az sql server firewall-rule create \
    --resource-group "$RESOURCE_GROUP" \
    --server "$SQL_SERVER_NAME" \
    --name "$RULE_NAME" \
    --start-ip-address "${QUICKCHAT_IPS[$index]}" \
    --end-ip-address "${QUICKCHAT_IPS[$index]}" \
    --output none
done

EXISTING_RULES="$(az sql server firewall-rule list \
  --resource-group "$RESOURCE_GROUP" \
  --server "$SQL_SERVER_NAME" \
  --query "[?starts_with(name, 'AllowQuickChatApp')].name" \
  --output tsv)"

while IFS= read -r RULE_NAME; do
  [[ -z "$RULE_NAME" ]] && continue
  if [[ " ${EXPECTED_RULES[*]} " != *" $RULE_NAME "* ]]; then
    az sql server firewall-rule delete \
      --resource-group "$RESOURCE_GROUP" \
      --server "$SQL_SERVER_NAME" \
      --name "$RULE_NAME" \
      --yes \
      --output none
  fi
done <<< "$EXISTING_RULES"

echo "Deploying the prebuilt ZIP..."
az webapp deploy \
  --resource-group "$RESOURCE_GROUP" \
  --name "$WEB_APP" \
  --src-path "$DEPLOY_DIRECTORY/quickchat.zip" \
  --type zip \
  --restart true \
  --output none

unset SQL_ADMIN_PASSWORD JWT_SECRET

curl --fail --show-error --silent \
  --retry 12 \
  --retry-all-errors \
  --retry-delay 15 \
  --max-time 30 \
  "https://$WEB_APP.azurewebsites.net/health/live"

echo
echo "Deployment verified: https://$WEB_APP.azurewebsites.net/"
echo "The F1 worker and auto-pausing SQL database can take time to wake up."
