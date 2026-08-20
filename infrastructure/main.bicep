targetScope = 'resourceGroup'

@description('Azure region for the Linux App Service plan and web app.')
param location string = resourceGroup().location

@description('Name of the F1 Linux App Service plan.')
param appServicePlanName string

@description('Globally unique name of the web app.')
param webAppName string

@description('Fully qualified host name of an EXISTING Azure SQL logical server.')
param sqlServerFqdn string

@description('Name of an EXISTING Azure SQL database. This template never creates or replaces it.')
param sqlDatabaseName string

@description('SQL administrator/user login used by QuickChat.')
param sqlAdminUser string = 'sqladmin'

@secure()
@description('Password for the existing SQL user. Stored as an App Service connection string.')
param sqlAdminPassword string

@secure()
@minLength(32)
@description('JWT signing key. Generate a random value of at least 32 characters.')
param jwtSecret string

resource appServicePlan 'Microsoft.Web/serverfarms@2023-12-01' = {
  name: appServicePlanName
  location: location
  kind: 'linux'
  sku: {
    name: 'F1'
    tier: 'Free'
    capacity: 1
  }
  properties: {
    reserved: true
  }
}

resource webApp 'Microsoft.Web/sites@2023-12-01' = {
  name: webAppName
  location: location
  kind: 'app,linux'
  properties: {
    serverFarmId: appServicePlan.id
    httpsOnly: true
    publicNetworkAccess: 'Enabled'
    clientAffinityEnabled: false
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|10.0'
      alwaysOn: false
      webSocketsEnabled: true
      http20Enabled: true
      minTlsVersion: '1.2'
      ftpsState: 'Disabled'
      appSettings: [
        {
          name: 'ASPNETCORE_ENVIRONMENT'
          value: 'Production'
        }
        {
          name: 'CacheSettings__Provider'
          value: 'Memory'
        }
        {
          name: 'AiSettings__Enabled'
          value: 'false'
        }
        {
          name: 'JwtSettings__SecretKey'
          value: jwtSecret
        }
        {
          name: 'JwtSettings__Issuer'
          value: 'QuickChat.Api'
        }
        {
          name: 'JwtSettings__Audience'
          value: 'QuickChat.Client'
        }
        {
          name: 'SCM_DO_BUILD_DURING_DEPLOYMENT'
          value: 'false'
        }
      ]
      connectionStrings: [
        {
          name: 'DefaultConnection'
          connectionString: 'Server=tcp:${sqlServerFqdn},1433;Initial Catalog=${sqlDatabaseName};User ID=${sqlAdminUser};Password=${sqlAdminPassword};Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;'
          type: 'SQLAzure'
        }
      ]
    }
  }
}

output appName string = webApp.name
output appUrl string = 'https://${webApp.properties.defaultHostName}'
output planName string = appServicePlan.name
