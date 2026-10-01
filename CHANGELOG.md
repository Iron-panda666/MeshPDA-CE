# Changelog

## MeshPDA-CE Ver. 03-B71 - ExperimentalBridgeConnectTimeout

Date: 2026-10-01

- The B71 PDA candidate (`0.3.71.0`) extends the Bluetooth SPP bridge BLECONNECT reply wait to 30 seconds. The M5 performs BLE security and a MeshCore AppStart readiness probe before replying.
- B70 device logs showed PDA pairing and BLE discovery over outgoing COM4 (one MeshCore node found), but BLECONNECT returned `PMB WARN no_response` at the prior 12-second PDA timeout. B71 compiled, but has not yet been checked on the PDA; BLE readiness and end-to-end data flow remain unverified.
- The B64 M5 environment builds `0.2.72-meshcore-cccd-auth`; that version was previously flashed to M5StickC PLUS2. The latest GAP-log privacy changes were rebuilt but not reflashed during this turn.
- B71 synchronizes the executable Windows resource version with assembly version `0.3.71.0`. GAP diagnostics omit Bluetooth addresses and passkey/numeric-confirmation values.
- Prepared `MeshPDA-CE-Ver-03-B71-Experimental-BT-Bridge-Test-20261001.zip` with the B71 PDA EXE, experimental ARM CAB, fresh M5 B64 firmware build, and empty log/data folder scaffolding. Both builds succeeded; PDA BLE connection and CAB installation remain unverified.

## MeshPDA-CE Ver. 03-B64 - ExperimentalBtSppDiagnostics

Date: 2026-09-30

- Isolated on branch `experiment/03-B64-bt-spp-diagnostics`; the A-series stable line remains the baseline.
- Adds an experimental MeshCore data path from PDA Bluetooth SPP through the M5 bridge to a BLE companion. Wi-Fi remains the primary path.
- Expands PDA logs from process startup, including runtime/display and physical/managed RAM, contact/cache counts, transport counters and 15-second snapshots. Bridge commands containing Wi-Fi credentials are redacted.
- Adds B64 M5 UART diagnostics for reset reason, heap/PSRAM headroom, SPP/BLE state, battery, command/transport counters and errors; heartbeat interval is 15 seconds. Capture over USB serial at 115200 baud.
- B64 firmware `0.2.68-b64-fixedpin-gapdiag` explicitly configures legacy PIN `1234` immediately after Bluetooth starts and instruments GAP PIN, SSP, passkey and authentication-result events. PlatformIO applies a reproducible, idempotent source patch to the pinned Arduino ESP32 framework during B64 builds.
- The earlier “no fixed PIN” experiment did not disable PIN prompting: Arduino ESP32 core 2.0.17 still automatically answers legacy PIN requests with `1234`. The current build both configures that PIN explicitly and logs the PDA's pairing path and stack result.
- B64 `0.2.67` exposed an Arduino-ESP32 2.0.17 assertion when `setPin()` ran before `begin()`; `0.2.68` moves PIN configuration immediately after `begin()`.

## MeshPDA-CE Ver. 03-A63 - CenteredMapContactPreview

Date: 2026-09-30

- MeshCore map contact preview now stays centered in the map viewport instead of jumping around the tapped marker.
- The map center coordinates and scale now occupy equal-width cards along the bottom edge; latitude and longitude are split into readable rows.
- Updated the PDA-to-MeshCore-bridge connection guide with the A60/A61 one-button BLE flow and Meshtastic fallback sequence.
- Field validation on the hx4700 and Honeywell PDA remains pending.

## MeshPDA-CE Ver. 03-A62 - LocalGpsAndPositionPrivacy

Date: 2026-09-30

- Added an independent, opt-in local map GPS refresh interval (off by default). It requests a Meshtastic NodeDB reload over the connected BLE/API bridge and does not change the LoRa position broadcast interval.
- Added the actual Meshtastic GPS sampling interval (`gps_update_interval`) to POSITION settings and configuration readback.
- Replaced the misleading `Exact/Reduced/Approx` control with channel privacy levels (`32` bits exact, `19/18/17/16` bits approximate, `0` disabled); writes apply to every active channel, use each channel's session passkey and preserve the full channel record.
- The new local refresh, GPS sampling, privacy and broadcast choices persist in `position-settings.ini` beside the executable. Physical T1000-E/map-refresh and firmware compatibility validation remain pending.
- Test build; local refresh transfers the complete NodeDB over the local API connection, so it can be slower on large node lists. It does not request position broadcasts.

## MeshPDA-Bridge-FW 0.2.20-dev - PhysicalButtonMarkers

Date: 2026-09-30

- PLUS2 LCD places `B` in the upper bar and `A` at the right edge of the LINK row, matching the physical button positions shown by the user.
- Removed the redundant footer action hints that overlapped the compact dashboard; TX/RX counters remain in the footer.
- PlatformIO `m5stickc_plus2` build succeeded and was flashed to the M5StickC PLUS2 on 2026-09-30. Application-partition readback exactly matches the build (SHA-256 `C4D5943289A9A611D4F3F4689573FA036075BE9CB45B0316FC180CE20074153E`); UART confirms boot as `0.2.20-dev` and Joystick HAT detection. BLE scan/end-to-end transport and visual confirmation of the new LCD labels remain pending.

## MeshPDA-CE Ver. 03-A61 - SdLogAndContactStoreDiagnostics

Date: 2026-09-29

- DEV session logging reports the actual startup/write error in the memory status, and retries the executable-folder log path if the SD log path cannot be opened.
- A failed MeshCore contact-store write remains dirty and is retried instead of being reported as saved.
- RAM telemetry remains enabled by default and is written at startup, sync checkpoints and at most once per minute during normal operation.
- Settings persistence by protocol and a future user-facing logging switch are recorded in the Czech project plan; logging remains enabled in this build.
- Test build; validate the DEV log path, RAM lines and contact TSV writes on the PDA/SD card.

## MeshPDA-Bridge-FW 0.2.19-dev - SafeAsyncBleScanCompletion

Date: 2026-09-29

- BLE scan callbacks now only flag completion; scan-result processing and LCD/status updates return to the main loop to avoid cross-task races.
- Added timeout and cancellation handling for asynchronous scans and block starting a scan while a BLE session is connected.
- PlatformIO `m5stickc_plus2` build succeeded (RAM 18.7%, flash 40.4%). Flashed the application partition to the M5StickC PLUS2 on 2026-09-30 and verified by readback that it matches the built binary. BLE scan and end-to-end transport validation remain pending.

