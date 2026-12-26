<#
Builds the Thunderstore package for Organized Crime.

Output: dist\MadJagStudios-OrganizedCrime-<version>.zip containing
  manifest.json, README.md, CHANGELOG.md, icon.png, LICENSE at the root and Mods\OrganizedCrime.dll,
the layout Thunderstore expects for a MelonLoader mod. The same zip is what Nexus takes.

Usage, from anywhere:
  powershell -ExecutionPolicy Bypass -File packaging\build-package.ps1            (builds Release first)
  powershell -ExecutionPolicy Bypass -File packaging\build-package.ps1 -SkipBuild  (packages the DLL already in bin\Release)
  pwsh -File packaging/build-package.ps1 -BetaGamePath <isolated game folder>  (manual candidate only)
  Add -Candidate rc2 to either command to keep that build in dist\rc2 without replacing earlier archives.

The version comes from packaging\thunderstore\manifest.json and must match the MelonInfo version in
tools\OrganizedCrime\Mod.cs; the script refuses to package a mismatch.
#>
param(
    [switch]$SkipBuild,
    [string]$BetaGamePath,
    [ValidatePattern('^rc[0-9]+$')][string]$Candidate
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$packaging = Join-Path $root "packaging\thunderstore"
$project = Join-Path $root "tools\OrganizedCrime\OrganizedCrime.csproj"
$dll = Join-Path $root "tools\OrganizedCrime\bin\Release\net6.0\OrganizedCrime.dll"
$modSource = Join-Path $root "tools\OrganizedCrime\Mod.cs"
$dist = Join-Path $root "dist"
if ($Candidate) { $dist = Join-Path $dist $Candidate }

$manifest = Get-Content (Join-Path $packaging "manifest.json") -Raw | ConvertFrom-Json
$version = $manifest.version_number
if ($manifest.description.Length -gt 250) { throw "manifest description is $($manifest.description.Length) characters; Thunderstore allows 250." }

$modText = Get-Content $modSource -Raw
if ($PSBoundParameters.ContainsKey("BetaGamePath")) {
    # The manual archive uses the player instructions from the release notes.
    # Keep this archive outside the release workflow's upload pattern.
    if ($SkipBuild -or [string]::IsNullOrWhiteSpace($BetaGamePath)) {
        throw "A manual candidate requires a fresh build against an explicit game folder."
    }
    $game = (Resolve-Path -LiteralPath $BetaGamePath).Path
    if (!(Test-Path -LiteralPath (Join-Path $game "MelonLoader/Il2CppAssemblies/Assembly-CSharp.dll"))) {
        throw "No generated IL2CPP assemblies at the selected game path."
    }
    $notes = Get-Content (Join-Path $root "docs/RELEASE-NOTES.md") -Raw -Encoding UTF8
    if ($notes -notmatch '(?ms)\A(# [^\r\n]+\r?\n\s*## (\d+\.\d+\.\d+) candidate\b.*?)(?=^## |\z)') {
        throw "Missing candidate release notes."
    }
    $readme = $Matches[1]
    $version = $Matches[2]
    if ($version -ne $manifest.version_number) { throw "Candidate and store versions disagree." }
    if ($modText -notmatch ('(?s)MelonInfo\(\s*typeof\([^)]+\),\s*"Organized Crime",\s*"' + [regex]::Escape($version) + '"')) {
        throw "Candidate and MelonInfo versions disagree."
    }
    & dotnet build $project -c Release --no-restore "-p:ScheduleOnePath=$game"
    if ($LASTEXITCODE -ne 0) { throw "Candidate build failed." }
    New-Item -ItemType Directory -Force $dist | Out-Null
    $zipPath = Join-Path $dist "OrganizedCrime-$version-manual-beta.zip"
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $zip = [System.IO.Compression.ZipFile]::Open($zipPath, [System.IO.Compression.ZipArchiveMode]::Create)
    try {
        [void][System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $dll, "Mods/OrganizedCrime.dll")
        [void][System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, (Join-Path $root "LICENSE"), "LICENSE")
        $writer = [System.IO.StreamWriter]::new($zip.CreateEntry("README.md").Open())
        try { $writer.Write($readme) } finally { $writer.Dispose() }
    } finally { $zip.Dispose() }
    Get-FileHash -LiteralPath $zipPath, $dll -Algorithm SHA256
    return
}
if ($modText -notmatch ('(?s)MelonInfo\(\s*typeof\([^)]+\),\s*"Organized Crime",\s*"' + [regex]::Escape($version) + '"')) {
    throw "Mod.cs does not carry MelonInfo version `"$version`"; bump Mod.cs and its reachability test first."
}

if (-not $SkipBuild) {
    & dotnet build $project -c Release --no-restore
    if ($LASTEXITCODE -ne 0) { throw "Release build failed." }
}
if (-not (Test-Path $dll)) { throw "Release DLL not found at $dll" }

Add-Type -AssemblyName System.Drawing
$icon = Join-Path $packaging "icon.png"
$image = [System.Drawing.Image]::FromFile($icon)
try {
    if ($image.Width -ne 256 -or $image.Height -ne 256) { throw "icon.png must be 256 by 256; it is $($image.Width) by $($image.Height)." }
} finally { $image.Dispose() }

New-Item -ItemType Directory -Force $dist | Out-Null
$zipPath = Join-Path $dist "MadJagStudios-OrganizedCrime-$version.zip"
if ($Candidate -and (Test-Path -LiteralPath $zipPath)) { throw "Candidate already exists. Choose another -Candidate rc number." }
if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = [System.IO.Compression.ZipFile]::Open($zipPath, [System.IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($name in @("manifest.json", "README.md", "CHANGELOG.md", "icon.png")) {
        [void][System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, (Join-Path $packaging $name), $name)
    }
    [void][System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, (Join-Path $root "LICENSE"), "LICENSE")
    [void][System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $dll, "Mods/OrganizedCrime.dll")
} finally { $zip.Dispose() }

$dllHash = (Get-FileHash $dll -Algorithm SHA256).Hash.ToLower()
$zipHash = (Get-FileHash $zipPath -Algorithm SHA256).Hash.ToLower()
Write-Output "package  $zipPath"
Write-Output "zip      sha256 $zipHash"
Write-Output "dll      sha256 $dllHash"
Write-Output "entries:"
$zip = [System.IO.Compression.ZipFile]::OpenRead($zipPath)
try { $zip.Entries | ForEach-Object { Write-Output "  $($_.FullName)  $($_.Length) bytes" } } finally { $zip.Dispose() }
