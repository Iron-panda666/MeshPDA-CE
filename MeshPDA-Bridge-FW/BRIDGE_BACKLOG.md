# MeshPDA-Bridge backlog

The current prioritized project TODO is [`../TODO.md`](../TODO.md); accepted work belongs in linked GitHub Issues. This file preserves detailed bridge implementation notes and deferred ideas. Verify each item against the current firmware before treating it as active. Physical validation of the current firmware is tracked in [Issue #10](https://github.com/Iron-panda666/MeshPDA-CE/issues/10); reconciliation of this legacy list is tracked in [Issue #11](https://github.com/Iron-panda666/MeshPDA-CE/issues/11).

Historical firmware baseline recorded by this backlog: `0.2.15-dev`. Firmware `0.2.20-dev` adds physical button-position markers to the LCD and was flashed/readback-verified on the M5StickC PLUS2 on 2026-09-30. BLE scan and end-to-end behavior still require physical validation; see Issue #10.

## Implemented in the current firmware draft

- M5StickC PLUS2 / M5StickC PLUS / M5StickC PlatformIO environments.
- Safe mode switching from bad `WIFI_TCP` states: the Mode button is handled before TCP reconnect/tunnel work, TCP target connects use a short timeout and stale clients are closed when changing mode.
- Compact graphical LCD dashboard:
  - boot splash with rotating short startup quote,
  - status-terminal main layout,
  - PDA side status,
  - bridge status,
  - mesh/upstream side status,
  - selected mode,
  - AP IP,
  - STA IP/status,
  - target IP/port,
  - Bluetooth SPP status / guarded state,
  - byte counters.
- PDA-facing Wi-Fi AP:
  - SSID: `MeshPDA-Bridge`
  - password: `meshpda123`
  - AP IP: `192.168.77.1`
- PDA-facing TCP data port:
  - `192.168.77.1:4403`
- Separate command/status port:
  - `192.168.77.1:4499`
- First real Wi-Fi tunnel path:
  - PDA -> Wi-Fi -> Bridge -> TCP target
- Bluetooth Classic SPP mode is visible but guarded on the current M5StickC PLUS2 build:
  - name planned: `MeshPDA-Bridge`
  - PIN planned: `1234`
- First Bluetooth Classic tunnel path is drafted but not enabled by default:
  - PDA -> Bluetooth COM/SPP -> Bridge -> TCP target
- BLE scan and GATT client draft:
  - `PMB PROFILE [AUTO|MESHTASTIC|MESHCORE]`
  - `PMB BLESCAN START [seconds]`
  - `PMB BLESCAN STATUS`
  - `PMB BLESCAN [seconds]`
  - `PMB BLELIST`
  - `PMB BLESELECT <idx|addr|MESHTASTIC|MESHCORE|LAST>`
  - `PMB BLECONNECT [AUTO|MESHTASTIC|MESHCORE|addr]`
  - `PMB BLEDISCONNECT`
  - `PMB BLE STATUS`
- First experimental Wi-Fi to BLE data path:
  - PDA -> Wi-Fi AP -> Bridge -> BLE Meshtastic GATT
  - Meshtastic TCP frame payloads are translated to/from BLE notifications/writes.
  - MeshCore TCP companion frames are translated to/from BLE NUS payloads.
  - MeshCore BLE now performs security/passkey setup and an AppStart probe before reporting ready.
  - MeshCore command/response timing still needs real-device verification after `mc_ready=1`.
- M5-side asynchronous BLE scanning:
  - PDA starts scan with `PMB BLESCAN START`,
  - PDA polls `PMB BLESCAN STATUS`,
  - PDA reads saved results with `PMB BLELIST`,
  - the older blocking `PMB BLESCAN [seconds]` remains available as a fallback.
- Data-flow counters exposed through `PMB STATUS`:
  - PDA -> M5 bytes,
  - M5 -> PDA bytes,
  - BLE TX/RX bytes,
  - BLE notify count, write failures and queue depth,
  - last command / last response summary.
- MeshCore bridge-readiness diagnostics exposed through `PMB STATUS`:
  - `sec/auth/bond`,
  - `mc_probe`,
  - `mc_ready`.
- Button A cycles modes.
- Button B forces target reconnect/redraw.
- Stored configuration via ESP32 Preferences:
  - selected mode,
  - target IP/port,
  - optional STA Wi-Fi SSID/password.

## Command protocol

Send text commands to TCP port `4499`.

```text
STATUS
PMB STATUS
PMB MODE WIFI_TCP
PMB MODE BT_TCP
PMB MODE WIFI_BLE
PMB MODE BT_BLE
PMB TARGET 192.168.77.2 4403
PMB WIFI MyRouter MyPassword
PMB RECONNECT
PMB SAVE
PMB HELP
```

## Still not done

- BLE pairing/passkey flow and app-side one-time PIN prompt.
- MeshCore-specific BLE companion payload verification over the translated NUS path.
- Full Meshtastic BLE transport verification with a real PDA client, not only serial scan/connect tests.
- App-side bridge status polling from MeshPDA-CE is partially implemented for connect-time diagnostics; periodic low-impact polling is still planned.
- App-side bridge mode/target configuration UI.
- Secure application-level bridge auth/PIN.
- WPA/WPA2 compatibility testing with hx4700 and Honeywell.
- Automatic target discovery.
- Multi-client master/slave mode.
- Persistent config UI on the bridge LCD.
- Power menu / deep sleep.
- Battery telemetry on LCD, if supported by the selected M5Stick hardware.
- Release binary packaging for firmware.
- Fix/confirm BluetoothSerial startup on M5StickC PLUS2. Starting BT SPP during boot currently causes an ESP32 BT/coex abort on the tested board, so `BRIDGE_ENABLE_BT_SPP` stays `0` by default.
- Expand the beginner bridge setup guide into a real user manual with screenshots:
  - what Wi-Fi vs TCP means,
  - how to connect from Honeywell / Windows Mobile,
  - what each LCD status means,
  - how to set the TCP target,
  - troubleshooting for `PDA WiFi OK / TCP X`.

## Current caution

`WIFI_TCP` is the first mode that can become truly useful now.
`BT_TCP` is visible in the mode list, but remains guarded on M5StickC PLUS2
until BluetoothSerial startup is stable.
`WIFI_BLE` is now an experimental test path. It can scan BLE and attempt a
Meshtastic/MeshCore GATT connection. Meshtastic and MeshCore use separate
frame translation paths, but real PDA-to-bridge-to-node payload verification is
still required before it should be treated as stable.

`BT_BLE` is still only a visible/guarded target because PDA-facing Bluetooth
Classic SPP is disabled by default on the tested M5StickC PLUS2 build.
