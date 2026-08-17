param environmentName string = 'dev'
param location string = 'eastus'
param sqlAdminPassword string

// ============================================================
// RESOURCE NAMES
// ============================================================
var resourceGroupName = 'rg-quickchat-${environmentName}'
var appServicePlanName = 'plan-quickchat-${environmentName}'
var webAppName = 'app-quickchat-${environmentName}'
var sqlServerName = 'sql-quickchat-${environmentName}'
var sqlDatabaseName = 'sqldb-quickchat-${environmentName}'
var redisCacheName = 'redis-quickchat-${environmentName}'
var keyVaultName = 'kv-quickchat-${environmentName}'
var appInsightsName = 'appi-quickchat-${environmentName}'

// ============================================================
// 1. APPLICATION INSIGHTS
// ============================================================
resource appInsights 'Microsoft.Insights/components@2020-02-02' = {
  name: appInsightsName
  location: location
  kind: 'web'
  properties: {
    Application_Type: 'web'
  }
}

// ============================================================
// 2. KEY VAULT
// ============================================================
resource keyVault 'Microsoft.KeyVault/vaults@2023-07-01' = {
  name: keyVaultName
  location: location
  properties: {
    sku: {
      family: 'A'
      name: 'standard'
    }
    tenantId: subscription().tenantId
    enableRbacAuthorization: true
  }
}

// ============================================================
// 3. SQL SERVER AND DATABASE
// ============================================================
resource sqlServer 'Microsoft.Sql/servers@2023-05-01-preview' = {
  name: sqlServerName
  location: location
  properties: {
    administratorLogin: 'sqladmin'
    administratorLoginPassword: sqlAdminPassword
  }
}

resource sqlDatabase 'Microsoft.Sql/servers/databases@2023-05-01-preview' = {
  parent: sqlServer
  name: sqlDatabaseName
  location: location
  sku: {
    name: 'Basic'
    tier: 'Basic'
  }
}

// ============================================================
// 4. REDIS CACHE
// ============================================================
resource redisCache 'Microsoft.Cache/Redis@2023-08-01' = {
  name: redisCacheName
  location: location
  properties: {
    sku: {
      name: 'Basic'
      family: 'C'
      capacity: 0
    }
    enableNonSslPort: false
  }
}

// ============================================================
// 5. APP SERVICE PLAN
// ============================================================
resource appServicePlan 'Microsoft.Web/serverfarms@2023-01-01' = {
  name: appServicePlanName
  location: location
  sku: {
    name: 'B1'
    tier: 'Basic'
  }
}

// ============================================================
// 6. WEB APP (CONTAINER)
// ============================================================
resource webApp 'Microsoft.Web/sites@2023-01-01' = {
  name: webAppName
  location: location
  properties: {
    serverFarmId: appServicePlan.id
    siteConfig: {
      alwaysOn: true
      linuxFxVersion: 'DOCKER|ghcr.io/kupimzs/quickchat-api:latest'
      appSettings: [
        {
          name: 'ASPNETCORE_ENVIRONMENT'
          value: 'Production'
        }
        {
          name: 'ConnectionStrings__DefaultConnection'
          value: 'Server=tcp:${sqlServer.properties.fullyQualifiedDomainName},1433;Database=${sqlDatabase.name};User ID=sqladmin;Password=${sqlAdminPassword};Trusted_Connection=false;Encrypt=True;'
        }
        {
          name: 'ConnectionStrings__RedisConnection'
          value: '${redisCache.properties.hostName}:6380,password=${redisCache.listKeys().primaryKey},ssl=True'
        }
        {
          name: 'JwtSettings__SecretKey'
          value: '@Microsoft.KeyVault(SecretUri=https://${keyVaultName}.vault.azure.net/secrets/jwt-secret/)'
        }
        {
          name: 'APPLICATIONINSIGHTS_CONNECTION_STRING'
          value: appInsights.properties.ConnectionString
        }
      ]
    }
  }
}

// ============================================================
// 7. OUTPUTS
// ============================================================
output appUrl string = 'https://${webApp.properties.defaultHostName}'
output sqlConnectionString string = 'Server=tcp:${sqlServer.properties.fullyQualifiedDomainName},1433;Database=${sqlDatabase.name};User ID=sqladmin;Password=${sqlAdminPassword};Trusted_Connection=false;Encrypt=True;'
output redisConnectionString string = '${redisCache.properties.hostName}:6380,password=${redisCache.listKeys().primaryKey},ssl=True'
output appInsightsConnectionString string = appInsights.properties.ConnectionString
