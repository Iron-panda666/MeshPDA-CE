# Changelog

## 2026-12-14 - Source maintenance during the C++ transition

- Paused active development of the Compact Framework edition. Existing ZIPs are unchanged.
- Simplified [BLE connection](docs/development/CONNECTION_FLOW_PUBLICATION.md) for both protocols and removed two unsupported thread setters.
- Restored the full regression command. See the [issue review](docs/development/ISSUE_TRIAGE_20261214.md) for remaining device checks.

## Unreleased - A119 - mode-aware Wi-Fi radio

- Stop AP/STA and Wi-Fi services in BT>Bridge>BLE; block background retries/scans/provisioning from waking the radio. Restore Wi-Fi when selecting another route without restarting the shared Bluetooth controller.
- Add radio, boot/uptime and bounded memory diagnostics; keep PDA/protocol behavior unchanged apart from version metadata.
- Document a Vita-first/PSP-second web-client proposal; no web service is enabled. Preserve A118/A116 and protected milestones during verified local cleanup.

## Unreleased - A118 - connection setup and chat channels

- Add a verified external QGIS Geofabrik-to-XYZ guide (GUI/CMD, PBF vs vector GeoPackage, styling, zoom and size). Distinguish OSM/data/style licences from app GPL; scope #76 as optional user-supplied attribution support, not a licence-display obligation caused by the tutorial or dataset-free viewer. No map data, converter binary or native app/firmware change is bundled.

- Document TCP/PC-proxy exposure and require an isolated VLAN with enforced firewall rules for M5 TCP-target use. Clarify both TCP routes, BLE-mode LAN exposure and A118 Wi-Fi setup availability. Documentation only; firmware security behavior and existing ZIPs are unchanged.

- Include the complete local A117 protocol, storage, delivery and M5 session fixes and the SDK-free contact-import implementation.
- Open CONNECT for both protocols. Match M5 route names, keep TCP under Expert and hide unsupported MeshCore TCP routes.
- Add M5 Wi-Fi scan, manual SSID/password configuration and association feedback; fix Set target via Bluetooth SPP.
- Select an enabled, freshly synchronized Meshtastic chat channel. Separate broadcast/private targets and read-only Events; retain channel identity in new history.
- Preserve complete bounded M5 replies, with credentials and discovered SSID lists redacted.
- Simplify downloads, installation and current documentation; preserve history and protected A74/A76/A77 baselines.
- Candidate only: Release CF and firmware builds plus synthetic checks; PDA/M5/RF, camera/ScanWedge and installer acceptance remain pending.

## Portable contact-import candidate - 0.3.116.1

PDA-only SDK-free text/wedge, clipboard, image-file and optional camera import, mandatory preview/confirmation, memory preflight and release-matched ZXing CF. Device acceptance pending.

## A116 - last device-accepted reference

Paired PDA/M5 reference. Historical Honeywell-linked binary and decoder reviews remain open; runtime bytes are preserved.

[Earlier change history](docs/archive/CHANGELOG_HISTORY.md) · [Downloads](ReleasePackages/README.md)
