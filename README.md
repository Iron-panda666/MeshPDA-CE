# MeshPDA-CE

MeshPDA-CE is a lightweight Windows Mobile 5/6 client prototype for HP iPAQ hx4700-class PDA devices.

## Project status

Latest PDA source/test build: **MeshPDA-CE Ver. 03-A61 - SdLogAndContactStoreDiagnostics** (metadata `0.3.61.0`). DEV logging now reports startup/write failures and retries the executable-folder path; failed MeshCore contact-store saves stay queued for retry. A portable A61 folder and ZIP are prepared locally without map tiles; both are ignored by source Git. See [`ReleasePackages/README.md`](ReleasePackages/README.md) for package contents and field-validation status.

For a new Codex/Copilot session on another PC, start with [`CODEX_HANDOFF.md`](CODEX_HANDOFF.md). It summarizes the current toolchain, latest builds, hardware assumptions, known tests, and next steps.

Active work is currently split into two practical parts:

- `MeshPDA-CE/` - the Windows Mobile / Windows CE PDA client application.
- `MeshPDA-Bridge-FW/` - the ESP32-class companion bridge firmware prototype, with M5StickC PLUS2 / M5StickC PLUS as the first recommended reference hardware.

The older `MeshPDA-CE-CF-BLE-Serial-Bridge/` hardware concept is **paused** and kept only as archived research notes. It is superseded by `MeshPDA-Bridge-FW` because the CF card direction requires high-risk CompactFlash I/O hardware, Windows Mobile `COMx` enumeration, possible driver/CIS work, and custom PCB validation before the bridge protocol is proven.

Current recommended development path:

```text
PDA -> MeshPDA-CE
    -> direct Wi-Fi TCP, PC/USB proxy, or MeshPDA-Bridge
MeshPDA-Bridge-FW / ESP32-class bridge
    -> Wi-Fi TCP first
    -> Wi-Fi -> BLE bridge bring-up in progress
    -> Bluetooth Classic SPP later
Heltec V4 / Meshtastic
```

## PC helper tools

For PC-assisted testing, the recommended helper is now `MeshPDA-LinkTool.exe`.
It is the universal PC-side "link tool" for the current portable builds.

Use it when the PDA app connects to a local TCP endpoint on the notebook/PC:

```text
MeshCore BLE companion -> MeshPDA-LinkTool -> TCP 127.0.0.1:4404 -> MeshPDA-CE
MeshCore USB COM       -> MeshPDA-LinkTool -> TCP 127.0.0.1:4404 -> MeshPDA-CE
Meshtastic USB COM     -> MeshPDA-LinkTool -> TCP 127.0.0.1:4403 -> MeshPDA-CE
```

Typical MeshCore BLE setup:

1. Pair/connect the MeshCore device in Windows Bluetooth settings.
2. Keep the MeshCore device awake and in mobile/BLE companion mode.
3. Run `MeshPDA-LinkTool.exe` from the portable release folder.
4. Select `Auto` or `MeshCore BLE`, then press `Start`.
5. In MeshPDA-CE select `MeshCore -> SET -> CONNECTION -> NT/BLE proxy -> 127.0.0.1:4404 -> Connect`.

Typical USB setup:

1. Connect the Meshtastic or MeshCore device over USB.
2. Run `MeshPDA-LinkTool.exe`.
3. Press `Scan` to list COM ports and BLE candidates.
4. Select `Meshtastic USB` for TCP `4403` or `MeshCore USB` for TCP `4404`.
5. In MeshPDA-CE connect to the matching proxy mode and port.

Notes:

