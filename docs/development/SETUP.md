# Development setup on Windows

MeshPDA-CE has two toolchains. Clone the repository and use the main branch for current source:

```powershell
git clone https://github.com/Iron-panda666/MeshPDA-CE.git
cd MeshPDA-CE
git switch main
```

## PDA application

Install Visual Studio 2008, the Windows Mobile 6 Professional SDK and .NET Compact Framework 3.5 development tools. Modern .NET alone cannot build the legacy Windows Mobile/PocketPC target.

```powershell
& 'C:\Program Files\Microsoft SDKs\Windows\v6.0A\Bin\RC.Exe' /fo 'MeshPDA-CE\Assets\MeshPDACE_version.res' 'MeshPDA-CE\Assets\MeshPDACE_version.rc'
& 'C:\Windows\Microsoft.NET\Framework\v3.5\MSBuild.exe' 'MeshPDA-CE\MeshPDACE.csproj' /t:Build /p:Configuration=Release /v:minimal
```

The generated `MeshPDACE.exe` is under `MeshPDA-CE\bin\Release`; it is local build output. Confirm its version metadata before packaging. The current paired A79 bundle and retained packages are indexed under `ReleasePackages/`.

## M5StickC PLUS2 bridge

Install Python 3, Git and PlatformIO Core. To build the Bluetooth Classic SPP + BLE bridge:

```powershell
cd MeshPDA-Bridge-FW
py -m pip install --upgrade platformio
py -m platformio run -e m5stickc_plus2_bt_bridge
```

This unified environment also supports Wi-Fi PDA transport; A79 publishes only this image for all four A-button modes. Both BLE routes use Bluedroid. The historical `m5stickc_plus2` NimBLE environment remains a reference build option, not a second current firmware. PlatformIO downloads the pinned Arduino ESP32 framework and libraries. The pre-build script applies idempotent diagnostics and BLE scan-name merging to that local framework package.

For upload or UART monitoring, use the actual M5 port shown by Device Manager. Do not assume COM3 on a different PC. UART is 115200 baud; avoid toggling DTR/RTS on open if possible because some serial tools reset the M5.

## Hardware and user data

The development PDA's outgoing Bluetooth SPP port was COM4; the assigned port varies by device. Pairing used display name `MeshPDA-Bridge` and PIN `1234`.

The portable bundle is in `ReleasePackages/` and includes the paired A79 app/one unified M5 image, ARM CAB, instructions, checksums and empty log/data/maps/backup/UART folder scaffolding. Extract to the SD root and start the root EXE. It contains no personal logs, contacts, credentials or map tiles. When updating an existing PDA folder, preserve its populated `logs`, `data`, `backup` and `maps`; replace only files intended for update.

## Building a complete paired package

Compile the RC resource before committing the intended source and packaging tools; the helper rejects source inputs changed by its own rebuild. From the repository root:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools/build_release.ps1 -Version A79 -PackageName MeshPDA-CE-Ver-03-A79-UnifiedBridgeMilestone.zip -Validation 'Both BLE routes initially confirmed in the B79 candidate; A79 changes public metadata. Fresh incoming messages, prolonged stability, reverse switching, TCP targets and CAB installation remain pending.'
```

The helper rebuilds PDA resources/EXE, one unified PLUS2 firmware and ARM CAB, byte-checks the extracted CAB EXE against the portable EXE, then packages only three named binaries plus generated instructions, scaffold directories, hashes and a source/build record. It refuses an existing output ZIP and checks that the build did not alter source inputs. It does not upload firmware or touch SD data. Tool paths can be overridden with `-ResourceCompiler`, `-MSBuild` and `-CabWiz`.

The unified PLUS2 build pins ESP32 platform 7.0.1, Arduino core 2.0.17, M5Unified 0.2.18 and M5GFX 0.2.25. Only the historical Wi-Fi environment uses NimBLE-Arduino 1.4.3. A74 BT and A76/A77 Wi-Fi images/ZIPs/source references are permanently protected. Retained historical binaries do not gain an invented Git source identity from reference snapshots.
