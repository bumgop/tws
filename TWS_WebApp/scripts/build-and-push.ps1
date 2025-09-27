# Build and push Docker image to Azure Container Registry
param(
    [Parameter(Mandatory=$true)]
    [string]$RegistryName,
    
    [Parameter(Mandatory=$true)]
    [string]$ImageName = "tws-web",
    
    [string]$Tag = "latest"
)

Write-Host "Building and pushing Docker image..." -ForegroundColor Green

# Set working directory to project root
$projectRoot = Split-Path -Parent $PSScriptRoot
Set-Location $projectRoot

# Login to Azure Container Registry
Write-Host "Logging in to Azure Container Registry..." -ForegroundColor Yellow
az acr login --name $RegistryName

if ($LASTEXITCODE -ne 0) {
    Write-Host "Failed to login to Azure Container Registry" -ForegroundColor Red
    exit 1
}

# Build Docker image
Write-Host "Building Docker image..." -ForegroundColor Yellow
docker build -t "${RegistryName}.azurecr.io/${ImageName}:${Tag}" -f TWS.Web/Dockerfile .

if ($LASTEXITCODE -ne 0) {
    Write-Host "Failed to build Docker image" -ForegroundColor Red
    exit 1
}

# Push Docker image
Write-Host "Pushing Docker image to registry..." -ForegroundColor Yellow
docker push "${RegistryName}.azurecr.io/${ImageName}:${Tag}"

if ($LASTEXITCODE -ne 0) {
    Write-Host "Failed to push Docker image" -ForegroundColor Red
    exit 1
}

Write-Host "Docker image successfully built and pushed!" -ForegroundColor Green
Write-Host "Image: ${RegistryName}.azurecr.io/${ImageName}:${Tag}" -ForegroundColor White