## MeshPDA-CE Ver. 03-A60 - MapMarkerHoldAndLegendFixes

Date: 2026-09-29

- MeshCore map marker labels now use the contact name instead of the internal role short code (`REP`, `ROOM`, etc.).
- A 550 ms marker hold opens the preview from zoom 12 upward, matching the zoom shown on the hx4700; hit testing follows displayed singles and cluster centers.
- Map legend is narrower, centered in the map viewport and sized to contain every legend entry.
- Test build; verify marker labels, hold selection and legend on the hx4700.

## MeshPDA-CE Ver. 03-A59 - MapContactPreviewBubble

Date: 2026-09-29

- At MeshCore map zoom 18, a 550 ms stylus hold on a contact marker opens a compact preview bubble.
- The bubble shows contact name, actual last advert age (or `unknown`) and entity role, with a `Detail contact` action.
- Opening a contact detail from MAP returns to MAP; opening it from CONTACTS retains the CONTACTS return path.
- Room server preview is informational and does not request a password or attempt room login.
- Test build; validate long press, bubble placement/actions, room preview and both return paths on the HP iPAQ.

## MeshPDA-CE Ver. 03-A58 - ContactDetailHardwareNavigation

Date: 2026-09-29

- MeshCore contact detail hardware Up/Down scrolls the detail, clamped at its top and bottom.
- Left/Right selects Msg/Fav/Tele/Map with a visible highlight; Enter activates the selected action.
- Backspace/Escape closes the detail; stylus action buttons keep their existing behavior.
- Test build; validate D-pad navigation and each action on the HP iPAQ.

## MeshPDA-CE Ver. 03-A57 - AccurateMeshCoreLastAdvert

Date: 2026-09-29

- MeshCore contact `Last advert` now comes only from the contact advert epoch timestamp.
- Missing or invalid advert timestamps display as `unknown` instead of using local import/sync time.
- Contact load/upsert no longer copies the local import time into the MeshCore last-seen field.
- Future timestamps beyond clock tolerance display `clock?` rather than `now`.
- Test build; compare a known contact advert time with the PDA display.

## MeshPDA-CE Ver. 03-A56 - OneStepMeshCoreBridgeConnect

Date: 2026-09-29

- Removed the redundant BLE `Use` button; selecting a scan result now identifies the target.
- In MeshCore `WiFi>Bridge>BLE` mode, `BLE Conn` selects the highlighted target, connects the M5 to it, opens the PDA TCP data session, and starts sync.
- Kept the bottom `Connect` button as a retry/fallback; other protocol/mode flows retain their prior connection behavior.
- Test build; validate on the Honeywell and M5 bridge before relying on the one-step flow.

## MeshPDA-CE Ver. 03-A55 - BatchedStartupContactCache

Date: 2026-09-29

- Moved MeshCore contact TSV loading out of the form constructor so the main window appears first.
- Load up to 24 cached contacts per UI timer tick, keeping startup responsive on low-RAM PDA devices.
- Skip malformed contact rows and record row counts/read failures in the DEV session log.
- Close the cache reader on form shutdown and report completion or recovery details in the status line.
- Test build; real Honeywell cold-start testing with a large SD contact store is still required.

## MeshPDA-Bridge-FW 0.2.18-dev - JoystickHatQuietLcd

Date: 2026-08-11

- Added optional M5StickC Joystick HAT U073 auto-detection through Grove I2C (`0x38`, GPIO0/GPIO26).
- HAT left/right selects the previous/next bridge mode; up/down/centre runs the same safe secondary action as Button B.
- Kept the static LCD dashboard frame and repaint only narrow dynamic bands, reducing visual flashing.
- Kept external 18650C capacity aggregation intentionally out of scope; the dashboard reports only measurable M5 battery state.
- Verified with PlatformIO `m5stickc_plus2`: RAM 18.7%, flash 40.4%.

## MeshPDA-CE Ver. 03-A54 - LegacyCfLayoutFix

Date: 2026-08-05

- Replaced the unavailable `ParameterizedThreadStart` path used by the MeshCore raw reader with the WM5/WM6-safe `ThreadStart` pattern. This prevents the Honeywell `MissingMethodException` seen during bridge connection.
- Kept the reader free of `Thread.IsBackground`, another API absent on some older .NET Compact Framework 3.5 installations.
- Restored the compact `CAN` navigation label and removed clipped MeshCore channel helper text that could paint above the first channel.
- Made long Contact IDs safe for QVGA/VGA display by shortening their middle only. Full IDs remain unchanged in the contact store, export and routing logic.
- Rebuilt the PDA executable metadata as `0.3.54.0` for the field-test package.

## MeshPDA-CE Ver. 03-A52 - FullChooserContactDetail

Date: 2026-07-28

- Turned the protocol chooser into a full-client-area overlay. The MeshCore/Meshtastic hands now occupy the whole app surface during startup and normal navigation/status controls stay hidden until a protocol is chosen.
- Made `WiFi>Bridge>BLE` the default normal connection choice for a fresh MeshCore session, with matching PDA, bridge-command and M5 dashboard labels.
- Reworked the MeshCore contact detail into a lightweight custom canvas with its own right-side scrollbar and hardware-key scrolling. Opening a contact no longer walks every hidden ListView item in a 350+ contact list.
- Kept `Msg`, `Fav`, `Tele` and `Map` as fixed actions while the contact data below can scroll independently.
- Rebuilt the PDA executable metadata as `0.3.52.0` and verified the release build under .NET Compact Framework 3.5 project settings.

## MeshPDA-Bridge-FW 0.2.17-dev - CanonicalModeLabels

Date: 2026-07-28

- Updated the reference M5StickC PLUS2 firmware version and rebuilt the `m5stickc_plus2` image successfully.
- The dashboard uses the canonical labels `WiFi>Bridge>BLE`, `BT>Bridge>BLE`, `WiFi>Bridge>TCP` and `BT>Bridge>TCP` to match MeshPDA-CE.
- A device that still displays `WIFI->BLE` is running an older flashed image; the 0.2.17 binary must be uploaded manually before expecting its LCD text to change.

## MeshPDA-CE Ver. 03-A51 - ResilientRuntimeLiveDebug

Date: 2026-07-28

