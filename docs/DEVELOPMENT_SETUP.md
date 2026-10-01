# Development setup on Windows

This repository has two separate build toolchains. Clone the repository and switch to the active experiment branch before building:

```powershell
git clone https://github.com/Iron-panda666/MeshPDA-CE.git
cd MeshPDA-CE
git switch experiment/03-B64-bt-spp-diagnostics
```

## PDA application

Install Visual Studio 2008, the Windows Mobile 6 Professional SDK, and .NET Compact Framework 3.5 development tools. The project targets the legacy Windows Mobile/PocketPC APIs and cannot be built with modern .NET alone. From the repository root, build the Release configuration:

```powershell
& 'C:\Program Files\Microsoft SDKs\Windows\v6.0A\Bin\RC.Exe' /fo 'MeshPDA-CE\Assets\MeshPDACE_version.res' 'MeshPDA-CE\Assets\MeshPDACE_version.rc'
& 'C:\Windows\Microsoft.NET\Framework\v3.5\MSBuild.exe' 'MeshPDA-CE\MeshPDACE.csproj' /t:Build /p:Configuration=Release /v:minimal
```

The generated executable is local build output under `MeshPDA-CE\bin\Release`; it is normally excluded from source Git. The active B64 experiment branch also carries an explicitly requested, downloadable B71 test ZIP under `ReleasePackages/`.

## M5StickC PLUS2 bridge

Install Python 3, Git, and PlatformIO Core. From the firmware folder, build the experimental SPP environment:

```powershell
cd MeshPDA-Bridge-FW
py -m pip install --upgrade platformio
py -m platformio run -e m5stickc_plus2_b64
```

PlatformIO downloads the pinned Arduino ESP32 framework and libraries. The B64 pre-build script adds pairing diagnostics to that local framework copy; it is idempotent. Connect the M5 over USB and select the port reported by Device Manager before uploading. Do not assume COM3 from another PC. Use `py -m platformio device monitor -b 115200 -p COMx` to capture the M5 UART log; redact addresses, passkeys and private node/contact data before sharing logs.

## Hardware and test files

The PDA executable and firmware binaries are build outputs, not source files; rebuild them on the new PC or transfer the verified build separately. Pair the Windows Mobile PDA with the M5 and create/select its outgoing Bluetooth SPP COM port on the PDA. The current field check uses COM4, but the assigned port may differ. No successful end-to-end PDA-to-MeshCore data flow has been confirmed yet; see `CODEX_HANDOFF.md` and Issue #10 for the current evidence and next device check.

Personal photos, raw PDA logs, SD-card contents and credentials are not tracked in Git. Keep them local and sanitize before attaching evidence to an Issue.
