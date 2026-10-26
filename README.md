# MeshPDA-CE

![MeshPDA-CE — Classic handhelds. Modern mesh. Windows Mobile 5/6 · CE.](docs/branding/field-amber-banner.png)

<p align="center">
  <a href="#overview"><img src="docs/branding/badge-working.svg" alt="Current working build: A116" width="108"></a>
  <a href="#devices"><img src="docs/branding/badge-platform.svg" alt="Platform: Windows Mobile 5/6 · CE" width="229"></a>
  <a href="#architecture"><img src="docs/branding/badge-bridge.svg" alt="Bridge: M5StickC PLUS2" width="166"></a>
  <a href="#features"><img src="docs/branding/badge-mesh.svg" alt="Mesh: MeshCore · Meshtastic" width="202"></a>
  <a href="#license"><img src="docs/branding/badge-license.svg" alt="Original code: GPL-3.0-only" width="168"></a>
  <br><br><br>
  <a href="#overview">Overview</a> · <a href="#features">Features</a> · <a href="#devices">Devices</a> · <a href="#architecture">Architecture</a> · <a href="#installation">Installation</a> · <a href="#downloads">Downloads</a> · <a href="#documentation">Documentation</a>
  <br><br><br>
  <strong><a href="#installation">First installation</a> · <a href="ReleasePackages/README.md">Downloads and checksums</a> · <a href="docs/user-guides/INSTALLATION_AND_FIRST_START.md">Step-by-step guide</a></strong>
</p>

| Version scope | PDA | M5 |
|---|---|---|
| Last device-accepted reference | **A116 / 0.3.116.0** | **A116** |
| Portable contact-import candidate | **0.3.116.1** | A116 unchanged; PDA-only candidate ZIP |

The repository and downloads are private: sign in with repository access. The prepared A116
archive retains the accepted binaries and their open historical license review. The QR
candidate has separate pending device acceptance. Local A117 development is not included.

## Overview

MeshPDA-CE brings MeshCore and Meshtastic to Windows Mobile / Windows CE handhelds with
real buttons and a stylus: contacts/nodes, messages, offline maps and bridge diagnostics.
The M5StickC PLUS2 links the PDA's Wi-Fi or Classic Bluetooth to a prepared mesh node.
Each protocol keeps its own data and connection profile.

Start with the prepared downloads and [first-installation guide](docs/user-guides/INSTALLATION_AND_FIRST_START.md).
Building from source is an optional developer path, not the first step for every user.

## Features

