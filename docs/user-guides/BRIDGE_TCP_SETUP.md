# Expert TCP bridge setup

Existing Meshtastic TCP paths, with their missing setup UI made explicit. A116 is
the accepted download; native TCP-route acceptance remains pending.

## Route names

| ID | M5 full name | Downloaded A116 app | Local A117 correction |
|---|---|---|---|
| 3 | `WiFi>Bridge>BLE` | Same | Same |
| 6 | `BT>Bridge>BLE` | Same | Same |
| 1 | `WiFi>Bridge>TCP` | Same | Same |
| 2 | `BT>Bridge>TCP` | `BT COM->TCP`; heading `BT COM -> Wi-Fi TCP` | `BT>Bridge>TCP` |

A117's label/help correction is local, not in current A116 ZIPs or main app source.
Numeric route IDs, saved profiles and PMB commands are unchanged. M5's short LCD
labels (`WiFi>TCP`, `BT>TCP`, `WiFi>BLE`, `BT>BLE`) omit Bridge to fit its screen.
The PDA's direct `WiFi>TCP` choice is a different path without M5.

## Missing Wi-Fi setup UI

**Neither main A116 nor the inspected local A117 has M5 Wi-Fi network discovery or
a PDA SSID/password form.** Expert **Upstream target** means node IP/port only.
The app's **Scan** beside Target IP searches TCP endpoints; **BLE Scan** discovers
BLE nodes. Neither lists home Wi-Fi SSIDs. This gap is tracked in
[#72](https://github.com/Iron-panda666/MeshPDA-CE/issues/72); naming is separate [#74](https://github.com/Iron-panda666/MeshPDA-CE/issues/74).

## 1. Prepare the node and M5 upstream network

1. Use a Meshtastic node with an enabled TCP API. Configure its home-WLAN connection
   in the companion app and record its actual IP/port (normally **4403**). Release
   any client session occupying that API. A BLE-only node is not a TCP target.
2. M5 needs a working Wi-Fi route to that service. If it already has the correct
   saved home SSID/password, check status before changing settings.
3. Otherwise configure M5 through its existing maintenance command interface **before
   opening a data session**. For USB use its actual PC COM port, **115200 baud**, newline
   commands and a console that disables **DTR/RTS before opening**. Generic terminals
   can reset ESP32; the supplied read-only UART capture tool cannot send configuration.

```text
PMB WIFI <SSID_WITHOUT_SPACES> <PASSWORD>
PMB STATUS
```

Replace the placeholders privately; do not type the angle brackets or save/share
credential transcripts. The legacy parser splits at the first space: **SSIDs with
spaces are unsupported**, and quotes do not fix it. `PMB OK wifi_set` means settings
were accepted/saved in NVS, not that association succeeded. Wait and read status:
`sta=0.0.0.0` means no upstream IP; a real `sta` address confirms association/address
assignment, not TCP or radio delivery. Close the maintenance console afterward.
No erase, bond removal or factory reset is part of this procedure.

The home router can remain WPA2. The PDA-facing M5 AP remains separate WPA/TKIP;
see [the topology](BRIDGE_SETUP.md#keep-the-home-wlan-on-wpa2). This is an expert
maintenance prerequisite, not a finished PDA setup wizard.

## 2A. BT>Bridge>TCP

```text
PDA -- Bluetooth SPP --> M5 -- home Wi-Fi --> Meshtastic TCP node
```

1. Complete section 1. The PDA does not need to join the home WLAN or M5 AP.
2. Use button A on M5 to select **BT>Bridge>TCP**. Hold B for three seconds to unlock
   mode selection if needed; do not reflash when switching routes.
3. In Windows Mobile pair with M5, enable its Serial Port service and create an
   outgoing COM port. Follow the [illustrated pairing guide](bluetooth-serial-port/README.md).
   Use M5's SPP PIN; a node BLE PIN is not involved in this TCP path.
4. Open **Meshtastic > CON > Expert mode** in the app. Select **BT COM->TCP** in A116,
   or **BT>Bridge>TCP** in the renamed local A117. Choose the outgoing **PDA Serial COM**;
   the PC USB COM assignment is unrelated.
5. Under **Upstream target**, enter the **node's home-network IP** and TCP port, normally
   **4403**. These fields are not M5's AP address or Wi-Fi credentials.
6. Press **Connect once**. It checks `mode=BT_TCP`, applies the Meshtastic profile/target
   through SPP, starts the data tunnel and opens the PDA session.
7. Wait for actual node/channel/configuration data. Inspect DEV and **Status**, including
   the mode and `sta` address. Changing TX/RX counters does not prove remote radio delivery.

**Use Connect directly.** A116 and the inspected local A117 incorrectly send the separate
**Set target** button's command through Wi-Fi even in BT mode. Connect already applies
the target correctly through SPP; the extra button is not required. The separate defect
is [#73](https://github.com/Iron-panda666/MeshPDA-CE/issues/73); renaming does not fix it.
**Status** uses the selected command transport. Do not use BLE Scan/BLE Conn or start
a PC proxy when connecting to a native TCP node this way.

## 2B. WiFi>Bridge>TCP

1. Complete section 1, then select **WiFi>Bridge>TCP** on M5.
2. Join M5's AP from the PDA using its actual AP credentials. The PDA does not need
   the home-WLAN credentials.
3. Choose **Meshtastic > CON > Expert mode > WiFi>Bridge>TCP**.
4. Set **Link IP** to M5's PDA-facing AP IP (factory **192.168.77.1**), data port **4403**.
   The command service normally uses **4499**.
5. Set **Upstream target** to the **node's home-network IP/TCP port**.
6. Press **Connect once**, wait for configuration and use the same readiness checks as 2A.

## Failure checks

- No `sta` IP: stop at upstream Wi-Fi setup. Changing node IP/port cannot configure SSID/password.
- Wrong mode: align the full M5/PDA names; the short M5 LCD line is only an abbreviation.
- BT pairing works but Connect fails: check outgoing COM, BT_TCP mode, upstream Wi-Fi and node API separately.
- Upstream IP exists but no node: verify target IP, API/port and network reachability.
- MeshCore backend message: A116 does not implement these two M5 TCP routes for MeshCore.

These steps are source-verified, not new device acceptance. Current ZIPs/firmware are
unchanged; local A117 naming work remains separate.
