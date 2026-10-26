$ErrorActionPreference = 'Stop'
$taskRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
Push-Location $taskRoot
try {
    New-Item -ItemType Directory -Force -Path 'tmp' | Out-Null
    $taskSources = @('tools/check_a117_transport.cs', 'MeshPDA-CE/Core/RadioClient.cs', 'MeshPDA-CE/Core/RadioClient.NodeCleanup.cs',
        'MeshPDA-CE/Core/BridgeHealth.cs', 'MeshPDA-CE/Core/MeshtasticCodec.cs', 'MeshPDA-CE/Core/MeshtasticDelivery.cs',
        'MeshPDA-CE/Core/MeshCoreProtocol.cs', 'MeshPDA-CE/Core/ProtoReader.cs', 'MeshPDA-CE/Core/ChannelKey.cs', 'MeshPDA-CE/Models.cs')
    $taskOutput = Join-Path $taskRoot 'tmp/check-a117-transport.exe'
    $taskSources = @($taskSources | ForEach-Object { $_.Replace('/', '\') })
    & 'C:\Windows\Microsoft.NET\Framework\v3.5\csc.exe' /nologo /noconfig /nowin32manifest /r:System.dll ('/out:' + $taskOutput) @taskSources
    if ($LASTEXITCODE -ne 0) { throw 'A117 transport checks failed to compile.' }
    & $taskOutput
    if ($LASTEXITCODE -ne 0) { throw 'A117 synthetic transport checks failed.' }
} finally { Pop-Location }
