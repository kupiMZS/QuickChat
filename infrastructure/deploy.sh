#!/bin/bash

# ============================================================
# DEPLOY QUICKCHAT TO AZURE
# ============================================================

set -e

echo "🚀 Deploying QuickChat to Azure..."

# Variables
ENVIRONMENT=${1:-dev}
LOCATION=${2:-eastus}
SQL_PASSWORD=${3:-YourStrongPassword123!}

echo "Environment: $ENVIRONMENT"
echo "Location: $LOCATION"

# Login to Azure
echo "🔑 Logging in to Azure..."
az login --use-device-code

# Create resource group
echo "📁 Creating resource group..."
az group create --name "rg-quickchat-$ENVIRONMENT" --location "$LOCATION"

# Deploy Bicep
echo "📦 Deploying infrastructure..."
az deployment group create \
  --resource-group "rg-quickchat-$ENVIRONMENT" \
  --template-file main.bicep \
  --parameters environmentName="$ENVIRONMENT" location="$LOCATION" sqlAdminPassword="$SQL_PASSWORD"

# Get outputs
echo "📋 Deployment outputs:"
az deployment group show \
  --resource-group "rg-quickchat-$ENVIRONMENT" \
  --name "main" \
  --query "properties.outputs" \
  --output json | jq '.[] | {value: .value}'

echo "✅ Deployment complete!"
