param(
    [string]$ReleaseDir = (Join-Path $PSScriptRoot "Releases"),
    [switch]$SkipDeploy
)

$ErrorActionPreference = "Stop"

$root = $PSScriptRoot
$project = Join-Path $root "src\IsntItReallyFunHuh\IsntItReallyFunHuh.csproj"
$props = Join-Path $root "Directory.Build.props"

function Get-BuildProperty {
    param(
        [xml]$Xml,
        [string]$FilePath,
        [string]$Name
    )

    $value = $Xml.Project.PropertyGroup.$Name | Where-Object { $_ } | Select-Object -First 1
    if (-not $value) {
        throw "Property '$Name' is missing from $FilePath."
    }

    return [string]$value
}

function Add-ZipEntries {
    param(
        [string]$SourceDir,
        [string]$ZipPath
    )

    Add-Type -AssemblyName System.IO.Compression
    Add-Type -AssemblyName System.IO.Compression.FileSystem

    if (Test-Path -LiteralPath $ZipPath) {
        Remove-Item -LiteralPath $ZipPath -Force
    }

    $archive = [System.IO.Compression.ZipFile]::Open($ZipPath, [System.IO.Compression.ZipArchiveMode]::Create)
    try {
        Get-ChildItem -LiteralPath $SourceDir -Recurse -File | ForEach-Object {
            # Always forward slashes: Thunderstore and Linux mod managers expect POSIX paths.
            $entryName = $_.FullName.Substring($SourceDir.Length + 1).Replace("\", "/")
            [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile(
                $archive,
                $_.FullName,
                $entryName,
                [System.IO.Compression.CompressionLevel]::Optimal
            ) | Out-Null
        }
    }
    finally {
        $archive.Dispose()
    }
}

[xml]$csproj = Get-Content -LiteralPath $project -Raw
[xml]$buildProps = Get-Content -LiteralPath $props -Raw

$assemblyName = Get-BuildProperty $csproj $project "AssemblyName"
$version = Get-BuildProperty $csproj $project "Version"
$packageName = Get-BuildProperty $csproj $project "ThunderstoreName"
$description = Get-BuildProperty $csproj $project "ThunderstoreDescription"
$team = Get-BuildProperty $buildProps $props "ThunderstoreTeam"
$website = $buildProps.Project.PropertyGroup.RepositoryUrl | Where-Object { $_ } | Select-Object -First 1
if (-not $website) {
    $website = ""
}

$dependencies = @()
foreach ($dependency in $csproj.Project.ItemGroup.ThunderstoreDependency) {
    if (-not $dependency) {
        continue
    }

    $dependencies += "$($dependency.Include)-$($dependency.Version)"
}

# Thunderstore rejects the upload before it reads a single file if any of these are wrong.
if ($packageName -notmatch "^[A-Za-z0-9_]+$") {
    throw "ThunderstoreName '$packageName' may only contain letters, digits and underscores."
}

if ($version -notmatch "^\d+\.\d+\.\d+$") {
    throw "Version '$version' must look like 1.2.3."
}

if ($description.Length -gt 250) {
    throw "ThunderstoreDescription is $($description.Length) characters; the limit is 250."
}

Write-Host "Building $assemblyName $version (Release)..." -ForegroundColor Cyan
$buildArgs = @("build", $project, "-c", "Release", "--nologo")
if ($SkipDeploy) {
    $buildArgs += "-p:DeployModFiles=false"
}
# The script produces the upload archive; ThunderPipe's own pack would duplicate it.
$buildArgs += "-p:RunThunderPipePackAfterBuild=false"
& dotnet @buildArgs
if ($LASTEXITCODE -ne 0) {
    throw "dotnet build failed with exit code $LASTEXITCODE."
}

$dll = Join-Path $root "artifacts\bin\IsntItReallyFunHuh\release\$assemblyName.dll"
if (-not (Test-Path -LiteralPath $dll)) {
    throw "Built assembly not found at $dll."
}

$packageDir = Join-Path $root "artifacts\package"
if (Test-Path -LiteralPath $packageDir) {
    Remove-Item -LiteralPath $packageDir -Recurse -Force
}

$pluginDir = Join-Path $packageDir "BepInEx\plugins"
New-Item -ItemType Directory -Force -Path $pluginDir | Out-Null

Copy-Item -LiteralPath $dll -Destination (Join-Path $pluginDir "$assemblyName.dll") -Force

foreach ($file in @("README.md", "CHANGELOG.md", "icon.png", "LICENSE")) {
    $source = Join-Path $root $file
    if (-not (Test-Path -LiteralPath $source)) {
        throw "Required package file '$file' is missing from $root."
    }

    Copy-Item -LiteralPath $source -Destination (Join-Path $packageDir $file) -Force
}

$icon = Join-Path $packageDir "icon.png"
Add-Type -AssemblyName System.Drawing
$image = [System.Drawing.Image]::FromFile($icon)
try {
    if ($image.Width -ne 256 -or $image.Height -ne 256) {
        Write-Warning "icon.png is $($image.Width)x$($image.Height); Thunderstore expects exactly 256x256."
    }
}
finally {
    $image.Dispose()
}

function ConvertTo-JsonText {
    param([string]$Value)
    return (ConvertTo-Json -InputObject $Value -Compress)
}

$dependencyJson = @()
foreach ($dependency in $dependencies) {
    $dependencyJson += "    " + (ConvertTo-JsonText $dependency)
}

$dependencyBlock = if ($dependencyJson.Count -eq 0) {
    ""
}
else {
    $dependencyJson -join ",`n"
}

# Hand-written layout: ConvertTo-Json's default output is valid but ugly to read in a PR.
$manifestJson = @"
{
  "name": $(ConvertTo-JsonText $packageName),
  "version_number": $(ConvertTo-JsonText $version),
  "website_url": $(ConvertTo-JsonText ([string]$website)),
  "description": $(ConvertTo-JsonText $description),
  "dependencies": [
$dependencyBlock
  ]
}
"@

[System.IO.File]::WriteAllText(
    (Join-Path $packageDir "manifest.json"),
    $manifestJson,
    (New-Object System.Text.UTF8Encoding($false))
)

New-Item -ItemType Directory -Force -Path $ReleaseDir | Out-Null
$zip = Join-Path $ReleaseDir "$team-$packageName-$version.zip"
Add-ZipEntries -SourceDir $packageDir -ZipPath $zip

$size = [math]::Round((Get-Item -LiteralPath $zip).Length / 1KB, 1)
$hash = (Get-FileHash -LiteralPath $dll -Algorithm SHA256).Hash

Write-Host ""
Write-Host "Upload archive: $zip" -ForegroundColor Green
Write-Host "Size: $size KB"
Write-Host "DLL SHA-256: $hash"
Write-Host ""
Write-Host "Contents:"
Get-ChildItem -LiteralPath $packageDir -Recurse -File | ForEach-Object {
    $name = $_.FullName.Substring($packageDir.Length + 1).Replace("\", "/")
    Write-Host ("  {0}  ({1} bytes)" -f $name, $_.Length)
}

Write-Output $zip
