<#
.SYNOPSIS
  Adds a timestamped EF migration and applies it.
.PARAMETER Name
  Optional base name for the migration.
#>

param(
  [string]$Name = "Auto"
)

$ErrorActionPreference = "Stop"

# e.g., Auto20250828_1430
$stamp = Get-Date -Format "yyyyMMdd_HHmm"
$migName = "$Name$stamp"

Write-Host "📝 Adding migration $migName" -ForegroundColor Cyan
dotnet ef migrations add $migName `
  -p src/SecureBank.Infrastructure `
  -s src/SecureBank.Api

Write-Host "🗄️ Updating database" -ForegroundColor Cyan
dotnet ef database update `
  -p src/SecureBank.Infrastructure `
  -s src/SecureBank.Api

Write-Host "✅ Migration created and applied." -ForegroundColor Green
