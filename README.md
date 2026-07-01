# MeshPDA-CE

MeshPDA-CE is a lightweight Windows Mobile 5/6 client prototype for HP iPAQ hx4700-class PDA devices.

## Project status

Active work is currently split into two practical parts:

- `MeshPDA-CE/` - the Windows Mobile / Windows CE PDA client application.
- `MeshPDA-Bridge-FW/` - the planned M5StickC / ESP32-PICO companion bridge firmware.

The older `MeshPDA-CE-CF-BLE-Serial-Bridge/` hardware concept is **paused** and kept only as archived research notes. It is superseded by `MeshPDA-Bridge-FW` because the CF card direction requires high-risk CompactFlash I/O hardware, Windows Mobile `COMx` enumeration, possible driver/CIS work, and custom PCB validation before the bridge protocol is proven.

Current recommended development path:

```text
PDA -> MeshPDA-CE
    -> direct Wi-Fi TCP, or planned MeshPDA-Bridge
MeshPDA-Bridge-FW / M5StickC
    -> Wi-Fi TCP first
    -> Bluetooth Classic SPP and BLE later
Heltec V4 / Meshtastic
```

Current target:

- Meshtastic first, MeshCore later.
- Low-RAM UI for older PDA hardware.
- Heltec WiFi LoRa 32 V4 / Meshtastic connection over TCP API.
- Offline raster map tiles from SD card.
- Chat, node list, telemetry, map view, device/status/settings screens.

## Protocol chooser

Ver. 03 preview builds can show a startup chooser:

- `Meshtastic` - current live/working path.
- `MeshCore` - UI preview / placeholder path for the future adapter.

MeshCore selection changes the UI wording toward contacts, channels, repeaters and room servers, but live MeshCore transport is intentionally disabled until the adapter and bridge protocol are implemented. `Ver. 03-A01` is therefore the first MeshCore-capable UI line, not a finished MeshCore backend.

The startup chooser can use a small AI-generated original "mesh guide" artwork. The visible hands/pills are used as lightweight hit zones for protocol selection so the screen stays simple and touch-friendly on old PDA hardware.

## Map marker legend

The MAP screen uses a compact legend:

- green - normal node/contact,
- blue - local device,
- yellow - repeater/router placeholder or weak signal,
- purple - room server placeholder,
- gray - old/uncertain contact,
- red/orange - bad signal or stale position.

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

A companion bridge firmware is planned for M5StickC / ESP32-PICO hardware under the working name `MeshPDA-Bridge`.

First bridge goal:

- PDA connects to the bridge over Wi-Fi AP (`MeshPDA-Bridge`) or Bluetooth Classic SPP/COM.
- Bridge connects onward to Heltec V4 / Meshtastic over Wi-Fi TCP first.
- BLE/MeshCore bridge modes are planned later.
- First firmware will support one PDA client only; multi-client master/slave mode is intentionally postponed.
- Bridge AP security target is WPA-PSK for hx4700 compatibility where possible, and WPA2-PSK for Honeywell/newer PDA devices.

Active firmware work lives in [`MeshPDA-Bridge-FW/`](MeshPDA-Bridge-FW/).

The old CF/BLE Serial Bridge folder is marked as paused here: [`MeshPDA-CE-CF-BLE-Serial-Bridge/README.md`](MeshPDA-CE-CF-BLE-Serial-Bridge/README.md).

## Repository layout

- `MeshPDA-CE/` - .NET Compact Framework 3.5 application source.
- `MeshPDA-Bridge-FW/` - PlatformIO firmware skeleton for M5StickC / ESP32-PICO bridge.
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

