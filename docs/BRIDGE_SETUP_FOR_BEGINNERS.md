# MeshPDA-Bridge setup guide for beginners

This document is a beginner-friendly draft for setting up `MeshPDA-Bridge`.
It should eventually become the normal user manual for PDA + bridge testing.

## What the bridge does

The bridge is a small helper device between an old PDA and a mesh radio/client.

Current working path:

```text
PDA -> Wi-Fi -> MeshPDA-Bridge -> TCP target
```

Think of it as a wireless extension cable:

- Wi-Fi connects the PDA to the bridge.
- TCP is the actual data conversation between the PDA app and the bridge.
- The bridge forwards that data to the configured target device or proxy.

## Current bridge Wi-Fi

Current test firmware uses a legacy PDA-friendly access point:

```text
SSID: MeshPDA-Bridge
Password: meshpda123
Security: WPA-PSK / TKIP
Bridge IP: 192.168.77.1
Data port: 4403
Command/status port: 4499
```

`WPA-PSK / TKIP` is used because tested Windows Mobile / Honeywell Wi-Fi tools
show WPA-PSK but not WPA2 as an available option.

## Status shown on the bridge LCD

The bridge separates two different states:

```text
PDA WiFi OK
```

means the PDA is connected to the bridge Wi-Fi network.

```text
TCP OK
```

means the MeshPDA-CE application opened the actual TCP connection to the bridge
data port.

So this is normal:

```text
PDA WiFi OK / TCP X
```

It means the PDA is on Wi-Fi, but the app has not connected yet.

This is the desired app-connected state:

```text
PDA WiFi OK / TCP OK
```

## How to connect from the PDA

1. Turn on Wi-Fi on the PDA.
2. Find the network:

```text
MeshPDA-Bridge
```

3. Select authentication:

```text
WPA-PSK
```

4. Select encryption, if the PDA asks:

```text
TKIP
```

5. Enter password:

```text
meshpda123
```

6. After Wi-Fi connects, the bridge LCD should show at least:

```text
PDA WiFi OK
```

7. Start `MeshPDA-CE` on the PDA.
8. In `CON`, use the bridge/TCP path when it is available in the app.
9. Connect to:

```text
192.168.77.1:4403
```

10. When the app opens the TCP connection, the bridge LCD should show:

```text
TCP OK
```

## Target side

The bridge also needs to know where to forward data.

Current command draft:

```text
PMB TARGET <target-ip> <target-port>
```

Example:

```text
PMB TARGET 192.168.1.50 4403
```

This means:

```text
Forward PDA data to 192.168.1.50:4403
```

## What is not done yet

- Full MeshPDA-CE `CON` screen integration for bridge status and target setup.
- Friendly target selection / discovery.
- Bluetooth Classic SPP path.
- BLE path for Meshtastic/MeshCore.
- Bridge security profile selection from the PDA app.
- Final user-facing manual with screenshots.
