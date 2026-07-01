# Changelog

## MeshPDA-CE Ver. 03-A03 - MeshCoreContactDemoFix

Date: 2026-07-02

- Fixed MeshCore demo direct-message naming: `CONTACTS -> Msg -> Open` now opens a contact-style chat instead of old Meshtastic `Private:` text.
- MeshCore demo chat target now shows `Contact: <name>`.
- Demo send lines now use contact names for MeshCore direct messages.
- Demo replies from contacts stay grouped in the selected contact room.
- Chat parsing now accepts longer contact labels before the message colon.
- Retains the MeshCore public auto-reply safety guard from A02.

## MeshPDA-CE Ver. 03-A02 - MeshCoreSafetyPolicy

Date: 2026-07-02

- Added MeshCore safety policy guard: MeshCore `ping/test` auto-reply is disabled in this build.
- Kept Meshtastic auto-reply available, but clearly labels it as Meshtastic-only in SET/CHAT.
- Added MeshCore planning notes for contacts, My Contact QR, room servers/BBS capsules and sensor request limits.
- Updated MeshCore CON text: future live connect must start with read-only inventory sync before any write action.
- Added DEV/raw log redaction for sensitive strings such as secrets, PSK and private keys.
- Updated INFO change summary with MeshCore 2B path-hash and LiFePO/LTO warning notes.
- Bumped executable metadata to version `0.3.2.0`.

## MeshPDA-CE Ver. 03-A01 - MeshCorePreview

Date: 2026-07-01

- Opened the Ver. 03 development line for MeshCore-capable UI work.
- Added startup protocol chooser with two lightweight buttons: Meshtastic and MeshCore.
- Added AI-generated startup guide artwork and made the two hands/pills act as protocol selection hit zones.
- Made the startup chooser cover the full app including the bottom navigation bar until a protocol is selected.
- Removed debug-style colored hit boxes/text from the image chooser; labels are provided by the artwork itself.
- Fixed the top status bar layout so battery/PDA/time remain visible in narrower PC/VGA test windows.
- Fixed NODE card metric overlap by drawing RSSI/SNR/BAT in bounded slots on narrower layouts.
- Meshtastic remains the live/working protocol path.
- MeshCore is selectable as a UI preview/placeholder, but live connection is blocked until the MeshCore adapter exists.
- Added protocol-aware CHAT labels: Meshtastic uses channel/admin naming, MeshCore prepares channel/contacts/rooms wording.
- Added MAP `LEG` button with a compact marker legend.
- Updated MAP marker colors: green normal node/contact, blue local device, yellow weak/repeater/router placeholder, purple room server placeholder, gray old/uncertain, red bad signal/stale position.
- Improved CHAT input layout: compact LCD keeps the small row, while VGA/hx4700 layouts use a taller multiline input with a matching-height Send button.
- Split MAP legends by selected protocol: Meshtastic and MeshCore now show their own marker meanings.
- Reworked MAP overlay boxes to use a clean light background instead of striped bands for scale/GPS/legend readability.
- Reduced NODE card name font only on compact/QVGA layouts; VGA/hx4700 keeps the larger node name style.
- Added Zebra WT41N0 320x240 display preset.
- Moved DEMO MODE into SET as a pinned full-width button under EXIT APPLICATION.
- Removed visible low-battery voltage tuning from SET/SYSTEM and moved local node power readout into SET/INFO.
- Added protocol-profile UI split: MeshCore changes NODE wording to CONTACTS, CHAT to Public/Contacts/Rooms, and the top count from N to C.
- Added MeshCore-only SET sections for CONTACTS and ROOMS, while hiding Meshtastic-only NODE/POSITION/REMOTE NODE settings in MeshCore mode.
- Reworked CON MeshCore route priorities: Wi-Fi TCP if available, MeshPDA-Bridge Wi-Fi, PC/USB proxy, Bridge BT COM, then BLE/future.
- MeshCore Connect now reports the selected planned route instead of attempting the Meshtastic TCP backend.

## MeshPDA-CE Ver. 02-B31 - ProtocolChooser

Date: 2026-07-01

- Superseded by `Ver. 03-A01 - MeshCorePreview` because MeshCore support starts a new major development line.
- Kept only as a local transitional preview/package name if needed for comparison.

## MeshPDA-CE Ver. 02-B30 - VGA layout fix

Date: 2026-06-30

- Fixed CHAT tabs so `LongFast` stays on one line on wider/VGA layouts.
- Made CHAT input resize with the LCD/window width and kept `Send` anchored on the right.
- Centered and widened SET section rows on VGA/PC layout checks instead of keeping the QVGA column pinned to the left.
- Kept the QVGA-friendly compact layout for narrow PDA screens.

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
- Published as the first LightCardUI preview build for visual testing.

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
