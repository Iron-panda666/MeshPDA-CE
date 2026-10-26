# Expert TCP bridge setup

For Meshtastic TCP endpoints. A118 adds M5 Wi-Fi setup and fixes Bluetooth Set target. A116 keeps its older limitations. Ordinary BLE routes need neither home WLAN nor PC helper.

## Names and topology

| M5 and A118 app | PDA side | M5 upstream |
|---|---|---|
| `WiFi>Bridge>BLE` | M5 AP / TCP | Node BLE |
| `BT>Bridge>BLE` | Classic Bluetooth SPP | Node BLE |
| `WiFi>Bridge>TCP` (Expert) | M5 AP / TCP | Home WLAN → TCP endpoint |
| `BT>Bridge>TCP` (Expert) | Classic Bluetooth SPP | Home WLAN → TCP endpoint |

The M5 LCD abbreviates names to fit. A116 calls the last route `BT COM->TCP`. Direct `WiFi>TCP` omits M5. MeshCore TCP through M5 is unsupported and hidden in A118.

## 1. Prepare the node

Initialize in Meshtastic Android, configure home WLAN and enable the supported TCP API. Record the node's IP/port (normally 4403). A BLE-only node is not a TCP target. Release competing sessions. A native TCP node needs no PC helper. A deliberately chosen USB/BLE-to-TCP PC proxy needs a separate helper and reachable PC address, not `127.0.0.1` on M5/PDA.

## 2. Configure M5 home Wi-Fi in A118

1. Use paired A118 PDA/M5. Disconnect app data and wait for its lease to end.
2. In Meshtastic > CON enable Expert and select either bridge TCP route. Select the outgoing PDA COM port for BT, or join M5's AP for Wi-Fi.
3. Open **Set M5 home Wi-Fi...**. Capability is checked first; old firmware is reported without sending settings.
4. **Scan Wi-Fi**, select a network and enter its password. Cancel stops scanning. Empty results/timeout allow manual SSID entry, including hidden networks. Spaces/UTF-8 are supported within the 32-byte SSID limit.
5. **Save / connect** requires confirmation before replacing M5 settings. Password is masked, excluded from PDA settings/RAW, and saved in M5 NVS.
6. Wait for **M5 Wi-Fi connected: IP**. Save acknowledgment alone is not association. Timeout does not prove a wrong password: check SSID, network availability and authentication. This form targets personal WPA/WPA2; enterprise authentication is not implemented.

AP and STA share one M5 radio. Joining home Wi-Fi may change the AP channel and interrupt the PDA's Wi-Fi connection; reconnect and inspect Status. BT can be used for provisioning. Native WLAN acceptance remains pending.

A116 only: older maintenance `PMB WIFI <SSID_WITHOUT_SPACES> <PASSWORD>` is still a manual path; SSIDs with spaces are unsupported. Never share credential transcripts. Prefer the A118 form when evaluating A118. No erase/bond removal is required.

## 3A. BT>Bridge>TCP

`PDA — Bluetooth SPP → M5 — home Wi-Fi → Meshtastic TCP node`

1. Select **BT>Bridge>TCP** on M5. Button-A mode changes need no restart/reflash.
2. Pair the Serial Port service and assign an outgoing **PDA** COM port using the [Windows Mobile guide](bluetooth-serial-port/README.md). PC USB COM is unrelated. Use M5's SPP PIN, not node BLE PIN.
3. In Meshtastic > CON > Expert choose the same route and PDA COM. **Upstream target** is the node's home-WLAN IP and port, normally 4403.
4. **Set target** uses SPP in A118; **Connect** also applies target. In A116 the separate Set target button incorrectly uses Wi-Fi: use Connect directly there.
5. Connect once and wait for node/channel/config synchronization. TX/RX counters do not prove RF delivery.

## 3B. WiFi>Bridge>TCP

`PDA — M5 AP Wi-Fi → M5 — home WPA2 Wi-Fi → Meshtastic TCP node`

1. Select this mode on M5 and join its PDA-facing AP.
2. In Meshtastic > CON > Expert select the same route. Bridge IP is M5 AP IP (factory 192.168.77.1); upstream target is the node WLAN IP/port.
3. Verify M5 STA association, apply target, Connect and wait for synchronization.

The home router stays WPA2; M5's separate legacy-compatible AP uses the security described in [bridge setup](BRIDGE_SETUP.md#keep-the-home-wlan-on-wpa2). M5 forwards supported application TCP traffic; it is not a general Internet gateway or HTML renderer.

## Troubleshooting

Check matching modes, PDA association/COM, M5 STA IP, target, endpoint availability and competing clients. Keep PDA/LINK/NODE readiness separate. Status/RAW preserve bounded full M5 replies, with credentials and scan lists redacted. A timeout cannot distinguish every network or service failure.
