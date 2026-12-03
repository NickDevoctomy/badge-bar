<#
.SYNOPSIS
    Publishes Badge Bar and packages it as artifacts\installer\BadgeBar-<version>-x64.msi.
.DESCRIPTION
    Each step writes its full output to artifacts\logs. If a step fails, its errors are repeated in the failure message.
.EXAMPLE
    .\scripts\build-installer.ps1
#>
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$logs = Join-Path $root 'artifacts\logs'
New-Item -ItemType Directory -Force $logs | Out-Null

function Invoke-DotNet([string] $Step, [string[]] $Arguments) {
    $log = Join-Path $logs "$Step.log"
    $errorLog = Join-Path $logs "$Step.errors.log"
    Remove-Item $log, $errorLog -ErrorAction Ignore

    # MSBuild writes these files itself, so they are complete whatever happens to the console output.
    & dotnet @Arguments "-flp1:LogFile=$log;Verbosity=normal" "-flp2:LogFile=$errorLog;ErrorsOnly" | Out-Host
    if ($LASTEXITCODE -ne 0) {
        $errors = if (Test-Path $errorLog) { Get-Content $errorLog -Raw }
        throw "'dotnet $Arguments' failed with exit code $LASTEXITCODE.`n$errors`nFull log: $log"
    }
}

Invoke-DotNet 'publish' @('publish', "$root\src\BadgeBar", '-p:PublishProfile=win-x64')

# Always rebuild: after a failed validation, an incremental build would reuse the rejected .msi and report success.
Invoke-DotNet 'installer' @('build', "$root\installer\BadgeBar.Installer.wixproj", '-c', 'Release', '-t:Rebuild')
