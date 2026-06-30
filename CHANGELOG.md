# Changelog

## MeshPDA-CE Ver. 02-B29 - LightCardUI

Date: 2026-06-30

- Started the light custom-drawn card UI preview.
- Updated NODE list rendering toward white card layout with blue active border.
- Added larger node titles, status dot, compact metrics, and visible chevron expand/collapse.
- Reworked expanded node detail into stacked rows with Info / Msg / Ping tabs.
- Updated top overview/status bar toward the new light dashboard style.
- Improved MAP overlay: smaller semi-transparent-style GPS/zoom label and larger map overlay font.
- Moved MAP GPS/zoom overlay slightly higher and added a clear no-map-data message.
- Added automatic EXE `maps` folder detection at startup when valid tiles are present.
- Reduced QVGA bottom navigation height and centered NODE card layout on wider displays.
- Adjusted NODE card text/metric positioning to reduce overlap in VGA/QVGA layouts.
- Fixed Matrix easter egg typo.
- Switched project build baseline to Windows Mobile 6 Professional SDK while keeping WM5+ compatibility as the runtime goal.
- Kept this as a local preview change; not published until visual approval.

## MeshPDA-CE Ver. 02-B28 - BridgeInfo

Date: 2026-06-30

- Updated `CON` mode descriptions for the planned `MeshPDA-Bridge` M5StickC firmware.
- Documented first firmware as single-client only: one PDA, one bridge, one Heltec target.
- Added bridge AP security notes: WPA-PSK target for hx4700 where possible, WPA2-PSK for Honeywell/newer PDA devices.
- Added Git-visible `MeshPDA-Bridge` M5StickC plan documentation.
- Added `MeshPDA-Bridge-FW/` as the active firmware project skeleton.
- Marked `MeshPDA-CE-CF-BLE-Serial-Bridge/` as paused and superseded by `MeshPDA-Bridge-FW`.
- Documented the pause reason: CompactFlash I/O, Windows Mobile `COMx` enumeration, CF driver/CIS risk, and custom PCB validation are too risky before the bridge protocol is proven.
- Kept actual Bridge BT COM/BLE transport backends as future work.

## MeshPDA-CE Ver. 02-B27 - ConnectPanel

Date: 2026-06-30

- Replaced bottom `DEV` tab with `CON`.
- Moved diagnostics to `SET -> DEV/DIAGNOSTICS`.
- Added first `CONNECT` panel layout with mode selector.
- Added planned connection modes: Direct TCP, BridgeAP WiFi, Bridge BT COM, Bridge BLE.
- Kept Direct TCP as the currently functional mode.
- Prepared bridge profile fields for M5StickC BridgeAP and future Bluetooth COM/SPP backend.

## MeshPDA-CE Ver. 02-B26 - DisplayMode

Date: 2026-06-29

- Added `SET -> SCREEN` display mode controls.
- Added display presets: Native, QVGA, hx4700, PC test.
- Added orientation selector: Auto, Portrait, Landscape.
- Added UI font scale presets: Auto, 100%, 125%, 150%.
- Added INFO display readout for the active display/orientation/scale mode.
- Added release ZIP package for convenient PDA transfer.

Notes:

- Landscape is currently a safe test/window-size mode, not a forced Windows Mobile LCD rotation.
- Maps should stay on SD/CF storage; the app should only point to the selected map folder.

## MeshPDA-CE Ver. 02-B25 - FolderRename

Date: 2026-06-29

- Renamed public project/app name to MeshPDA-CE.
- Renamed executable to `MeshPDACE.exe`.
- Renamed project folders and release package naming.
- Kept previous B24 functionality.

## MeshPDA-CE Ver. 02-B24 - Rename

Date: 2026-06-29

- Started public rename from PocketMesh to MeshPDA-CE.
- Updated visible app naming and project metadata.

## Earlier Ver. 02 development summary

- Added Meshtastic TCP connection prototype.
- Added chat UI, private/direct message rooms, demo mode, node list, node detail tabs, ping/test controls, map tile folder support, map dataset selection, telemetry display, device info, remote node buttons, battery/status top bar, light/dark UI, fullscreen options, software keyboard, and Matrix-style easter egg.
- Added low-memory oriented UI choices for Windows Mobile / Windows CE devices.
