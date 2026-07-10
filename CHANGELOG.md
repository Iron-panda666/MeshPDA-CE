# Changelog

## MeshPDA-CE Ver. 03-A20 - MeshCoreChannelChatPolish

Date: 2026-07-08

- Generated `MeshPDA-CE-Ver-03-A20-MeshCoreChannelChatPolish-Portable.zip` and matching SD-card-ready folder under `MeshPDA-CE/bin/`.
- Polished MeshCore hashtag channel chat UX: opening `#test` or another `KAN` tile now presents it as a normal chat channel.
- `MSG/Public` header now shows `MeshCore - #test` when a hashtag channel is active, instead of `MeshCore - Public - #test`.
- Chat input no longer shows the small active-hashtag button; channel selection belongs to `KAN`, while typing stays plain.
- Outgoing and incoming hashtag channel bubbles now display normal message text, while the internal MeshCore Public TX still carries the required `#channel text` prefix.
- Kept raw/debug logs and documentation explicit about the Public-prefix transport so protocol troubleshooting remains possible.

## MeshPDA-CE Ver. 03-A19 - MeshCoreChannelTxLinkFix

Date: 2026-07-06

- Generated `MeshPDA-CE-Ver-03-A19-MeshCoreChannelTxLinkFix-Portable.zip` and matching SD-card-ready folder under `MeshPDA-CE/bin/`.
- Made `#test` the first add/use hint in `KAN`, while keeping the default hashtag catalog including `#meshcore`, `#praha`, `#brno`, `#ostrava`, `#test`, `#info`, `#sos`, `#cz`, `#sk` and `#bbs`.
- Clarified KAN details: selecting a tile opens `MSG/Public`; with `#test` active, typed Public text is sent as `#test <message>`.
- Kept Public without a leading hashtag separate from hashtag channel messages.
- Fixed MeshCore BLE TX through `MeshPDA-LinkTool` by using GATT write-without-response by default and retrying with the opposite write mode on failure.
- Updated `MeshPDA-LinkTool.exe` plus bundled `tools/` so monitor clients can still read copies of MeshCore traffic while the PDA/app owns the main TCP link.
- Documented the current A19 state: MeshCore RX sync and guarded Public/direct text TX are live, while trace/path discovery, room login/posting and hardware channel setting writes remain guarded/planned.

## MeshPDA-CE Ver. 03-A15 - MeshCoreContactCache

Date: 2026-07-04

- Generated `MeshPDA-CE-Ver-03-A15-MeshCoreContactCache-Portable.zip` and matching SD-card-ready folder under `MeshPDA-CE/bin/`.
- Added persistent read-only MeshCore PC/USB proxy session so `Connect` keeps TCP open instead of doing only a reachability probe.
- Added contact/node view refresh, sort/filter modes, favorites, relative contact age, entity type badges and richer contact details.
- Replaced text contact badges with drawn pictograms, fixed the online status dot contrast, shortened narrow Rooms tab text, and added route/reverse-route detail plus MeshCore raw hex preview logging.
- Added bundled Noto Emoji-derived pictogram PNG assets and a local alias/emoji-to-pictogram renderer for contact badges, status dots and basic chat inline icons.
- Added shared `tools/meshpda_usb_tcp_proxy.py` plus `tools/start_proxy_gui.bat` for a small PC GUI launcher.
- Added `tools/build_proxy_gui_exe.bat` for packaging the PC proxy GUI as `MeshPDA-Proxy-GUI.exe`.
- Kept the older Meshtastic and MeshCore proxy script names as compatibility wrappers.
- Added COM port discovery/error handling so missing USB serial devices show a readable setup message instead of a traceback.
- Added live proxy GUI status for `COM open`, `TCP listening` and `Connect success: PDA connected`.
- Fixed chat bubble layout so timestamps and last message rows stay above the text input panel.
- Added first local PDA-side MeshCore contact cache model with contact ID, alias, raw QR/text payload, route status and hardware sync status.
- Added manual `SET -> CONTACTS -> Import contact` workflow for pasted QR/contact text.
- Imported contacts are shown in CONTACTS with `route unknown` and `HW pending`, while MeshCore hardware remains the future authority for real routing and sending.
- Stored imported contacts in `meshcore-contacts.tsv` under the configured data folder.

## MeshPDA-CE Ver. 03-A14 - MeshCoreUsbProxy

Date: 2026-07-04

- Added `tools/meshcore_usb_tcp_proxy.py`, a raw MeshCore USB/serial to TCP bridge for first protocol-discovery tests.
- Added `tools/start_meshcore_usb_proxy_com4.bat` for the currently detected MeshCore USB serial device on `COM4`.
- MeshCore `CON -> PC/USB proxy` now defaults to `127.0.0.1:4404` and `COM4`, starts the MeshCore proxy helper, and performs a read-only TCP reachability probe.
- MeshCore write commands remain disabled; this build only proves the USB/proxy path before a real parser/adapter is added.

## MeshPDA-CE Ver. 03-A13 - MeshCoreContactDemo

Date: 2026-07-03

- Split Demo content by selected protocol: Meshtastic still shows radio nodes, MeshCore now shows contacts/repeater/room server/sensor-style demo entries.
- MeshCore detail labels now use `Contact ID` and `Path` instead of Meshtastic `Node ID` and `Hops`.
- MeshCore demo chat now uses contact/public wording instead of `CH` node wording.
- Updated selected-item messages and info dialog wording so MeshCore no longer looks like renamed node data.

## MeshPDA-CE Ver. 03-A12 - MeshCoreReadOnlyFoundation