- Removed another .NET Compact Framework incompatibility: the app no longer calls `Thread.IsBackground`, which is absent on some Windows Mobile 5/6 runtimes and caused a `MissingMethodException` before a transport could start.
- Reworked transport recovery into a conservative suspend/resume state machine: application deactivation records a possible suspend, raw socket loss is detected, activation schedules an automatic reconnect, and explicit user disconnects remain respected.
- Deferred normal MeshCore SD contact-store snapshots during large syncs instead of repeatedly writing full contact TSV files while the user is scrolling; forced save/export/shutdown still flushes the latest state.
- Expanded RAM/session log checkpoints with CONTACTS, visible cache, node, map-tile and MeshCore command-queue counts so 350+ contact behaviour can be measured on real PDA hardware.
- Added a live MeshCore RX/TX diagnostic block to DEV: current queued command, acknowledged command count, retry/timeout/failure counts and ages of the last TX/RX/ACK.
- Kept MeshCore command flow one-at-a-time and made retries/timeouts visible in diagnostics rather than treating a TCP write as a mesh delivery confirmation.
- Made KAN input/action controls reflow to the actual QVGA/VGA width and retained the compact channel-card/scroll layout.
- Refined map cluster priority so local, room/repeater, stale and weak-signal markers keep their intended protocol colors before normal signal coloring.
- Made the protocol chooser consume the complete client area and redraw the status dot against its actual parent background, avoiding white/foreign corners on desktop and PDA themes.
- Rebuilt the PDA executable metadata as `0.3.51.0` and verified the release build under .NET Compact Framework 3.5 project settings.

## MeshPDA-CE Ver. 03-A50 - ContactMapKanPolish

Date: 2026-07-28

- Continued the Android-like MeshCore CONTACTS polish with larger Favorite/avatar and right-side chevron tap zones for stylus/finger use on QVGA hardware.
- Kept MeshCore contact rows compact while making the inline `age - path - kind` metadata easier to fit beside the contact name.
- Persisted MeshCore telemetry-request state immediately when the `Tele` action is pressed.
- Reworked MeshCore `KAN` rows into taller row cards with clearer active/selected/unread states, a right chevron and a wider scrollbar/tap target.
- Improved MAP missing-tile wording, cleaner overlay boxes and shorter protocol-specific map legend labels.
- Relaxed MeshCore map stale ageing so recently seen contacts keep repeater/room/sensor colors instead of becoming gray too aggressively.
- Rebuilt the PDA executable metadata as `0.3.50.0` and packaged the A50 portable ZIP.

## MeshPDA-Bridge-FW 0.2.16-dev - LcdModeUiPolish

Date: 2026-07-28

- Synchronized the M5 LCD mode labels with the PDA app wording: `WiFi>Bridge>BLE`, `BT>Bridge>BLE`, `WiFi>Bridge>TCP` and `BT>Bridge>TCP`.
- Added a status-signature based LCD redraw throttle so the M5 dashboard no longer blinks every few seconds when nothing changed.
- Added a button-hold restart path with a short `Restart...` LCD animation before reboot.
- Lowered the default PlatformIO upload speed to `460800` for more reliable Windows USB flashing attempts.
- Kept the existing short Mode/Scan button behavior unchanged for normal operation.

## MeshPDA-CE Ver. 03-A49 - BridgeUiStability

Date: 2026-07-28

- CONTACTS/NODE rows can no longer paint over the sticky toolbar while scrolling; the toolbar now redraws as an opaque top band.
- The CONTACTS/NODE `Refresh` toolbar button now performs a light redraw instead of forcing a full cache rebuild and scroll reset, reducing freezes with large MeshCore contact stores.
- Rebuilt the PDA executable metadata as `0.3.49.0` and verified the Compact Framework build after the toolbar fix.
- A49 is paired with `MeshPDA-Bridge-FW 0.2.16-dev` for bridge LCD/mode UI stability testing.

## MeshPDA-Bridge-FW 0.2.15-dev - SafeModeSwitch

Date: 2026-07-28

- Fixed a firmware-side mode switching freeze where `WIFI_TCP` could keep trying a TCP target and make the M5 mode button feel stuck.
- M5 button handling now runs before TCP tunnel/reconnect work, so pressing Mode can escape a bad TCP target state.
- TCP target reconnect attempts are throttled with a longer retry interval and a short connect timeout.
- Mode changes through the button or `PMB MODE` now close stale PDA/TCP clients and reset the TCP retry timer.
- The firmware now defaults to `WIFI_BLE` when no saved mode exists, matching the current PDA -> Bridge -> BLE test path.

## MeshPDA-CE Ver. 03-A48 - MeshCoreFavInboxRx

Date: 2026-07-18

- Added a clearer MeshCore CONTACTS toolbar flow: the redundant `CONTACTS` title is removed, the toolbar shows a separate visible contact count cell, and the `Filter` button now cycles through `All`, `Fav`, `User`, `Rep`, `Room` and `Sens`.
- MeshCore favorite handling is now a real toggle: pressing `Fav` again removes the contact from favorites, immediately redraws CONTACTS/detail, persists the favorite flag and shows a small star marker on favorite contacts.
- Compact MeshCore contact rows now show the contact name with short inline metadata such as `20m - direct - client/router`, while the `mc:...`/prefix remains on the smaller secondary line.
- MeshCore Public and Direct RX handling now polls/drains the MeshCore inbox periodically after sync, after push notifications and after TX, so replies are less likely to remain hidden until a manual refresh.
- Public messages without a local `#tag` are shown in the Public chat instead of being filtered out by the active hashtag view.
- Incoming MeshCore Public/direct messages now use the message timestamp from the MeshCore frame when available; outgoing MeshCore timestamps use the MeshCore network-time offset after `device time` is received, avoiding bad PDA clock drift in normal use.
- A48 is a PDA-side contacts/chat RX polish build. No M5 bridge firmware change is required from the current `MeshPDA-Bridge-FW 0.2.14-dev` testing firmware.

## MeshPDA-CE Ver. 03-A47 - MeshCoreOnlineTx

Date: 2026-07-18

