# MeshPDA-Bridge FW

Firmware project for the experimental `MeshPDA-Bridge` companion device, currently targeting M5StickC PLUS2.

This is the active replacement for the paused `MeshPDA-CE-CF-BLE-Serial-Bridge` hardware concept. The firmware-first path is used because it can validate the PDA-to-bridge-to-Heltec communication model before any custom CompactFlash hardware or Windows Mobile driver work is attempted.

Reference prototype hardware:

- M5StickC PLUS2 or M5StickC PLUS
- ESP32 / ESP32-PICO class SoC
- built-in LCD
- two built-in buttons
- Wi-Fi AP/STA
- Bluetooth Classic SPP planned/guarded
- BLE bridge experiments in progress

The reference board is not intended to be a hard requirement. The firmware should stay portable across ESP32-class boards by keeping board-specific LCD, button, battery and power code isolated.

## Hardware recommendation

### B64 Bluetooth SPP pairing diagnostics

The experimental `m5stickc_plus2_b64` environment explicitly configures the legacy pairing PIN `1234` immediately after Bluetooth starts and instruments GAP PIN requests, SSP confirmation/passkey events, authentication completion, and SPP connection events. Its pre-build script patches the installed Arduino ESP32 BluetoothSerial source; the pinned framework package is `3.20017.241212` (Arduino-ESP32 core 2.0.17). The patch is applied automatically and idempotently on B64 builds.

The earlier B64 “no fixed PIN” build did **not** mean PIN-free pairing: in this Arduino core, the built-in legacy GAP handler still replied to a regular PIN request with `1234`. The current diagnostic build configures the fixed PIN after Bluetooth initialization and reports which pairing path the PDA requests and the Bluetooth stack result over USB serial at 115200 baud.

The bridge has two different hardware needs:

1. Wi-Fi AP/TCP bridge mode for PDA devices that can connect over Wi-Fi.
2. Bluetooth Classic SPP/COM bridge mode for old PDA devices that expose Bluetooth as a serial `COM` port.

Recommended starting point:

- **M5StickC PLUS2** - preferred current reference board.
- **M5StickC PLUS** - also suitable if available.

Acceptable alternatives:

| Hardware class | Works for | Notes |
| --- | --- | --- |
| ESP32 / ESP32-PICO boards with Wi-Fi + Bluetooth Classic SPP | Wi-Fi bridge + PDA Bluetooth COM bridge | Best class for the full firmware goal. Add display/buttons if the board does not include them. |
| M5Stack Core/Core2 | Wi-Fi bridge + PDA Bluetooth COM bridge | Larger and more expensive, but comfortable for development and debugging. |
| M5Stack Atom-class ESP32 boards | Wi-Fi bridge + PDA Bluetooth COM bridge | Small and cheap; needs external display/buttons for standalone use. |
| ESP32-S3/C3/C6 or XIAO ESP32-S3/C3 class boards | Wi-Fi bridge + BLE experiments | Not suitable for old PDA Bluetooth Classic SPP/COM by themselves. |
| nRF52840 / XIAO nRF52840 | BLE experiments only | No Wi-Fi TCP bridge by itself. |
| RP2040 / SAMD21 / Raspberry Pi Pico 2 without extra radio | Lab helper only | Not a standalone MeshPDA bridge without external Wi-Fi/Bluetooth hardware. |

Minimum full-bridge checklist:

- Wi-Fi AP mode for the PDA-facing `BridgeAP`.
- Wi-Fi STA/client mode for the mesh-device-facing side.
- Bluetooth Classic SPP if PDA Bluetooth COM support is required.
- Enough GPIO or built-in controls for at least two buttons.
- Some status output: built-in LCD, OLED, LEDs, or serial console.
- Stable USB power/programming; optional battery is useful but not required.

## Goal

`MeshPDA-Bridge` is a small bridge for old Windows Mobile / Windows CE PDA devices.

First planned topology:

```text
PDA -> Wi-Fi AP MeshPDA-Bridge -> M5StickC -> Wi-Fi TCP -> Heltec V4
```

Second planned topology:

```text
PDA -> Bluetooth Classic SPP/COM -> M5StickC -> Wi-Fi TCP -> Heltec V4
```

## Packaged firmware baseline and experimental SPP build

