# MeshPDA-Bridge FW

Firmware project for the planned `MeshPDA-Bridge` companion device.

This is the active replacement for the paused `MeshPDA-CE-CF-BLE-Serial-Bridge` hardware concept. The firmware-first path is used because it can validate the PDA-to-bridge-to-Heltec communication model before any custom CompactFlash hardware or Windows Mobile driver work is attempted.

Target prototype hardware:

- M5StickC / ESP32-PICO class board
- built-in LCD
- two built-in buttons
- Wi-Fi AP/STA
- Bluetooth Classic SPP later
- BLE later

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

## First firmware scope

Version `0.1.0-dev` is a skeleton / bring-up firmware.

Planned first milestones:

1. Boot screen and LCD status.
2. Wi-Fi AP named `MeshPDA-Bridge`.
3. TCP command server on `192.168.77.1:4403`.
4. `PMB STATUS` command.
5. Single PDA client only.
6. Target Heltec IP/port configuration command.
7. Transparent TCP proxy to Heltec.

Not in first firmware:

- multi-client master/slave mode
- BLE Meshtastic transport
- Bluetooth COM/SPP backend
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
PMB MODE AP_TCP
PMB CONNECT
PMB DISCONNECT
```

Example response:

```text
PMB OK fw=0.1.0-dev mode=AP_TCP pda=0 mesh=0 ip=192.168.77.1
```

## Build

Open this folder in PlatformIO and build the `m5stickc` environment:

```text
pio run -e m5stickc
```

Upload:

```text
pio run -e m5stickc -t upload
```

Monitor:

```text
pio device monitor -b 115200
```