- `MeshPDA-LinkTool.exe` is bundled in current portable ZIP packages and beside `MeshPDACE.exe` in current release folders.
- The `tools/` folder remains included for diagnostics, fallback launches and rebuilding the helper.
- `tools/start_meshpda_linktool.bat` starts the Python/Tk version when Python dependencies are installed.
- `tools/build_linktool_exe.bat` rebuilds `MeshPDA-LinkTool.exe` with PyInstaller.
- The older individual proxy scripts are still useful for troubleshooting and compatibility, but they are no longer the recommended first path.
- "BLE companion" describes the transport/profile; it does not mean the hardware vendor must be Nordic.
- Since `Ver. 03-A19`, MeshCore BLE writes use "write without response" by default, with a fallback retry, because that is the mode the tested MeshCore companion link accepts on Windows.

Manual fallback commands:

```powershell
python tools\meshpda_usb_tcp_proxy.py --profile meshtastic --serial COM3 --listen 127.0.0.1 --port 4403
python tools\meshcore_ble_tcp_proxy.py --listen 127.0.0.1 --port 4404
python tools\meshcore_readonly_probe.py --serial COM4
```

For manual USB troubleshooting, list detected COM ports with:

```powershell
python tools\meshpda_usb_tcp_proxy.py --list-ports
```

If the selected COM port is missing, the proxy reports a short setup error instead of a Python traceback.

Current target:

- Meshtastic remains stable; MeshCore is now a live preview path.
- Low-RAM UI for older PDA hardware.
- Heltec WiFi LoRa 32 V4 / Meshtastic connection over TCP API.
- Offline raster map tiles from SD card.
- Chat, node list, telemetry, map view, device/status/settings screens.

## Protocol chooser

Ver. 03 preview builds can show a startup chooser:

- `Meshtastic` - current live/working path.
- `MeshCore` - guarded live path through `MeshPDA-LinkTool` or MeshPDA-Bridge, with sync and guarded Public/direct TX.

MeshCore selection changes the UI wording toward contacts, channels, repeaters and room servers. Early `Ver. 03-A03` builds were UI-only; current `Ver. 03-A61` builds have a live guarded MeshCore path through `MeshPDA-LinkTool` and/or MeshPDA-Bridge testing.

The startup chooser can use a small AI-generated original "mesh guide" artwork. The visible hands/pills are used as lightweight hit zones for protocol selection so the screen stays simple and touch-friendly on old PDA hardware.

MeshCore UI profile:

- bottom navigation is reordered toward the MeshCore mobile-app workflow: `CONTACTS/CONT`, `KAN`, `MAP`, `MSG`, `SET`,
- `NODE` view becomes `CONTACTS`/`CONT` depending on available width,
- CHAT tabs become `Public`, `Contacts`, and `Rooms`,
- SET hides Meshtastic-only node/position/remote-radio actions, shows MeshCore `CONTACTS` and `ROOMS` planning sections, and opens connection profiles from `SET -> CONNECTION`,
- CONNECTION prioritizes MeshCore routes as Wi-Fi TCP if available, MeshPDA-Bridge Wi-Fi, PC/USB proxy, Bridge BT COM, then BLE/future.

The MeshCore backend remains guarded, but it is no longer only a placeholder. Current `Ver. 03-A61` preview status:

- MeshCore BLE/USB can be bridged through `MeshPDA-LinkTool` to TCP `127.0.0.1:4404`.
- MeshPDA-CE performs device/contact/channel/message sync over that link.
- Public text TX and direct contact text TX are implemented through the MeshCore app protocol, use the command queue, and show visible `1/3` to `3/3`, `SENT`, `ACK`, `TIMEOUT` or `FAIL` bubble status.
- Public/direct RX is now polled/drained from the MeshCore inbox after sync, after push notifications and after TX. Public messages without a local hashtag are shown in Public instead of being hidden by the active `#channel` filter.
- Incoming private/direct messages create or reuse a named private chat room.
- Outgoing message bubbles show send time and visible TX status: retry count `1/3` to `3/3`, `FAIL` on error, or tick-style OK/ACK markers when accepted/confirmed.
- MeshCore `device time` is used as a display/TX timestamp offset when available, so a bad PDA clock does not poison normal MeshCore message timestamps. MeshPDA-CE does not change the Windows Mobile system clock.
- `KAN` hashtag channels are a local Public-message prefix/filter layer. Selecting `#test` shows a normal channel chat while MeshPDA-CE internally sends Public text as `#test <message>`.
- Room login, traceroute/path discovery, hardware channel setting writes and room posting are still prepared/guarded until their payloads and replies are confirmed.
- The M5StickC PLUS2 bridge path is under active testing. `WiFi->Bridge->BLE` now has non-blocking BLE Scan, bridge data-flow diagnostics, safe PDA-friendly bridge error text for old .NET Compact Framework devices, and MeshCore BLE security/probe readiness reporting.
- MeshCore contacts are now cached incrementally to SD/fallback storage with no duplicate contact IDs, favorites/router sidecar files, CSV/TSV export, batched large-contact import progress, unread/new-contact signalling and compact contact action buttons.

