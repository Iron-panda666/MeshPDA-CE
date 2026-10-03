# MeshPDA-CE

MeshPDA-CE is a lightweight Windows Mobile 5/6 client for HP iPAQ hx4700-class PDAs and Honeywell Dolphin devices. It supports MeshCore and Meshtastic, with current development focused on MeshCore.

## Current paired build

**A78** is the current paired test build for the PDA and M5StickC PLUS2 bridge. The PDA assembly/file version is `0.3.78.0`; both M5 firmware paths report `A78`.

- [Download the complete A78 ZIP](ReleasePackages/MeshPDA-CE-Ver-03-A78-PacketForwardingInboxDrain.zip): portable EXE, ARM CAB, both M5 firmware variants, instructions, source/build record, checksums, and empty maps/log/data/backup folders.
- See [release inventory and validation notes](ReleasePackages/README.md).
- Temporary `B##` builds were internal debug experiments. They are not published as releases; `CHANGELOG.md` keeps only a short summary of the failure classes.

PDA, both firmware variants and CAB compile. An earlier build of the Wi-Fi A78 source was flashed and connected to the PDA; the user reports online. The public rebuild has new binary hashes and has not been deployed. Fresh incoming channel messages and prolonged UI/reconnect stability still need hardware validation. BT A78 and CAB installation are untested. A76 is retained as the previous pair with a user-confirmed Wi-Fi connection, loaded contacts/channels and responsive menus.

Known pending defects: [stale node time affects chat timestamps](https://github.com/Iron-panda666/MeshPDA-CE/issues/18), and [CAN Add creates a local shortcut rather than configuring a node channel](https://github.com/Iron-panda666/MeshPDA-CE/issues/19). Configure new channels using the mobile client, disconnect it, then reconnect the PDA to reload them. Node command acceptance does not prove delivery to another radio.

## Bridge architecture

```text
Wi-Fi>Bridge>BLE: PDA --Wi-Fi/TCP--> M5 --NimBLE-Arduino BLE--> MeshCore node
BT>Bridge>BLE:   PDA --Bluetooth Classic SPP--> M5 --Bluedroid BLE/GATT--> MeshCore node
```

The Wi-Fi route uses NimBLE-Arduino (`h2zero/NimBLE-Arduino` 1.4.x) as a compact BLE central. The BT route needs Bluetooth Classic SPP for the PDA and BLE central/GATT for the node at the same time. Arduino `BluetoothSerial` requires Bluedroid, so that route uses Bluedroid for both roles instead of running two host stacks on the ESP32 controller.

## Documentation

- [Documentation index](docs/README.md)
- [Changelog](CHANGELOG.md)
- [Release packages](ReleasePackages/README.md)
- [Development setup](docs/development/SETUP.md)
- [Development workflow](docs/development/WORKFLOW.md)

## Repository layout

- `MeshPDA-CE/` - Windows Mobile PDA application targeting .NET Compact Framework 3.5.
- `MeshPDA-Bridge-FW/` - ESP32 firmware for M5StickC PLUS and PLUS2.
- `ReleasePackages/` - current and retained downloadable milestones.
- `docs/user-guides/` - PDA/bridge and offline-map instructions.
- `docs/development/` - local setup and contribution/release workflow.

Map tiles, private logs, contact stores, credentials, and other personal data are not included in Git or release packages.
