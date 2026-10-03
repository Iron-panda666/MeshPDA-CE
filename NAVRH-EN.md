# MeshPDA-CE project plan

English-language version of the development plan. The Czech version is [`NAVRH-CZ.md`](NAVRH-CZ.md); current priorities are indexed in [`TODO.md`](TODO.md) and tracked in linked GitHub Issues.

## Project direction

MeshPDA-CE is a lightweight native client for Windows Mobile / Windows CE PDAs. **MeshCore is the current primary development focus. Meshtastic remains a supported protocol** with its own features and regression checks; it is not being replaced by MeshCore.

- Current paired test build: **A78 / 0.3.78.0** on PDA, **A78** on M5. Wi-Fi connected on hardware; fresh incoming messages and prolonged stability remain pending.
- Both PLUS2 firmware variants compile. BT A78 and CAB installation remain untested; A76 retains the previous user-confirmed Wi-Fi connection/UI pair.
- Target: ARM-compatible `.exe` for .NET Compact Framework 3.5. Include CAB in each paired ZIP and state installation validation separately.

## Target platform

- Build baseline: Windows Mobile 6 Professional SDK; Visual Studio 2008.
- Runtime goal: Windows Mobile 5/6 and Windows CE-class PDAs.
- Low-RAM reference device: HP iPAQ hx4700, VGA 480 × 640.
- Practical test device: Honeywell Dolphin 6110 / WM6.
- Keep the working set reasonable for 64 MB-class hardware.
- Avoid WebView, SQLite, Material UI and a full protobuf runtime.

## Architecture and scope

### Shared foundation `[SHARED]`

- Windows Mobile UI, hardware-key navigation, small-screen layout and low-RAM rendering.
- Offline map engine, tile cache, pan/zoom, local-device marker and shared map controls.
- Connection UX, connection status, logging, RAM telemetry, storage and backups.
- Share controls and data containers only when their meaning is the same in both protocols.

### MeshCore `[MESHCORE]` — primary development

- Contacts and advert records, true advert age, position, path/route, favorites and local cache.
- MeshCore-specific roles: client/contact, repeater, sensor and room server.
- Public/direct messages, KAN/hashtag channels and connections through LinkTool or the bridge.
- Contact detail: Contact ID, role, true advert age, path, signal/distance, available telemetry and Msg/Fav/Tele/Map actions.
- Validate local storage and contact restoration, large-list performance, reconnect and room-server limits.
- Room login/posting, traceroute and configuration writes remain separate protocol-validation tasks.

### Meshtastic `[MESHTASTIC]` — maintenance and dedicated features

- Preserve TCP API, NodeDB, channels, position, roles, hops, administration and reconnect.
- Node detail: Node ID, role/hardware, last heard, hops, GPS, RSSI/SNR, battery/voltage and available telemetry.
- The parser already reads temperature, humidity, pressure, gas/IAQ, light, wind, rain, soil values, power and node statistics. The current UI summary exposes only a few selected values; a complete scrollable telemetry view is a separate task.
- Every shared change to MAP, details, chat or connection UX must preserve the Meshtastic flow and be checked for regressions.

The current `MainForm` still contains many `activeProtocol` branches; clean protocol adapters are not complete. Keep new work isolated in small steps instead of replacing working code in a broad refactor.

## MAP: shared rendering, separate meanings

- Share tiles, scale, panning, zooming, hit testing and basic rendering components.
- Keep separate legends and map categories based on each protocol's actual data.
- MeshCore distinguishes contact/client, local device, repeater, sensor, room server, age/signal and cluster.
- Meshtastic distinguishes node, local device, router/repeater, old/unknown or weak node and cluster.
- Do not encode environmental telemetry as a node role. Design weather/sensor overlays separately from the base legend.

MeshCore contact detail and Meshtastic node detail may share layout/navigation primitives, but their fields and labels remain protocol-specific.

## Prioritized plan

The live priority index is [`TODO.md`](TODO.md); each accepted item links to its GitHub Issue for scope, decisions and acceptance checks. Keep this plan focused on product direction rather than duplicating the task list.

## Map preparation tool `[TOOL]`

The current visual direction is a simple guided workflow with a possible advanced view. The tool must offer English and Czech UI strings. Keep developer docs in English. Before implementation, agree on the source/licensing panel and make the supported-format limits visible.

### First-version proposal

