# Codex handoff for MeshPDA-CE

This file is the first document a new Codex session should read after cloning or opening this repository.
It summarizes the project intent, current state, toolchain, hardware assumptions, and near-term work so a new AI session can quickly get aligned without the original chat history.

## One sentence summary

MeshPDA-CE is a lightweight Windows Mobile / Windows CE client for old PDA hardware, currently focused on MeshCore while preserving Meshtastic as a supported protocol with its own features and regression checks.

## Current repository layout

- `MeshPDA-CE/` - main Windows Mobile / .NET Compact Framework client application.
- `MeshPDA-CE/Core/` - Meshtastic TCP framing, minimal protobuf codec, TCP transport and radio client.
- `MeshPDA-Bridge-FW/` - experimental ESP32-class bridge firmware; M5StickC PLUS2 / PLUS is the current reference target.
- `MeshPDA-CE-CF-BLE-Serial-Bridge/` - paused CompactFlash/BLE serial bridge research; keep as archived notes.
- `tools/` - PC helper scripts, LinkTool source/builder, MeshCore BLE/USB proxy, monitor and Meshtastic USB/serial to TCP proxy.
- `ReleasePackages/` - local portable folders/ZIPs for PDA transfer/testing; see `ReleasePackages/README.md` for the current package and publish rules.
- `CHANGELOG.md` - development history.
- `README.md` - public-facing project summary.
- `NAVRH*.md` - project planning documents.
- `docs/DEVELOPMENT_WORKFLOW.md` - English project tracking, coding, version-tag and release workflow.
- `docs/DEVELOPMENT_SETUP.md` - Windows/VS2008/PlatformIO setup for continuing work on another PC.
- `docs/OFFLINE_MAPS.md` and `docs/MAP_DATA_SOURCES.md` - English raster-map format, legal-source links and preparation constraints; the bilingual Map Prep GUI remains at design stage.
- `.github/ISSUE_TEMPLATE/` - English Bug report and Feature request forms.
- `maps/` - local-only map data area. Large map files are intentionally ignored and must not be committed, duplicated into build folders, or bundled into normal ZIP releases.

## Current builds

```text
Latest PDA ZIP tracked on main: A54 (historical)
Experimental test package on this branch: B71 / metadata 0.3.71.0 (ZIP includes PDA EXE, ARM CAB, M5 B64 firmware, and log/data folder scaffolding)
Experimental branch: experiment/03-B64-bt-spp-diagnostics
Experimental PDA candidate: Ver. 03-B71 / metadata 0.3.71.0 (compiled, not yet checked on PDA)
Experimental bridge env: m5stickc_plus2_b64 / firmware 0.2.72-meshcore-cccd-auth
```

The A61 PDA log review confirmed startup logging and RAM telemetry, a successful 199-contact sync/save with unique IDs, and preserved transport across suspend/resume in that session. A63 centers the MeshCore map contact preview and places map-center coordinates and scale in equal-width bottom cards. It has compiled for PDA deployment; visual behavior and Meshtastic map layout still require device confirmation.

B64 is an experiment for MeshCore PDA Bluetooth SPP -> M5 -> BLE. It logs from the earliest application bootstrap stage, adds 15-second PDA RAM/transport snapshots and expanded M5 UART diagnostics, and builds a separate M5 PLUS2 environment with SPP enabled. Wi-Fi remains the proven fallback. The M5 B64 environment builds firmware 0.2.72-meshcore-cccd-auth; an earlier image with this version label was flashed to M5StickC PLUS2. The package contains a fresh build, not reflashed during package preparation. PDA B70 logs confirm pairing and BLE scan over outgoing COM4 (one node found), but BLECONNECT returned `PMB WARN no_response` after the 12-second PDA timeout. PDA B71 increases that reply wait to 30 seconds. B71 compiles and is included in the branch's downloadable test ZIP, but has not yet been checked on the PDA; actual BLE connection and end-to-end T1000-E data remain unverified. Wi-Fi remains the fallback.

Next hardware check: confirm M5 shows `BT>Bridge>BLE`, PDA pairing and outgoing COM4 are active, select `BT>Bridge>BLE` / MeshCore / COM4, scan and select the node, then press `BLE Conn` once using B71. Check whether the UI reaches BLE connected and the M5 reports `PDA OK` plus MeshCore readiness. Then press Connect and verify real traffic/counters. Record the PDA log and M5 UART at 115200 baud. Do not treat pairing, discovery or compilation alone as end-to-end validation. Reconnect/suspend behavior remain pending.

Protocol chooser artwork and the eight small pictograms are embedded in `MeshPDACE.exe`; MeshPDA-LinkTool remains a separate Windows helper. Most release scratch folders under `ReleasePackages/` are ignored, but the B71 test ZIP is explicitly tracked on this branch for notebook download. Other local builds must be rebuilt or copied separately. Verify executable metadata before deploying because `MeshPDA-CE/bin/Release` is local build output.

Project tracking uses GitHub Issues as the durable task/bug record and the English issue forms in `.github/ISSUE_TEMPLATE/`. The concise open-work index is [`TODO.md`](TODO.md); current open work includes Issues #1–#14. Issue #10 tracks physical bridge validation; Issue #14 tracks measured BLE scan-time optimization. The bridge tag/release `bridge-v0.2.20-dev` exists; the PDA/bridge B64 experiment has no release tag. The board/milestone UI setup is still pending; see Issue #5.

Latest app notes:

- A63 centers the MeshCore map contact preview and puts map center coordinates and scale in equal-width bottom cards. It does not change MeshCore packet handling or Meshtastic-specific settings. The shared map layout still needs field review in both protocols.

- A62 adds an opt-in local map refresh over the Meshtastic API, actual `gps_update_interval` configuration, and channel privacy levels using each channel's required Admin session passkey. Privacy writes apply to every active channel. The raw channel protobuf is preserved while only nested `position_precision` is changed. Local refresh asks for `WantConfig`, so it reloads the full NodeDB over BLE and may be slow for large databases; it does not cause a LoRa position broadcast. Selected intervals/precision are persisted in `position-settings.ini`. Build and physical T1000-E/PDA behavior still need validation.

