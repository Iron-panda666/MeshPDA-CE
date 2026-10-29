# Development setup on Windows

This is the build route for developers. For a prepared download, use the installation guide instead. The PDA needs its old Compact Framework toolchain; installing the newest .NET won't persuade it to become a desktop app.

For normal installation use the [prepared packages and first-start guide](../user-guides/INSTALLATION_AND_FIRST_START.md). Source compilation is an optional developer path. MeshPDA-CE has two toolchains. Clone the repository, then switch to the branch you intend to build:

```powershell
git clone https://github.com/Iron-panda666/MeshPDA-CE.git
cd MeshPDA-CE
git switch <branch>
```

## PDA application

Install Visual Studio 2008, the Windows Mobile 6 Professional SDK and .NET Compact Framework 3.5 development tools. Modern .NET alone can't build the legacy Windows Mobile/PocketPC target.

```powershell
& 'C:\Program Files\Microsoft SDKs\Windows\v6.0A\Bin\RC.Exe' /fo 'MeshPDA-CE\Assets\MeshPDACE_version.res' 'MeshPDA-CE\Assets\MeshPDACE_version.rc'
& 'C:\Windows\Microsoft.NET\Framework\v3.5\MSBuild.exe' 'MeshPDA-CE\MeshPDACE.csproj' /t:Build /p:Configuration=Release /v:minimal
```

The generated `MeshPDACE.exe` is under `MeshPDA-CE\bin\Release`. It is local build output. Confirm its version metadata before packaging. The A116 source optionally references the locally installed Honeywell DecodeAssembly SDK at `C:\Program Files (x86)\Honeywell\SDK for Windows Embedded Handheld\Assemblies_CF3`; the proprietary DLL isn't in Git. Builds without it keep manual QR/key import and disable Honeywell scanning. The A116 pair, separate QR candidate and historical packages are indexed under `ReleasePackages/`.

## M5StickC PLUS2 bridge

Install Python 3, Git and PlatformIO Core. Build the unified Bluetooth Classic SPP + BLE bridge firmware:

```powershell
cd MeshPDA-Bridge-FW
py -m pip install --upgrade platformio
py -m platformio run -e m5stickc_plus2_bt_bridge
```

The unified firmware supports both Wi-Fi and Bluetooth PDA transports and all four A-button routes. The normal PDA modes are WiFi>Bridge>BLE and BT>Bridge>BLE; TCP-target modes are intended for expert use. One Bluedroid host serves BLE and Classic SPP on the shared controller. The historical Wi-Fi-only NimBLE environment is a reference build, not a second current firmware. PlatformIO downloads the pinned Arduino ESP32 framework and libraries. The pre-build script applies idempotent diagnostics and BLE scan-name merging to that local framework package.

For upload or UART monitoring, use the actual M5 port shown by Device Manager. Do not assume a COM number on another PC. UART is 115200 baud. Avoid toggling DTR/RTS when opening the port if possible, because some serial tools reset the M5.

## Hardware and user data

The development PDA's outgoing Bluetooth SPP port was COM4; the assigned port varies by device. Pairing used display name `MeshPDA-Bridge` and PIN `1234`.

Keep personal logs, contacts, channel/identity backups and map tiles out of Git. Do not overwrite the user's maps or data while preparing or deploying an explicitly requested package. A source build or documentation push doesn't deploy PDA/M5 hardware. Keep candidate/device acceptance separate.

## Product package builds

A product package is a separate, explicitly requested release task. It includes the PDA EXE, matching ARM CAB, one unified M5 image, user instructions, source/build identity, SHA-256 manifest and empty logs/data/backup/maps folders. Build it from committed source inputs; record compilation and device validation separately. A GitHub Release or version tag isn't created for B-series development candidates unless the user explicitly asks for one.

The unified PLUS2 build pins ESP32 platform 7.0.1, Arduino core 2.0.17, M5Unified 0.2.18 and M5GFX 0.2.25. The historical Wi-Fi environment uses NimBLE-Arduino 1.4.3. A74 BT and A76/A77 Wi-Fi images, ZIPs and source references are permanently protected.

## Arduino IDE

The project uses the Arduino framework through PlatformIO; Arduino IDE alone doesn't reproduce its pinned flags/libraries or framework pre-build patch. No validated Arduino IDE sketch is provided. See [M5 firmware installation](../user-guides/M5_FIRMWARE_INSTALL.md#can-arduino-ide-be-used).
