# Azure Deployment Guide for TWS Web App

This guide covers the migration from SQLite to Azure SQL Database and deployment to Azure App Service using Azure Container Registry.

## Prerequisites

1. **Azure CLI** - Install from https://docs.microsoft.com/en-us/cli/azure/install-azure-cli
2. **Azure PowerShell** - Install with `Install-Module -Name Az -AllowClobber`
3. **Docker** - Install from https://docs.docker.com/get-docker/
4. **Azure Subscription** - Active Azure subscription with appropriate permissions

## Architecture Overview

- **Azure App Service** - Hosts the containerized web application
- **Azure Container Registry** - Stores Docker images
- **Azure SQL Database** - Production database
- **GitHub Actions** - CI/CD pipeline for automated deployments

## Step 1: Prepare Azure Resources

### 1.1 Login to Azure
```powershell
# Login to Azure
Connect-AzAccount

# Set subscription (if you have multiple)
Set-AzContext -SubscriptionId "your-subscription-id"
```

### 1.2 Deploy Infrastructure
```powershell
# Run the deployment script
.\scripts\deploy-azure.ps1 `
    -ResourceGroupName "tws-webapp-rg" `
    -Location "East US" `
    -WebAppName "tws-webapp-unique" `
    -SqlAdminLogin "twsadmin" `
    -SqlAdminPassword (ConvertTo-SecureString "YourSecurePassword123!" -AsPlainText -Force)
```

## Step 2: Configure Database

### 2.1 Update Connection String
The deployment script automatically configures the connection string in Azure App Service. For local development, update `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=stories.db"
  }
}
```

### 2.2 Database Migration
The application automatically applies migrations on startup in production. For manual migration:

```bash
# Generate new migration (if needed)
dotnet ef migrations add MigrationName --project TWS.Web

# Apply migrations to Azure SQL Database
dotnet ef database update --project TWS.Web --connection "Server=tcp:your-server.database.windows.net,1433;Initial Catalog=tws-webapp-db;User ID=twsadmin;Password=YourPassword;Encrypt=True;"
```

## Step 3: Build and Deploy

### 3.1 Build and Push Docker Image
```powershell
# Build and push to Azure Container Registry
.\scripts\build-and-push.ps1 -RegistryName "twswebappregistry"
```

### 3.2 Manual Deployment (Alternative to CI/CD)
```bash
# Deploy to App Service
az webapp config container set `
    --name "tws-webapp-unique" `
    --resource-group "tws-webapp-rg" `
    --docker-custom-image-name "twswebappregistry.azurecr.io/tws-web:latest"
```

## Step 4: Configure CI/CD Pipeline

### 4.1 GitHub Secrets
Add these secrets to your GitHub repository:

- `ACR_USERNAME` - Container registry username
- `ACR_PASSWORD` - Container registry password  
- `AZURE_WEBAPP_PUBLISH_PROFILE` - App Service publish profile

### 4.2 Get Container Registry Credentials
```bash
# Get ACR credentials
az acr credential show --name twswebappregistry --resource-group tws-webapp-rg
```

### 4.3 Get Publish Profile
```bash
# Get publish profile
az webapp deployment list-publishing-profiles --name tws-webapp-unique --resource-group tws-webapp-rg --xml
```

## Step 5: Environment Configuration

### 5.1 App Service Configuration
The following settings are automatically configured:

- **Connection Strings**: Azure SQL Database connection
- **Container Settings**: Docker image from ACR
- **Environment Variables**: Production logging levels

### 5.2 Database Features
- **Full-Text Search**: Automatically configured for both SQLite (dev) and SQL Server (prod)
- **Audit Logging**: Enabled with proper indexing
- **Identity Management**: ASP.NET Core Identity with enhanced security

## Step 6: Monitoring and Maintenance

### 6.1 Application Insights (Optional)
```bash
# Add Application Insights
az monitor app-insights component create `
    --app tws-webapp-insights `
    --location "East US" `
    --resource-group tws-webapp-rg `
    --application-type web
```

### 6.2 Backup Strategy
- **Database**: Automated backups enabled by default
- **Application**: Source code in Git repository
- **Configuration**: Infrastructure as Code with Bicep templates

## Troubleshooting

### Common Issues

1. **Database Connection Failures**
   - Verify firewall rules allow Azure services
   - Check connection string format
   - Ensure SQL admin credentials are correct

2. **Container Registry Authentication**
   - Verify ACR credentials in App Service settings
   - Check registry permissions

3. **Migration Failures**
   - Review migration logs in App Service logs
   - Ensure database user has proper permissions

### Logs and Diagnostics
```bash
# View App Service logs
az webapp log tail --name tws-webapp-unique --resource-group tws-webapp-rg

# Download logs
az webapp log download --name tws-webapp-unique --resource-group tws-webapp-rg
```

## Cost Optimization

- **App Service Plan**: Start with B1 (Basic) tier
- **SQL Database**: Basic tier with 2GB storage
- **Container Registry**: Basic tier sufficient for single application

## Security Considerations

- SQL Server firewall configured for Azure services only
- Container registry with admin user (consider using managed identity in production)
- HTTPS enforced on App Service
- Connection strings stored securely in App Service configuration

## Next Steps

1. Configure custom domain and SSL certificate
2. Set up Application Insights for monitoring
3. Implement backup and disaster recovery procedures
4. Configure scaling rules based on usage patterns