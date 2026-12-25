// Hosts Amal-e-Peyhum online: one web app and one Azure SQL database.
// There are no passwords. People and the app both sign in to the database with Microsoft Entra.
targetScope = 'resourceGroup'

@description('A short name for everything here. Lowercase letters, numbers and hyphens.')
@minLength(3)
@maxLength(20)
param name string = 'amal'

@description('The Azure region. It uses the region of the resource group unless you choose another.')
param location string = resourceGroup().location

@description('The size of the web server. F1 is free but not suitable: it sleeps and allows few connections.')
@allowed(['B1', 'B2', 'S1', 'P0v3', 'P1v3'])
param webSize string = 'B1'

@description('Use the free database offer. When the free amount runs out, the database pauses until the next month and nothing is charged for it. Set it to false for a paid database.')
param freeDatabase bool = true

@description('The name of the Entra user or group that manages the database.')
param databaseAdminName string

@description('The object id of that user or group.')
@minLength(36)
@maxLength(36)
param databaseAdminObjectId string

@description('Whether the database admin is a user or a group.')
@allowed(['User', 'Group'])
param databaseAdminType string = 'User'

// Web and database server names must be unique across Azure.
var unique = '${name}-${uniqueString(resourceGroup().id, name)}'

resource plan 'Microsoft.Web/serverfarms@2024-11-01' = {
  name: '${name}-plan'
  location: location
  kind: 'linux'
  sku: { name: webSize, capacity: 1 }
  properties: { reserved: true } // Linux
}

resource web 'Microsoft.Web/sites@2024-11-01' = {
  name: unique
  location: location
  kind: 'app,linux'
  identity: { type: 'SystemAssigned' }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    clientAffinityEnabled: true // a person must stay on the same server while the page is open
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|10.0'
      webSocketsEnabled: true // Blazor keeps one open for every page
      alwaysOn: true
      http20Enabled: true
      ftpsState: 'Disabled'
      minTlsVersion: '1.2'
      connectionStrings: [
        {
          name: 'Amal'
          type: 'SQLAzure'
          connectionString: 'Server=tcp:${sql.properties.fullyQualifiedDomainName},1433;Database=${database.name};Authentication=Active Directory Managed Identity;Encrypt=True;Connect Timeout=60'
        }
      ]
    }
  }
}

// Deployments sign in with Entra too, so the old publishing passwords are off.
resource noPublishingPassword 'Microsoft.Web/sites/basicPublishingCredentialsPolicies@2024-11-01' = [
  for kind in ['scm', 'ftp']: {
    parent: web
    name: any(kind)
    properties: { allow: false }
  }
]

resource sql 'Microsoft.Sql/servers@2023-08-01' = {
  name: '${unique}-sql'
  location: location
  properties: {
    minimalTlsVersion: '1.2'
    administrators: {
      administratorType: 'ActiveDirectory'
      azureADOnlyAuthentication: true
      login: databaseAdminName
      sid: databaseAdminObjectId
      principalType: databaseAdminType
      tenantId: tenant().tenantId
    }
  }
}

// Lets Azure services reach the server, which the web app needs. Anyone connecting must still sign in with Entra.
resource azureServices 'Microsoft.Sql/servers/firewallRules@2023-08-01' = {
  parent: sql
  name: 'AllowAllWindowsAzureIps'
  properties: { startIpAddress: '0.0.0.0', endIpAddress: '0.0.0.0' }
}

resource database 'Microsoft.Sql/servers/databases@2023-08-01' = {
  parent: sql
  name: 'amal'
  location: location
  sku: { name: 'GP_S_Gen5', tier: 'GeneralPurpose', family: 'Gen5', capacity: 2 }
  properties: {
    autoPauseDelay: 60 // minutes without use
    minCapacity: json('0.5')
    maxSizeBytes: 34359738368 // 32 GB, the most the free offer includes
    requestedBackupStorageRedundancy: 'Local'
    useFreeLimit: freeDatabase
    freeLimitExhaustionBehavior: freeDatabase ? 'AutoPause' : null
  }
}

output webAppName string = web.name
output address string = 'https://${web.properties.defaultHostName}'
output databaseServer string = sql.properties.fullyQualifiedDomainName
output databaseName string = database.name