In `Ver. 03-A13`, Demo mode is also protocol-aware: Meshtastic demo data remains node-based, while MeshCore demo data uses contact/repeater/room-server/sensor wording so CONTACTS does not look like renamed Meshtastic nodes.

Since `Ver. 03-A27`, connection setup is no longer a bottom tab. Both Meshtastic and MeshCore open it from `SET -> CONNECTION`, while data and backup roots are automatically split into `meshtastic` and `meshcore` folders.

Since `Ver. 03-A28`, the recommended bridge BLE flow is explicit: choose `WiFi->Bridge->BLE`, choose BLE profile (`Meshtastic` or `MeshCore`), run `BLE Scan`, select the exact target, then press `BLE Conn` or `Connect`. The app no longer relies only on the bridge firmware's saved `LAST` target when a scanned item is selected.

Since `Ver. 03-A29`, bridge commands are sent directly to the M5 command port with retries. The PDA app no longer performs a separate pre-flight TCP probe before `BLE Scan`, because that probe could falsely report `Bridge command port not reachable` on older Windows Mobile / CE Wi-Fi stacks.

Since `Ver. 03-A30`, MeshPDA-CE detects the real display/client area at startup and switches layout behavior automatically for QVGA/small PDA screens, VGA/hx4700-class screens and PC test windows. The protocol chooser image auto-fits the available LCD area, and CONTACTS/NODE/status/navigation drawing is more compact on Honeywell/Dolphin-class QVGA devices.

Since `Ver. 03-A31`, bridge testing focuses on real data flow rather than only connection state. `WiFi->Bridge->BLE` BLE Scan runs outside the PDA UI thread, Connect closes stale sockets first, CONNECT includes `Keep PDA awake while connected`, and DEV shows bridge counters for PDA->M5, M5->PDA, BLE TX/RX and MeshCore raw TX/RX.

Since `Ver. 03-A44`, the historical MAP/KAN/icon UI backlog is polished: MeshCore `KAN` uses a row list with scrollbar and hardware-key navigation, map markers can cluster when zoomed out, MeshCore and Meshtastic have separate map legends, and the top ON/OFF/RCN dot is drawn cleanly without white square bitmap corners.

Since `Ver. 03-A45`, MeshCore CONTACTS has a persistent SD/fallback contact store, first lightweight `ContactRow` display cache, CSV/TSV export, batched import progress for large contact lists, unread/new-contact markers and contact detail actions for Msg/Fav/Telemetry/Map. Meshtastic also gained NodeDB diagnostics and ignores invalid `!00000000` node entries.

Since `Ver. 03-A46`, MeshCore CONTACTS uses a lighter Android-like row style and opens a separate contact detail page instead of expanding heavy inline node cards. Empty filter messages no longer overlap the toolbar, selected detail tabs are readable in dark/light themes, CONNECTION defaults to `WiFi->Bridge->BLE`, the protocol chooser auto-fit is tighter on QVGA/Honeywell screens, and MeshCore map marker colors follow the protocol legend priority more closely.

