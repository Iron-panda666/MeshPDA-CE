# PocketMesh

PocketMesh is a lightweight Windows Mobile 5/6 client prototype for HP iPAQ hx4700-class PDA devices.

Current target:

- Meshtastic first, MeshCore later.
- Low-RAM UI for older PDA hardware.
- Heltec WiFi LoRa 32 V4 / Meshtastic connection over TCP API.
- Offline raster map tiles from SD card.
- Chat, node list, telemetry, map view, device/status/settings screens.

## Repository layout

- `PocketMesh/` - .NET Compact Framework 3.5 application source.
- `PocketMesh-CF-BLE-Serial-Bridge/` - concept notes for a future CF/BLE serial bridge adapter.
- `NAVRH.md` - early project notes.

## Build notes

The application targets .NET Compact Framework 3.5 / Windows Mobile.

Known build output folders such as `PocketMesh/bin/` and `PocketMesh/obj/` are intentionally ignored by Git.

Offline maps are also ignored because they can be very large. Put maps on the PDA/SD card manually, for example:

```text
\Storage Card\PocketMesh\maps
```

or next to the executable:

```text
PocketMesh.exe
maps\
```

## GitHub notes

Use GitHub Releases or Git LFS for large binary builds/maps if needed. The normal repository should contain source code, documentation, and small assets only.