- Promoted the working MeshCore `WiFi->Bridge->BLE`, `PC/USB proxy` and `NT/BLE proxy` paths from read-only wording to online guarded TX wording.
- Public `#channel` text and direct contact text now use the MeshCore command queue with visible `1/3`, `2/3`, `3/3` retry status on outgoing chat bubbles.
- MeshCore `OK`, `SENT` and `ACK` responses now update the outgoing chat bubble instead of leaving it looking queued/offline.
- Timeout and TCP write failures retry queued public/direct TX up to three attempts before showing `TIMEOUT` or `FAIL`.
- The top ON/OFF indicator now treats an open MeshCore raw session as online, reducing false red `OFF` state while M5/PDA transport is actually connected.
- Removed old "read-only / no mesh message was sent" wording from MeshCore connection confirmations and DEV plan logs.
- A47 is a PDA-side online-TX polish build. No M5 bridge firmware change is required from the current `MeshPDA-Bridge-FW 0.2.14-dev` testing firmware.

## MeshPDA-CE Ver. 03-A46 - ContactDetailLayoutPolish

Date: 2026-07-18

- Polished the MeshCore CONTACTS view so it behaves more like a lightweight PDA version of the Android MeshCore contact list: simple avatar/initial, readable contact name, short `age - path` status line and a larger right-side tap target.
- MeshCore contacts now open a separate contact detail page instead of expanding a heavy inline node-style card inside the scrolling list. This keeps the virtualized list lighter and avoids the old "expanded row while scrolling" freeze pattern.
- Added a compact contact detail page with `Msg`, `Fav`, `Tele` and `Map` actions, hidden empty telemetry rows and a safer selected-tab text color for dark/light themes.
- Improved empty CONTACTS filtering layout so `No contacts match filter` no longer visually collides with the toolbar/filter row.
- Tightened protocol chooser auto-fit behavior for QVGA/Honeywell-class screens while keeping larger artwork on VGA/hx4700-class screens.
- Cleaned the top ON/OFF/RCN dot drawing to avoid the remaining light square/corner artifact around the status indicator.
- Adjusted MeshCore map marker color priority so local device, weak/stale/bad signal, repeater, sensor, room server and default contacts follow the protocol-specific legend more closely.
- Reordered CONNECTION modes so the normal/default bridge path starts with `WiFi->Bridge->BLE`; expert modes remain available behind `Expert mode`.
- Kept the existing `Use` button in CONNECTION as a safe stylus/HW-key confirmation path for old PDA controls; selection by tapping/scanning remains supported.
- A46 is a PDA-side UI/layout polish build. No M5 bridge firmware change is required from the A44/A41/A40 bridge testing firmware.

## MeshPDA-CE Ver. 03-A45 - ContactStoreImportFlow

Date: 2026-07-18

- Added a persistent MeshCore contact store on SD/fallback storage with incremental updates and no duplicate contact IDs. The store keeps contact metadata, favorites, router/repeater hints, first/last seen timestamps, seen counters, unread counters and last message/telemetry timestamps.
- Added separate MeshCore `favorites` and `routers` TSV sidecar stores so important contacts can be recovered or inspected without loading the full contact list.
- Added MeshCore contact export to both CSV and TSV under the protocol-specific backup folder.
- Added the first lightweight `ContactRow` backing model so CONTACTS can update/cache display rows without treating heavy UI objects as the only data model.
- Large MeshCore contact imports now update in smaller UI batches with progress such as `Loading contacts... 128/351`, reducing freezes after 350+ contact syncs.
- Incoming MeshCore Public/direct messages now update unread counters and reuse existing private chat rooms instead of repeatedly opening duplicate rooms for the same contact.
- MeshCore contact detail now has compact action buttons for `Msg`, `Fav`, `Tele` and `Map`; telemetry rows are hidden when no telemetry is available.
- Added Meshtastic NodeDB diagnostics: reported node count, parsed node count, ignored invalid/zero nodes and last `RX Node` timestamp. Node ID `!00000000` is ignored.
- A45 is a PDA-side data/persistence milestone. No M5 bridge firmware change is required from the A44/A41/A40 bridge testing firmware.

## MeshPDA-CE Ver. 03-A44 - MapKANIconBacklogPolish

Date: 2026-07-18

- Polished the historical MAP/KAN/icon backlog as a PDA-side UI milestone; no M5 bridge firmware change is required.
- `KAN` now uses a compact single-column MeshCore channel list with a right-side scrollbar and hardware-key navigation. Tapping a row selects it; `Open` jumps to `MSG`; delete works on the selected hashtag.
- `MAP` now clusters dense node/contact markers when zoomed out and uses protocol-specific legend entries for MeshCore contacts, repeaters, sensors, room servers, old contacts, bad/stale contacts and clusters.
- Meshtastic map legend remains separate from MeshCore so marker meanings are not mixed between protocols.
- The top ON/OFF/RCN status indicator is now drawn as a clean ellipse instead of a pictogram bitmap, avoiding white square/corner artifacts on Honeywell/QVGA screens.
- `SET -> INFO` now reports the A44 backlog polish changes for easier field verification.

## MeshPDA-CE Ver. 03-A43 - MeshCoreContactVirtualView

Date: 2026-07-18

- Added a cached/virtual CONTACTS/NODE drawing path so scrolling a large MeshCore contact list only draws visible cards instead of walking and laying out every contact on every repaint.
- Removed the redundant `CONTACTS (351/351)` title count from the MeshCore CONTACTS page; the top status bar already carries the contact count.
- Added RAM telemetry to the always-on DEV session log at app startup, contact sync start/end, and periodic/scroll checkpoints.
- Marked the CONTACTS/NODE view cache dirty whenever contacts/nodes, sort/filter, favorite state, expanded state, demo state or telemetry changes.
- A43 is a PDA-side performance/diagnostic milestone after real MeshCore contact batches were confirmed through the M5 bridge. No M5 firmware change is required from A42/A41 testing firmware.

## MeshPDA-CE Ver. 03-A42 - MeshCoreContactSyncUi

Date: 2026-07-18

- Confirmed that the M5 bridge can deliver real MeshCore BLE data back to the PDA; bridge `RX` growth now means the hardware path is alive.
- Reduced PDA freezes during large MeshCore contact sync by throttling on-screen DEV/raw updates and delaying NODE canvas redraws until the contact batch is finished.
- Full DEV session logging still writes to SD/fallback storage, but the on-screen 25-line DEV view no longer tries to repaint for every contact frame.
- Added Compact Framework-safe MeshCore display-name cleanup with Czech/European diacritic folding and fallback to contact ID for weak or icon-only names.
- Shortened MeshCore contact card status text on QVGA (`SYNCED`, `DIRECT`, `ROUTE`) so names and status fit better on small Honeywell-style screens.
- A42 keeps using `MeshPDA-Bridge-FW 0.2.14-dev`; no bridge firmware change is required for this build.