Date: 2026-07-03

- Added first MeshCore read-only foundation controls in SET: contacts sync plan, My Contact planning and Rooms/BBS planning.
- MeshCore Connect now stages a read-only sync checklist in DEV instead of only showing a placeholder.
- MeshCore normal UI no longer shows ping/test auto-reply controls; the feature remains blocked for MeshCore unless a future hidden/private-only guarded mode is designed.
- Kept A11 proxy start UX, selectable PC/USB COM proxy and Meshtastic TX/status fixes.

## Documentation update - Bridge hardware recommendations

Date: 2026-07-02

- Documented M5StickC PLUS2 / M5StickC PLUS as reference hardware for `MeshPDA-Bridge`, not as the only supported device.
- Added compatibility guidance for ESP32/ESP32-PICO, ESP32-S3/C3/C6, XIAO/nRF52840, RP2040/SAMD21/Pico-class boards.
- Clarified that old PDA Bluetooth `COM` support requires Bluetooth Classic SPP, while Wi-Fi-only bridge mode can use a wider range of ESP32-class boards.

## MeshPDA-CE Ver. 03-A11 - ProxyStartUX

Date: 2026-07-02

- Added `Start PC/USB proxy` button in CON, so the helper can be started from the app before pressing Connect.
- Direct TCP to local `127.0.0.1:4403` now also attempts proxy auto-start when no listener is running.
- DEV/raw log reports when the proxy is already listening.
- Keeps A10 selectable Serial COM for PC/USB proxy and A09 false `OFF` status fix.

## MeshPDA-CE Ver. 03-A10 - PcUsbComSelect

Date: 2026-07-02

- PC/USB proxy auto-start now uses the selected `Serial COM` value instead of hard-coded `COM3`.
- CON section wording changed from bridge-only labels to `PROFILE / LINK`, `Link IP`, `Serial COM`, and `Upstream target` so PC/USB proxy is not visually confused with MeshPDA-Bridge.
- `Serial COM` is enabled for both `Bridge BT COM` and `PC/USB proxy`.
- Added `tools/start_usb_proxy_choose_com.bat` as a manual fallback when Heltec is not on COM3.
- Keeps A09 false `OFF` status fix and A08 proxy script search/background start behavior.

## MeshPDA-CE Ver. 03-A09 - StatusOnlineFix

Date: 2026-07-02

- Fixed false `OFF` indicator after successful Meshtastic channel/direct message TX.
- `Connected, loading configuration`, `Channel message sent`, `Direct message sent`, `Config requested`, and similar successful radio actions are now treated as an online state in the top status bar.
- Reconnect notice now closes on any online/success radio status, not only exact `Connected`.
- Keeps A08 proxy script search and background `pythonw.exe` auto-start behavior.

## MeshPDA-CE Ver. 03-A08 - ProxyScriptSearch

Date: 2026-07-02

- Improved PC/USB proxy script lookup. The app now searches beside the EXE, current working directory and parent folders, so portable builds can find the shared `tools` folder more reliably.
- DEV/raw log now shows the missing proxy path when the script cannot be found.
- Auto-start prefers `pythonw.exe` when available, so the proxy can run in the background without an extra console window.
- Added a one-click COM3 helper BAT for manual proxy start when auto-start is blocked by Windows/Python.
- Keeps A07 automatic local proxy start and A06 channel TX ACK fix.

## MeshPDA-CE Ver. 03-A07 - AutoProxyStart

Date: 2026-07-02

- PC/USB proxy mode now attempts to auto-start `tools/meshtastic_usb_tcp_proxy.py` when connecting to local `127.0.0.1:4403` and no proxy is listening.
- The proxy is started beside the portable EXE and writes `meshtastic_usb_tcp_proxy.log` next to the EXE.
- If auto-start fails, the app logs a readable chat/DEV warning and the user can still start the proxy manually.
- Keeps A06 channel TX ACK fix.

## MeshPDA-CE Ver. 03-A06 - TxAckFix

Date: 2026-07-02

- Fixed Meshtastic channel text TX encoding: broadcast/channel text no longer requests ACK/response.
- Direct messages and ping still request response/ACK where useful.
- Added safer chat send error logging into chat and DEV/raw log.
- Keeps A05 PC/USB proxy default fix.

## MeshPDA-CE Ver. 03-A05 - ProxyDefaultFix

Date: 2026-07-02

- Fixed PC/USB proxy mode default target: when the old bridge default `192.168.77.1` is still present, the app now switches to `127.0.0.1:4403`.
- Prevents local PC proxy tests from accidentally connecting to the BridgeAP address.
- Keeps the A04 COM3 -> TCP 4403 proxy helper path.

## MeshPDA-CE Ver. 03-A04 - PcUsbProxy

Date: 2026-07-02

- Added `tools/meshtastic_usb_tcp_proxy.py`, a tiny raw COM/USB to TCP bridge for Meshtastic testing.
- Enabled Meshtastic `PC/USB proxy` mode in CON as a real TCP path instead of a placeholder.
- PC/USB proxy mode now copies bridge/proxy IP and port into the main connection fields.
- Typical PC test path: Heltec V3 on `COM3` -> proxy on `127.0.0.1:4403` -> MeshPDA-CE Direct TCP/PC proxy.
- Typical PDA path: Heltec V3 on PC USB -> proxy on PC LAN IP:4403 -> PDA connects over Wi-Fi.
- MeshCore remains guarded/read-only-planned; this proxy is currently for Meshtastic serial API testing.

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
