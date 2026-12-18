<#
.SYNOPSIS
    Builds, tests and packs Bars.Mvvm.FluentApi.Generator locally with plain dotnet commands.

.DESCRIPTION
    Restores and builds Source/Bars.Mvvm.FluentApi.sln, runs every test project, and packs the
    generator into the output folder. Nerdbank.GitVersioning sets the package version: the patch
    number is the git height, so every new commit gets a higher version. Builds from feature
    branches get a -g<commit> prerelease suffix.

    Uncommitted changes do not change the version, so by default this script also removes that
    exact package version from the local NuGet global packages folder. A project that consumes the
    package then picks up the new build instead of a stale cached copy.

    Publishing to nuget.org is not done here; see .github/workflows/release.yml.

.EXAMPLE
    ./build.ps1
    Release build, tests, and pack to ./output.

.EXAMPLE
    ./build.ps1 -Configuration Debug -SkipTests
#>
[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',

    # Skip running the tests.
    [switch]$SkipTests,

    # Folder the .nupkg is written to. Default: the output folder next to this script.
    [string]$Output,

    # Keep the cached copy of this package version in the NuGet global packages folder.
    [switch]$KeepNuGetCache
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$env:DOTNET_CLI_TELEMETRY_OPTOUT = 1
$env:DOTNET_NOLOGO = 1

if ([string]::IsNullOrEmpty($Output)) {
    $Output = Join-Path $PSScriptRoot 'output'
}

$solution = Join-Path $PSScriptRoot 'Source/Bars.Mvvm.FluentApi.sln'
$project = Join-Path $PSScriptRoot 'Source/FluentApi.Generator/FluentApi.Generator.csproj'
$packageId = 'Bars.Mvvm.FluentApi.Generator'

function Invoke-DotNet {
    param([Parameter(ValueFromRemainingArguments = $true)][string[]]$Arguments)

    Write-Host "> dotnet $($Arguments -join ' ')" -ForegroundColor Cyan
    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet $($Arguments[0]) failed with exit code $LASTEXITCODE"
    }
}

if (Test-Path $Output) {
    Get-ChildItem $Output -Include '*.nupkg', '*.snupkg' -Recurse | Remove-Item -Force
}
else {
    New-Item -ItemType Directory -Path $Output | Out-Null
}

Invoke-DotNet restore $solution
Invoke-DotNet build $solution --configuration $Configuration --no-restore

if (-not $SkipTests) {
    Invoke-DotNet test $solution --configuration $Configuration --no-build
}

Invoke-DotNet pack $project --configuration $Configuration --no-build --output $Output

$package = Get-ChildItem $Output -Filter "$packageId.*.nupkg" | Select-Object -First 1
if ($null -eq $package) {
    throw "No $packageId package was found in $Output"
}
$version = $package.Name.Substring($packageId.Length + 1, $package.Name.Length - $packageId.Length - 1 - '.nupkg'.Length)

if (-not $KeepNuGetCache) {
    $globalPackages = $env:NUGET_PACKAGES
    if ([string]::IsNullOrEmpty($globalPackages)) {
        $globalPackages = Join-Path ([Environment]::GetFolderPath('UserProfile')) '.nuget/packages'
    }
    $cached = Join-Path $globalPackages "$($packageId.ToLowerInvariant())/$($version.ToLowerInvariant())"
    if (Test-Path $cached) {
        Remove-Item $cached -Recurse -Force
        Write-Host "Removed cached copy $cached"
    }
}

Write-Host ''
Write-Host "Packed $packageId $version" -ForegroundColor Green
Write-Host "  $($package.FullName)"
Write-Host "To use it from another project, add the folder as a package source once:"
Write-Host "  dotnet nuget add source `"$Output`" --name FluentApiLocal"