- A61 is the predecessor local/test build for SD storage diagnostics. The reviewed PDA session logged normally and saved/synced 199 unique MeshCore contacts; RAM telemetry was present at startup/sync and during normal operation. The reviewed session preserved the transport across suspend/resume without reconnect. This validates that session only; it does not validate A62's GPS/privacy controls.
- A60 is the prior local/test target for hx4700 MAP feedback. MeshCore marker labels show contact names instead of role codes; a 550 ms hold opens the bubble from Z12 upward and hit testing matches visible singleton/cluster markers. Legend is centered and its box contains all entries. Validate on the device.
- A59 is the current local/test target for MAP contact preview. In MeshCore mode at zoom 18, hold a marker for 550 ms to show name, actual advert age (`unknown` when absent) and entity role, then use `Detail contact`. Closing a detail opened from MAP returns to MAP; details opened from CONTACTS retain their own close path. Room preview is informational; login/password submission remains guarded. Validate on hx4700.
- A58 is the current local/test target for MeshCore contact detail hardware-key navigation. Up/Down scroll within bounds, Left/Right selects and highlights Msg/Fav/Tele/Map, Enter activates that action, and Backspace/Escape closes. Stylus actions remain intact; validate on the HP iPAQ.
- A57 is the current local/test target for truthful MeshCore contact age. `Last advert` comes only from nonzero advert epoch data; missing/invalid values render `unknown`, and timestamps more than 90 seconds in the future render `clock?`. Local import time is no longer copied into the MeshCore last-seen field. Validate with contacts whose advert times are independently known.
- A56 is the current local/test build target for the MeshCore connection flow. In MeshCore `WiFi>Bridge>BLE`, select a scan result and press `BLE Conn` once to select it on the M5, establish BLE, open the PDA TCP data session and start sync. The redundant `Use` control is removed; bottom `Connect` remains a retry/fallback. Other protocol/mode connection behavior is retained. Validate with the Honeywell and bridge hardware.
- A55 is the current local/test build target for Honeywell startup resilience. It shows the main form before opening the MeshCore contact TSV, then loads at most 24 rows per UI timer tick, skips malformed rows, and logs skipped/read-failure details. This is a test build; validate with a large real SD contact store on Honeywell before calling startup recovery field-proven.
- A54 is a predecessor PDA compatibility milestone. It replaces the MeshCore raw reader's unavailable `ParameterizedThreadStart` invocation with WM5/WM6-compatible `ThreadStart`, avoids `Thread.IsBackground`, uses the compact `CAN` label, removes clipped channel helper text, and shortens only the display form of long contact IDs. Full contact IDs remain authoritative for route identity, persistence and export.
- A52 introduced the full-client chooser, `WiFi>Bridge>BLE` MeshCore default and lightweight scrollable contact detail. Bridge `0.2.20-dev` adds PLUS2 LCD button-position markers (`B` top-center, `A` at right of LINK), removes the redundant footer hints, and was flashed/readback-verified on the physical M5 on 2026-09-30 (SHA-256 `C4D5943289A9A611D4F3F4689573FA036075BE9CB45B0316FC180CE20074153E`). UART confirms boot and Joystick HAT detection. BLE scan/end-to-end transport and visual confirmation remain pending.
- A51 is the prior PDA reliability/debug target. It intentionally avoids another API missing from some WM 5/6 .NET CF 3.5 runtimes (`Thread.IsBackground`), tracks a possible suspend/deactivate plus raw transport loss, and schedules conservative automatic reconnect. It adds deferred background contact-store snapshots during heavy sync, RAM/cache counts in the always-on SD log, live MeshCore queue/RX/TX/ACK/retry diagnostics, responsive KAN control reflow and map-role color/cluster refinements.
- A50 is a PDA-side CONTACTS/MAP/KAN polish build. It keeps the A49 bridge/UI stability work, enlarges MeshCore Favorite/avatar and right-side chevron tap zones, persists telemetry-request state immediately, makes KAN rows taller and clearer, cleans MAP overlay/missing-tile wording, and relaxes MeshCore stale ageing so recently seen repeater/room/sensor map colors better match the legend.
- A49 is a PDA + bridge UI stability build. CONTACTS/NODE scrolling no longer lets rows paint through the sticky toolbar, the toolbar `Refresh` path performs a light redraw instead of forcing a heavy cache rebuild/scroll reset, and the paired bridge firmware `0.2.16-dev` synchronizes M5 mode labels with the PDA app while throttling unchanged LCD redraws.
- A48 is a PDA-side CONTACTS/chat RX polish build. MeshCore CONTACTS now has a clearer FAV toggle/filter/count flow, favorite star markers, compact inline `age - path - kind` row metadata, periodic MeshCore inbox polling/draining for Public and Direct RX, Public messages without local hashtags remain visible in Public, and MeshCore `device time` is used as an offset for display/TX timestamps when available. No M5 firmware change is required from A47/A46 testing firmware.
- A47 is a PDA-side online TX polish build. Working MeshCore paths (`WiFi->Bridge->BLE`, PC/USB proxy and NT/BLE proxy) are no longer described as read-only: Public and direct text messages use the MeshCore command queue, show visible `1/3`, `2/3`, `3/3` retry status, and update chat bubbles to `SENT`, `ACK`, `TIMEOUT` or `FAIL` from protocol responses/timeouts. The top status indicator now treats an active MeshCore raw session as online. No M5 firmware change is required from A46/A45/A44 testing firmware.
- A46 is a PDA-side CONTACTS/detail layout polish build. MeshCore contacts now render as lighter Android-like rows and open a separate contact detail page instead of expanding heavy inline node-style cards inside the scrolling list. It also tightens the protocol chooser auto-fit on QVGA/Honeywell screens, cleans the top status dot, keeps CONNECTION defaulted to `WiFi->Bridge->BLE`, improves selected tab readability and adjusts map marker color priority to match the MeshCore/Meshtastic legends. No M5 firmware change is required from A44/A41/A40 bridge testing firmware.
- A45 is a PDA-side data/persistence milestone. It adds a persistent/incremental MeshCore contact store on SD/fallback storage, separate favorites/router TSV sidecars, CSV/TSV export, first lightweight `ContactRow` display cache, batched large-contact import progress, unread/new-contact status signalling, MeshCore contact detail actions (`Msg`, `Fav`, `Tele`, `Map`) and Meshtastic NodeDB diagnostics including `!00000000` filtering. No M5 firmware change is required from A44/A41/A40 bridge testing firmware.
- A44 is a PDA-side historical UI backlog milestone for MAP, KAN and status icons. It keeps the M5 firmware unchanged, adds a compact MeshCore `KAN` row list with scrollbar and hardware-key navigation, clusters dense map markers when zoomed out, separates MeshCore/Meshtastic map legends, and draws the top ON/OFF/RCN dot cleanly without white bitmap corners.
- A43 is a PDA-side performance/diagnostic milestone after real MeshCore contact batches were observed through the bridge. It keeps the M5 firmware unchanged, adds cached/virtual CONTACTS/NODE drawing so scroll repaints only visible cards, removes the redundant MeshCore contacts title count, and logs RAM telemetry at app startup, contact sync start/end, periodic checkpoints and throttled contact scroll checkpoints.
- A42 is a PDA-side stability build after real MeshCore contact batches were observed through the bridge. It keeps the M5 firmware unchanged, throttles on-screen DEV/contact progress during large syncs, delays NODE canvas refresh until a contact batch is finished, cleans MeshCore contact display names with Compact Framework-safe ASCII/diacritic folding, and shortens QVGA contact status labels.
- A41 is a PDA-side stability build after real MeshCore RX was observed through the bridge. It removes unsupported Compact Framework surrogate helper calls from MeshCore text parsing, wraps MeshCore frame parsing in a DEV-log airbag, shortens bridge command read waits, and adds visible scan/connect progress. It still pairs with `MeshPDA-Bridge-FW 0.2.14-dev`.
- A40 pairs with `MeshPDA-Bridge-FW 0.2.14-dev` and exposes MeshCore BLE security/probe readiness state from the bridge: `sec/auth/bond`, `mc_probe`, `mc_ready` and BLE error text. This is intended to distinguish "GATT connected" from "MeshCore companion actually answered AppStart".
- A39 adds a one-command-at-a-time MeshCore companion command queue. MeshCore sync now sends one command, waits for a matching response or timeout, then sends the next. A47 builds on this queue for online Public/direct MeshCore TX with visible 3x retry status. DEV logs show `MESHCORE q`, `MESHCORE tx`, `MESHCORE done` and `MESHCORE timeout`.
- A38 enables always-on DEV/raw session logging from app startup. Logs are written to `\Storage Card\MeshPDA-CE\logs\dev-YYYYMMDD-HHMMSS.log` when a storage card is present, or to a `logs` folder beside `MeshPDACE.exe` as fallback. On-screen DEV still shows only 25 short lines, but the file keeps full redacted lines.
- A37 fixes MeshCore `WiFi->Bridge->BLE` raw data-session startup after successful `BLE Conn`: `Thread.IsBackground` was removed from the MeshCore raw reader thread because some Windows Mobile / .NET CF devices do not support it. If `BLE Conn` succeeds but the top icon stays red and M5 shows `PDA WAIT`, check this path first.
- A36 fixes immediate Honeywell `NotSupportedException` when pressing `BLE Scan`: the BLE Scan worker no longer reads the bridge IP textbox from a background thread. The UI thread captures the bridge IP before the worker starts.
- A35 changes Wi-Fi -> Bridge -> BLE discovery to a short polling model. The PDA sends `PMB BLESCAN START 8`, polls `PMB BLESCAN STATUS`, then reads `PMB BLELIST`; the M5 performs the long BLE scan itself. This avoids holding one long PDA command socket open for the full scan.
- A34 removes `NetworkStream.DataAvailable` from bridge command reads and removes `Thread.IsBackground` from the BLE Scan worker creation because both can throw `NotSupportedException` on some Windows Mobile / .NET CF devices. This targets the Honeywell failure at `BLE Scan`.
- A33 fixes `BLE Scan failed: NotSupportedException` by preventing the background scan worker from writing directly to UI/log controls. `BLE Conn` is clarified as an M5-to-BLE/GATT diagnostic and no longer sends `PMB MODE WIFI_BLE`; bottom `Connect` remains the real PDA data/session start.
- A32 fixes unreadable NETCF exception popups during Bridge BLE Scan/Select/Connect. Bridge errors now show safe PDA-friendly diagnostic text without requiring optional `NETCFv35.Messages.*.cab` files.
- A31 focuses on real MeshPDA-Bridge data flow. `WiFi->Bridge->BLE` BLE Scan now runs outside the PDA UI thread, Connect closes stale sockets before reopening a transport, CONNECT has `Keep PDA awake while connected`, and DEV shows bridge counters for PDA->M5, M5->PDA, BLE TX/RX and MeshCore raw TX/RX.
- A30 adds automatic QVGA/VGA/PC-like display profiling from the real Windows Mobile `ClientSize`, auto-fits the protocol chooser image, compacts the top/bottom bars on small LCDs and tightens CONTACTS/NODE text layout for Honeywell/Dolphin-class QVGA devices.
- A29 fixes PDA-side bridge command handling by removing the pre-flight `Socket.BeginConnect` port probe and retrying direct commands to `192.168.77.1:4499`; this targets false `Bridge command port not reachable` messages during `BLE Scan`.
- A28 fixes `SET -> CONNECTION -> WiFi->Bridge->BLE` BLE profile/target selection so MeshCore/Meshtastic profile selection influences the highlighted scan result and `Connect` uses the explicit selected scan index.
- A27 moves `CON` out of the bottom navigation and into `SET -> CONNECTION` for both Meshtastic and MeshCore.
- A27 compacts `SET -> INFO`, keeps expanded SET sections anchored while opening/closing, and splits data/backups into `meshtastic` and `meshcore` protocol folders.
- A26 simplifies CONNECT into normal and Expert modes. Normal mode shows only `WiFi->Bridge->BLE`, `WiFi->TCP` and guarded `BT->Bridge->BLE`; manual/proxy/dev options are hidden behind `Expert mode`.
- A26 keeps A24 embedded protocol chooser/pictogram PNGs and A25 guarded MeshPDA-Bridge `Wi-Fi -> BLE` connection handling.
- A25 checks bridge command port `192.168.77.1:4499` with a short timeout and requires a selected BLE target from `BLE Scan`, avoiding UI freezes when the bridge is not reachable.
- A24 embeds protocol chooser/pictogram PNGs into the PDA executable and pairs with MeshPDA-Bridge-FW compact LCD status work.
- A23 adds CONNECT-side BLE profile and target selection for MeshPDA-Bridge.
- `Wi-Fi -> BLE` can now run bridge commands for profile, scan, select and connect before the data port is opened.
- The intended two-device workflow is: choose app/protocol, choose BLE profile, scan, select exact SenseCAP/Heltec, then connect.
- The default firmware keeps `BT COM -> BLE` guarded. Experimental B64 enables MeshCore SPP -> M5 -> BLE; PDA pairing and BLE discovery worked on COM4, but B70 BLECONNECT timed out. B71 raises the wait to 30 seconds and is awaiting a hardware check.
- BLE PIN/password UI is still planned: the bridge should report a PIN/passkey request, then MeshPDA-CE can ask once and remember it per profile without logging secrets.

