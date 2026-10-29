# Expert TCP bridge setup

These are the Expert routes for reaching a TCP node through the M5. For an ordinary BLE connection, use the main bridge guide instead. The extra network setup is useful on old PDAs, but it brings real access-control limits; read the next section before entering Wi-Fi credentials.

For Meshtastic TCP endpoints. A118 adds M5 Wi-Fi setup and fixes Bluetooth Set target. A116 keeps its older limitations. Ordinary BLE routes need neither home WLAN nor PC helper.

## Security scope and isolated-network requirement

**Do not connect the current M5 TCP bridge directly to an unsegmented trusted home/office LAN or an untrusted shared network. Use these routes only in a dedicated VLAN or isolated network with verified access restrictions.** This applies even if the main WLAN uses a strong WPA2 password.

| Connection choice | Scope of this recommendation |
|---|---|
| `WiFi>Bridge>TCP` | Applies: M5 reaches the TCP target over Wi-Fi. |
| `BT>Bridge>TCP` | Applies equally: Bluetooth replaces the PDA link, while M5 still reaches the target over Wi-Fi. |
| `WiFi>Bridge>BLE` / `BT>Bridge>BLE` | No upstream WLAN is required. If M5 is nevertheless joined to a LAN, the same service-exposure warning applies; A118 keeps Wi-Fi services active in BT mode too. |
| PC/USB or NT/BLE proxy | If exposed beyond loopback, limit access to the intended client with host/network firewall rules and isolate the endpoint. |
| Direct PDA `WiFi>TCP` | No M5 is involved; the node TCP API still needs protection on a trusted, restricted network. |

A118 starts TCP data port 4403 and command port 4499 without application authentication or TLS, listening on the Wi-Fi interfaces. Command access can change the destination IP/port; the TCP relay forwards raw bytes and doesn't enforce a Meshtastic-only destination. An actor reaching the bridge can therefore try to access other TCP services reachable from M5. It isn't general IP routing, but it is a possible path into the LAN. The legacy PDA-facing AP also uses WPA/TKIP with a fixed default passphrase. Expert mode doesn't authorize a client.

For the isolated setup:

- Permit only M5 to the specific node IP and required TCP port, normally 4403; deny other trusted-LAN destinations and unnecessary outbound access. If both devices share one VLAN, verify same-segment restrictions too: a router rule may not filter local switched traffic.
- Keep only the intended devices in the segment. Allow administration from a chosen PC/phone separately if needed; do not expose bridge/proxy ports to the Internet.
- Verify isolation on the actual router/switch. A differently named SSID or an unrestricted VLAN doesn't enforce these rules. See [CISA segmentation guidance](https://www.cisa.gov/resources-tools/resources/enhanced-visibility-and-hardening-guidance-communications-infrastructure).

The firmware doesn't install these network rules. Isolation limits damage to other devices; it doesn't add authentication, confidentiality or a fixed-target allowlist to A118. Firmware hardening remains unimplemented. TCP on the selected node may itself provide powerful client access.

Wi-Fi credential hex encoding, a masked password field and log redaction are not transport encryption. Do not send trusted home/shared-WLAN credentials through the legacy network setup link. Use only credentials for the isolated segment; use local USB maintenance when the provisioning link's confidentiality can't be assured.

## Names and topology

| M5 and A118 app | PDA side | M5 upstream |
|---|---|---|
| `WiFi>Bridge>BLE` | M5 AP / TCP | Node BLE |
| `BT>Bridge>BLE` | Classic Bluetooth SPP | Node BLE |
| `WiFi>Bridge>TCP` (Expert) | M5 AP / TCP | Isolated WLAN/VLAN -> TCP endpoint |
| `BT>Bridge>TCP` (Expert) | Classic Bluetooth SPP | Isolated WLAN/VLAN -> TCP endpoint |

The M5 LCD abbreviates names to fit. A116 calls the last route `BT COM->TCP`. Direct `WiFi>TCP` omits M5. MeshCore TCP through M5 is unsupported and hidden in A118.

## 1. Prepare the node