Since `Ver. 03-A47`, working MeshCore bridge/proxy paths are treated as online guarded TX paths rather than read-only previews. Public and direct text messages retry up to three times on timeout, `OK`/`SENT`/`ACK` responses update chat bubbles, and the top status indicator uses the open MeshCore raw session to avoid false red `OFF` while the bridge is connected.

Since `Ver. 03-A48`, MeshCore CONTACTS adds a real favorite toggle/filter/count flow, compact inline contact metadata, star markers for favorites, periodic inbox polling/draining for Public/direct RX and MeshCore network-time based message timestamps.

Since `Ver. 03-A49`, CONTACTS/NODE scrolling keeps the toolbar sticky without rows painting through it, the toolbar `Refresh` path performs a light redraw instead of a heavy cache rebuild, and the paired `MeshPDA-Bridge-FW 0.2.16-dev` firmware synchronizes M5 mode names with the PDA app while throttling unchanged LCD redraws.

Since `Ver. 03-A50`, MeshCore CONTACTS continues the Android-like polish with larger Favorite/avatar and chevron tap zones, immediate persistence for telemetry-request state, taller KAN row cards with clearer active/selected/unread states, and cleaner MAP overlay/legend wording with less aggressive MeshCore stale color ageing.

Since `Ver. 03-A51`, the PDA build avoids additional APIs missing from real Windows Mobile .NET Compact Framework runtimes, tracks possible suspend/resume and raw-socket loss for conservative automatic reconnect, batches background contact-store writes, and records live MeshCore queue/RX/TX/ACK/retry state plus RAM/cache counts in DEV logs. This is a reliability build; it does not claim that a TCP write alone confirms mesh delivery.

Since `Ver. 03-A52`, the startup chooser occupies the entire MeshPDA-CE client area until a protocol is selected, normal MeshCore CONNECTION defaults to `WiFi>Bridge>BLE`, and the MeshCore contact detail uses a light custom scrollable canvas rather than walking a large hidden UI list.

Since `Ver. 03-A54`, the MeshCore reader uses APIs supported by older Compact Framework runtimes, and long contact IDs are clipped only for display. A55 loads cached contacts in small batches so the main screen can appear first. A56 combines selected bridge target setup, BLE connection and PDA data connection into one MeshCore `BLE Conn` action, retaining `Connect` as a fallback. A57 uses only real advert timestamps for `Last advert`; A58 adds hardware-key navigation to contact details; A59 adds the MAP contact preview and correct return-to-MAP flow; A60 fixes marker labels and centers/fits the map legend. A61 reports DEV log path/write failures and keeps failed contact-cache writes queued for retry. These remain PDA test builds and still need real-device validation.

## MeshCore safety policy

MeshCore support must be conservative because public channels and test rooms can be airtime-limited.

Current policy in `Ver. 03-A12`:

- MeshCore `ping/test` auto-reply is removed from normal MeshCore settings and remains blocked in code.
- Public room/channel auto-responders are intentionally blocked.
- If a future helper ever returns, it must be hidden/guarded, private-only, opt-in and strongly rate-limited.
- MeshCore live work should continue from the current safe base: read-only sync plus guarded public/direct text TX are working; new writes still need explicit payload confirmation.
- DEV/raw logs redact sensitive terms such as channel secrets, PSK and private keys.
- Sensor polling should be on-demand, cached, and limited by nearest/radius filters to protect airtime.
- Room servers/BBS views are treated as offline capsules that are reachable only when mesh routing can reach that server.
- Demo `CONTACTS -> Msg -> Open` creates a contact-style chat room so the future MeshCore direct-message flow can be tested safely without sending packets.

MeshCore notes for future adapter work:

- show My Contact / public identity QR in INFO,
- support manual contact import first, camera QR scan later,
- optionally use Honeywell Dolphin scanner SDK for MeshCore contact QR import, while keeping a non-Honeywell fallback,
- display 1B/2B path hash mode as read-only information before any write support,
- warn about nRF + LiFePO/LTO firmware/battery caveats before remote reboot or power actions.