## MeshPDA-CE Ver. 03-A41 - MeshCoreCfParserBridgeProgress

Date: 2026-07-17

- Fixed a real-device `.NET Compact Framework` crash in MeshCore self-info parsing:
  - removed unsupported `Char.IsHighSurrogate` / surrogate helper usage,
  - replaced it with PDA-safe numeric surrogate filtering,
  - MeshCore text with emoji/pictograms is now downgraded to safe placeholder text instead of crashing.
- Added a parser airbag around MeshCore RX frames; unexpected payload/text parsing errors are written to the DEV log and no longer kill the whole application.
- Bridge command reads now use short receive waits with an overall deadline instead of one long blocking read, reducing the apparent freeze during `Connect` / `BLE Conn`.
- `BLE Scan` now shows progress stages and a countdown while the M5 performs the scan.
- `WiFi->Bridge->BLE` connect now shows staged progress (`profile`, `mode`, `select target`, `BLE connect`, `status`) so the user can see where the wait is happening.
- A41 keeps using `MeshPDA-Bridge-FW 0.2.14-dev`; no bridge firmware change is required for this build.

## MeshPDA-CE Ver. 03-A40 - MeshCoreBridgeHandshake

Date: 2026-07-17

- Added PDA-side bridge diagnostics for MeshCore BLE security and readiness:
  - `sec/auth/bond`,
  - `mc_probe`,
  - `mc_ready`,
  - bridge BLE error text.
- `BLE Conn` now reports MeshCore bridge handshake state instead of only generic connected/not connected text.
- `SET -> DEV` bridge data-flow text now shows whether the M5 completed the MeshCore AppStart probe.
- A40 pairs with `MeshPDA-Bridge-FW 0.2.14-dev` for MeshCore `WiFi->Bridge->BLE` testing.

## MeshPDA-Bridge-FW 0.2.14-dev - MeshCoreSecureProbe

Date: 2026-07-17

- Added MeshCore BLE pairing/security support using default passkey `123456`.
- Added explicit BLE `secureConnection()` before MeshCore companion/NUS probing.
- Added MeshCore AppStart probe after GATT setup; the bridge now marks MeshCore BLE as ready only after receiving `PACKET_SELF_INFO (0x05)`.
- Added `PMB STATUS` diagnostics for MeshCore probe/security state:
  - `sec`,
  - `auth`,
  - `bond`,
  - `mc_probe`,
  - `mc_ready`.
- Limited MeshCore companion BLE frame size to the documented 176-byte payload limit.
- Built and uploaded successfully to M5StickC PLUS2 / ESP32-PICO-V3-02 on `COM12`.

## MeshPDA-CE Ver. 03-A39 - MeshCoreCommandQueue

Date: 2026-07-17

- Added a one-command-at-a-time MeshCore companion command queue.
- Read-only MeshCore sync now sends one command, waits for a matching response or timeout, then sends the next command.
- MeshCore public/direct chat bubbles no longer show immediate OK after a TCP write; they remain `QUEUED` and are updated to `SENT`, `ACK`, `TIMEOUT` or `FAIL` from protocol responses.
- DEV/raw logs now show queue lifecycle lines such as `MESHCORE q`, `MESHCORE tx`, `MESHCORE done` and `MESHCORE timeout`.
- PMB status logging no longer redacts the whole bridge status just because it contains `WPA-PSK` or `WPA2-PSK` text.
- DEV session header no longer claims a fixed startup protocol; protocol selection is logged during runtime instead.
- M5 bridge firmware is unchanged for this build; continue using `MeshPDA-Bridge-FW 0.2.13-dev` for MeshCore WiFi->Bridge->BLE testing.

## MeshPDA-Bridge-FW 0.2.13-dev - MeshCoreFrameBridge

Date: 2026-07-17

- Added MeshCore-specific TCP-frame-to-BLE-frame translation for `WiFi->Bridge->BLE`.
- PDA-side MeshCore frames are now unwrapped before writing to the MeshCore BLE/NUS RX characteristic:
  - TCP input: `<` + little-endian length + payload
  - BLE output: payload only
- MeshCore BLE notifications are now wrapped back for the PDA:
  - BLE input: payload only
  - TCP output: `>` + little-endian length + payload
- This path is gated by the selected BLE profile `MESHCORE`, so Meshtastic framing remains unchanged.
- Reset the shared TCP frame parser when the BLE target disconnects to avoid stale partial frames after reconnect.
- Real MeshCore command/response timing and payload parsing still require field verification with a live MeshCore target.

## MeshPDA-CE Ver. 03-A38 - AlwaysOnDevLog

Date: 2026-07-17

- Added always-on DEV/raw session logging from application startup.
- Every `AppendRawLog()` line is now also written to a timestamped file.
- Primary log path: `\Storage Card\MeshPDA-CE\logs\dev-YYYYMMDD-HHMMSS.log`.
- Fallback path when no storage card is available: `logs` next to `MeshPDACE.exe`.
- The on-screen DEV log remains limited to 25 short lines, but the file keeps the full redacted text.
- Existing sensitive-data redaction is reused before writing to disk.

## MeshPDA-CE Ver. 03-A37 - MeshCoreRawThreadFix

Date: 2026-07-17

- Fixed MeshCore `WiFi->Bridge->BLE` raw data session failing right after a successful `BLE Conn` on Honeywell / Windows Mobile.
- Root cause is likely another Compact Framework unsupported API: `Thread.IsBackground` was still used on the MeshCore raw reader thread.
- Removed `Thread.IsBackground` from the MeshCore raw reader thread creation.
- MeshCore raw connect failure logging now uses PDA-safe `SafeExceptionText()`.
- Clarified runtime meaning:
  - `BLE Conn` means M5 -> BLE target is connected.
  - Top status turns green only when PDA -> M5 data socket is alive and the raw MeshCore session can run.

## MeshPDA-CE Ver. 03-A36 - BridgeScanThreadIpFix

Date: 2026-07-17

- Fixed immediate `NotSupportedException` on Honeywell / Windows Mobile when pressing `BLE Scan`.
- Root cause: the BLE Scan worker thread still resolved the bridge command IP by reading the `bridgeIp` textbox from a background thread.
- The bridge IP is now captured on the UI thread before the worker starts, then passed to bridge command calls as a plain string.
- Keeps the A35 M5-side polling scan flow:
  - `PMB BLESCAN START`
  - `PMB BLESCAN STATUS`
  - `PMB BLELIST`

