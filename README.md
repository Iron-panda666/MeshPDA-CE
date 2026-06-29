# MeshPDA-CE

MeshPDA-CE is a lightweight Windows Mobile 5/6 client prototype for HP iPAQ hx4700-class PDA devices.

Current target:

- Meshtastic first, MeshCore later.
- Low-RAM UI for older PDA hardware.
- Heltec WiFi LoRa 32 V4 / Meshtastic connection over TCP API.
- Offline raster map tiles from SD card.
- Chat, node list, telemetry, map view, device/status/settings screens.

## Hardware / Wi-Fi notes

MeshPDA-CE is currently developed for Windows Mobile PDA devices that can connect to the same network as the Meshtastic node, preferably with WPA2-capable Wi-Fi hardware.

The HP iPAQ hx4700 is used as an important low-RAM optimization target because it has only 64 MB RAM. However, the original hx4700 Wi-Fi hardware is legacy 802.11b and should not be expected to support modern WPA2 networks reliably. For hx4700 testing, use one of these options:

- compatible/open isolated 2.4 GHz test network,
- external/CF Wi-Fi hardware with suitable Windows Mobile drivers,
- future serial/COM bridge transport,
- another Windows Mobile PDA with WPA2-capable Wi-Fi.

In short: the UI and memory budget are optimized with hx4700-class hardware in mind, but direct Wi-Fi testing is currently better suited to PDA hardware with WPA2 support.

## Repository layout

- `PocketMesh/` - .NET Compact Framework 3.5 application source. The folder name is kept for historical compatibility; the public application name is now MeshPDA-CE.
- `PocketMesh-CF-BLE-Serial-Bridge/` - concept notes for a future CF/BLE serial bridge adapter.
- `NAVRH.md` - early project notes.

## Build notes

The application targets .NET Compact Framework 3.5 / Windows Mobile.

Known build output folders such as `PocketMesh/bin/` and `PocketMesh/obj/` are intentionally ignored by Git.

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

