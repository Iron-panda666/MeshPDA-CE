param([switch]$Regression)
$ErrorActionPreference='Stop'
$taskRepo=Split-Path -Parent $PSScriptRoot
Push-Location $taskRepo
try {
    New-Item -ItemType Directory tmp -Force | Out-Null
    $taskCompiler='C:\Windows\Microsoft.NET\Framework\v3.5\csc.exe'
    & $taskCompiler /nologo /out:tmp\check-a118.exe tools\check_a118_setup.cs MeshPDA-CE\Core\BridgeWifiProtocol.cs MeshPDA-CE\Core\MeshtasticChatRoute.cs MeshPDA-CE\Core\MeshtasticCodec.cs MeshPDA-CE\Core\ProtoReader.cs MeshPDA-CE\Core\ChannelKey.cs MeshPDA-CE\Core\MeshCoreProtocol.cs MeshPDA-CE\Models.cs
    if($LASTEXITCODE -ne 0){throw 'A118 checks did not compile'}
    & .\tmp\check-a118.exe
    if($LASTEXITCODE -ne 0){throw 'A118 checks failed'}
    if($Regression){ & .\tools\check_a117_transport.ps1; & .\tools\check_b117.ps1 }
}finally{Pop-Location}
