$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$collector = Join-Path $PSScriptRoot 'collect-multiplayer-logs.ps1'
$fixture = Join-Path ([System.IO.Path]::GetTempPath()) ('oc-mp-collector-test-' + [Guid]::NewGuid().ToString('N'))
$null = New-Item -ItemType Directory -Path $fixture
try {
    $log = Join-Path $fixture 'Player.log'
    $dll = Join-Path $fixture 'OrganizedCrime.dll'
    Set-Content -LiteralPath $log -Value @('normal line', 'ERROR: simulated failure', 'normal end')
    Set-Content -LiteralPath $dll -Value 'fixture only; not a game binary'
    $inputHash = (Get-FileHash -LiteralPath $log).Hash
    $options = @{
        Peer = 'Host'; MachineAlias = 'RigA'; AccountAlias = 'OwnerA'
        BuildKind = 'Diagnostic'; ArtifactIdentity = 'test-fixture'; GameBuild = 'fixture'
        Scenario = 'LateJoin'; LogPath = @($log); DllPath = @($dll); DestinationRoot = $fixture
    }
    $first = & $collector @options
    $second = & $collector @options
    if ($first -eq $second) { throw 'Collection destinations must be unique.' }
    if ((Get-FileHash -LiteralPath $log).Hash -ne $inputHash) { throw 'Collector modified input.' }
    $manifest = Get-Content -LiteralPath (Join-Path $first 'manifest.json') -Raw | ConvertFrom-Json
    if ($manifest.dllHashes[0].sha256 -ne (Get-FileHash -LiteralPath $dll).Hash) { throw 'DLL hash mismatch.' }
    if ($manifest.buildKind -ne 'Diagnostic' -or $manifest.scenario -ne 'LateJoin') { throw 'Identity lost.' }
    if (@(Get-ChildItem -LiteralPath $first -Filter '*.dll').Count -ne 0) { throw 'DLLs must only be hashed.' }
    if ((Get-Content -LiteralPath (Join-Path $first 'errors-first.txt') -Raw) -notmatch 'ERROR: simulated failure') { throw 'Error index missing.' }
    $saveFolder = New-Item -ItemType Directory -Path (Join-Path $fixture 'Saves/SaveGame_5')
    $before = @(Get-ChildItem -LiteralPath $fixture -Directory).Count
    $saveLog = Join-Path $saveFolder.FullName 'Player.log'
    Set-Content -LiteralPath $saveLog -Value 'a real file, so only the path check can reject it'
    $options.LogPath = @($saveLog)
    $message = ''
    try { & $collector @options | Out-Null } catch { $message = $_.Exception.Message }
    if ($message -ne 'Save and Cloud paths are forbidden.') { throw "Save path was not rejected: '$message'" }
    $options.LogPath = @($dll)
    $rejected = $false
    try { & $collector @options | Out-Null } catch { $rejected = $true }
    if (-not $rejected) { throw 'Non-log input was not rejected.' }
    if (@(Get-ChildItem -LiteralPath $fixture -Directory).Count -ne $before) { throw 'Invalid input created output.' }
    'PASS: unique destinations, input preservation, DLL hashes only, error index, save-path and extension rejection.'
}
finally {
    # Only the unique fixture created here; verify containment before recursive cleanup.
    $resolved = [System.IO.Path]::GetFullPath($fixture)
    $tempRoot = [System.IO.Path]::GetFullPath([System.IO.Path]::GetTempPath())
    if ($resolved.StartsWith($tempRoot, [System.StringComparison]::OrdinalIgnoreCase) -and
        ([System.IO.Path]::GetFileName($resolved)).StartsWith('oc-mp-collector-test-')) {
        Remove-Item -LiteralPath $resolved -Recurse -Force
    }
}
