# MeshPDA-CE project plan

This is the English development plan. The Czech counterpart is `NAVRH-CZ.md`. Current accepted work and device acceptance criteria are tracked in `TODO.md` and the linked GitHub Issues.

## Project direction

MeshPDA-CE is a lightweight native Windows Mobile/Windows CE client for MeshCore and Meshtastic radios. It gives older PDAs a practical second life as a mesh-radio console.

The **A87** is the retained working milestone. **B94** is the current PDA development candidate for MeshCore contact QR sharing/import and Honeywell scanner input. Its Release build and SD staging are complete; physical Honeywell scanner acceptance is pending. B93's Meshtastic channel editor also awaits physical PDA/node acceptance. B94 is not an A-series release and does not change M5 firmware.

## Target platform

- Windows Mobile 5/6 and Windows CE-class handhelds.
- HP iPAQ hx4700 reference PDA with VGA 480 × 640 display and limited RAM.
- Honeywell Dolphin 6110 as a practical small-screen test device.
- Visual Studio 2008, Windows Mobile 6 Professional SDK and .NET Compact Framework 3.5.
- Native controls and compact layouts; avoid WebView, SQLite and a full protobuf runtime.

## Architecture

### Shared foundation

- Low-memory UI, hardware-key navigation and QVGA/VGA/landscape layouts.
- Offline raster maps, tile cache, panning, zoom and map hit-testing.
- Connection state, bridge configuration, logging, memory telemetry, storage and backups.
- Reuse UI/rendering components only where the two protocols have the same meaning.

### MeshCore

- Contacts, advert records, role, path, age, signal/distance, favorites and local cache.
- Public/direct messages, hashtag/private channels and Room conversations.
- Contact detail and map actions.
- Configured channel sync, channel add/reload, selected-contact transfer and channel chat switching.
- MeshCore hashtag keys are derived from the exact hashtag. Private-channel keys are 16 random bytes generated on the PDA and shared by the participants.

### Meshtastic

- BLE/TCP transport, NodeDB, channel slots, position, roles, hops, administration and reconnect.
- Separate node detail with node ID, hardware, last-heard, hops, GPS, signal, battery and available telemetry.
- Public and secondary channel conversations with channel-index-aware sending/receiving.
- B93 adds channel slot add/edit/delete, PSK generation and authenticated node readback from CAN.
- B94 displays the MeshCore identity QR, imports standard QR/contact text and legacy contact-packet QR, syncs supported public contacts to the node, and enables Honeywell scan-key input only in an armed import dialog.
- MeshCore keys and Meshtastic PSKs follow separate protocol formats; the UI may reuse the cryptographic random generator, but must not merge their channel semantics.

### Unified M5 bridge

One M5StickC PLUS2 firmware supports four routes selected on the device:

- BT>Bridge>BLE and WiFi>Bridge>BLE are the normal PDA modes.
- BT>Bridge>TCP and WiFi>Bridge>TCP are expert modes for a configured TCP endpoint.
- Button A cycles modes. Holding B locks/unlocks physical mode changes.
- One Bluedroid host serves Classic SPP and BLE/GATT. Do not reintroduce simultaneous NimBLE/Bluedroid initialization.

## Maps

Share tiles, scale, panning, zoom, hit testing and basic rendering. Keep map roles, legends and details specific to each protocol. Center cluster counts using measured text width. Do not infer an environmental sensor role from telemetry.

The optional Map Prep tool should process local MBTiles or already downloaded raster XYZ/TMS folders, estimate output size, validate samples, preserve attribution and avoid bulk-downloading public tile servers. Raw vector OSM data is not currently rendered by the PDA app.

## Priorities

Use `TODO.md` as the prioritized index. Keep one independently verifiable result per GitHub Issue. The current device-validation backlog includes MeshCore adverts/message reception, Meshtastic BLE receive and channel management, long-running operation, room behavior and shared map/UI checks.

## Development and distribution

- Keep source, documentation and code comments in English; `NAVRH-CZ.md` is the sole Czech documentation exception.
- Use the legacy VS2008/.NET CF 3.5 toolchain and build affected targets.
- Report successful compilation separately from physical PDA/M5/node validation.
- Add comments for protocol assumptions, state sequencing, compatibility behavior and safety guards.
- Keep TODO items human-readable with short **What / How / Done when** notes linked to their Issues.
- A source push and changelog entry do not constitute a product release.
- Do not create B-series packages, tags or GitHub Releases, or deploy B-series code to SD/M5, unless the user explicitly requests that action.
- A product release must identify its exact source, matching PDA/M5 binaries, CAB, checksums and actual validation status. Keep personal data and map tiles out of packages.
