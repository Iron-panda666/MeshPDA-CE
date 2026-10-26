param([switch]$Regression)
$ErrorActionPreference = 'Stop'
$taskRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
Push-Location $taskRoot
try {
    New-Item -ItemType Directory -Force -Path tmp | Out-Null
    $taskSources = @('tools\check_b117.cs','MeshPDA-CE\Core\AutoAdvertGate.cs','MeshPDA-CE\Core\MeshtasticDelivery.cs',
        'MeshPDA-CE\Core\MeshtasticCodec.cs','MeshPDA-CE\Core\MeshCoreProtocol.cs','MeshPDA-CE\Core\ProtoReader.cs',
        'MeshPDA-CE\Core\ChannelKey.cs','MeshPDA-CE\Core\AppPreferenceProfiles.cs','MeshPDA-CE\Core\AppPreferenceStore.cs','MeshPDA-CE\Models.cs')
    & 'C:\Windows\Microsoft.NET\Framework\v3.5\csc.exe' /nologo /out:tmp\check-b117.exe @taskSources
    if ($LASTEXITCODE -ne 0) { throw 'B117 checks did not compile.' }
    & .\tmp\check-b117.exe
    if ($LASTEXITCODE -ne 0) { throw 'B117 protocol/state checks failed.' }
    if ($Regression) { & .\tools\check_b110.ps1 }
} finally { Pop-Location }
