<#
.SYNOPSIS
    Publishes Badge Bar and packages it as artifacts\installer\BadgeBar-<version>-x64.msi.
.EXAMPLE
    .\scripts\build-installer.ps1
#>
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent

dotnet publish "$root\src\BadgeBar" -p:PublishProfile=win-x64
if ($LASTEXITCODE -ne 0) { throw 'Publishing Badge Bar failed.' }

dotnet build "$root\installer\BadgeBar.Installer.wixproj" -c Release
if ($LASTEXITCODE -ne 0) { throw 'Building the installer failed.' }