Historical bridge implementation notes (versions 0.2.18-dev and older):

- `MeshPDA-Bridge-FW 0.2.18-dev` synchronizes the M5 LCD mode names with the PDA app (`WiFi>Bridge>BLE`, `BT>Bridge>BLE`, `WiFi>Bridge>TCP`, `BT>Bridge>TCP`), retains the static LCD frame while repainting only narrow dynamic bands, adds a restart animation triggered by holding the power button or holding A+B together, and lowers the default upload speed to `460800`. It also auto-detects an optional M5StickC Joystick HAT U073 over Grove I2C (`0x38`, GPIO0/GPIO26): left/right changes mode; up/down/centre runs the safe secondary action. The external 18650C capacity is intentionally out of scope. A M5 which still displays `WIFI->BLE` is running an older flashed image; select the correct COM port/cable/boot state and upload the `0.2.18-dev` binary before expecting its screen to change.
- `MeshPDA-Bridge-FW 0.2.15-dev` fixes the M5 mode-switch lockup observed when the bridge is left in `WIFI_TCP` with an unreachable TCP target. Button handling now runs before TCP reconnect/tunnel work, TCP connects use a short timeout plus longer retry interval, mode changes close stale clients and reset the retry timer, and the no-config default is `WIFI_BLE`. It was built and uploaded successfully to M5StickC PLUS2 on `COM12`.
- `MeshPDA-Bridge-FW 0.2.14-dev` adds MeshCore BLE security/passkey handling and an AppStart probe. It returns default MeshCore BLE passkey `123456`, calls `secureConnection()`, enables MeshCore companion/NUS GATT, sends AppStart, and marks MeshCore BLE ready only after receiving `PACKET_SELF_INFO (0x05)`. `PMB STATUS` now reports `sec/auth/bond`, `mc_probe` and `mc_ready`. It was built and uploaded successfully to M5StickC PLUS2 on `COM12`.
- `MeshPDA-Bridge-FW 0.2.13-dev` adds MeshCore-specific frame translation for `WiFi->Bridge->BLE`: PDA TCP frames (`<` + length + payload) are unwrapped before BLE/NUS writes, and BLE notifications are wrapped back as `>` + length + payload for MeshPDA-CE. Meshtastic framing is unchanged because this is gated by the selected BLE profile.
- `MeshPDA-Bridge-FW 0.2.12-dev` adds asynchronous BLE scanning with `PMB BLESCAN START [seconds]`, `PMB BLESCAN STATUS` and `PMB BLELIST`. It was built and uploaded successfully to M5StickC PLUS2 on `COM12` using `python -m platformio run -e m5stickc_plus2 -t upload --upload-port COM12`.
- `MeshPDA-Bridge-FW 0.2.11-dev` adds bridge data-flow counters in `PMB STATUS` and was built/uploaded successfully to M5StickC PLUS2 on `COM12`.
- `MeshPDA-Bridge-FW 0.2.10-dev` was previously built for `m5stickc_plus2` and uploaded to `COM12`.
- The M5 LCD status now treats green as a real data-ready state: PDA green requires an active PDA app TCP data connection, and NODE green requires a real BLE/GATT connection.
- A scan-only BLE candidate is no longer reported as NODE OK; it should appear as a found/waiting state.
- Meshtastic BLE `fromNum` notifications now cause the bridge to read the real `fromRadio` payload before forwarding it to MeshPDA-CE.
- BLE scan selection text was cleaned up so switching between MeshCore and Meshtastic does not keep showing an older saved target from the other profile.
- Switching to `WIFI_BLE` no longer auto-starts BLE scan.
- `BLECONNECT` also no longer auto-scans; it requires a selected BLE target and otherwise returns `ble_target_not_selected`.
- Scanning is now explicit via M5 scan button, `PMB BLESCAN`, or PDA `BLE Scan`.
- Command port `4499` is one-command-per-session and drops stale/empty command clients so old PDA probes cannot block later commands.