The packaged/default firmware baseline is `0.2.20-dev`, with BLE profile/target selection, LCD status, command-port handling, Wi-Fi -> BLE data counters, asynchronous BLE scanning, MeshCore frame translation/security/AppStart probe, safer mode switching, synchronized PDA/M5 labels and optional Joystick HAT control. The experimental B64 PlatformIO environment layers Bluetooth Classic SPP and pairing diagnostics onto the PLUS2 target and currently builds `0.2.72-meshcore-cccd-auth`. PDA pairing and node discovery were observed, but the B70 BLECONNECT timed out; the PDA B71 timeout extension remains unverified. Do not treat the experimental path as end-to-end working.

Implemented or drafted in this milestone:

1. Compact graphical M5StickC LCD dashboard plus boot splash.
2. Wi-Fi AP named `MeshPDA-Bridge`.
3. PDA data TCP server on `192.168.77.1:4403`.
4. Separate command/status server on `192.168.77.1:4499`.
5. `STATUS`, `PMB STATUS`, `PMB MODE`, `PMB TARGET`, `PMB WIFI` and `PMB RECONNECT` commands.
6. Single PDA client model.
7. Transparent first-pass TCP tunnel:

```text
PDA -> Wi-Fi AP -> Bridge -> TCP target
```

8. Bluetooth Classic SPP / BT-to-TCP path is visible in the UI and command protocol. It is enabled experimentally only in `m5stickc_plus2_b64`; the default PLUS2 build keeps it guarded:

```text
PDA -> Bluetooth COM/SPP -> Bridge -> TCP target
```

9. Drawn boot splash at startup:

```text
MeshPDA
Bridge
0.2.18-dev
Welcome to the real world Neo...
```

The quote rotates between several short lines on each boot/restart.

10. Synchronized LCD mode labels:

```text
WiFi>Bridge>BLE
BT>Bridge>BLE
WiFi>Bridge>TCP
BT>Bridge>TCP
```

11. LCD redraw throttling: the static dashboard frame is retained and only narrow dynamic status bands are repainted when state changes. This substantially reduces the old 2-3 second visible blink on M5StickC PLUS/PLUS2.

12. Button restart shortcut: hold the power button, or hold A+B together, to show a short `Restart...` animation and reboot the bridge.

13. Optional M5StickC Joystick HAT U073 auto-detection on the Grove I2C port (`0x38`, GPIO0/GPIO26). Left/right choose the previous/next bridge mode; up/down/centre trigger the same safe secondary action as Button B.

14. The M5Stick 18650C remains a power accessory only. The bridge reports its measurable internal M5 battery and intentionally does not invent or sum an external 18650C percentage.

15. Default PlatformIO upload speed is `460800`, chosen as a more conservative Windows USB flashing speed than the earlier `921600`.

16. BLE scan/GATT client draft for Meshtastic and MeshCore:

```text
PMB BLESCAN START 8
PMB BLESCAN STATUS
PMB BLELIST
PMB PROFILE MESHTASTIC
PMB PROFILE MESHCORE
PMB BLESELECT 0
PMB BLECONNECT MESHTASTIC
PMB BLECONNECT MESHCORE
PMB BLEDISCONNECT
PMB BLE STATUS
```

The older blocking `PMB BLESCAN [seconds]` command remains as a fallback, but the preferred Windows Mobile flow is now:

```text
PDA -> PMB BLESCAN START 8
PDA -> PMB BLESCAN STATUS
PDA -> PMB BLESCAN STATUS
PDA -> PMB BLELIST
```

This lets the M5 do the long BLE scan while the PDA only makes short command requests.

17. Bridge data-flow diagnostics in `PMB STATUS`:

```text
pda_tx=<bytes> pda_rx=<bytes> ble_tx=<bytes> ble_rx=<bytes> ble_notify=<count> ble_fail=<count> ble_q=<queued>
```

These counters answer the field-test question: did the PDA send bytes to the bridge, did the bridge write them to BLE, did BLE answer, and did the answer reach the PDA data socket?

11. M5 battery and power status in the LCD/header and `PMB STATUS` output:

```text
bat=87 chg=0 bat_min=42
```

`bat_min` is only a rough estimate. Treat USB/charging state as more trustworthy than remaining minutes.

12. Experimental Wi-Fi-to-BLE bridge path:

```text
PDA -> Wi-Fi AP -> M5StickC -> BLE -> Meshtastic/MeshCore target
```

Meshtastic BLE transport has the first TCP-frame-to-GATT translation draft. `fromNum` notifications are handled by reading `fromRadio` and forwarding the real payload to the PDA TCP stream.
MeshCore BLE/NUS transport now unwraps the PDA-side MeshCore TCP companion frames before writing to the BLE RX characteristic, and wraps BLE TX notifications back into the PDA-side TCP frame format:

```text
PDA TCP -> '<' + len16le + payload -> M5 -> BLE NUS payload
BLE NUS notification -> M5 -> '>' + len16le + payload -> PDA TCP
```

This is intentionally gated by the selected BLE profile (`MESHCORE`), so Meshtastic framing remains separate. Command/response timing and real MeshCore payload behavior still need field verification with a real MeshCore target.

LCD status note:

- `PDA OK` means the PDA app has an active TCP data connection to the bridge data port.
- A PDA merely associated with the bridge Wi-Fi AP is only a waiting/partial state.
- `NODE BLE OK` means the BLE target is connected and GATT is ready.
- A BLE target seen by scan is only a found/waiting state, not a full data link.
- After a scan, the strongest candidate matching the selected profile is shown as the temporary selected target to avoid stale MeshCore/Meshtastic cross-profile display.
- Switching to `WIFI_BLE` does not auto-scan.
- `BLECONNECT` does not auto-scan; it requires a selected target from a previous scan/list selection.
- Scan starts only after an explicit action: M5 scan button, `PMB BLESCAN START`, blocking fallback `PMB BLESCAN`, or the PDA app `BLE Scan` button.
- Command port `4499` is one-command-per-session. Empty/stale command clients are dropped so old PDA socket probes do not block later commands.
- `WIFI_TCP` has a short TCP connect timeout and a longer retry interval, and the Mode button is handled before TCP reconnect work. If a bad target is configured, the M5 should still be able to switch back to `WIFI_BLE`.

When both a Meshtastic and MeshCore SenseCAP are powered nearby, do not rely on
automatic first-device selection. Use the profile and target selection flow:

```text
PMB PROFILE MESHTASTIC
PMB BLESCAN START 8
PMB BLESCAN STATUS
PMB BLELIST
PMB BLESELECT 0
PMB BLECONNECT LAST
```

or the same flow with `PMB PROFILE MESHCORE`.

Not in first firmware:

- multi-client master/slave mode
- stable BLE Meshtastic/MeshCore transport
- BLE PIN/passkey handling
- MeshPDA-CE bridge-status integration
- image transfer / chunking

## AP security plan

The bridge should support at least two PDA-facing profiles if ESP32 SoftAP allows it:

- legacy PDA profile: WPA-PSK for hx4700 compatibility
- modern PDA profile: WPA2-PSK for Honeywell/newer devices

If WPA-PSK is not reliable or not supported by the ESP32 SoftAP stack, fallback is:

- open AP
- application-level PIN/auth in MeshPDA-CE / bridge protocol

## Display concept

Short LCD status examples:

```text
MeshPDA-Bridge
PDA X <-> MESH X
AP: 192.168.77.1
BAT: 87%
```

```text
MeshPDA-Bridge
PDA OK <-> MESH X
Waiting mesh
```

```text
MeshPDA-Bridge
PDA OK <-> MESH OK
Mode: AP->TCP
```

## Button concept

- Button A short: next item / next mode
- Button A long: back
- Button B short: confirm
- Button B long: menu / power options

`Power off` may be implemented as deep sleep depending on the selected M5StickC hardware support.

## Command protocol draft

Text commands are used first because they are easy to debug from MeshPDA-CE DEV logs and a serial monitor.

```text
PMB STATUS
PMB TARGET 192.168.1.50 4403
PMB MODE WIFI_TCP
PMB MODE BT_TCP
PMB MODE WIFI_BLE
PMB MODE BT_BLE
PMB WIFI MyRouter MyPassword
PMB RECONNECT
```

Example response:

```text
PMB OK fw=0.2.18-dev mode=WIFI_TCP pda=0 mesh=0 ble=0 ap=192.168.77.1 sta=0.0.0.0 target=192.168.77.2:4403 data_port=4403 cmd_port=4499 bat=87 chg=0 bat_min=42 bt=0 pda_tx=0 pda_rx=0 ble_tx=0 ble_rx=0 sec=0 auth=0 bond=0 mc_probe=idle mc_ready=0
```

## Build

Open this folder in PlatformIO and build the current reference environment:

```text
pio run -e m5stickc_plus2
```

Upload:

```text
pio run -e m5stickc_plus2 -t upload --upload-port COM12
```

Monitor:

```text
pio device monitor -p COM12 -b 115200
```

The older non-Plus M5StickC environment is still present:

```text
pio run -e m5stickc
```

M5StickC PLUS can be built separately:

```text
pio run -e m5stickc_plus
```

## Notes

See [`BRIDGE_BACKLOG.md`](BRIDGE_BACKLOG.md) for the current list of missing or guarded features.