Initialize in Meshtastic Android, configure the isolated WLAN described above and enable the supported TCP API. Record the node's IP/port (normally 4403). A BLE-only node isn't a TCP target. Release competing sessions. A native TCP node needs no PC helper. A deliberately chosen USB/BLE-to-TCP PC proxy needs a separate helper and reachable PC address, not `127.0.0.1` on M5/PDA.

## 2. Configure M5 home Wi-Fi in A118

This dialog is part of MeshPDA-CE on the PDA, not a separate PC program. The [README picture](../screenshots/a118-preview/README.md) is a desktop preview of the same form. It sets the M5's upstream Wi-Fi, not the PDA's own network connection.

1. Use paired A118 or A119 PDA/M5. Disconnect app data and wait for its lease to end.
2. Open **Meshtastic -> CON -> Expert mode** and select **WiFi>Bridge>TCP** or **BT>Bridge>TCP**. If needed, reach CON through **SET -> CONNECTION -> Open connection setup**. Select the outgoing PDA COM port for BT, or join M5's AP for Wi-Fi.
3. Open **Set M5 home Wi-Fi...**. This button is hidden in BLE routes and the MeshCore profile. Capability is checked first; old firmware is reported without sending settings.
4. **Scan Wi-Fi**, select a network and enter its password. Cancel stops scanning. Empty results/timeout allow manual SSID entry, including hidden networks. Spaces/UTF-8 are supported within the 32-byte SSID limit.
5. **Save / connect** requires confirmation before replacing M5 settings. Password is masked, excluded from PDA settings/RAW, and saved in M5 NVS.
6. Wait for **M5 Wi-Fi connected: IP**. Save acknowledgment alone isn't association. Timeout doesn't prove a wrong password: check SSID, network availability and authentication. This form targets personal WPA/WPA2; enterprise authentication isn't implemented.

AP and STA share one M5 radio. Joining home Wi-Fi may change the AP channel and interrupt the PDA's Wi-Fi connection; reconnect and inspect Status. BT can be used for provisioning. Native WLAN acceptance remains pending.

A116 only: older maintenance `PMB WIFI <SSID_WITHOUT_SPACES> <PASSWORD>` is still a manual path; SSIDs with spaces are unsupported. Never share credential transcripts. Prefer the A118 form when evaluating A118. No erase/bond removal is required.

## 3A. BT>Bridge>TCP

`PDA - Bluetooth SPP -> M5 - isolated Wi-Fi/VLAN -> Meshtastic TCP node`

1. Select **BT>Bridge>TCP** on M5. Button-A mode changes need no restart/reflash.
2. Pair the Serial Port service and assign an outgoing **PDA** COM port using the [Windows Mobile guide](bluetooth-serial-port/README.md). PC USB COM is unrelated. Use M5's SPP PIN, not node BLE PIN.
3. In Meshtastic > CON > Expert choose the same route and PDA COM. **Upstream target** is the node's home-WLAN IP and port, normally 4403.
4. **Set target** uses SPP in A118; **Connect** also applies target. In A116 the separate Set target button incorrectly uses Wi-Fi: use Connect directly there.
5. Connect once and wait for node/channel/config synchronization. TX/RX counters do not prove RF delivery.

## 3B. WiFi>Bridge>TCP

`PDA - M5 AP Wi-Fi -> M5 - isolated WPA2 Wi-Fi/VLAN -> Meshtastic TCP node`

1. Select this mode on M5 and join its PDA-facing AP.
2. In Meshtastic > CON > Expert select the same route. Bridge IP is M5 AP IP (factory 192.168.77.1); upstream target is the node WLAN IP/port.
3. Verify M5 STA association, apply target, Connect and wait for synchronization.

The home router stays WPA2; M5's separate legacy-compatible AP uses the security described in [bridge setup](BRIDGE_SETUP.md#keep-the-home-wlan-on-wpa2). M5 forwards supported application TCP traffic; it isn't a general Internet gateway or HTML renderer.

## Troubleshooting

Check matching modes, PDA association/COM, M5 STA IP, target, endpoint availability and competing clients. Keep PDA/LINK/NODE readiness separate. Status/RAW preserve bounded full M5 replies, with credentials and scan lists redacted. A timeout can't distinguish every network or service failure.