If this repository was opened on another PC, check local untracked/modified files before assuming GitHub is current.

## Build environment

Primary build target:

```text
Windows Mobile 6 Professional SDK
.NET Compact Framework 3.5
Visual Studio 2008 / MSBuild 3.5
```

Known working command on the current development PC:

```powershell
& 'C:\Program Files\Microsoft SDKs\Windows\v6.0A\Bin\RC.Exe' /fo 'MeshPDA-CE\Assets\MeshPDACE_version.res' 'MeshPDA-CE\Assets\MeshPDACE_version.rc'
& 'C:\Windows\Microsoft.NET\Framework\v3.5\MSBuild.exe' 'MeshPDA-CE\MeshPDACE.csproj' /t:Build /p:Configuration=Release /v:minimal
```

Notes:

- The project is a .NET Compact Framework 3.5 Windows Mobile/PocketPC project.
- Do not casually replace the UI stack with HTML/CSS, WPF, WinForms desktop-only APIs, or modern .NET.
- Use low-RAM, old-device-friendly code. Avoid heavy libraries and large allocations.
- Some Windows Mobile devices have fragile or missing API support. Add fallbacks and keep code conservative.
- Git may not be available in PowerShell `PATH` on every machine; GitHub Desktop may still work.

## Runtime hardware targets

Primary optimization target:

```text
HP iPAQ hx4700
Windows Mobile 5/6 class
64 MB RAM class device
VGA 640x480 reference screen
```

Practical test target:

```text
Honeywell Dolphin 6110
Windows Mobile 6 class
QVGA/smaller screen behavior matters
```

Important Wi-Fi note:

- hx4700 legacy Wi-Fi is not reliable for modern WPA2.
- Honeywell-class devices are more practical for WPA2 testing.
- For hx4700, expect to need open/legacy test Wi-Fi, compatible CF Wi-Fi hardware, Bluetooth COM, serial, or a bridge.

## Current Meshtastic status

Working path:

```text
Heltec V3/V4 or similar Meshtastic radio
-> USB COM on PC
-> tools/meshtastic_usb_tcp_proxy.py
-> TCP 127.0.0.1:4403
-> MeshPDA-CE
```

