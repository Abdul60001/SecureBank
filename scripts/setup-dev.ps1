<# 
.SYNOPSIS
  Sets up the dev environment: restore, build, migrate DB, optional seed.
.PARAMETER Conn
  ADO.NET connection string for SQL Server.
.PARAMETER Seed
  Switch: also seed sample data.
.EXAMPLE
  ./scripts/setup-dev.ps1 -Conn "Server=.;Database=SecureBank;Trusted_Connection=True;TrustServerCertificate=True;" -Seed
#>

param(
  [string]$Conn = "Server=localhost;Database=SecureBank;Trusted_Connection=True;TrustServerCertificate=True;",
  [switch]$Seed
)

$ErrorActionPreference = "Stop"

# Surface the connection string to your app via aspnet config style
$env:ConnectionStrings__SqlServer = $Conn

Write-Host "🔧 Restoring packages..." -ForegroundColor Cyan
dotnet restore

Write-Host "🏗️ Building solution..." -ForegroundColor Cyan
dotnet build -c Debug

Write-Host "🗄️ Applying EF migrations..." -ForegroundColor Cyan
dotnet ef database update `
  -p src/SecureBank.Infrastructure `
  -s src/SecureBank.Api

if ($Seed) {
  Write-Host "🌱 Seeding data..." -ForegroundColor Cyan
  ./scripts/seed.ps1 -Conn $Conn
}

Write-Host "✅ Dev setup complete." -ForegroundColor Green