## MeshPDA-CE Ver. 03-A35 - BridgeScanPolling

Date: 2026-07-17

- Changed `SET -> CONNECTION -> WiFi->Bridge->BLE` BLE discovery to a safer polling flow for Windows Mobile / .NET Compact Framework devices.
- PDA no longer holds one long command socket open during an 8-second BLE scan.
- New PDA flow:
  - `PMB BLESCAN START 8`
  - repeated `PMB BLESCAN STATUS`
  - final `PMB BLELIST`
- This keeps the expensive BLE scan work on the M5 bridge and lets the PDA use short command requests only.
- Kept the A34 Compact Framework socket fixes for command reads and worker thread creation.
- Pairs with `MeshPDA-Bridge-FW 0.2.12-dev`.

## MeshPDA-Bridge-FW 0.2.12-dev - AsyncBleScan

Date: 2026-07-17

- Added asynchronous bridge-side BLE scan support.
- New bridge commands:
  - `PMB BLESCAN START [seconds]`
  - `PMB BLESCAN STATUS`
  - `PMB BLELIST`
- `PMB BLESCAN START` starts scanning on the M5 and returns immediately.
- `PMB BLESCAN STATUS` reports `idle`, `scanning` or `done`, plus count/profile timing information.
- `PMB BLELIST` returns the saved scan result list after the scan finishes.
- The older blocking `PMB BLESCAN [seconds]` remains available as a fallback/diagnostic path.

## MeshPDA-CE Ver. 03-A34 - BridgeCfSocketFix

Date: 2026-07-17

- Removed `NetworkStream.DataAvailable` from MeshPDA-Bridge command reads because some Windows Mobile / .NET Compact Framework devices throw `NotSupportedException` there.
- Removed `Thread.IsBackground` from the BLE Scan worker creation for older Compact Framework compatibility.
- Kept A33 behavior: `BLE Conn` is only an M5-to-BLE/GATT diagnostic; bottom `Connect` starts the full PDA data session.
- This build targets the Honeywell BLE Scan failure observed at step 6 of the WiFi->Bridge->BLE test flow.

## MeshPDA-CE Ver. 03-A33 - BridgeBleScanThreadFix

Date: 2026-07-17

- Fixed `BLE Scan failed: NotSupportedException` on Windows Mobile / .NET Compact Framework by preventing the background BLE Scan worker from writing directly to UI/log controls.
- BLE Scan command results are now applied back on the UI thread after the worker returns.
- `BLE Conn` is now worded as a diagnostic M5-to-BLE/GATT link check, not as full MeshPDA-CE data/session connection.
- `BLE Conn` no longer sends `PMB MODE WIFI_BLE`, so pressing the diagnostic button should not close an already-open PDA data socket.
- Use bottom `Connect` for the real PDA data session and MeshCore/Meshtastic sync.

## MeshPDA-CE Ver. 03-A32 - BridgeErrorTextFix

Date: 2026-07-17

- Fixed unreadable .NET Compact Framework exception popups during `SET -> CONNECTION -> WiFi->Bridge->BLE` BLE Scan / Select / Connect.
- Bridge command and BLE errors now use a safe PDA-friendly diagnostic string and no longer depend on optional `NETCFv35.Messages.*.cab` files.
- BLE Scan startup failures now show the bridge command endpoint (`192.168.77.1:4499`) so field testing can distinguish Wi-Fi/AP issues from BLE target issues.
- Kept A31 bridge data-flow diagnostics and non-blocking BLE Scan behavior.

## MeshPDA-CE Ver. 03-A31 - BridgeDataFlow

Date: 2026-07-17

- Moved `WiFi->Bridge->BLE` BLE Scan to a background worker so old Windows Mobile / CE UI does not freeze while the M5 performs a BLE scan.
- BLE Scan now shows a `Scanning... please wait` state and the scan button can be used as a soft cancel/ignore request.
- `Connect` now closes stale MeshCore raw sockets and Meshtastic TCP sessions before opening a new transport, reducing dead-socket states after PDA sleep/wake.
- Added CONNECT option `Keep PDA awake while connected`; it resets the CE idle timer while a transport is active.
- Added DEV bridge data-flow diagnostics for MeshCore bridge testing:
  - PDA->M5 bytes,
  - M5->PDA bytes,
  - BLE TX/RX bytes,
  - MeshCore raw TX/RX bytes,
  - last bridge command and response.
- MeshCore `WiFi->Bridge->BLE` queues a guarded data-socket reconnect if the raw session drops unexpectedly after sleep/wake.

## MeshPDA-Bridge-FW 0.2.11-dev - BridgeDataFlowCounters

Date: 2026-07-17

- Added bridge-side data counters to `PMB STATUS`: `pda_tx`, `pda_rx`, `ble_tx`, `ble_rx`, BLE notify count, write-fail count, BLE queue depth and age of last traffic.
- Added `last_cmd` / `last_rsp` status attributes for PDA diagnostics.
- MeshCore NUS and Meshtastic BLE writes now choose write-without-response or write-with-response based on characteristic capabilities.
- BLE subscription setup now accepts notify or indicate characteristics where available.

## MeshPDA-CE Ver. 03-A30 - AutoDisplayProfile

Date: 2026-07-17

- Added automatic QVGA/VGA/PC-like display profile detection from the real Windows Mobile `ClientSize`.
- The protocol chooser image now auto-fits and stays centered on small LCDs instead of assuming the hx4700/VGA layout.
- QVGA/small-screen mode uses more compact top status and bottom navigation bars.
- CONTACTS/NODE toolbar and card text are tightened for Honeywell/Dolphin-class QVGA devices so names, status and metrics collide less.
- PC test display mode now keeps PDA portrait sizing more predictably for layout checks.
- SET -> INFO now reports the detected display profile.

## MeshPDA-Bridge-FW 0.2.10-dev - CommandServerOneShot

Date: 2026-07-16

- Hardened the M5 command server used by the PDA app on port `4499`.
- Each TCP command connection is now closed after a command response, making the protocol one-command-per-session.
- Empty/stale command connections are dropped after a short timeout so old PDA socket probes cannot block later `BLE Scan` commands.

## MeshPDA-CE Ver. 03-A29 - BridgeCommandRetryFix

Date: 2026-07-16