- Input: local MBTiles or an already downloaded raster XYZ/TMS folder or ZIP. Rendering vector `.pbf`/OSM data is a later phase because it needs styling and a renderer.
- Select an area, zoom range and output folder; show estimated tile count, output size and available disk space before conversion.
- Output matching the app: `maps/{z}/{x}/{y}.jpg` or `.png` (256 × 256 tiles).
- Show progress, allow cancellation, validate sample tiles and write a short report with source and destination.
- Process source files locally; do not bulk-download public map tile servers automatically.
- Require the user to have rights to use the source and preserve required attribution/licensing.
- Provide a source-links panel for official data/download pages and current terms. Do not label a source universally "free/legal"; terms depend on dataset, format and intended use.
- Keep OSM data extracts separate from rendered raster tiles. Raw `.osm.pbf` and vector MBTiles are not currently readable by MeshPDA-CE; future rendering support is a separate scope.
- Do not fetch offline tiles from `tile.openstreetmap.org`; its current policy prohibits bulk/offline tile downloads. See [`docs/user-guides/MAP_DATA_SOURCES.md`](docs/user-guides/MAP_DATA_SOURCES.md) for reviewed links and compatibility notes.

## Development and completion rules

Follow [`docs/development/WORKFLOW.md`](docs/development/WORKFLOW.md) for Issues, Project status, milestones, code-comment scope, annotated tags, and GitHub Release assets.

Before work:

1. Inspect branch, Git status, remote and local/ignored files. Preserve existing user changes.
2. Tag each task `[SHARED]`, `[MESHCORE]`, `[MESHTASTIC]`, `[BRIDGE]` or `[TOOL]` and state which protocols may change.
3. Inspect the relevant source paths and current behavior; do not repeat completed work.

After work:

1. Build the affected targets. State separately what compiled and what was verified on physical PDA/M5 hardware.
2. For a PDA version change, synchronize `MainForm.cs`, `AssemblyInfo.cs`, `Assets/MeshPDACE_version.rc/.res` and a new `CHANGELOG.md` entry.
3. Update `README.md` for public behavior/current status, `CODEX_HANDOFF.md` for current technical state and the plan only when priorities/TODO change.
4. Update `ReleasePackages/README.md` and prepare a complete portable folder + ZIP. Include the ARM CAB in each complete paired ZIP; mark installation validation separately from compilation.
5. Review the diff, stage only intended files and use an English Conventional Commit subject no longer than 72 characters.
6. Under the established workflow, push reviewed source/docs to GitHub `main` after completion and report the commit/build result.

### Portable package contents

- `MeshPDACE.exe`, `README.txt`, release notes, and placeholder directories for `logs`, `data`, `backup` and `maps`, all beside the executable in the target `\Storage Card\MeshPDA-CE` folder.
- Do not include personal data, logs, backups or map tiles in the ZIP. Users prepare or provide their own maps.
- On each requested Git publication, compile the matching PDA EXE, both M5 alternatives and ARM CAB into a tracked versioned ZIP in ReleasePackages with empty maps/log/data/backup folders, instructions, source/build identity and hashes. Keep private data and map tiles out. GitHub Release publication is separate. Retain named milestones A52/A54/A74 plus latest builds A76/A77/A78; label test validation honestly.
- Never overwrite the user's `maps` folder. When deploying to a card, replace only the explicitly selected EXE/package and add missing empty directories.
- The release index must state exact version, type (test/stable), contents, validated hardware, date and package location. Mark old builds historical instead of current.

## Map data

The app reads offline raster tiles from a `maps` folder beside the executable or `\Storage Card\MeshPDA-CE\maps`.

```text
maps/
  12/
    2205/
      1376.jpg
```

Application packages contain instructions only, not tile datasets. Neither the app nor the preparation tool should bulk-download public OSM tiles.

## Device acceptance

- **MeshCore:** connect the bridge, sync contacts/messages, try MAP/detail, reconnect and SD storage.
- **Meshtastic:** connect a test node, load NodeDB/channels and verify position, messages and known telemetry values.
- **Shared:** repeat after UI/transport changes; inspect RAM, minimize/wake behavior and confirm the user's map data is untouched.

## Development environment

- Visual Studio 2008 / Windows Mobile 6 Professional SDK.
- .NET Compact Framework 3.5.
- PlatformIO for M5 firmware; record the board environment and build result.
