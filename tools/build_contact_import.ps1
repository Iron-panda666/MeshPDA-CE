param([switch]$Package, [string]$PackageOutput = 'tmp\portable-qr\MeshPDA-CE-ContactImport-Candidate.zip')
$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path -Parent $PSScriptRoot
Push-Location $taskRoot
try {
    $taskBuildRoot = Join-Path $taskRoot 'tmp\portable-qr'
    New-Item -ItemType Directory -Path $taskBuildRoot, (Join-Path $taskBuildRoot 'checks') -Force | Out-Null
    & 'C:\Program Files\Microsoft SDKs\Windows\v6.0A\Bin\RC.Exe' /fo (Join-Path $taskBuildRoot 'MeshPDACE_version.res') 'MeshPDA-CE\Assets\MeshPDACE_version.rc'
    if ($LASTEXITCODE -ne 0) { throw 'Candidate version resource failed' }
    & 'C:\Windows\Microsoft.NET\Framework\v3.5\MSBuild.exe' 'MeshPDA-CE\MeshPDACE.csproj' /t:Rebuild /p:Configuration=Release /p:DebugType=None /p:DebugSymbols=false '/p:OutputPath=..\tmp\portable-qr\app\' '/p:IntermediateOutputPath=..\tmp\portable-qr\obj\' ('/p:Win32Resource=' + (Join-Path $taskBuildRoot 'MeshPDACE_version.res')) /v:minimal
    if ($LASTEXITCODE -ne 0) { throw 'Genuine CF Release build failed' }
    & 'C:\Windows\Microsoft.NET\Framework\v3.5\csc.exe' /nologo /out:tmp\portable-qr\checks\check-scan-references.exe tools\check_scan_references.cs
    if ($LASTEXITCODE -ne 0) { throw 'Assembly checker failed to compile' }
    & .\tmp\portable-qr\checks\check-scan-references.exe (Join-Path $taskBuildRoot 'app')
    if ($LASTEXITCODE -ne 0) { throw 'Unexpected assembly references or decoder identity' }
    & .\tools\check_portable_qr.ps1
    if ($Package) {
        & py -3 tools\package_contact_import.py --app-dir (Join-Path $taskBuildRoot 'app') --output $PackageOutput
        if ($LASTEXITCODE -ne 0) { throw 'Candidate package validation failed' }
    }
} finally { Pop-Location }
