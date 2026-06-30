# MeshPDA-Bridge M5StickC plan

Working public name: `MeshPDA-Bridge`

Target development board: M5StickC / ESP32-PICO family with built-in LCD, buttons, USB-C, Wi-Fi, Bluetooth Classic and BLE.

## Purpose

MeshPDA-Bridge is a small companion adapter for old PDA devices that cannot easily connect to the same modern network as a Meshtastic node.

The bridge should let a PDA use one legacy-friendly link on the PDA side and a modern link on the mesh side.

```text
PDA / Windows Mobile
    -> Wi-Fi AP or Bluetooth COM
MeshPDA-Bridge / M5StickC
    -> Wi-Fi TCP first, BLE later
Heltec V4 / Meshtastic
```

## First firmware scope

The first firmware is intentionally single-client.

- One PDA client only.
- No multi-client master/slave mode yet.
- No read-only spectator clients yet.
- No shared fan-out of Meshtastic data yet.

This keeps the first debugging phase simple: one PDA, one bridge, one Heltec target.

## First supported modes

### Mode 1: Wi-Fi AP to Wi-Fi TCP

```text
PDA -> MeshPDA-Bridge AP -> M5StickC -> Wi-Fi TCP -> Heltec V4
```

Planned defaults:

- AP SSID: `MeshPDA-Bridge`
- AP IP: `192.168.77.1`
- TCP port toward PDA: `4403`
- Target: Heltec IP and port `4403`

Bridge AP security targets:

- `WPA-PSK` / legacy-compatible mode for hx4700 if supported by ESP32 SoftAP stack.
- `WPA2-PSK` for Honeywell Dolphin 6110 and newer PDA devices.
- If WPA-PSK is not supported reliably by ESP32 SoftAP, fallback is open AP plus application-level bridge PIN/auth.

### Mode 2: Bluetooth COM to Wi-Fi TCP

```text
PDA -> Bluetooth Classic SPP/COM -> M5StickC -> Wi-Fi TCP -> Heltec V4
```

Planned defaults:

- Bluetooth name: `MeshPDA-Bridge`
- Service: Bluetooth Classic SPP
- PDA side: `COMx`
- Default baud for app profile: `115200`

This mode is meant for PDA devices with weak Wi-Fi support but usable Bluetooth SPP/serial support.

## Later modes

These are planned after Wi-Fi TCP forwarding works reliably:

- Wi-Fi AP to BLE Meshtastic.
- Bluetooth COM to BLE Meshtastic.
- MeshCore bridge mode.
- USB serial service/debug mode.
- Optional multi-client mode with master/slave roles.

## LCD status concept

Use short status strings suitable for the small M5StickC display.

Examples:

```text
MeshPDA-Bridge
PDA OK <-> MESH OK
Mode: AP->TCP
```

```text
MeshPDA-Bridge
PDA OK <-> MESH X
Target: no link
```

```text
MeshPDA-Bridge
PDA X  <-> MESH OK
Waiting PDA
```

Recommended status words:

- `Connected`
- `Link OK`
- `PDA OK`
- `Mesh OK`
- `No PDA`
- `No Mesh`

Avoid confusing test text in normal UI. Matrix-style text can remain an easter egg only.

## Button concept

Two buttons should be enough for the first firmware.

- Button A short: next item / next mode.
- Button A long: back.
- Button B short: confirm.
- Button B long: menu / power options.

LCD menu draft:

```text
Status
Mode
Target
WiFi
BT
Restart
Power off
```

`Power off` may mean deep sleep if full power-off is not available on the selected M5StickC hardware/library.

## MeshPDA-CE app integration

The app already has a `CON` panel prepared for:

- `Direct TCP`
- `BridgeAP WiFi`
- `Bridge BT COM`
- `Bridge BLE`

First bridge protocol commands are expected to be simple text commands for easy debugging:

```text
PMB STATUS
PMB TARGET 192.168.1.50 4403
PMB MODE AP_TCP
PMB CONNECT
PMB DISCONNECT
```

The first firmware should only need `PMB STATUS` and `PMB TARGET` before transparent forwarding is enabled.