| Area | Current behavior |
|---|---|
| Contacts/nodes | Local lists, details, favorites, notes and MeshCore contact sharing/import. |
| Messages | Channel and private conversations, unread indicators and delivery/reception details. Meshtastic chat currently sends on primary index 0; CAN channel management is separate. |
| MeshCore Rooms | Server contacts with explicit login and read/write permissions; separate from Meshtastic channels. |
| Maps | Local tiles, positions, pan/zoom and clusters; tiles are supplied separately. |
| Diagnostics | Separate PDA/LINK/NODE readiness, synchronization, TX/RX, Events and RAW. |
| Preferences | Light, Dark and Field Amber; shared display/language and separate protocol profiles. |
| Portable QR candidate | SDK-free text/ScanWedge, clipboard, image-file and optional camera import; [candidate scope](https://github.com/Iron-panda666/MeshPDA-CE/pull/68), not accepted A116 behavior. |

See [channels and chat](docs/user-guides/CHANNELS_AND_CHAT.md), [themes](docs/user-guides/THEMES.md)
and [open work](TODO.md) for feature-specific limits and validation.

## Devices

| Component | Requirement / scope |
|---|---|
| PDA | Compatible Windows Mobile 5/6 or CE device with **.NET Compact Framework 3.5**. Each model/OS combination needs its own check. |
| Honeywell Dolphin 6110 | Physical QVGA test device; illustrated OS setup uses Windows Mobile 6.5. |
| HP iPAQ hx4700 | Original VGA target; the removed generated images were not current physical-device acceptance. |
| M5 bridge | **M5StickC PLUS2**, unified MeshPDA firmware. |
| Mesh node | MeshCore or Meshtastic firmware, initialized in its Android companion first. Custom Dual firmware is optional. |

## Architecture

```mermaid
flowchart LR
    PDA["Windows Mobile / CE PDA"] -->|"Wi-Fi / TCP or Bluetooth SPP"| M5["M5StickC PLUS2 bridge"]
    M5 -->|"BLE / GATT"| MC["MeshCore node"]
    M5 -->|"BLE / GATT"| MT["Meshtastic node"]
    M5 -.->|"Expert TCP target route"| TCP["Configured TCP endpoint"]
```

**Normal M5 routes - no PC helper required:**

| M5 route | PDA side | Node side |
|---|---|---|
| `WiFi>Bridge>BLE` | Wi-Fi / TCP | BLE companion |
| `BT>Bridge>BLE` | Classic Bluetooth SPP | BLE companion |

**Expert mode only - M5 forwards to a reachable TCP service:**

The main use case for `WiFi>Bridge>TCP` is a **Wi-Fi compatibility gateway for an older
PDA**: the PDA joins the M5 access point, while M5 joins the home WLAN using WPA2-PSK
and reaches the Meshtastic node there. The home router can retain WPA2 rather than
enabling legacy security for the PDA. In A116 the separate PDA-to-M5 access point uses
WPA-PSK/TKIP; this does not make that older link WPA2 or guarantee network isolation.

**Setup gap:** M5 Wi-Fi discovery and a PDA SSID/password form are not implemented.
Upstream target fields accept the node IP/port only. First provision M5 through its
maintenance command interface; then follow the [BT/Wi-Fi TCP steps](docs/user-guides/BRIDGE_TCP_SETUP.md).
The local A117 naming correction uses `BT>Bridge>TCP`; downloaded A116 still says `BT COM->TCP`.

| M5 route | PDA side | Target and application scope |
|---|---|---|
| `WiFi>Bridge>TCP` | Wi-Fi / TCP to M5 | Meshtastic TCP node/service; enter the target IP/port. |
| `BT>Bridge>TCP` | Classic Bluetooth SPP to M5 | Same TCP target; app choice is **BT COM->TCP**. |

Both TCP-target choices require **Expert mode** in the app and a TCP target reachable
over the M5's Wi-Fi. Configure upstream Wi-Fi when the target is on another WLAN.
A TCP-capable Meshtastic node needs no PC helper;
if a service is supplied by a PC proxy, that helper must be running. These M5 TCP routes
are **not enabled for MeshCore in A116**, and their native device acceptance remains pending.

The separate Expert choices **PC/USB proxy** and **NT/BLE proxy** require a helper running
on a PC/notebook; they are not the two M5 TCP routes above. The proxy connects to the node
over USB or BLE and exposes TCP to the app. See [TCP routes and proxy requirements](docs/user-guides/BRIDGE_SETUP.md#expert-tcp-routes-and-pc-proxies).

M5 button A cycles all four firmware routes independently of the app's Expert checkbox;
hold B for three seconds to lock/unlock physical mode selection. Match the PDA route to
the M5 display. One Bluedroid host serves Classic SPP and BLE; switching routes does not
require reflashing. See [bridge setup](docs/user-guides/BRIDGE_SETUP.md).

**PDA**, **LINK** and **NODE** report separate readiness. A node can remain connected while the PDA app is closed. TX/RX show activity independently of readiness; a quiet healthy link need not turn yellow. Radio send acceptance does not prove delivery to another user.

## Installation

**Before the PDA's first connection, initialize the node in Android.** Use MeshCore Android
or Meshtastic Android to set the name, radio/region, channels/keys, position policy and BLE
PIN. Check it works, then **disconnect Android from the node**. Backgrounding the app may
leave BLE occupied. The M5 bridge does not perform this initial node configuration.

1. **Prepare the M5 firmware.** Select the A116 pair in [ReleasePackages](ReleasePackages/README.md).
   Follow [M5 first installation / update](docs/user-guides/M5_FIRMWARE_INSTALL.md).
   One unified firmware supports Wi-Fi and Bluetooth. PlatformIO is the documented build/upload
   path; the packaged application BIN at `0x10000` is only for an already compatible flash layout.
2. **Copy the PDA application.** Extract the ZIP on the PC and keep the EXE, decoder DLL and
   supplied folders together on the storage card. Preserve existing maps, settings, history and
   backups. [Exact files and candidate differences](docs/user-guides/INSTALLATION_AND_FIRST_START.md#2-copy-the-pda-application).
3. **Set up Windows Mobile's connection to M5.** For Bluetooth, pair the bridge and assign an
   outgoing SPP COM port using the [illustrated guide](docs/user-guides/bluetooth-serial-port/README.md)
   ([PDF](docs/user-guides/bluetooth-serial-port/MeshPDA-CE-Bluetooth-Setup.pdf)). For Wi-Fi, join the
   M5 access point using the [Wi-Fi steps](docs/user-guides/BRIDGE_SETUP.md#wifi-bridge-ble).
4. **Connect in MeshPDA-CE.** Choose MeshCore or Meshtastic, open **CON**, select the matching M5
   route and the PDA COM port when using Bluetooth. Scan, select the node, enter its current BLE
   PIN and press **BLE Conn** once. It starts both the node link and PDA session.
   [Illustrated app steps](docs/user-guides/application-connection/README.md)
   ([PDF](docs/user-guides/application-connection/MeshPDA-CE-Application-Connection.pdf)).
5. **Wait for synchronization and check readiness.** Inspect PDA/LINK/NODE and loaded contacts
   or nodes/channels before using MSG, CAN or MAP. Changing TX/RX counters shows transport
   activity, not delivery to another radio. [State meanings and troubleshooting](docs/user-guides/BRIDGE_SETUP.md).

The complete [installation and first-start guide](docs/user-guides/INSTALLATION_AND_FIRST_START.md)
joins these steps in order. Windows Mobile pairing and app connection are separate steps;
the M5 SPP PIN and node BLE PIN are different credentials. CAB installation is an alternative
to portable use and still needs native acceptance. Run only one application copy.

## Downloads

- [A116 PDA/M5 reference ZIP](ReleasePackages/MeshPDA-CE-Ver-03-A116-Working.zip): accepted runtime
  bytes, matching unified M5 image, CAB, source/build materials and notices. **Historical
  Honeywell-linked binary-license review remains open**; see [status](LICENSE_STATUS.md).
- [Portable QR candidate 0.3.116.1](ReleasePackages/MeshPDA-CE-ContactImport-0.3.116.1-Candidate.zip):
  PDA EXE, official CF decoder, CAB, corresponding sources and licenses. **PDA-only; no M5 firmware**.
  Camera, ScanWedge, native memory and installer acceptance remain pending.
- [Catalog and SHA-256 checksums](ReleasePackages/README.md): exact package contents and historical
  rollback references, including protected A74/A76/A77 archives.

No new GitHub Release, version tag or device installation is implied. Source on main is A116;
the QR implementation remains in [PR #68](https://github.com/Iron-panda666/MeshPDA-CE/pull/68).

## Documentation

- [First installation](docs/user-guides/INSTALLATION_AND_FIRST_START.md) · [M5 firmware](docs/user-guides/M5_FIRMWARE_INSTALL.md).
- [Windows Mobile illustrated Bluetooth setup](docs/user-guides/bluetooth-serial-port/README.md) · [Illustrated app connection](docs/user-guides/application-connection/README.md).
- [Bridge modes, Wi-Fi and troubleshooting](docs/user-guides/BRIDGE_SETUP.md) · [Channels and chat](docs/user-guides/CHANNELS_AND_CHAT.md).
- [Offline maps](docs/user-guides/OFFLINE_MAPS.md) · [Clock/messages](docs/user-guides/CLOCK_AND_MESSAGES.md) · [Local cleanup](docs/user-guides/LOCAL_CLEANUP.md).
- [Documentation index](docs/README.md) · [Windows developer setup](docs/development/SETUP.md) · [Changelog](CHANGELOG.md) · [Open tasks](TODO.md).

## Development and validation

A116 is the last user-accepted PDA/M5 reference; see [working scope](docs/development/A116_WORKING.md)
and [deployment evidence](docs/development/A116_PAIRED_BUILD.md). That does not close every
protocol/transport/device combination. Compile and synthetic checks are separate from PDA,
RF, long-runtime and CAB acceptance. Historical version details live in [CHANGELOG.md](CHANGELOG.md),
Git history and the corresponding development notes rather than this installation overview.

The proposed shared start screen and clearer Meshtastic conversation targets are tracked in
[#69](https://github.com/Iron-panda666/MeshPDA-CE/issues/69) and
[#70](https://github.com/Iron-panda666/MeshPDA-CE/issues/70); this documentation does not implement them.

## Contributors and development approach

Iron-panda666 is the project creator and maintainer. Codex (OpenAI) assists with implementation,
documentation and automated checks; the maintainer reviews decisions and tests real hardware.
Commit attribution and the [contributors graph](https://github.com/Iron-panda666/MeshPDA-CE/graphs/contributors)
are separate from this AI-assistance credit.

## License

Original project code is [GPL-3.0-only](LICENSE). See [copyright/scope](COPYRIGHT.md),
[third-party notices](THIRD_PARTY_NOTICES.md) and [open provenance/distribution review](LICENSE_STATUS.md).
Meshtastic provenance, historical Honeywell-linked binaries and applicable firmware dependency
obligations remain open. This is not a statement that the complete project is legally cleared.
