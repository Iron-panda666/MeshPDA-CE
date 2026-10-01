# Codex handoff for MeshPDA-CE

Read this first when resuming repository work on another PC. The full implementation history remains in Git; this file records the current milestone and the practical facts needed to continue.

## Current project state (2026-10-01)

- Current PDA milestone: **A64**, metadata `0.3.64.0`.
- Matching reference M5StickC PLUS2 firmware: **`0.2.B74`**. PDA and M5 use independent version identifiers.
- User reports A64-era `BT>Bridge>BLE` operation as successful: PDA Bluetooth Classic SPP -> M5 -> BLE MeshCore companion. Keep this as field validation based on user report. CAB installation itself has not been separately verified.
- B64–B74 were temporary PDA diagnostic builds that led to the milestone. Do not resume or publish them as a parallel supported line. Mention them only as a concise historical episode.
- Current downloadable bundle and retained package policy: [`ReleasePackages/README.md`](ReleasePackages/README.md). Keep feature milestones A52 and A54 plus the latest three A-series packages. Do not track raw/private logs or map datasets.
- Recent UI changes in the paired source: M5 bottom-right `B SCAN` / `A MODE` hints share the TX/RX footer; map GPS/scale cells use a shorter, width-limited layout; BLE scan response names are merged by the Bluedroid framework patch.

## Bluetooth bridge architecture

```text
Wi-Fi>Bridge>BLE: PDA --Wi-Fi/TCP--> M5 --NimBLE-Arduino BLE central--> MeshCore node
BT>Bridge>BLE:   PDA --Bluetooth Classic SPP--> M5 --Bluedroid BLE central/GATT--> MeshCore node
```

The Wi-Fi mode uses `h2zero/NimBLE-Arduino` 1.4.x for its BLE central. The BT mode needs Classic SPP to the PDA and BLE central/GATT to the node concurrently. ESP32 Arduino `BluetoothSerial` uses Bluedroid; the BT mode uses that same Bluedroid stack for BLE, avoiding competing NimBLE and Bluedroid hosts on one controller. PlatformIO environments stay separate: `m5stickc_plus2` for the established Wi-Fi path and `m5stickc_plus2_bt_bridge` for SPP + BLE.

## Build commands

### PDA

Requirements: Visual Studio 2008, Windows Mobile 6 Professional SDK and .NET Compact Framework 3.5 development tools.

```powershell
& 'C:\Program Files\Microsoft SDKs\Windows\v6.0A\Bin\RC.Exe' /fo 'MeshPDA-CE\Assets\MeshPDACE_version.res' 'MeshPDA-CE\Assets\MeshPDACE_version.rc'
& 'C:\Windows\Microsoft.NET\Framework\v3.5\MSBuild.exe' 'MeshPDA-CE\MeshPDACE.csproj' /t:Build /p:Configuration=Release /v:minimal
```

Output is `MeshPDA-CE\bin\Release\MeshPDACE.exe`. Build tools and outputs are host-specific; inspect version metadata before packaging.

### M5 PLUS2 BT bridge

Requirements: Python 3, Git and PlatformIO Core. The pre-build script applies idempotent changes to the locally installed Arduino ESP32 framework source; use the pinned core/package from `platformio.ini`.

```powershell
cd MeshPDA-Bridge-FW
py -m platformio run -e m5stickc_plus2_bt_bridge
```

For the M5 UART, select the actual port shown by Device Manager; do not assume COM3. Monitor at 115200 baud with DTR/RTS disabled when possible to avoid resetting the board merely by opening the port. Release the monitor before uploading.

## Hardware / validation notes

- PDA outgoing Bluetooth SPP port was COM4 on the development Honeywell; this is device-assigned and may differ elsewhere.
- PDA paired with display name `MeshPDA-Bridge`; legacy pairing PIN used during setup was `1234`.
- M5 is the PLUS2 target. Select `BT>Bridge>BLE`, MeshCore profile and the actual outgoing PDA COM port. `PDA OK`, `LINK READY`, `NODE BLE FOUND` mean the individual links/discovery stages; verify actual data/sync separately when changing transport code.
- User has already reset both M5 and PDA during field debugging. Do not ask them to repeat setup unless current evidence requires it.
- B64–B74 failures included legacy .NET Compact Framework missing methods, incorrect call/scan readiness assumptions, incomplete BLE notify framing and PDA serial idle timeout. Corrected behavior is in A64; exact step-by-step evidence is retained in Git commit history, not repeated here.

## Versioning and packages

- PDA uses A-series milestone labels. Next PDA version advances from A64.
- Firmware version is independent; the currently field-used image is `0.2.B74`. Do not rename an M5 binary merely to force it to match the PDA's version family.
- On an explicit “upni/nahraj vše na Git” request after a milestone: compile PDA and M5, prepare portable EXE + matching firmware + CAB + log/data/map/backup scaffolding + README/checksums in a versioned ZIP, update this file, root README, changelog and package index, prune downloads to named milestones plus latest three, then push/merge source, docs and the tracked ZIP to `main`.
- State exactly which build/install/device checks succeeded. A build is not a physical test; CAB compilation is not CAB installation.
- Before updating an existing PDA install, preserve user `logs`, `data`, `backup` and `maps`; replacing the EXE must not erase them.

See [`docs/DEVELOPMENT_SETUP.md`](docs/DEVELOPMENT_SETUP.md), [`docs/DEVELOPMENT_WORKFLOW.md`](docs/DEVELOPMENT_WORKFLOW.md) and [`ReleasePackages/README.md`](ReleasePackages/README.md) for setup, rules and downloadable artifacts.