Pictogram assets:

- Small contact/status pictograms under `MeshPDA-CE/Assets/Pictograms/` are sourced from the Google Noto Emoji project: https://github.com/googlefonts/noto-emoji
- The app uses them through a local pictogram map and falls back to simple built-in GDI drawings if an asset is missing.
- The app embeds eight small role/status pictograms and maps a limited set of text aliases and emoji code points to them for inline rendering. This is not general Unicode emoji-font support or an emoji keyboard; unsupported emoji may render as missing glyphs on Windows Mobile.

MeshCore hashtag channels:

- `Ver. 03-A20` includes a dedicated `KAN` bottom tab for local Public hashtag channel management and `#test` is included by default.
- `Ver. 03-A21` keeps the `KAN` channel layer but moves it next to CONTACTS in MeshCore mode, so channels are treated as a main section instead of a hidden chat option.
- In MeshCore mode, add channels as text hashtags such as `#test`, `#praha` or `#abc`; they are shown as tiles.
- The fixed `Public` tile shows only Public messages without a leading hashtag.
- Tapping a `#channel` tile opens `MSG/Public` filtered to that hashtag, clears the tile unread count, and makes outgoing Public messages use that prefix.
- Incoming Public messages with a leading hashtag increase only the matching `#channel` tile unread count until the channel is opened.
- With `#test` active, the chat header shows `MeshCore - #test`, the input/history show normal message text, and MeshPDA-CE internally sends `#test ahoj` over the MeshCore Public channel.
- If the outgoing Public message already starts with `#`, MeshPDA-CE keeps that manual hashtag unchanged.
- This is currently a UI/message-prefix layer only; it does not write MeshCore hardware channel settings yet.

## Map marker legend

The MAP screen uses a compact legend:

- green - normal node/contact,
- blue - local device,
- yellow - repeater/router placeholder or weak signal,
- purple - room server placeholder,
- gray - old/uncertain contact,
- red/orange - bad signal or stale position.

Offline raster tiles are loaded through a small in-memory LRU cache so repeated map redraws avoid reopening the same tile files from SD/CF storage.

## Build and compatibility target

MeshPDA-CE is now developed and built against the **Windows Mobile 6 Professional SDK** with **.NET Compact Framework 3.5**.

The runtime goal remains:

```text
Windows Mobile 5 / Windows Mobile 6 / Windows CE-class PDA devices
```

The code intentionally avoids WM6-only APIs unless a safe fallback exists. In practice:

- WM6 Professional SDK is the build/development baseline.
- WM5 compatibility is preserved where possible.
- HP iPAQ hx4700 remains the low-RAM/VGA reference device.
- Honeywell Dolphin 6110 / WM6-class devices are the practical test baseline.

## Hardware / Wi-Fi notes

MeshPDA-CE is currently developed for Windows Mobile PDA devices that can connect to the same network as the Meshtastic node, preferably with WPA2-capable Wi-Fi hardware.

The HP iPAQ hx4700 is used as an important low-RAM optimization target because it has only 64 MB RAM. However, the original hx4700 Wi-Fi hardware is legacy 802.11b and should not be expected to support modern WPA2 networks reliably. For hx4700 testing, use one of these options:

- compatible/open isolated 2.4 GHz test network,
- external/CF Wi-Fi hardware with suitable Windows Mobile drivers,
- future serial/COM bridge transport,
- another Windows Mobile PDA with WPA2-capable Wi-Fi.

In short: the UI and memory budget are optimized with hx4700-class hardware in mind, but direct Wi-Fi testing is currently better suited to PDA hardware with WPA2 support.

## MeshPDA-Bridge development

A companion bridge firmware is being developed under the working name `MeshPDA-Bridge`.

