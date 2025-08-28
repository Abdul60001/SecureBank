<#
.SYNOPSIS
  Seeds the database by running the API in 'seed' mode.
.PARAMETER Conn
  Connection string. If omitted, uses env var or appsettings.
#>

param([string]$Conn)

$ErrorActionPreference = "Stop"

if ($Conn) {
  $env:ConnectionStrings__SqlServer = $Conn
}

# --seed is a custom switch we'll handle in Program.cs
dotnet run --project src/SecureBank.Api -- --seed
