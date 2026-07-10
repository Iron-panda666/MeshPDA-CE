# MeshPDA-CE

MeshPDA-CE is a lightweight Windows Mobile 5/6 client prototype for HP iPAQ hx4700-class PDA devices.

## Project status

For a new Codex/Copilot session on another PC, start with [`CODEX_HANDOFF.md`](CODEX_HANDOFF.md). It summarizes the current toolchain, latest builds, hardware assumptions, known tests, and next steps.

Active work is currently split into two practical parts:

- `MeshPDA-CE/` - the Windows Mobile / Windows CE PDA client application.
- `MeshPDA-Bridge-FW/` - the planned ESP32-class companion bridge firmware, with M5StickC PLUS2 / M5StickC PLUS as the first recommended reference hardware.

The older `MeshPDA-CE-CF-BLE-Serial-Bridge/` hardware concept is **paused** and kept only as archived research notes. It is superseded by `MeshPDA-Bridge-FW` because the CF card direction requires high-risk CompactFlash I/O hardware, Windows Mobile `COMx` enumeration, possible driver/CIS work, and custom PCB validation before the bridge protocol is proven.

Current recommended development path:

```text
PDA -> MeshPDA-CE
    -> direct Wi-Fi TCP, or planned MeshPDA-Bridge
MeshPDA-Bridge-FW / ESP32-class bridge
    -> Wi-Fi TCP first
    -> Bluetooth Classic SPP and BLE later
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
5. In MeshPDA-CE select `MeshCore -> CON -> NT/BLE proxy -> 127.0.0.1:4404 -> Connect`.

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
- `MeshCore` - guarded live preview path through `MeshPDA-LinkTool`, with read-only sync and guarded Public/direct TX.

MeshCore selection changes the UI wording toward contacts, channels, repeaters and room servers. Early `Ver. 03-A03` builds were UI-only; current `Ver. 03-A20` builds have a live MeshCore TCP adapter path through `MeshPDA-LinkTool`.

The startup chooser can use a small AI-generated original "mesh guide" artwork. The visible hands/pills are used as lightweight hit zones for protocol selection so the screen stays simple and touch-friendly on old PDA hardware.

MeshCore UI profile:

- bottom `NODE` view becomes `CONTACTS`/`CONT` depending on available width,
- CHAT tabs become `Public`, `Contacts`, and `Rooms`,
- SET hides Meshtastic-only node/position/remote-radio actions and shows MeshCore `CONTACTS` and `ROOMS` planning sections,
- CON prioritizes MeshCore routes as Wi-Fi TCP if available, MeshPDA-Bridge Wi-Fi, PC/USB proxy, Bridge BT COM, then BLE/future.

The MeshCore backend remains guarded, but it is no longer only a placeholder. Current status in `Ver. 03-A20`:

- MeshCore BLE/USB can be bridged through `MeshPDA-LinkTool` to TCP `127.0.0.1:4404`.
- MeshPDA-CE performs read-only device/contact/channel/message sync over that link.
- Public text TX and direct contact text TX are implemented through the MeshCore app protocol and remain visible in the UI/raw log.
- `KAN` hashtag channels are a local Public-message prefix/filter layer. Selecting `#test` shows a normal channel chat while MeshPDA-CE internally sends Public text as `#test <message>`.
- Room login, traceroute/path discovery, hardware channel setting writes and room posting are still prepared/guarded until their payloads and replies are confirmed.

In `Ver. 03-A13`, Demo mode is also protocol-aware: Meshtastic demo data remains node-based, while MeshCore demo data uses contact/repeater/room-server/sensor wording so CONTACTS does not look like renamed Meshtastic nodes.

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
- Supported text aliases include `:star:`, `:user:`, `:radio:`, `:room:` and `:sensor:` for basic inline chat rendering.

MeshCore hashtag channels:

- `Ver. 03-A20` includes a dedicated `KAN` bottom tab for local Public hashtag channel management and `#test` is included by default.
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

A companion bridge firmware is planned under the working name `MeshPDA-Bridge`.

The first recommended reference hardware is **M5StickC PLUS2** or **M5StickC PLUS**, because it already combines:

- original ESP32 / ESP32-PICO-class Wi-Fi,
- Bluetooth Classic support for the future PDA `COM` / SPP path,
- built-in LCD,
- built-in buttons,
- battery and USB-C power/programming.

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
- BLE/MeshCore bridge modes are planned later.
- PC/USB proxy mode can already be used for Meshtastic serial API testing through `tools/meshtastic_usb_tcp_proxy.py`.
- First firmware will support one PDA client only; multi-client master/slave mode is intentionally postponed.
- Bridge AP security target is WPA-PSK for hx4700 compatibility where possible, and WPA2-PSK for Honeywell/newer PDA devices.
- The bridge should stay hardware-portable: keep board-specific LCD/buttons/power code behind a small hardware abstraction layer once firmware work starts.

Active firmware work lives in [`MeshPDA-Bridge-FW/`](MeshPDA-Bridge-FW/).

The old CF/BLE Serial Bridge folder is marked as paused here: [`MeshPDA-CE-CF-BLE-Serial-Bridge/README.md`](MeshPDA-CE-CF-BLE-Serial-Bridge/README.md).

## Repository layout

- `MeshPDA-CE/` - .NET Compact Framework 3.5 application source.
- `MeshPDA-Bridge-FW/` - PlatformIO firmware skeleton for the ESP32-class MeshPDA bridge.
- `MeshPDA-CE-CF-BLE-Serial-Bridge/` - paused CF/BLE serial bridge research notes, superseded by `MeshPDA-Bridge-FW/`.
- `docs/screenshots/` - UI screenshots and device-size reference images.
- `NAVRH.md` / `NAVRH-EN.md` - English project plan.
- `NAVRH-CZ.md` - Czech project plan.

## Development roadmap

- `v0.1` - TCP / diagnostics prototype: IP:4403, framing, reconnect, minimal protobuf codec, MyNodeInfo/channels/node DB/config readout, DEV log.
- `v0.2` - Chat: channels/rooms, broadcast/direct text, queue/ACK state, bounded history.
- `v0.3` - Nodes: node list/detail, SNR/RSSI, dBm/percent/bars, battery, hops, last contact, sorting/filtering.
- `v0.4` - Offline map: local OSM raster tiles, pan/zoom, GPS/node markers, RAM-limited tile cache.
- `v0.5` - Device and Settings: persistent settings, device info, restart/shutdown, reconnect stability, suspend/resume behavior, CAB installer.
- `v0.6+` - MeshCore: new transport/protocol adapter behind the shared UI and capability-based feature display.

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

Use GitHub Releases or Git LFS for large binary builds/maps if needed. The normal repository should contain source code, documentation, and small assets only.