- Fixed PDA-side `SET -> CONNECTION -> WiFi->Bridge->BLE` command handling for old Windows Mobile networking stacks.
- Removed the pre-flight `Socket.BeginConnect` port probe from bridge commands; it could report `bridge command port is not reachable` even when the M5 command server was alive.
- Bridge commands now connect directly to `192.168.77.1:4499` and retry up to three times before reporting the command port unreachable.
- `WiFi->Bridge->BLE` now reapplies the fixed bridge AP defaults (`192.168.77.1:4403`) before scan/connect so stale proxy/router IP values are not reused.
- This specifically targets PDA-triggered `BLE Scan`, `BLE Select` and `BLE Conn` through the M5 bridge.

## MeshPDA-Bridge-FW 0.2.9-dev - StrictManualBleScan

Date: 2026-07-16

- Removed the last hidden auto-scan path from `BLECONNECT`.
- `BLECONNECT` now fails with `ble_target_not_selected` if no target was selected by an earlier scan/list selection.
- The BLE flow is now fully explicit: select mode, run scan, select target, then connect.

## MeshPDA-Bridge-FW 0.2.8-dev - ManualBleScanOnly

Date: 2026-07-16

- Removed automatic BLE scan when switching bridge mode to `WIFI_BLE`.
- Removed automatic BLE scan when cycling modes with the M5 button.
- BLE scan now starts only from an explicit action: M5 scan button, `PMB BLESCAN`, or the PDA app `BLE Scan` button.
- This matches the intended flow: choose mode first, then scan/select/connect the BLE target.

## MeshPDA-Bridge-FW 0.2.7-dev - BleScanSelectionStatusFix

Date: 2026-07-16

- Fixed stale BLE selection text after switching profiles; a MeshCore scan no longer keeps showing an older saved Meshtastic selection.
- BLE scan now promotes the best matching candidate for the selected profile into the temporary selected target, while the PDA app can still override it with an explicit list selection.
- Kept the 0.2.6 status fix: green PDA/NODE indicators mean real data-ready links, not only AP association or scan discovery.
- Built and uploaded the PLUS2 firmware to `COM12`.

## MeshPDA-Bridge-FW 0.2.6-dev - BleStatusAndMeshtasticNotifyFix

Date: 2026-07-16

- Fixed misleading M5 LCD status colors in BLE bridge modes.
- `PDA OK` now means the PDA app has an active data TCP connection to the bridge, not only that a PDA is associated with the Wi-Fi AP.
- `NODE BLE OK` now means the BLE target is connected and GATT is ready; a device found by scan is shown as a waiting/found state instead of full OK.
- Fixed Meshtastic BLE RX handling: `fromNum` notifications now trigger a read from `fromRadio`, and the real radio payload is forwarded to the PDA TCP stream.
- Built and uploaded the PLUS2 firmware to `COM12`.

## MeshPDA-CE Ver. 03-A28 - BridgeBleSelectionFix

Date: 2026-07-16

- Fixed `SET -> CONNECTION -> WiFi->Bridge->BLE` target selection behavior for both MeshCore and Meshtastic.
- `BLE Scan` now prefers the currently selected BLE profile (`MeshCore`, `Meshtastic`, or `Auto`) when choosing the default highlighted item.
- Changing `BLE profile` clears the old scan list so stale Meshtastic/MeshCore selections are not reused silently.
- `BLE Conn` / `Connect` now connects the explicit selected scan index instead of relying only on the bridge firmware's saved `LAST` target.
- If no target is selected in the PDA UI, `Connect` can still try the bridge's saved `LAST` target for compatibility with an already-selected M5 target.
- Generated `MeshPDA-CE-Ver-03-A28-BridgeBleSelectionFix-Portable.zip` and matching SD-card-ready folder under `MeshPDA-CE/bin/`.

## MeshPDA-CE Ver. 03-A27 - SettingsConnectionBackup

Date: 2026-07-16

- Moved `CON` out of the bottom navigation and into `SET -> CONNECTION` for both Meshtastic and MeshCore.
- Bottom navigation now keeps the everyday views cleaner while `SET` highlights when the connection screen is open.
- Compact `SET -> INFO` so version/device/storage information fits better on PDA screens.
- Improved collapsible SET sections so expanding/collapsing a section keeps that section visible instead of jumping back to the top.
- Split data and backup storage by protocol under the selected root folders: `meshtastic` and `meshcore`.
- CSV export now writes protocol-specific filenames such as `meshtastic-nodes-...csv` or `meshcore-contacts-...csv`.
- Generated `MeshPDA-CE-Ver-03-A27-SettingsConnectionBackup-Portable.zip` and matching SD-card-ready folder under `MeshPDA-CE/bin/`.

## MeshPDA-CE Ver. 03-A26 - SimplifiedBridgeConnect

Date: 2026-07-16

- Simplified the CONNECT screen into normal and Expert modes.
- Normal mode now shows only the practical routes: `WiFi->Bridge->BLE`, `WiFi->TCP` and guarded `BT->Bridge->BLE`.
- Manual bridge IP/port, upstream TCP target, Serial COM, PC/USB proxy and NT/BLE proxy controls are hidden behind `Expert mode`.
- `WiFi->Bridge->BLE` keeps fixed bridge defaults for the normal user path: `192.168.77.1`, data port `4403`, command port `4499`.
- Generated `MeshPDA-CE-Ver-03-A26-SimplifiedBridgeConnect-Portable.zip` and matching SD-card-ready folder under `MeshPDA-CE/bin/`.

## MeshPDA-Bridge-FW 0.2.4-dev - LcdBatteryIp

Date: 2026-07-16

- Added M5 battery status to the bridge LCD top/status area.
- Added AP IP visibility directly in the main LCD layout so `192.168.77.1` is no longer hidden at the bottom edge.
- Bridge `PMB STATUS` now reports `bat`, `chg` and `bat_min` fields.
- `bat_min` is only a rough estimate based on current battery percentage and discharge current; USB/charging state is preferred when available.
- Built and uploaded the PLUS2 firmware to `COM12`.

## MeshPDA-CE Ver. 03-A25 - BridgeConnectGuard

Date: 2026-07-16

- Added a guard around `Wi-Fi -> BLE` connect so the PDA UI no longer waits blindly on an unreachable MeshPDA-Bridge command port.
- MeshPDA-CE now checks bridge command port `192.168.77.1:4499` with a short timeout before sending bridge commands.
- `BLE Conn` / `Connect` now requires a selected BLE target from `BLE Scan`, instead of silently trying an unknown/old target.
- `BT COM -> BLE` remains visible as a planned route, but is now blocked with a clear message until the Bluetooth COM backend is implemented.
- Added safer error handling for `BLE Scan`, `Use` and `BLE Conn` so bridge failures become readable messages instead of UI freezes.
- Generated `MeshPDA-CE-Ver-03-A25-BridgeConnectGuard-Portable.zip` and matching SD-card-ready folder under `MeshPDA-CE/bin/`.

