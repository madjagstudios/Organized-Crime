[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidateSet('Host', 'Guest')][string]$Peer,
    [Parameter(Mandatory)][ValidatePattern('^[A-Za-z][A-Za-z0-9_-]{0,31}$')][string]$MachineAlias,
    [Parameter(Mandatory)][ValidatePattern('^[A-Za-z][A-Za-z0-9_-]{0,31}$')][string]$AccountAlias,
    [Parameter(Mandatory)][ValidateSet('ReleasedBaseline', 'Diagnostic')][string]$BuildKind,
    [Parameter(Mandatory)][string]$ArtifactIdentity,
    [Parameter(Mandatory)][string]$GameBuild,
    [Parameter(Mandatory)][ValidateSet('JoinBeforeLoad', 'LateJoin')][string]$Scenario,
    [Parameter(Mandatory)][string[]]$LogPath,
    [Parameter(Mandatory)][string[]]$DllPath,
    [Parameter(Mandatory)][string]$DestinationRoot
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Assert-OutsideSaveTree([string]$Path) {
    if ($Path -match '(?i)(^|[\\/])(Saves|SaveGame[^\\/]*|remote|steamcloud)([\\/]|$)') {
        throw 'Save and Cloud paths are forbidden.'
    }
}

function Assert-NoReparseAncestor([System.IO.FileSystemInfo]$Item) {
    for ($current = $Item; $null -ne $current; $current = $current.Parent) {
        if (($current.Attributes -band [System.IO.FileAttributes]::ReparsePoint) -ne 0) {
            throw 'Reparse points are forbidden for collection paths.'
        }
        # FileInfo has Directory, DirectoryInfo has Parent.
        if ($current -is [System.IO.FileInfo]) { $current = $current.Directory; break }
    }
    if ($Item -is [System.IO.FileInfo]) { Assert-NoReparseAncestor $Item.Directory }
}

function Resolve-InputFile([string]$Path, [string]$Extension) {
    $full = [System.IO.Path]::GetFullPath($Path)
    Assert-OutsideSaveTree $full
    if ([System.IO.Path]::GetExtension($full) -ine $Extension) {
        throw "Only explicit $Extension files are allowed in this input."
    }
    $item = Get-Item -LiteralPath $full
    if ($item -isnot [System.IO.FileInfo]) { throw 'Inputs must be individual files.' }
    Assert-NoReparseAncestor $item
    return $item
}

# Validate all inputs before creating a destination. Never search for logs, saves, or DLLs.
if ($LogPath.Count -eq 0 -or $DllPath.Count -eq 0) { throw 'At least one log and DLL are required.' }
if ([string]::IsNullOrWhiteSpace($ArtifactIdentity) -or [string]::IsNullOrWhiteSpace($GameBuild)) {
    throw 'Explicit artifact identity and game build are required.'
}
if (($MachineAlias + $AccountAlias + $ArtifactIdentity + $GameBuild) -match '\d{17}') {
    throw 'Use aliases and build identifiers, never Steam IDs.'
}
$logs = @($LogPath | ForEach-Object { Resolve-InputFile $_ '.log' })
$dlls = @($DllPath | ForEach-Object { Resolve-InputFile $_ '.dll' })
$rootPath = [System.IO.Path]::GetFullPath($DestinationRoot)
Assert-OutsideSaveTree $rootPath
$rootItem = Get-Item -LiteralPath $rootPath
if ($rootItem -isnot [System.IO.DirectoryInfo]) { throw 'DestinationRoot must be an existing directory.' }
Assert-NoReparseAncestor $rootItem

$destination = Join-Path $rootItem.FullName ("oc-mp-{0}-{1}-{2}" -f $Peer.ToLowerInvariant(), (Get-Date).ToUniversalTime().ToString('yyyyMMddTHHmmssfffZ'), [Guid]::NewGuid().ToString('N'))
$null = New-Item -ItemType Directory -Path $destination
$logRecords = @()
$errorLines = [System.Collections.Generic.List[string]]::new()
for ($i = 0; $i -lt $logs.Count; $i++) {
    $leaf = '{0:D2}-{1}' -f $i, $logs[$i].Name
    $copy = Join-Path $destination $leaf
    Copy-Item -LiteralPath $logs[$i].FullName -Destination $copy
    $logRecords += [ordered]@{ file = $leaf; sha256 = (Get-FileHash -LiteralPath $copy -Algorithm SHA256).Hash; bytes = (Get-Item -LiteralPath $copy).Length }
    # Error-first triage index; preserve full logs, bounded excerpts, no game/save inspection.
    $hits = @(Select-String -LiteralPath $copy -Pattern '(?i)(\berror\b|exception|\bfatal\b|\bfail(?:ed|ure)?\b)' | Select-Object -First 100)
    foreach ($hit in $hits) { $errorLines.Add(('{0}:{1}: {2}' -f $leaf, $hit.LineNumber, $hit.Line)) }
}
$dllRecords = @($dlls | ForEach-Object {
    [ordered]@{ file = $_.Name; sha256 = (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash; bytes = $_.Length }
})
$manifest = [ordered]@{
    schema = 1; collectedUtc = (Get-Date).ToUniversalTime().ToString('o'); peer = $Peer
    machineAlias = $MachineAlias; accountAlias = $AccountAlias; buildKind = $BuildKind
    artifactIdentity = $ArtifactIdentity; gameBuild = $GameBuild; scenario = $Scenario
    logs = $logRecords; dllHashes = $dllRecords
    note = 'Owner-supplied identity; verify released 2.0.0 provenance separately. Logs can contain private data; review before sharing. No save or Cloud files collected.'
}
$manifest | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $destination 'manifest.json') -Encoding UTF8
if ($errorLines.Count -eq 0) { $errorLines.Add('No matching error lines in supplied log snapshots; this does not prove a passing run.') }
$errorLines | Set-Content -LiteralPath (Join-Path $destination 'errors-first.txt') -Encoding UTF8
Write-Output $destination
