# PDA and M5 bridge setup

Start with one link at a time: PDA -> M5, then M5 -> node. A paired PDA and an authenticated node are different milestones. If something stalls, the troubleshooting section helps you find which link needs attention.

Current device-accepted reference: **PDA A116 / M5 A116**. Prepared downloads and their
license/validation scope are in [ReleasePackages](../../ReleasePackages/README.md).
Start with [first installation](INSTALLATION_AND_FIRST_START.md) and
[M5 firmware installation](M5_FIRMWARE_INSTALL.md) when the hardware isn't prepared.

## First use: initialize the node in Android

Use the Android companion matching the node firmware: MeshCore or Meshtastic.
Configure its name, radio/region, channels/keys, position policy and BLE PIN, and verify
operation there. The M5 bridge doesn't replace this initialization.

**Disconnect Android from the node before connecting the PDA.** Backgrounding Android
may leave BLE occupied. When later changing configuration in Android, disconnect the PDA
first, then disconnect Android before reconnecting the PDA.

The node's BLE PIN is separate from the M5's Classic SPP PIN. Use current configured
values and preserve settings/bonds; the factory examples below are not universal credentials.

## One firmware, matching routes

The Unified PLUS2 image supports four modes. Button A cycles them when unlocked; hold
B alone for three seconds to lock/unlock. Match the mode in **CON** to the M5 display.
For normal PDA-to-node use, choose `WiFi>Bridge>BLE` or `BT>Bridge>BLE`.
The two TCP-target routes are Expert options for configured network endpoints; see
[TCP routes and PC proxies](#expert-tcp-routes-and-pc-proxies). In A116 these M5 TCP
routes are implemented for Meshtastic, not for MeshCore.

For a BLE route, start scanning from PDA BLE Scan. BLE Conn starts the complete node/PDA session;
there is no required second Connect press. Switching M5 modes needs no firmware reflash.

## WiFi Bridge BLE

1. Select `WiFi>Bridge>BLE` on M5.
2. On Windows Mobile join the M5 access point. A116 factory defaults are SSID
   `MeshPDA-Bridge`, WPA-PSK/TKIP and password `meshpda123`; use changed values when configured.
3. Confirm actual association to the access point. Default M5 IP is `192.168.77.1`,
   data port 4403 and command/status port 4499. Ordinary mode uses the bridge defaults;
   inspect address/port details in Expert if required.
4. Launch the PDA app, choose the same Mesh protocol as the node and open **CON**.
   Alternatively SET -> CONNECTION -> Open connection setup leads to the same page.
5. Choose `WiFi>Bridge>BLE`, press BLE Scan, select your node and enter its current
   six-digit BLE PIN. Disconnect Android from the node first.
6. Press BLE Conn once and wait for handshake/synchronization. Confirm loaded contacts
   or nodes/channels and the separate status rows below.

If USB docking/WMDC disables a needed PDA data connection, check its allow-data-connections
setting. Wi-Fi power alone doesn't establish association. USB Internet passthrough is a
separate setting; do not enable Internet sharing merely to power Wi-Fi.

## BT Bridge BLE

1. Select `BT>Bridge>BLE` on M5.
2. In Windows Mobile Bluetooth, pair with your bridge and enable its Serial Port service.
   A116 factory name/PIN are `MeshPDA-Bridge` / `1234`; use the values of your device.
3. Create an outgoing COM port. Follow the
   [illustrated WM6.5 guide](bluetooth-serial-port/README.md)
   ([PDF](bluetooth-serial-port/MeshPDA-CE-Bluetooth-Setup.pdf)).
4. Launch the app, choose MeshCore/Meshtastic and open CON. Select `BT>Bridge>BLE` and
   the outgoing **PDA** port. COM4 in the illustrations is an example; the PC USB COM
   port has a different role and can have a different number.
5. Disconnect Android, then BLE Scan -> select node -> enter the node BLE PIN -> BLE Conn.
   The [illustrated app guide](application-connection/README.md)
   ([PDF](application-connection/MeshPDA-CE-Application-Connection.pdf)) shows the MeshCore controls.

In A116, MeshCore initially opens CONT while Meshtastic opens CON. Use the CON button
for either protocol. A118 opens CON after either protocol is selected; this differs from accepted A116 behavior.

## Expert TCP routes and PC proxies

**Use `WiFi>Bridge>TCP` and `BT>Bridge>TCP` only in a dedicated VLAN/isolated network with firewall rules permitting the intended node service and blocking other trusted devices. Do not use the current bridge on an unsegmented home/office/shared LAN.** A118 doesn't authenticate its network interfaces or enforce a fixed TCP target. The same exposure applies in BLE modes if M5 is joined to a LAN. In A116/A118, selecting Bluetooth alone doesn't disable Wi-Fi services. A119 turns Wi-Fi off in `BT>Bridge>BLE`; the other modes retain the documented network limits. Read the [security scope and restrictions](BRIDGE_TCP_SETUP.md#security-scope-and-isolated-network-requirement).

These are different connection choices. Enable **Expert mode** to expose the two
M5 TCP-target choices and the PC proxy choices. The M5's A button can still select all
four firmware modes regardless of that PDA checkbox.

Follow the [step-by-step TCP guide](BRIDGE_TCP_SETUP.md) for both paths. A118 provides M5 Wi-Fi discovery and a PDA SSID/password form; A116 uses the older maintenance interface. Apply the isolated-network and credential-handling restrictions before provisioning. Expert **Upstream target** fields mean node IP/port, not M5 Wi-Fi credentials.

### Keep the home WLAN on WPA2

The main compatibility use case for `WiFi>Bridge>TCP` is an older PDA that can't join
the home router's WPA2 network directly. M5 runs an access point and a Wi-Fi station
at the same time: the PDA connects to M5, and M5 connects to the isolated node WLAN. Keep that segment separated from the trusted home LAN as required above.

```text
PDA -- legacy WPA-PSK/TKIP --> M5 -- WPA2-PSK --> isolated WLAN/VLAN --> Meshtastic TCP node
```

The home router keeps its WPA2 security. Use the isolated node WLAN/VLAN described above. Provision its SSID/password with A118's Set M5 home Wi-Fi form, or A116's older maintenance commands; then set the node's reachable IP/TCP port in Expert mode. See [both procedures](BRIDGE_TCP_SETUP.md).
The PDA needs only the separate M5 access-point credentials. No PC helper is required
when the node provides its own TCP service.

A116's PDA-facing AP is still WPA-PSK/TKIP. Keeping the home router on WPA2 doesn't
upgrade that first link or establish security isolation: M5 forwards application data
from the PDA side to the configured TCP service. This firmware is an application TCP
relay, not a general Internet router. The WPA2/AP+STA topology is supported by its
source configuration; native TCP-route acceptance remains pending.

With `BT>Bridge>TCP`, Bluetooth SPP replaces only the PDA-to-M5 link; M5 still reaches
the target through Wi-Fi. If the PDA can join the home WLAN itself, the app's direct
`WiFi>TCP` option can reach a compatible Meshtastic TCP node without M5.

### Targets and PC helpers

| Choice | Path | PC helper required? |
|---|---|---|
| `WiFi>Bridge>TCP` | PDA Wi-Fi -> M5 -> reachable TCP node/service | No, when the node itself provides the TCP service. Yes, if the target is a PC proxy. |
| `BT>Bridge>TCP` (A116 app: `BT COM->TCP`) | PDA SPP -> M5 -> reachable TCP node/service | Same target requirement as above. |
| `PC/USB proxy` | App TCP -> PC helper -> node USB/serial | Yes; the helper runs on the PC. |
| `NT/BLE proxy` | App TCP -> notebook helper -> node BLE | Yes; the helper runs on the notebook. |

For the M5 TCP routes, set the target IP/port and ensure it is reachable over the M5's
Wi-Fi. Configure the M5's upstream Wi-Fi when reaching a target on another WLAN; a
target connected to the M5 access point can instead be reached on that local network.
PDA association alone doesn't establish the node's network connection or TCP service.
The Meshtastic client TCP API normally uses port 4403; see the
[official TCP definition](https://meshtastic.org/docs/terms/#t).
The A116 application prepares these M5 TCP routes for Meshtastic. MeshCore Connect
rejects them as an unimplemented backend even though the choices are visible in Expert.
Their source implementation isn't a claim of completed native device acceptance.

The repository supplies a [USB proxy GUI](../../tools/meshpda_proxy_gui.py),
[USB/serial proxy](../../tools/meshpda_usb_tcp_proxy.py) and
[MeshCore BLE proxy](../../tools/meshcore_ble_tcp_proxy.py). These are PC tools;
Python/PowerShell proxy helpers do not run on Windows Mobile. USB proxy profiles use
4403 for Meshtastic and 4404 for MeshCore by default. The supplied BLE proxy is MeshCore-specific.

For a PDA connecting to a PC proxy, use the PC's reachable LAN address and configure the
helper's listening interface accordingly. `127.0.0.1` is only the same machine; on the PDA
it refers to the PDA, not the PC. Desktop auto-start behavior doesn't install or launch
a helper on a remote PC. The ordinary `WiFi>Bridge>BLE` / `BT>Bridge>BLE` routes use the
M5's own BLE implementation and need neither PC proxy nor notebook.

## M5 LCD states

| Current A116 state | Meaning |
|---|---|
| PDA OFF / WAIT / OK | No associated peer / peer present but waiting for app / verified app communication. Wi-Fi association alone is insufficient. |
| LINK WAIT / READY | End-to-end readiness: current app lease and node handshake. A quiet healthy connection stays READY. |
| NODE BLE FOUND | Discovery found a candidate; selection/connection is still needed. |
| NODE BLE OK | The BLE companion handshake is ready. |
| TX / RX | Transport activity, not proof of reception by another mesh device. |

The illustrated M5 photographs are older setup references; their earlier LINK READY
caption did not have the current A116 meaning. Do not infer current firmware/readiness
from those historical counters or labels alone. Use DEV for the actual synchronization
stage and wait for configured data to load before sending.

## Channels and conversations

MeshCore channels, MeshCore Room servers and Meshtastic channels are different concepts;
see [channels and chat](CHANNELS_AND_CHAT.md). CAN manages configured channels. In the
A116 Meshtastic chat path outgoing texts use primary index 0; CAN selection doesn't
select a different outgoing conversation channel. In A118/A119, tap the MSG channel title
to choose a synchronized enabled channel; verify reception with another node (#70).

## Troubleshooting

- **M5 unavailable:** verify the PDA-to-M5 Wi-Fi association or paired SPP/outgoing port
  first, then the selected route. A powered wireless adapter isn't a completed link.
- **No node found:** wait for scan completion, verify node power/BLE/protocol and release
  Android's BLE connection. An occupied node is a possible cause, not proven by an empty list.
- **Timeout / PMB WARN no_response:** the command path did not return a result. This is
  not proof of a wrong BLE PIN. Check the failed stage and DEV before changing credentials.
- **Actual authentication failure:** use the node's current BLE PIN, not the M5 SPP PIN.
  A restart doesn't remove an incompatible bond. Do not erase bonds/NVS as routine setup.
- **Selected node but no data:** node readiness, PDA data transport and synchronization
  are separate. Capture their states before retrying; avoid repeated Connect taps.
- **Connected but no remote message:** command acceptance/TX counters do not establish
  RF delivery. Diagnose separately with an explicitly requested two-node test.

Record exact PDA/M5 versions, route, PDA port, time, displayed states and private logs.
Keep credentials, addresses, channel keys and contact/message records local. Read-only M5
UART is 115200 baud; avoid DTR/RTS resets and competing node inbox commands.