## MeshPDA-Bridge-FW 0.2.3-dev - CompactLcdStatus

Date: 2026-07-16

- Reworked the M5StickC PLUS2 LCD status screen into a compact status-terminal layout.
- Main screen now emphasizes `MODE`, `PDA`, `LINK`, `NODE`, AP/client count and compact TX/RX counters.
- Added clearer color state handling: green OK, yellow waiting/partial, red offline/error.
- Fixed misleading BLE diagnostics where `wanted=MESHCORE` could still display an older saved Meshtastic target name; the bridge now shows/selects the wanted profile more clearly.
- Built and uploaded the PLUS2 firmware to `COM12`; build memory remained about 18.7% RAM and 39.4% flash.

## MeshPDA-CE Ver. 03-A24 - EmbeddedAssetsBridgeSplash

Date: 2026-07-16

- Embedded protocol chooser guide images directly into `MeshPDACE.exe`.
- Embedded map/contact pictograms directly into `MeshPDACE.exe`.
- Portable ZIP/build folders no longer need separate `Assets/` image folders for normal PDA use.
- Updated executable metadata to `0.3.24.0`.
- Generated `MeshPDA-CE-Ver-03-A24-EmbeddedAssetsBridgeSplash-Portable.zip` and matching SD-card-ready folder under `MeshPDA-CE/bin/`.

## MeshPDA-Bridge-FW 0.2.2-dev - BootSplash

Date: 2026-07-16

- Replaced the old red/green/blue LCD test screen with a lightweight drawn boot splash.
- Boot splash shows `MeshPDA`, `Bridge`, firmware version and a short rotating Matrix-style quote with animated dots.
- Built and uploaded the PLUS2 firmware to `COM12`; build memory remained modest at about 18.7% RAM and 39.3% flash.

## MeshPDA-CE Ver. 03-A23 - BridgeBleTargetSelect

Date: 2026-07-16

- Added BLE profile selection in CONNECT: `Auto`, `Meshtastic`, `MeshCore`.
- Added `BLE Scan`, `Use` and `BLE Conn` controls for MeshPDA-Bridge.
- MeshPDA-CE can now send bridge control commands over `192.168.77.1:4499`: `PMB PROFILE`, `PMB MODE WIFI_BLE`, `PMB BLESCAN`, `PMB BLESELECT`, `PMB BLECONNECT` and `PMB STATUS`.
- `Wi-Fi -> BLE` now prepares the bridge BLE target before opening the app data port.
- The two-SenseCAP case is handled by explicit profile + target selection instead of automatically attaching to the first BLE candidate.
- Generated `MeshPDA-CE-Ver-03-A23-BridgeBleTargetSelect-Portable.zip` and matching SD-card-ready folder under `MeshPDA-CE/bin/`.

## MeshPDA-Bridge-FW 0.2.1-dev - BleProfileTargetSelect

Date: 2026-07-16

- Continued the practical `MeshPDA-Bridge-FW` firmware draft for M5StickC PLUS2 / ESP32-PICO-V3-02, with M5StickC PLUS and older M5StickC build environments kept as secondary targets.
- Added a graphical LCD dashboard showing PDA side, bridge, upstream mesh/TCP side, selected mode, AP/STA/target info, guarded BT/BLE state and byte counters.
- Added PDA-facing Wi-Fi AP `MeshPDA-Bridge` at `192.168.77.1`, data port `4403`, and command/status port `4499`.
- Added the first real transparent bridge path: `PDA -> Wi-Fi -> Bridge -> TCP target`.
- Added command protocol draft: `PMB STATUS`, `PMB MODE`, `PMB TARGET`, `PMB WIFI`, `PMB RECONNECT`, `PMB SAVE` and `PMB HELP`.
- Added guarded BT/BLE mode visibility in the firmware UI and command protocol. Bluetooth Classic SPP remains disabled by default on the tested PLUS2 build because `BluetoothSerial.begin()` currently triggers an ESP32 BT/coex boot abort.
- Added BLE profile/target selection commands: `PMB PROFILE`, `PMB BLELIST` and `PMB BLESELECT`.
- Built the safe PLUS2 firmware as `0.2.1-dev`. Upload/boot test still requires the M5StickC PLUS2 to appear as a COM port.

## MeshPDA-CE Ver. 03-A22 - ConnectModeHelp

Date: 2026-07-16

- Renamed CON/CONNECT mode entries to clearer transport names: `Wi-Fi -> TCP`, `BT COM -> TCP`, `Wi-Fi -> BLE` and `BT COM -> BLE`.
- Split the old generic `Bridge BLE` wording into separate Wi-Fi-facing and Bluetooth-COM-facing BLE bridge paths.
- Added a scrollable `?` help window in CONNECT with short explanations for all connection modes and the planned BLE PIN/password flow.
- Kept BT COM paths guarded until the M5StickC Bluetooth Classic/SPP backend is stable.

## MeshPDA-CE Ver. 03-A21 - MeshCoreLayoutSendStatus

Date: 2026-07-13

- Generated `MeshPDA-CE-Ver-03-A21-MeshCoreLayoutSendStatus-Portable.zip` and matching SD-card-ready folder under `MeshPDA-CE/bin/`.
- Kept `MeshPDA-LinkTool.exe` as the bundled PC helper for MeshCore BLE/USB and Meshtastic USB proxy testing.
- Moved MeshCore UI closer to the Android-style workflow: CONTACTS first, KAN/Channels second, MAP as the third main pillar, with MSG/CON/SET after the everyday views.
- MeshCore startup now opens the CONTACTS view and shows a clearer MeshCore status/profile marker in the top bar.
- Verified and preserved automatic private-room creation for incoming private/direct messages; MeshCore direct RX now uses the same private-chat handler as Meshtastic DM, including auto-open/unread behavior.
- Added outgoing chat status handling: sent bubbles show time plus retry state `1/3`, `2/3`, `3/3`, then `FAIL` on error or tick-style OK/ACK markers when accepted/confirmed.
- Added guarded retry handling around Meshtastic text TX and MeshCore Public/direct text TX so UI feedback is visible instead of silently failing.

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