The first recommended reference hardware is **M5StickC PLUS2** or **M5StickC PLUS**, because it already combines:

- original ESP32 / ESP32-PICO-class Wi-Fi,
- Bluetooth Classic support for the future PDA `COM` / SPP path,
- built-in LCD,
- built-in buttons,
- battery and USB-C power/programming.

Battery note: M5StickC PLUS2 has only a small internal battery, so it is useful as backup/short testing power. Field bridge use should assume USB-C power, a power bank, or an external battery module.

This is a reference target, not a hard lock. Other hardware can be used if it matches the required bridge mode:

| Hardware class | Recommended use | Notes |
| --- | --- | --- |
| ESP32 / ESP32-PICO board with Wi-Fi + Bluetooth Classic SPP | Full bridge target | Best for old PDA Bluetooth `COM` support plus Wi-Fi bridge mode. Display/buttons are strongly recommended. |
| M5Stack Core/Core2, M5StickC PLUS/PLUS2, Atom-class ESP32 boards | Good candidates | Core/Core2 are larger but comfortable for development. Atom-class boards need external display/buttons if standalone status UI is wanted. |
| ESP32-S3/C3/C6, XIAO ESP32-S3/C3 class boards | Wi-Fi/BLE-only candidate | Useful for Wi-Fi AP/TCP and future BLE work, but not suitable for old PDA Bluetooth Classic `COM` unless another BT Classic module is added. |
| nRF52840 / XIAO nRF52840 | BLE-only candidate | Useful only for BLE experiments; not enough for the planned Wi-Fi TCP bridge by itself. |
| RP2040 / SAMD21 / Raspberry Pi Pico 2 without extra radio | Not a standalone bridge | Can be a lab UART/USB helper, but lacks the Wi-Fi + Bluetooth combination needed here. |

Compatibility rule of thumb: **for hx4700-era PDA Bluetooth COM, choose hardware with Bluetooth Classic/SPP; for Wi-Fi-only BridgeAP mode, any stable ESP32-class Wi-Fi board may be enough.**

First bridge goal:

- PDA connects to the bridge over Wi-Fi AP (`MeshPDA-Bridge`) or Bluetooth Classic SPP/COM.
- Bridge connects onward to Heltec V4 / Meshtastic over Wi-Fi TCP first.
- BLE/MeshCore bridge modes are experimental and under active bring-up.
- PC/USB proxy mode can already be used for Meshtastic serial API testing through `tools/meshtastic_usb_tcp_proxy.py`.
- First firmware will support one PDA client only; multi-client master/slave mode is intentionally postponed.
- Bridge AP security target is WPA-PSK for hx4700 compatibility where possible, and WPA2-PSK for Honeywell/newer PDA devices.
- The bridge should stay hardware-portable: keep board-specific LCD/buttons/power code behind a small hardware abstraction layer once firmware work starts.

Active firmware work lives in [`MeshPDA-Bridge-FW/`](MeshPDA-Bridge-FW/).
Beginner setup notes are being collected in [`docs/BRIDGE_SETUP_FOR_BEGINNERS.md`](docs/BRIDGE_SETUP_FOR_BEGINNERS.md).

Current bridge bring-up:

