param([string]$AppPath = 'tmp\portable-qr\app\MeshPDACE.exe')
$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path -Parent $PSScriptRoot
Push-Location $taskRoot
try {
    New-Item -ItemType Directory -Path 'tmp\portable-qr\checks' -Force | Out-Null
    $taskDecoder = 'ThirdParty\ZXing.Net-0.16.11\zxing.ce3.5.dll'
    & 'C:\Windows\Microsoft.NET\Framework\v3.5\csc.exe' /nologo /r:System.Drawing.dll /r:System.Windows.Forms.dll ('/r:' + $taskDecoder) /out:tmp\portable-qr\checks\check-portable-qr.exe tools\check_portable_qr.cs MeshPDA-CE\Core\BarcodeDecoder.cs MeshPDA-CE\Core\BarcodeImageHeader.cs MeshPDA-CE\Core\ScanTextSession.cs MeshPDA-CE\Core\ScanSources.cs
    if ($LASTEXITCODE -ne 0) { throw 'QR checks did not compile.' }
    Copy-Item -LiteralPath $taskDecoder -Destination 'tmp\portable-qr\checks\zxing.ce3.5.dll' -Force
    & .\tmp\portable-qr\checks\check-portable-qr.exe 'tmp\portable-qr\fixtures' (Resolve-Path -LiteralPath $AppPath).Path
    if ($LASTEXITCODE -ne 0) { throw 'QR decoder/input checks failed.' }
} finally { Pop-Location }
