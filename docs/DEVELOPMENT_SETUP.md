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

The generated `MeshPDACE.exe` is under `MeshPDA-CE\bin\Release`; it is local build output. Confirm its version metadata before packaging. The current downloadable A64 bundle and retained packages are indexed under `ReleasePackages/`.

## M5StickC PLUS2 bridge

Install Python 3, Git and PlatformIO Core. To build the Bluetooth Classic SPP + BLE bridge:

```powershell
cd MeshPDA-Bridge-FW
py -m pip install --upgrade platformio
py -m platformio run -e m5stickc_plus2_bt_bridge
```

To build the Wi-Fi + BLE bridge, use `py -m platformio run -e m5stickc_plus2` instead. These paths use separate ESP32 Bluetooth implementations; see the root README for the stack rationale. PlatformIO downloads the pinned Arduino ESP32 framework and libraries. The BT bridge pre-build script applies idempotent diagnostics and BLE scan-name merging to that local framework package.

For upload or UART monitoring, use the actual M5 port shown by Device Manager. Do not assume COM3 on a different PC. UART is 115200 baud; avoid toggling DTR/RTS on open if possible because some serial tools reset the M5.

## Hardware and user data

The development PDA's outgoing Bluetooth SPP port was COM4; the assigned port varies by device. The A64 field pairing used display name `MeshPDA-Bridge` and PIN `1234`.

The portable bundle is in `ReleasePackages/` and includes the matching A64 app/M5 image, ARM CAB, instructions, checksums and empty log/data/maps/backup folder scaffolding. It contains no personal logs, contacts, credentials or map tiles. When updating an existing PDA folder, preserve its populated `logs`, `data`, `backup` and `maps`; replace only files intended for update.
