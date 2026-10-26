param(
    [Parameter(Mandatory=$true)][ValidatePattern('^[AB]\d+$')][string]$Version,
    [Parameter(Mandatory=$true)][string]$PackageName,
    [Parameter(Mandatory=$true)][string[]]$SourceArchive,
    [string]$Validation = 'Builds compiled; physical validation pending.',
    [string]$ResourceCompiler = 'C:\Program Files\Microsoft SDKs\Windows\v6.0A\Bin\RC.Exe',
    [string]$MSBuild = 'C:\Windows\Microsoft.NET\Framework\v3.5\MSBuild.exe',
    [string]$CabWiz = 'C:\Program Files (x86)\Windows Mobile 6 SDK\Tools\CabWiz\Cabwiz.exe'
)
$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path -Parent $PSScriptRoot
if ([IO.Path]::GetFileName($PackageName) -ne $PackageName -or -not $PackageName.EndsWith('.zip')) { throw 'PackageName must be a ZIP filename' }
Push-Location $taskRoot
try {
    $taskCommit = (& git rev-parse HEAD).Trim()
    if ($LASTEXITCODE -ne 0) { throw 'Cannot identify source commit' }
    $taskSourceFiles = @(& git ls-files MeshPDA-CE MeshPDA-Bridge-FW tools/build_release.ps1 tools/package_release.py)
    $taskDirty = @(& git status --porcelain -- MeshPDA-CE MeshPDA-Bridge-FW tools/build_release.ps1 tools/package_release.py)
    if ($taskDirty.Count -gt 0) { throw 'Commit source and packaging tools before building a tagged package' }
    $taskExpected = '0.3.' + $Version.Substring(1) + '.0'
    $taskConfig = Get-Content -LiteralPath 'MeshPDA-Bridge-FW\include\BridgeConfig.h' -Raw
    if ($taskConfig -notmatch ('"' + $Version + '"')) { throw 'M5 source identifier does not match Version' }
    $taskInputs = @{}
    foreach ($taskPath in $taskSourceFiles) { $taskInputs[$taskPath] = (Get-FileHash -LiteralPath $taskPath -Algorithm SHA256).Hash }
    $taskStage = Join-Path $taskRoot ('tmp\publish-' + $Version + '-' + (Get-Date -Format 'yyyyMMdd-HHmmssfff'))
    $taskCabFolder = Join-Path $taskStage 'cab-build'
    New-Item -ItemType Directory -Path $taskCabFolder -Force | Out-Null
    & $ResourceCompiler /fo 'MeshPDA-CE\Assets\MeshPDACE_version.res' 'MeshPDA-CE\Assets\MeshPDACE_version.rc'
    if ($LASTEXITCODE -ne 0) { throw 'Resource compilation failed' }
    & $MSBuild 'MeshPDA-CE\MeshPDACE.csproj' /t:Rebuild /p:Configuration=Release /v:minimal
    if ($LASTEXITCODE -ne 0) { throw 'PDA build failed' }
    $taskExe = Join-Path $taskRoot 'MeshPDA-CE\bin\Release\MeshPDACE.exe'
    if ((Get-Item -LiteralPath $taskExe).VersionInfo.FileVersion -ne $taskExpected) { throw 'PDA version mismatch' }
    Push-Location 'MeshPDA-Bridge-FW'
    try {
        & py -m platformio run -e m5stickc_plus2_bt_bridge
        if ($LASTEXITCODE -ne 0) { throw 'M5 build failed' }
    } finally { Pop-Location }
    $taskInf = @'
[Version]
Signature="$Windows NT$"
Provider="MeshPDA-CE contributors"
CESignature="$Windows CE$"
[CEDevice]
VersionMin=5.0
VersionMax=1000.0
ProcessorType=2577
[CEStrings]
AppName="MeshPDA-CE @VERSION@"
InstallDir="\Program Files\MeshPDA-CE"
[DefaultInstall]
CopyFiles=Files.Common
CEShortcuts=Shortcuts
[DestinationDirs]
Files.Common=0,%InstallDir%
Shortcuts=0,%CE11%
[SourceDisksNames]
1=,"MeshPDA-CE @VERSION@",,.
[SourceDisksFiles]
MeshPDACE.exe=1
zxing.ce3.5.dll=1
ZXing-Apache-2.0.txt=1
ZXing-ATTRIBUTION.md=1
ZXing-provenance.json=1
ZXing-upstream-evidence.json=1
ZXing-CF-source.zip=1
LICENSE=1
COPYRIGHT.md=1
LICENSE_STATUS.md=1
THIRD_PARTY_NOTICES.md=1
[Files.Common]
MeshPDACE.exe,,,0x00000000
zxing.ce3.5.dll,,,0x00000000
ZXing-Apache-2.0.txt,,,0x00000000
ZXing-ATTRIBUTION.md,,,0x00000000
ZXing-provenance.json,,,0x00000000
ZXing-upstream-evidence.json,,,0x00000000
ZXing-CF-source.zip,,,0x00000000
LICENSE,,,0x00000000
COPYRIGHT.md,,,0x00000000
LICENSE_STATUS.md,,,0x00000000
THIRD_PARTY_NOTICES.md,,,0x00000000
[Shortcuts]
%AppName%,0,MeshPDACE.exe,%InstallDir%
'@
    $taskInfPath = Join-Path $taskCabFolder 'MeshPDACE.inf'
    Set-Content -LiteralPath $taskInfPath -Value $taskInf.Replace('@VERSION@',$Version) -Encoding ASCII
    Copy-Item -LiteralPath $taskExe -Destination (Join-Path $taskCabFolder 'MeshPDACE.exe')
    Copy-Item 'ThirdParty\ZXing.Net-0.16.11\zxing.ce3.5.dll' (Join-Path $taskCabFolder 'zxing.ce3.5.dll')
    $taskDecoderNotices = @{'LICENSE.txt'='ZXing-Apache-2.0.txt'; 'ATTRIBUTION.md'='ZXing-ATTRIBUTION.md'; 'provenance.json'='ZXing-provenance.json'; 'upstream-release-evidence.json'='ZXing-upstream-evidence.json'; 'ZXing.Net-0.16.11-CF-source.zip'='ZXing-CF-source.zip'}
    foreach ($taskPair in $taskDecoderNotices.GetEnumerator()) {
        Copy-Item (Join-Path 'ThirdParty\ZXing.Net-0.16.11' $taskPair.Key) (Join-Path $taskCabFolder $taskPair.Value)
    }
    foreach ($taskNotice in @('LICENSE', 'COPYRIGHT.md', 'LICENSE_STATUS.md', 'THIRD_PARTY_NOTICES.md')) {
        Copy-Item -LiteralPath (Join-Path $taskRoot $taskNotice) -Destination (Join-Path $taskCabFolder $taskNotice)
    }
    # CabWiz resolves SourceDisksNames relative paths from its working directory.
    # Building elsewhere can silently pick an older EXE with the same filename.
    Push-Location $taskCabFolder
    try {
        & $CabWiz $taskInfPath /dest $taskCabFolder /err (Join-Path $taskCabFolder 'cabwiz.err')
        if ($LASTEXITCODE -ne 0 -or -not (Test-Path -LiteralPath (Join-Path $taskCabFolder 'MeshPDACE.CAB'))) { throw 'CAB build failed' }
    } finally { Pop-Location }
    $taskCabInspect = Join-Path $taskCabFolder 'inspect'
    New-Item -ItemType Directory -Path $taskCabInspect -Force | Out-Null
    & "$env:SystemRoot\System32\expand.exe" -F:* (Join-Path $taskCabFolder 'MeshPDACE.CAB') $taskCabInspect | Out-Null
    if ($LASTEXITCODE -ne 0) { throw 'Cannot inspect CAB' }
    $taskExeHash = (Get-FileHash -LiteralPath $taskExe -Algorithm SHA256).Hash
    $taskMatchingMembers = @(Get-ChildItem -LiteralPath $taskCabInspect -File | Where-Object { (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash -eq $taskExeHash })
    if ($taskMatchingMembers.Count -ne 1) { throw 'CAB does not contain the identical portable EXE' }
    Copy-Item -LiteralPath $taskExe -Destination (Join-Path $taskStage 'MeshPDACE.exe')
    $taskCabDestination = Join-Path $taskStage ('MeshPDA-CE\CAB\MeshPDA-CE-' + $Version + '.ARM.CAB')
    New-Item -ItemType Directory -Path (Split-Path -Parent $taskCabDestination) -Force | Out-Null
    Copy-Item -LiteralPath (Join-Path $taskCabFolder 'MeshPDACE.CAB') -Destination $taskCabDestination
    # Public packages use one Bluedroid application for all four A-button modes.
    $taskVariants = @{'Unified'='m5stickc_plus2_bt_bridge'}
    foreach ($taskVariant in $taskVariants.GetEnumerator()) {
        $taskDestination = Join-Path $taskStage ('MeshPDA-CE\firmware\' + $taskVariant.Key + '\MeshPDA-Bridge-FW-' + $Version + '-M5StickC-PLUS2-' + $taskVariant.Key + '.bin')
        New-Item -ItemType Directory -Path (Split-Path -Parent $taskDestination) -Force | Out-Null
        Copy-Item -LiteralPath ('MeshPDA-Bridge-FW\.pio\build\' + $taskVariant.Value + '\firmware.bin') -Destination $taskDestination
    }
    foreach ($taskPath in $taskSourceFiles) {
        if ((Get-FileHash -LiteralPath $taskPath -Algorithm SHA256).Hash -ne $taskInputs[$taskPath]) { throw ('Build modified source input: ' + $taskPath) }
    }
    $taskRecord = Join-Path $taskStage 'build-record.json'
    @{ source_input_sha256=$taskInputs; msbuild=$MSBuild; resource_compiler=$ResourceCompiler; cabwiz=$CabWiz;
       platformio=((& py -m platformio --version) -join ' '); environments=@('m5stickc_plus2_bt_bridge');
       built_at_utc=(Get-Date).ToUniversalTime().ToString('o') } | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $taskRecord -Encoding UTF8
    $taskSourceArguments = @()
    foreach ($taskSourceZip in $SourceArchive) { $taskSourceArguments += @('--source-archive', $taskSourceZip) }
    & py 'tools\package_release.py' --version $Version --artifact-root $taskStage --output (Join-Path $taskRoot ('ReleasePackages\' + $PackageName)) --source-commit $taskCommit --build-record $taskRecord --validation $Validation @taskSourceArguments
    if ($LASTEXITCODE -ne 0) { throw 'Release packaging failed' }
    Write-Output ('Source commit: ' + $taskCommit)
    Write-Output ('Build staging: ' + $taskStage)
} finally { Pop-Location }
