Param(
  [switch]$Install
)

Write-Host "== TWS Setup ==" -ForegroundColor Cyan

# 1) Check Docker
if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
  Write-Warning "Docker not found. Install Docker Desktop first: https://docs.docker.com/desktop/install/windows-install/"
  if ($Install) { Start-Process "https://docs.docker.com/desktop/install/windows-install/" }
  exit 1
} else {
  docker version | Out-Null
  if ($LASTEXITCODE -ne 0) {
    Write-Warning "Docker is installed but not running. Start Docker Desktop."
    exit 1
  }
}

# 2) Check .NET SDK pinned by global.json
$required = (Get-Content ./global.json | ConvertFrom-Json).sdk.version
$dotnetVersion = (& dotnet --version) 2>$null
if (-not $dotnetVersion) {
  Write-Warning ".NET SDK not found. Install: https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/sdk-$required-windows-x64-installer"
  if ($Install) { Start-Process "https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/sdk-$required-windows-x64-installer" }
  exit 1
} else {
  Write-Host ".NET SDK: $dotnetVersion (global.json requires $required)"
}

# 3) Node (optional for local builds; Docker will build assets regardless)
$node = (node --version) 2>$null
if (-not $node) {
  Write-Warning "Node is not installed. Optional locally (Docker builds assets). Recommended: https://nodejs.org/en/download"
}

# 4) Restore .NET tools if present
if (Test-Path ".\.config\dotnet-tools.json") {
  dotnet tool restore
}

Write-Host "Setup checks complete." -ForegroundColor Green
Write-Host "Next:"
Write-Host "  1) docker compose build"
Write-Host "  2) docker compose up"
Write-Host "  3) Open http://localhost:8080"