- M5StickC PLUS2 / ESP32-PICO-V3-02 on the current development PC appears as `USB-Enhanced-SERIAL CH9102 (COM12)`.
- Firmware source is currently at draft `0.2.19-dev`. It includes a safer asynchronous BLE scan completion handoff to the M5 main loop; the `m5stickc_plus2` PlatformIO build succeeds, but the image still needs a real-device flash/scan validation before it is treated as field-tested. A M5 screen still showing `WIFI->BLE` is running an older flashed image.
- MeshPDA-CE `Ver. 03-A61` is the current PDA test build. A30 adds screen profiling and chooser auto-fit; A31 adds bridge data-flow diagnostics and reconnect/keep-awake handling; A44 polishes MAP/KAN; A45 adds persistent MeshCore contacts; A47 enables guarded Public/direct TX; A51 improves low-RAM runtime/reconnect diagnostics; A52 adds the full-screen protocol chooser and scrollable contact detail. A54 fixes older Compact Framework compatibility, A55 batches cached-contact startup loading, A56 combines the MeshCore bridge connection flow, A57 corrects advert age, A58 adds contact-detail hardware keys, A59 adds MAP contact preview, A60 fixes marker labels/legend layout, and A61 surfaces SD log errors and retries failed contact-store writes. There is no A53 release entry in the current changelog.
- First real target mode: `PDA -> Wi-Fi AP MeshPDA-Bridge -> TCP target`.
- Bluetooth Classic SPP/COM -> TCP target is visible in the bridge UI/command protocol, but guarded on the current PLUS2 firmware until BluetoothSerial startup is stable.
- BLE modes are experimental. `Wi-Fi -> BLE` can scan/select/connect through the bridge command port using M5-side scan polling. Meshtastic and MeshCore now use separate frame translation paths, but stable end-to-end data transport still needs device-specific testing.
- Bridge-specific backlog lives in [`MeshPDA-Bridge-FW/BRIDGE_BACKLOG.md`](MeshPDA-Bridge-FW/BRIDGE_BACKLOG.md).

The old CF/BLE Serial Bridge folder is marked as paused here: [`MeshPDA-CE-CF-BLE-Serial-Bridge/README.md`](MeshPDA-CE-CF-BLE-Serial-Bridge/README.md).

## Repository layout

- `MeshPDA-CE/` - .NET Compact Framework 3.5 application source.
- `MeshPDA-Bridge-FW/` - PlatformIO firmware skeleton for the ESP32-class MeshPDA bridge.
- `MeshPDA-CE-CF-BLE-Serial-Bridge/` - paused CF/BLE serial bridge research notes, superseded by `MeshPDA-Bridge-FW/`.
- `docs/screenshots/` - UI screenshots and device-size reference images.
- `NAVRH.md` / `NAVRH-EN.md` - English project plan.
- `TODO.md` - concise English priority list linked to GitHub Issues.
- `docs/DEVELOPMENT_WORKFLOW.md` - English issue, implementation, comment, and release process.
- `docs/MAP_DATA_SOURCES.md` - English source links, license notes, and supported-format distinctions.

## Development roadmap

The old `v0.1`–`v0.6` sequence described an early Meshtastic-first prototype and is no longer the active plan. See [`TODO.md`](TODO.md) for current priorities, [`NAVRH-EN.md`](NAVRH-EN.md) for product direction, and [`docs/DEVELOPMENT_WORKFLOW.md`](docs/DEVELOPMENT_WORKFLOW.md) for issue, version-tag and release rules.

- Current PDA baseline: `Ver. 03-A61` / `0.3.61.0`, a test build awaiting field validation.
- MeshCore is the primary development focus; Meshtastic remains supported with its own UI data and telemetry.
- Current accepted work and priority order: see [`TODO.md`](TODO.md); detailed scopes and completion checks live in its linked GitHub Issues.

## Build notes

The application targets .NET Compact Framework 3.5 / Windows Mobile.

Known build output folders such as `MeshPDA-CE/bin/` and `MeshPDA-CE/obj/` are intentionally ignored by Git.

Offline maps are also ignored because they can be very large. Put maps on the PDA/SD card manually, for example:

```text
\Storage Card\MeshPDA-CE\maps
```

or next to the executable:

```text
MeshPDACE.exe
maps\
```

## GitHub notes

Source code and documentation are pushed to the repository. Portable EXE folders, ZIPs and CABs are prepared separately as GitHub Release assets; map datasets and personal logs/data are excluded. The current test package is indexed in [`ReleasePackages/README.md`](ReleasePackages/README.md). See the development plan for package contents and the stable-versus-test policy.
