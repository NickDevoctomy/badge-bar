<#
.SYNOPSIS
    Sets the next version (major.minor.build.revision) in Directory.Build.props.
.DESCRIPTION
    Bumps the minor part unless told otherwise. The revision is the time, as in .NET's automatic versions:
    the number of seconds since midnight, halved.
.PARAMETER Major
    Bump the major part instead, and reset the minor part to 0.
.PARAMETER Version
    Use this version: two to four parts. The revision is filled in from the time unless all four are given.
.EXAMPLE
    .\scripts\bump-version.ps1                 # 1.2.0.x -> 1.3.0.<time>
.EXAMPLE
    .\scripts\bump-version.ps1 -Major          # 1.2.0.x -> 2.0.0.<time>
.EXAMPLE
    .\scripts\bump-version.ps1 -Version 2.5.1  # -> 2.5.1.<time>
#>
[CmdletBinding(DefaultParameterSetName = 'Minor')]
param(
    [Parameter(ParameterSetName = 'Major', Mandatory)]
    [switch] $Major,

    [Parameter(ParameterSetName = 'Version', Mandatory, Position = 0)]
    [ValidatePattern('^\d+(\.\d+){1,3}$')]
    [string] $Version
)

$ErrorActionPreference = 'Stop'
$propsFile = Join-Path (Split-Path $PSScriptRoot -Parent) 'Directory.Build.props'
$text = [IO.File]::ReadAllText($propsFile)
$match = [regex]::Match($text, '(?<=<Version>)[^<]+(?=</Version>)')
if (-not $match.Success) { throw "No <Version> found in $propsFile." }

$current = [version] $match.Value
$next = switch ($PSCmdlet.ParameterSetName) {
    'Major' { [version]::new($current.Major + 1, 0) }
    'Minor' { [version]::new($current.Major, $current.Minor + 1) }
    'Version' { [version] $Version }
}

$build = [Math]::Max($next.Build, 0)
$revision = $next.Revision
if ($revision -lt 0) { $revision = [int] [Math]::Floor((Get-Date).TimeOfDay.TotalSeconds / 2) }

# Windows Installer allows 255 for the first two parts; .NET assembly versions allow 65534 for the others.
if ($next.Major -gt 255 -or $next.Minor -gt 255 -or $build -gt 65534 -or $revision -gt 65534) {
    throw "$($next.Major).$($next.Minor).$build.$revision is out of range: the limits are 255.255.65534.65534."
}

$new = "$($next.Major).$($next.Minor).$build.$revision"
[IO.File]::WriteAllText($propsFile, $text.Remove($match.Index, $match.Length).Insert($match.Index, $new))
Write-Output "$($match.Value) -> $new"
