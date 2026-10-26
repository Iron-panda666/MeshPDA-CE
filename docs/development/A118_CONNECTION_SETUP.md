> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# A118 implementation and validation

A118 builds on the portable-import PR #68 branch plus the full local A117 implementation. [Input hashes](A118_LOCAL_INPUTS.json) record the 86 imported source inputs before A118 edits, with no private records or absolute local paths. The source uses the existing C# compiler and .NET Compact Framework 3.5; no async/await or modern framework is introduced.

## Changes

- Both protocol chooser outcomes open CONNECT. Canonical route names match M5; TCP choices are Expert-only and unsupported MeshCore TCP choices are hidden.
- Set target uses the chosen SPP/Wi-Fi command transport.
- Wi-Fi API v1: asynchronous `PMB WIFISCAN START/STATUS/LIST/CANCEL`, 12 unique results, cancellation/timeout; `PMB WIFISET_HEX` validates UTF-8 SSID/password including spaces. The PDA probes capability before save, masks passwords and requires confirmation. Firmware rejects busy sessions, saves in NVS and defers application until after its reply.
- Status reports association separately from saved settings, with STA IP only when connected. The workflow targets personal WPA/WPA2, with manual hidden SSIDs; enterprise configuration is not provided. AP+STA channel changes can require reconnecting the PDA.
- Meshtastic broadcasts use the selected fresh enabled channel, with a separate private target and read-only Events. Older unclassified history is not assigned to a guessed channel.
- Complete bounded M5 diagnostics redact credentials and discovered Wi-Fi lists. Timeout/empty scan does not diagnose an occupied node by itself.

## Local verification

Genuine CF 3.5 Release build, no Honeywell reference or DLL, official release-matched ZXing CF. Synthetic checks: 58 setup/channel, 166 QR/header/input/parser, 37 transport, 34 codec/state, 14 storage, 30 MeshCore, 16 firmware Wi-Fi codec assertions and SPP generation/GATT host checks. Matching Unified M5 firmware builds with pinned dependencies. Exact binary/source hashes and link sizes are recorded in the package.

These checks do not prove PDA OS/serial/BLE/WLAN behavior, runtime free heap, RF reception, camera/ScanWedge or CAB installation. No hardware had been flashed at packaging time. [Later A118 installation/boot verification](A118_DEPLOYMENT_20261026.md) is recorded separately; PDA/RF acceptance remains pending. The desktop preview uses synthetic networks.

## Last discussion topics

| Topic | Result |
|---|---|
| A117 → A118 | Full source input set carried forward; acceptance remains pending. |
| M5 Wi-Fi | New API and PDA form (#72); device check pending. |
| BT Set target | SPP dispatch fixed (#73); device check pending. |
| Route names | Canonical names and Expert visibility (#74). |
| First start | CONNECT for both protocols (#69). |
| MT chat | Channel/private target/Events separation (#70); second-node reception pending. |
| README and ZIPs | Current index and three ordinary packages; protected baselines separate. |
| Images | Obsolete hx4700 gallery removed; explicit desktop-dialog preview. |
| Heltec docs | One English landing page plus technical guide; firmware unchanged. |
| PSP/Vita and Palm | Explicitly deferred. |
