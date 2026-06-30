# MeshPDA-CE project plan

This file is the English project plan. The Czech version is kept in `NAVRH-CZ.md`.

## Goal

MeshPDA-CE is a lightweight native client for Windows Mobile / Windows CE PDA devices.

The first product line targets Meshtastic over Wi-Fi / TCP API, with MeshCore support planned later through a separate adapter layer.

The output is not an Android APK. It is a portable ARM-compatible `.exe` for .NET Compact Framework 3.5, with optional CAB packaging for stable builds.

## Target platform

- Build baseline: Windows Mobile 6 Professional SDK.
- Runtime goal: Windows Mobile 5 / Windows Mobile 6 / Windows CE-class PDA devices.
- Framework: .NET Compact Framework 3.5.
- Reference low-RAM device: HP iPAQ hx4700, VGA 480 x 640 px.
- Practical test device: Honeywell Dolphin 6110 / WM6-class PDA.
- RAM target: keep the working set small enough for 64 MB-class PDA devices.
- Avoid heavy dependencies: no WebView UI, no Material UI, no SQLite, no full protobuf runtime.

## Architecture

1. `Transport` - TCP socket, reconnect, timeout and Meshtastic stream framing.
2. `MeshtasticCodec` - compact protobuf reader/writer for only the fields we need.
3. `MeshtasticAdapter` - initialization, chat, nodes, position and admin commands.
4. `Domain` - shared models for rooms, messages, nodes, positions and device state.
5. `Storage` - small append-only files, bounded history and user preferences.
6. `UI` - one main form with MAP / CHAT / NODE / CON / SET panels.

Future `MeshCoreAdapter` should implement the same boundary as the Meshtastic adapter, so the UI does not need to know protocol-specific details.

## Development versions

### v0.1 - TCP / diagnostics prototype

Status: mostly implemented.

- Connect to IP:4403.
- Stream framing and reconnect.
- Minimal protobuf codec.
- Read MyNodeInfo, channels, node database and core configuration.
- DEV diagnostics console and raw communication log.

### v0.2 - Chat

Status: implemented as a working prototype.

- Channel / room list.
- Receive and send text.
- Broadcast and direct messages.
- Limited history.
- Queue / ACK state and failure reporting are still future hardening work.

### v0.3 - Nodes

Status: active preview / UI polish phase.

- Node overview and expandable detail.
- RSSI/SNR, dBm, battery, hops, last contact and GPS state.
- Sorting/filtering should stay memory-friendly and avoid duplicate data copies.
- Current focus: custom-drawn LightCardUI for readable PDA screens.

### v0.4 - Offline map

Status: partially implemented.

- Local OSM-style raster tiles from storage.
- Pan / zoom.
- GPS position and node markers.
- Scale indicator and map overlay.
- RAM-limited tile cache and a PC-side map preparation workflow remain planned.

### v0.5 - Device and Settings

Status: partially implemented.

- Persistent settings.
- Device information.
- Reconnect behavior.
- Remote restart / shutdown controls where firmware supports them.
- Suspend/resume stability and CAB installer workflow still need hardening.

### v0.6+ - MeshCore

Status: future milestone.

- Add a new transport/protocol adapter without changing the shared UI.
- Select network type in settings.
- Show or hide features according to adapter capabilities.

## Map data policy

The PDA app should use offline raster tiles stored on SD/CF card or next to the executable in a `maps` folder.

Expected structure:

```text
maps/
  12/
    2205/
      1376.jpg
```

The app should not bulk-download OpenStreetMap public tile servers directly.

## First acceptance test

On a real PDA:

1. Connect the PDA to the same network as the Heltec V4 / Meshtastic node.
2. Start MeshPDA-CE.
3. Connect to the Meshtastic TCP API.
4. Read local node information, channels and visible nodes.
5. Display chat, node list, telemetry and offline map data.
6. Survive Wi-Fi loss, reconnect and suspend/resume without memory growth.

## Confirmed development environment

- Visual Studio 2008.
- Windows Mobile 6 Professional SDK as the build baseline.
- .NET Compact Framework 3.5 SDK.
- Runtime compatibility target: Windows Mobile 5 and newer where practical.
