# Azure deployment script for TWS Web App
param(
    [Parameter(Mandatory=$true)]
    [string]$ResourceGroupName,
    
    [Parameter(Mandatory=$true)]
    [string]$Location,
    
    [Parameter(Mandatory=$true)]
    [string]$WebAppName,
    
    [Parameter(Mandatory=$true)]
    [string]$SqlAdminLogin,
    
    [Parameter(Mandatory=$true)]
    [SecureString]$SqlAdminPassword
)

Write-Host "Starting Azure deployment for TWS Web App..." -ForegroundColor Green

# Login to Azure (if not already logged in)
$context = Get-AzContext
if (-not $context) {
    Write-Host "Please login to Azure..." -ForegroundColor Yellow
    Connect-AzAccount
}

# Create resource group if it doesn't exist
$rg = Get-AzResourceGroup -Name $ResourceGroupName -ErrorAction SilentlyContinue
if (-not $rg) {
    Write-Host "Creating resource group: $ResourceGroupName" -ForegroundColor Yellow
    New-AzResourceGroup -Name $ResourceGroupName -Location $Location
}

# Deploy infrastructure using Bicep template
Write-Host "Deploying infrastructure..." -ForegroundColor Yellow
$deployment = New-AzResourceGroupDeployment `
    -ResourceGroupName $ResourceGroupName `
    -TemplateFile "../azure-resources.bicep" `
    -webAppName $WebAppName `
    -location $Location `
    -sqlAdminLogin $SqlAdminLogin `
    -sqlAdminPassword $SqlAdminPassword `
    -Verbose

if ($deployment.ProvisioningState -eq "Succeeded") {
    Write-Host "Infrastructure deployment completed successfully!" -ForegroundColor Green
    
    # Output important information
    Write-Host "`nDeployment Information:" -ForegroundColor Cyan
    Write-Host "Web App URL: $($deployment.Outputs.webAppUrl.Value)" -ForegroundColor White
    Write-Host "Container Registry: $($deployment.Outputs.containerRegistryLoginServer.Value)" -ForegroundColor White
    Write-Host "SQL Server: $($deployment.Outputs.sqlServerFqdn.Value)" -ForegroundColor White
    Write-Host "Database: $($deployment.Outputs.databaseName.Value)" -ForegroundColor White
    
    Write-Host "`nNext steps:" -ForegroundColor Yellow
    Write-Host "1. Build and push your Docker image to the container registry" -ForegroundColor White
    Write-Host "2. Configure GitHub secrets for CI/CD pipeline" -ForegroundColor White
    Write-Host "3. Push code to trigger deployment" -ForegroundColor White
} else {
    Write-Host "Infrastructure deployment failed!" -ForegroundColor Red
    Write-Host $deployment.ProvisioningState -ForegroundColor Red
}