The PC/USB proxy is intentionally simple. It forwards Meshtastic API frames between serial and TCP.

Useful commands:

```powershell
python tools\meshtastic_usb_tcp_proxy.py --serial COM3 --listen 127.0.0.1 --port 4403
python tools\meshtastic_usb_tcp_proxy.py --serial COM3 --listen 0.0.0.0 --port 4403
```

MeshCore USB discovery helper:

```powershell
python tools\meshcore_usb_tcp_proxy.py --serial COM4 --listen 127.0.0.1 --port 4404
python tools\meshcore_usb_tcp_proxy.py --serial COM4 --listen 0.0.0.0 --port 4404
```

Shared PC helper:

```powershell
python tools\meshpda_usb_tcp_proxy.py --profile meshtastic --serial COM3
python tools\meshpda_usb_tcp_proxy.py --profile meshcore --serial COM4
tools\start_proxy_gui.bat
```

The protocol-specific Python filenames are compatibility wrappers around the shared helper.

Helper BAT files:

```text
tools/start_usb_proxy_com3.bat
tools/start_usb_proxy_choose_com.bat
```

Current app behavior:

- `SET -> CONNECTION -> PC/USB proxy` supports selecting `Serial COM`.
- `Start PC/USB proxy` button was added in A11.
- Direct TCP to local `127.0.0.1:4403` also attempts proxy auto-start.
- If auto-start fails, manual BAT start remains the reliable fallback.

Observed real test:

- Heltec V3 with Meshtastic on `COM3` connected successfully through the proxy.
- MeshPDA-CE received MyInfo, config, channel data and telemetry.
- Text TX to `MediumFast` channel worked.
- False `OFF` status after TX was fixed in A09.
- The local test radio had only one node in NodeDB, so NODE showed only the local node. This was confirmed with:

```powershell
$env:PYTHONIOENCODING='utf-8'
meshtastic --port COM3 --nodes
```

## Meshtastic node parsing follow-up

The app currently logs `RX Node ...` when it receives `FromRadio.node_info`.

Potential next improvement:

- Ignore node ID `!00000000`.
- Add NodeDB diagnostics:
  - radio-reported node count,
  - parsed node count,
  - ignored zero/invalid nodes,
  - last `RX Node` timestamp.

This will help distinguish "radio hears nobody" from "parser is dropping data".

## MeshCore direction

MeshCore is not a direct Android APK fork.

Known direction:

- Treat the official MeshCore Android app as behavior/reference material.
- Reimplement the needed behavior in MeshPDA-CE using shared UI and protocol adapters.
- MeshCore live backend is now an intentionally guarded preview through `MeshPDA-LinkTool`; it is not disabled anymore.
- MeshCore contact import should later support QR text from a Honeywell Dolphin scanner via an optional SDK adapter; keep manual text/file import as fallback so the main app does not require Honeywell libraries.
- PDA-side contact cache is a UI/history/import cache only. MeshCore hardware/client remains the protocol authority for learned routes, ACKs and settings.
- Current safe MeshCore base in A21: BLE/USB LinkTool -> TCP `127.0.0.1:4404`, read-only device/contact/channel/message sync, guarded Public/direct text TX, polished `KAN` hashtag channel chat, contact-first bottom navigation, and visible outgoing chat send status/retry feedback.
- A13 makes Demo protocol-aware: Meshtastic demo remains node-based, MeshCore demo uses contacts/repeater/room server/sensor wording.
- Still guarded/not complete: traceroute/path discovery TX, route-mode selection, room login/posting, hardware channel setting writes, sensor polling and automatic helper replies.

MeshCore safety:

- Public `ping/test` auto-reply must stay unavailable in normal MeshCore UI.
- Any future helper reply should be hidden/guarded, private-only, opt-in, and cooldown-limited.
- Sensor polling should be on-demand, cached, and rate-limited.

Likely test hardware:

- SenseCAP T1000E #1 can remain on Meshtastic as a known working/reference Meshtastic device.
- SenseCAP T1000E #2 can be flashed to MeshCore for real MeshCore experiments.
- SenseCAP T1000E may be accessible from PC via pogo pins; first verify whether Windows exposes a COM port.

## Bridge direction

Preferred first bridge hardware:

```text
M5StickC PLUS2 or M5StickC PLUS
```

Reason:

- Uses original ESP32/ESP32-PICO class hardware.
- Supports Wi-Fi and Bluetooth Classic/SPP, which matters for old PDA Bluetooth COM.
- Includes LCD/buttons/power hardware, so the first prototype can show status without extra wiring.

Do not present M5StickC as the only supported hardware. It is the reference target. Other ESP32-class boards are acceptable if they match the desired transport:

- Full bridge including PDA Bluetooth COM: ESP32 / ESP32-PICO board with Wi-Fi and Bluetooth Classic SPP.
- Wi-Fi-only BridgeAP prototype: ESP32-S3/C3/C6 or similar Wi-Fi-capable boards can be considered, but Bluetooth COM will not work without a Classic BT module.
- BLE experiments: nRF52840 / XIAO nRF52840 can be useful later, but not as the full Wi-Fi TCP bridge.
- RP2040/SAMD21/Pico 2 without extra radio are lab helpers only, not standalone bridge targets.

Avoid for the first PDA Bluetooth COM bridge:

- ESP32-S3/C3 boards as the main bridge if Bluetooth Classic/SPP is required.
- Raspberry Pi Pico 2 as the first bridge path.

First bridge modes:

1. PDA -> Wi-Fi BridgeAP -> Bridge -> Heltec/MeshCore over Wi-Fi TCP.
2. PDA -> Bluetooth Classic COM/SPP -> Bridge -> Heltec/MeshCore over Wi-Fi TCP.
3. BLE side later, only after Wi-Fi/SPP basics work.

Bridge firmware lives in:

```text
MeshPDA-Bridge-FW/
```

Current bridge bring-up:

- Packaged/default firmware baseline: `0.2.20-dev`; experimental B64 environment: `m5stickc_plus2_b64`, firmware `0.2.72-meshcore-cccd-auth`.
- Firmware `0.2.72` was previously flashed to the PLUS2 and reported BT bridge mode. This turn rebuilt it after making GAP logs privacy-safe but did not reflash that rebuilt image. USB port numbers vary by PC; a prior upload used COM3.
- The PLUS2 startup/dashboard shows firmware version, `MODE`, `PDA`, `LINK`, `NODE`, AP/client count, TX/RX counters, battery and AP IP. It supports the optional Joystick HAT and synchronized PDA/M5 mode names.
- The first practical bridge mode remains PDA Wi-Fi -> Bridge AP/data port `192.168.77.1:4403` -> TCP target; command/status port is `192.168.77.1:4499`.
- The default PLUS2 build keeps Bluetooth Classic SPP guarded. The experimental B64 environment enables it for PDA SPP -> M5 -> BLE and logs pairing/stack events without device addresses or PIN/passkey values.
- PDA B70 pairing and BLE discovery worked over outgoing COM4 (one MeshCore node found), but BLECONNECT returned `PMB WARN no_response` after the 12-second PDA wait. PDA B71 extends the wait to 30 seconds and is compiled, not yet checked on the PDA. BLE readiness and end-to-end data flow are unverified.
- MeshCore uses the MeshCore NUS service, security and AppStart readiness probe; Meshtastic and MeshCore retain separate BLE frame paths.
- See `MeshPDA-Bridge-FW/BRIDGE_BACKLOG.md` and Issue #10 before extending or treating the experimental transport as supported.

The old CF card bridge concept is paused:

```text
MeshPDA-CE-CF-BLE-Serial-Bridge/
```

Reason: CompactFlash I/O requires high-risk CF/PCMCIA-side logic, 16550-compatible UART behavior, possible driver/CIS work, and Windows Mobile `COMx` enumeration validation.

## UI direction and constraints

Preferred UI direction:

- light, readable, custom-drawn .NET Compact Framework UI,
- low RAM,
- no heavy graphics stack,
- owner-drawn controls are acceptable when they improve readability,
- keep QVGA/Honeywell and VGA/hx4700 layouts both usable.

Important existing UI elements:

- top status bar with colored dot, `ON/OFF/RCN`, node count, node battery, PDA battery, time,
- Meshtastic bottom tabs: `MAP`, `MSG`, `NODE`, `KAN`, `SET`,
- MeshCore bottom tabs are intentionally reordered toward the Android companion workflow: `CONTACTS/CONT`, `KAN`, `MAP`, `MSG`, `SET`,
- `NODE` cards with expandable detail and visible scrolling,
- `MSG`/chat with channel/private rooms,
- connection routes are opened from `SET -> CONNECTION`,
- `SET` with collapsible sections.

Known layout follow-ups:

- QVGA node name font may need fixed smaller sizing.
- Map overlay/legend backgrounds should stay readable but not block map too much.
- Display/orientation work should stay under `SET -> SCREEN`.
- PC test window size should mimic PDA size rather than producing misleading stretched layouts.
- MeshCore KAN/chat polish was implemented in A20 and A21: when the user opens `#test` or another hashtag channel, the UI feels like a real channel. Header shows `MeshCore - #test`, input/history show normal message text, and the internal `#channel text` Public-prefix detail remains only in documentation/debug/details.
- A21 adds outgoing bubble status: retry state `1/3`, `2/3`, `3/3`, `FAIL` on errors, and compact tick-style OK/ACK markers after the protocol accepts/confirms a send.

## Maps

Maps use offline raster tiles from local storage/SD card.

Important local-data rule:

- Do **not** put large map packs in Git.
- Do **not** copy/duplicate map packs into `MeshPDA-CE/bin/` or normal `ReleasePackages/` ZIPs.
- The local folder `C:\Users\jirka\Documents\6 - HP iPAQ hx4700\maps\` may contain several GB of offline tiles.
- `.gitignore` is expected to hide `maps/`, nested `**/maps/`, `.mbtiles` and `.pbf` files. If Git ever shows map files as staged/untracked, stop and fix ignore rules before committing.
- Maps should be transferred manually to PDA storage, usually SD/CF card, or distributed separately through GitHub Releases / external storage / Git LFS only if explicitly requested.

Expected pattern:

```text
maps/<dataset>/<z>/<x>/<y>.jpg
maps/<dataset>/<z>/<x>/<y>.png
```

Future improvements:

- dataset dropdown for multiple map sets,
- clearer missing-map message,
- better map diagnostics,
- transparent/clean overlay for scale/GPS/legend.

## Release/package rules

Portable EXE builds are kept in:

```text
MeshPDA-CE/bin/
ReleasePackages/
```

Working convention:

- prepare a complete portable folder and ZIP for each finished PDA test milestone; keep the current package clearly indexed in `ReleasePackages/README.md`,
- keep older builds only as clearly labeled rollback/history artifacts; never call them current,
- keep the final milestone build from the previous major development level,
- when moving from Ver. 03 to Ver. 04, preserve the last important Ver. 03 build as milestone.

The portable package contains `MeshPDACE.exe` plus `maps`, `logs`, `data` and `backup` side by side, matching the default `\Storage Card\MeshPDA-CE` layout. It never contains map tiles or user data. CAB is normally reserved for stable, hardware-validated builds; when the user explicitly requests a ready-to-test bundle, include a CAB clearly labeled experimental and state that installation is untested. Source Git carries code and documentation; package ZIPs are normally GitHub Release assets, but explicitly requested notebook-download packages may be tracked under `ReleasePackages/` as on the B71 experiment branch. Do not publish a GitHub Release asset before the user requests or approves that release.

Do not delete user-created or historical folders without checking current disk state first.

## Coding rules for future Codex sessions

- Use `rg` for searching.
- Use `apply_patch` for source edits.
- Preserve user changes and dirty worktree state.
- Do not use destructive Git commands.
- The user has asked for completed source/documentation work to be pushed to GitHub `main`; honor that standing instruction after reviewing the diff. This does not authorize publishing a binary GitHub Release, which is a separate release action.
- When implementing, build and package a new version folder/ZIP.
- Bump:
  - `AppDisplayName` / `AppChangeTitle` in `MainForm.cs`,
  - `AssemblyInfo.cs`,
  - `Assets/MeshPDACE_version.rc`,
  - `CHANGELOG.md`,
  - `ReleasePackages/README.md`.
- Re-run `RC.Exe` before building if `.rc` changed.

## Good first steps for a new Codex session

1. Read this file.
2. Read `README.md`.
3. Read latest top entries in `CHANGELOG.md`.
4. Inspect `MeshPDA-CE/MainForm.cs`, `MeshPDA-CE/Core/RadioClient.cs`, `MeshPDA-CE/Core/MeshtasticCodec.cs`.
5. Check local build folders and packages.
6. Ask the user what hardware is currently connected before doing live COM/USB tests.

## Current near-term backlog

The current, prioritized work list is [`TODO.md`](TODO.md), with scope and acceptance checks in the linked GitHub Issues. Do not treat every item in this older section as active work. These A47+ observations are retained as historical technical context and must be checked against current code/device evidence before reuse. Issue [#11](https://github.com/Iron-panda666/MeshPDA-CE/issues/11) tracks their triage.

Historical and deferred A47+ observations from Honeywell / MeshCore testing, beginning 2026-07-18:

- A44 implemented the historical MAP/KAN/status-icon UI backlog: MeshCore `KAN` is now a compact selectable row list with a right scrollbar and HW-key navigation, `Open` explicitly jumps to `MSG`, map markers cluster at lower zoom levels, MeshCore/Meshtastic legends are protocol-specific, and the top ON/OFF/RCN indicator is drawn as a clean ellipse instead of a bitmap.
- A43 implemented the first CONTACTS performance step: `nodesCanvas` now caches the sorted/filtered CONTACTS/NODE view and draws only the visible row range, instead of recalculating layout and walking all 350+ contacts on every paint. The code still uses `ListViewItem`/node records as the backing model, so the next deeper refactor is a lightweight `ContactRow` model plus optional SD-backed index/cache.
- A43 implemented DEV log RAM telemetry: app startup, MeshCore contact sync start/end, periodic connected checkpoints, and throttled contact-scroll checkpoints write RAM/free-memory lines into the always-on DEV session log. Use these logs before deciding whether SQL CE/SQLite/flat cache is necessary.
- A45 makes the MeshCore contact cache incremental and SD-backed. Future work should verify low-rate refresh strategy against real MeshCore push events (`NEW_ADVERT`, `MSG_WAITING`, path update, contact delete/full) and avoid full contact refresh unless requested or protocol indicates the cache is stale.
- A46 implements the first Android-like CONTACTS visual pass on top of the A43/A45 virtualized/cache work: contacts are lightweight rows, opening a contact switches to a separate detail page, the empty filter state is moved below the toolbar, selected detail tabs use readable dark/light text, `WiFi->Bridge->BLE` is the first CONNECTION mode, the chooser fit is tighter on QVGA, and map marker color priority better follows the protocol legend. Field-test these changes on Honeywell and hx4700 before deeper rewrites.
- A47 promotes MeshCore Public/direct messaging from guarded preview wording to online guarded TX. Public/direct messages are queued through the same one-command-at-a-time MeshCore command queue and retry up to three times before final `TIMEOUT`/`FAIL`. Field-test against a real MeshCore node and confirm whether the target firmware returns `SENT` and/or `ACK` reliably for both Public and direct messages.
- Current code does not appear to use `DataTable`/`DataReader` for CONTACTS; it uses `ListViewItem`/node records as a backing model plus custom `nodesCanvas` drawing. Still evaluate whether a real storage/index layer would reduce RAM and repaint cost.
- If a database layer is added, compare SQL Server Compact 3.5 SP2, SQLite and a custom flat/indexed cache. Favor `DataReader`-style sequential reads over loading full tables into RAM.
- A47+ CONTACTS graphics/architecture target: continue the Android-like contact-list appearance, but keep it as a lightweight virtualized canvas. Rows should remain compact: small shared status/avatar marker on the left, display name as the primary text, one short secondary line such as `7d ago - Flood` or `now - path unknown`, and a large tap target/arrow on the right. Avoid returning to heavy inline detail drawing for every contact row.
- Do not expose paging as a "web page" concept to the user. A43 already draws only the visible row range; A45+ should replace the backing model with lighter contact rows and, if RAM telemetry demands it, page/cache around 50 entries on QVGA and more on VGA.
- During large MeshCore contact import, show a non-blocking progress state such as `Loading contacts... 128/351` and keep the app responsive. Add contacts to the model in small batches, suppress repeated full invalidation, then repaint once per batch.
- Avoid adding/updating visible list rows one by one without batching. If any real `ListView` is used for CONTACTS/KAN, wrap bulk operations with `BeginUpdate()` / `EndUpdate()` where Compact Framework supports it; otherwise suppress invalidates and repaint once.
- Avoid per-contact icon/image overhead for large CONTACTS on QVGA. Default row/card should show only display name and, if space allows, compact contact type/role such as client/router/repeater. Load extra icons/details only in expanded detail.
- A43 removed the redundant MeshCore `CONTACTS (351/351)` title count because the top status bar already shows the contact count beside ON/OFF.
- A45 adds the first unread/new-contact status markers and direct-room reuse. Future work should polish visible badges/icons and notification behavior.
- Clarify deeper live update strategy: MeshCore app should process push events where available (`NEW_ADVERT`, `MSG_WAITING`, contact deleted/full, path updated, send confirmed), and otherwise poll queued messages/contacts at a low rate. Avoid full contact refresh unless requested or protocol indicates the cache is stale.
- Evaluate contact storage before A43 implementation: SQL Server Compact 3.5 SP2, SQLite, XML/flat files, or a custom TSV/binary cache. Prefer the lowest-dependency option that supports incremental update and visible-page loading on Windows Mobile.
- Consider paging CONTACTS in batches of 50 or 100 items, with an index/search layer so scrolling does not instantiate or repaint all 350+ contacts at once. Initial recommendation for QVGA is 50 visible/page-cache entries plus search/filter.
- Re-check MeshCore UI layout against the Android companion app so normal users are not confused: Contacts first, Channels second, Map third, then message/settings flows.
- A45 has the first persistent MeshCore contact store. Verify on real SD card that `data/meshcore/meshcore-contacts.tsv`, `meshcore-favorites.tsv` and `meshcore-routers.tsv` are written incrementally and do not duplicate contacts after repeated sync.
- A45 export writes MeshCore contacts to CSV/TSV under the protocol-specific backup root. Verify export on a real PDA SD card and confirm Czech/symbol-heavy names remain readable enough after Compact Framework-safe cleanup.
- A45 adds a lightweight `ContactRow` cache, but some compatibility glue still uses existing `NodeRecord`/node item paths. A deeper future refactor can remove more heavy UI/backing-model coupling if RAM logs still show pressure.
- A45 batches large import parsing/UI updates, but real Honeywell timing still needs field testing with 350+ contacts and scroll stress.
- 2026-07-27 A48/Honeywell startup diagnostic: the A42/A43/A45 freeze fixes are real, but they mainly cover live MeshCore contact sync and CONTACTS scrolling. Startup still calls `LoadMeshCoreContacts()` in the `MainForm` constructor, reads the full `data/meshcore/meshcore-contacts.tsv` store, calls `UpsertMeshCoreContact()` for every row, and then calls `RebuildMeshCoreContactRows()`. If Honeywell appears not to start with many cached MeshCore contacts, first test by temporarily renaming `\Storage Card\MeshPDA-CE\data` to `data_OFF`; delayed/batched cache loading after first UI paint remains a future safety improvement.
- 2026-07-27 A48 packaging diagnostic was handled in A49: `Assets/MeshPDACE_version.res` was regenerated and the executable metadata was bumped to `0.3.49.0` before packaging.
- 2026-07-28 A51 field-test target: keep the Honeywell awake, load 350+ contacts, then scroll/detail/open KAN while watching the SD DEV log. Verify that deferred CONTACT STORE writes occur after the burst, that RAM/cache figures remain bounded, that the status changes to RCN after a real Wi-Fi suspend/raw disconnect and that it reconnects after activation. Verify MESHCORE LIVE ACK/retry/timeout counters against an actual Public/direct message. The M5 firmware is unchanged for this test.
- 2026-07-29 A52 field-test target: start with the protocol chooser and confirm it fills the whole app client area (only the Windows title/status area remains). Choose MeshCore on the left or Meshtastic on the right. In `SET -> CONNECTION`, confirm the first/default mode is `WiFi>Bridge>BLE`. After flashing bridge firmware `0.2.18-dev`, confirm the M5 LCD uses the same canonical mode name, scan once, choose a target, and then connect. Load 350+ contacts and repeatedly open/close a detail, scroll its right-side detail scrollbar, and open `Msg`; no blank/reverted page or long pause should occur.
- 2026-07-28 A49 field-test target: verify on Honeywell that CONTACTS toolbar buttons stay sticky while scrolling and that `Refresh` no longer freezes with 350+ MeshCore contacts. If it still stalls, the next fix should make refresh fully asynchronous and process cached contacts in time-sliced batches.
- 2026-07-28 bridge field-test target: verify that `MeshPDA-Bridge-FW 0.2.16-dev` no longer blinks the LCD every few seconds, that `WiFi>Bridge>BLE` fits on M5StickC PLUS/PLUS2, and that the hold-to-restart animation works without interfering with normal Mode/Scan presses.
- A44 KAN row list should be tested on real QVGA/VGA hardware: verify scrollbar hit area, HW arrows, selected row contrast, `Open`, `Delete`, and whether the old `Use` button can be removed later.
- A46 tightens the protocol chooser/start screen auto-fit on Honeywell/QVGA. Verify on real QVGA and hx4700/VGA whether the artwork now uses the available LCD area without hiding the Windows status bar.
- Top Windows/title status area only shows the system "1" icon. Investigate showing the MeshPDA icon/status marker there if Windows Mobile allows it safely: connected, disconnected, new message. Ensure fullscreen mode does not break this.
- `SET -> CONNECTION` small dropdown/arrow hit targets can still be hard to tap on real Honeywell hardware. A46 keeps the `Use` button as a safe fallback; future work can replace it only after stylus/HW-key selection is reliable.
- When opening a CONTACT/SET section, align the selected item under the top status bar, similar to the desired SET behavior, so the user does not need to re-scroll after expansion. A46 opens MeshCore contact detail as a separate page, but SET anchoring still needs a later pass.
- MeshCore CONTACT detail now has a first-pass `Tele` action and hides telemetry rows when empty. Confirm the real MeshCore telemetry/info request payload later; A45 uses a safe queued poll/request placeholder rather than an aggressive sensor query.
- A46 fixes selected inline/detail tab text contrast for dark/light themes. Still verify both themes on PDA hardware.
- MeshCore may require 2B/outgoing path settings for some sends, but if the client/node was configured in the Android app first, MeshPDA-CE should probably read and respect that configuration instead of exposing every expert setting early.
- `SET -> CONNECTION` now defaults first to `WiFi->Bridge->BLE` for current bridge testing. Re-evaluate whether the `Use` button is still needed if stylus selection is reliable; arrow scrolling at the end of the selector may be enough.
- `SET -> CONNECTION` countdown/progress text exists but does not visibly count down during some waits; fix the timer/progress refresh without blocking the UI thread.
- A44 MAP clustering/legend should be tested with real large contact/node sets: verify cluster density, color priority, and whether the legend remains readable without covering too much of the map.

High priority:

- A49 should prioritize Honeywell startup resilience: show the UI first, then load MeshCore contact cache in small batches; suppress repeated invalidation; show `Loading contacts... x/y`; skip corrupt TSV rows; and provide a recovery path if the previous startup failed during contact cache load.
- Verify A45 NodeDB diagnostics on a live Meshtastic radio: reported count, parsed count, ignored `!00000000`, and last `RX Node` timestamp.
- Improve PC/USB proxy auto-start diagnostics if it still requires manual BAT.
- Confirm SenseCAP T1000E pogo-pin COM behavior.
- Confirm live MeshCore TX/RX behavior with real hardware after each protocol change. For A47 specifically, verify Public and direct text messages show `SENT`/`ACK` only after real MeshCore protocol confirmation and remain `TIMEOUT`/`FAIL` if the bridge/node never answers.

Medium priority:

- Continue integrating MeshPDA-Bridge status/mode/target UI under `SET -> CONNECTION`.
- Fix/confirm Bluetooth Classic SPP startup on M5StickC PLUS2.
- Expand `docs/BRIDGE_SETUP_FOR_BEGINNERS.md` into a complete beginner manual.
- Improve QVGA NODE font/layout.
- Add clearer map dataset selection and missing-map diagnostics.
- Plan optional Honeywell scanner SDK integration for MeshCore QR contact import when the contact QR format is known.

Lower priority:

- CAB installer.
- Traceroute support if the protocol path is confirmed.
- QR/contact import for MeshCore.
- Sensor polling filters by nearest/radius.

## Human context

The user prefers practical, concise Czech collaboration, but this handoff file is intentionally written in English so another Codex/Copilot session can understand it quickly.

When unsure, favor:

- safe read-only tests first,
- low-RAM implementation,
- visible diagnostics,
- no accidental RF spam,
- no secrets in logs,
- small versioned forks/packages rather than large risky rewrites.
