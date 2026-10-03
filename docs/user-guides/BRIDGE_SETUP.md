# PDA and M5 bridge setup

Current paired test build: A78. Start the root portable EXE from the [complete ZIP](../../ReleasePackages/README.md), or install the ARM CAB; do not run both copies. Preserve existing maps/logs/data/backup when updating. CAB installation remains unvalidated.

## Choose the firmware and mode

Use `m5stickc_plus2` for Wi-Fi>Bridge>BLE (NimBLE), or `m5stickc_plus2_bt_bridge` for BT>Bridge>BLE (Classic SPP + Bluedroid BLE). These are alternative application images, not two simultaneous installations. M5 A cycles modes; B scans. The app mode in SET must match the M5 mode. WiFi>Bridge>TCP and BT>Bridge>TCP forward to a configured network target instead of a BLE companion; do not select them for a MeshCore BLE node.

## Wi-Fi>Bridge>BLE

1. Turn on M5 with the Wi-Fi variant and select WiFi>Bridge>BLE.
2. Connect Windows Mobile Wi-Fi to `MeshPDA-Bridge`, WPA-PSK/TKIP, factory password `meshpda123`. Bridge IP is `192.168.77.1`; data port 4403, command/status port 4499.
3. Disconnect any Android companion from the node. Start the PDA app; choose MeshCore and WiFi>Bridge>BLE in SET.
4. Press BLE Scan, select the intended node, then BLE Conn. Wait for BLE readiness and the separate PDA data connection/initial sync.
5. Check ON, contacts in CONT and configured channels in CAN. NODE should become BLE OK. Command acceptance alone does not prove that another radio received a message.

## BT>Bridge>BLE

1. Install the BT variant and select BT>Bridge>BLE on M5 and PDA.
2. In Windows Mobile Bluetooth, pair with `MeshPDA-Bridge` using the Classic SPP factory PIN `1234`; assign an outgoing serial port.
3. Select that PDA port under Mode in SET. COM4 was used on the development PDA; the PC USB port (such as COM3) is unrelated. Do not guess another device's assignment.
4. Disconnect the Android companion. BLE Scan -> select node -> BLE Conn starts node pairing/readiness and the PDA session.

The MeshCore node BLE PIN is separate from the PDA/M5 Classic PIN; this development node uses `123456`. Preserve saved bonds. Restarting does not remove an incompatible bond. Troubleshoot with captured evidence before changing credentials or erasing settings.

## M5 LCD states

| Row | Meaning |
|---|---|
| PDA WAIT / OK | No active app data session / active app data session; Wi-Fi association alone is insufficient |
| LINK READY | Bridge endpoint ready to accept the PDA connection |
| NODE BLE FOUND | A scan found a candidate; selecting/connecting it is still required |
| NODE BLE OK | BLE companion handshake is ready |
| TX / RX | Transport traffic counters; not proof of mesh delivery |

BLE Scan may show BLE FOUND before selecting a node. Use Disconnect or SET Exit to close the app session. Wi-Fi association may remain after Exit; PDA should return to WAIT. BLE/session cleanup and prolonged reconnect behavior still need hardware validation; a persistent WAIT/OK mismatch should be captured, not treated as a confirmed healthy connection.

## Channels and known A78 limits

CAN displays configured node channels plus saved local shortcuts. In A78, Add only creates a shortcut; a missing/unconfigured/ambiguous channel is blocked before sending. Join a new channel through the mobile client, disconnect it, then reconnect PDA to reload current slots. Do not replace existing channel keys or assume a text hashtag chooses the radio channel. See [Issue #19](https://github.com/Iron-panda666/MeshPDA-CE/issues/19).

A stale node clock can produce incorrect displayed/transmit times; the repair is tracked in [Issue #18](https://github.com/Iron-panda666/MeshPDA-CE/issues/18). Fresh incoming channel messages, long-running stability, BT A78 and CAB installation remain separate checks. A76 is retained as the previous user-confirmed Wi-Fi connection/UI pair.

## Capture a failure

Record exact paired versions, selected mode/port, time, LCD rows and PDA log. M5 UART uses 115200 baud; discover its USB COM port and avoid toggling DTR/RTS during monitoring. Close the owned monitor before flashing. Never issue competing inbox commands while the PDA owns the companion session. Keep private logs, contact data, channel/identity keys and map tiles local.

This is the current text guide; the illustrated/photo guide remains [Issue #13](https://github.com/Iron-panda666/MeshPDA-CE/issues/13).
