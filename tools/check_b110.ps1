param([string]$HoneywellSdkPath = '')
$ErrorActionPreference = 'Stop'
$taskRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$taskCompiler = 'C:\Windows\Microsoft.NET\Framework\v3.5\csc.exe'
$taskBuild = 'C:\Windows\Microsoft.NET\Framework\v3.5\MSBuild.exe'
function Invoke-Check([string]$Name,[string[]]$Sources) {
    $taskOutput = Join-Path 'tmp' ($Name+'.exe')
    $taskInputs=@($Sources | ForEach-Object {$_.Replace('/','\')})
    & $taskCompiler /nologo ('/out:'+$taskOutput) @taskInputs
    if($LASTEXITCODE -ne 0){throw ($Name+' compilation failed')}
    & (Join-Path $taskRoot $taskOutput)
    if($LASTEXITCODE -ne 0){throw ($Name+' checks failed')}
}
Push-Location $taskRoot
try {
    if(-not (Test-Path tmp)){New-Item -ItemType Directory tmp | Out-Null}
    $taskCore=@('MeshPDA-CE/Core/MeshCoreProtocol.cs','MeshPDA-CE/Core/MeshtasticCodec.cs','MeshPDA-CE/Core/ProtoReader.cs','MeshPDA-CE/Core/ChannelKey.cs','MeshPDA-CE/Models.cs')
    Invoke-Check 'check-b110' (@('tools/check_b110_features.cs','MeshPDA-CE/Core/AppPreferenceStore.cs','MeshPDA-CE/Core/AppPreferenceProfiles.cs','MeshPDA-CE/Core/MeshCoreTelemetry.cs','MeshPDA-CE/Core/PositionSharingPolicy.cs','MeshPDA-CE/Core/EmojiCatalog.cs','MeshPDA-CE/Core/ChatScrollPosition.cs','MeshPDA-CE/Core/DevScrollMath.cs','MeshPDA-CE/Core/MeshCoreRepeats.cs','MeshPDA-CE/Core/BridgeCommandReply.cs')+$taskCore)
    Invoke-Check 'check-position' (@('tools/check_position_transaction.cs','MeshPDA-CE/Core/RadioClient.cs','MeshPDA-CE/Core/RadioClient.NodeCleanup.cs','MeshPDA-CE/Core/BridgeHealth.cs')+$taskCore)
    Invoke-Check 'check-remote-cleanup' (@('tools/check_node_cleanup.cs','MeshPDA-CE/Core/RadioClient.cs','MeshPDA-CE/Core/RadioClient.NodeCleanup.cs','MeshPDA-CE/Core/BridgeHealth.cs')+$taskCore)
    Invoke-Check 'check-local-cleanup' @('tools/check_local_node_cleanup.cs','MeshPDA-CE/Core/LocalNodeCleanup.cs')
    Invoke-Check 'check-chat' @('tools/check_chat_navigation.cs','MeshPDA-CE/Core/ChatScrollPosition.cs','MeshPDA-CE/Core/DevScrollMath.cs','MeshPDA-CE/Core/EmojiCatalog.cs')
    Invoke-Check 'check-composer' @('tools/check_chat_composer.cs','MeshPDA-CE/Core/ChatComposer.cs','MeshPDA-CE/Core/ChatScrollPosition.cs','MeshPDA-CE/Core/DevScrollMath.cs','MeshPDA-CE/Core/EmojiCatalog.cs')
    Invoke-Check 'check-map' @('tools/check_map_clusters.cs','MeshPDA-CE/Core/MapClusterLayout.cs')
    Invoke-Check 'check-routing' (@('tools/check_meshcore_routing.cs','MeshPDA-CE/Core/MeshCoreRouting.cs')+$taskCore)
    Invoke-Check 'check-reception' (@('tools/check_message_reception.cs','MeshPDA-CE/Core/MessageReceptionInfo.cs')+$taskCore)
    Invoke-Check 'check-received' (@('tools/check_received_messages.cs','MeshPDA-CE/Core/MeshCoreReceivedMessages.cs')+$taskCore)
    Invoke-Check 'check-preferences' @('tools/check_app_preferences.cs','MeshPDA-CE/Core/AppPreferenceStore.cs','MeshPDA-CE/Core/DisplayUnits.cs','MeshPDA-CE/Core/UiLanguage.cs','MeshPDA-CE/Core/ImperialJokes.cs')
    Invoke-Check 'check-health' @('tools/check_bridge_health.cs','MeshPDA-CE/Core/BridgeHealth.cs')
    # Validate a generic PDA target without a proprietary Honeywell dependency.
    & $taskBuild MeshPDA-CE\MeshPDACE.csproj /t:Rebuild /p:Configuration=Release '/p:HoneywellSdkPath=nonexistent-sdk-for-generic-check.dll' '/p:OutputPath=..\tmp\B110-generic\' '/p:IntermediateOutputPath=..\tmp\B110-generic-obj\' /v:minimal > tmp/B110-generic-build.log
    if($LASTEXITCODE -ne 0){Get-Content tmp/B110-generic-build.log;throw 'Generic CF build failed'}
    if($HoneywellSdkPath.Length -gt 0){
        if(-not (Test-Path -LiteralPath $HoneywellSdkPath)){throw 'Device-owned Honeywell SDK is missing'}
        & $taskBuild MeshPDA-CE\MeshPDACE.csproj /t:Rebuild /p:Configuration=Release ('/p:HoneywellSdkPath='+$HoneywellSdkPath) /v:minimal > tmp/B110-build.log
        if($LASTEXITCODE -ne 0){Get-Content tmp/B110-build.log;throw 'Honeywell CF build failed'}
    }
    Write-Output 'B110 focused checks and genuine CF build(s) passed.'
} finally {Pop-Location}
