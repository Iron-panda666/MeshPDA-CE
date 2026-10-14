# PDA and M5 bridge setup

Current working pair: **PDA A116 / M5 A116**, source on main. Start the installed root portable EXE; do not run both executable copies. Preserve maps/data/settings/backup when updating. [Older packaged downloads](../../ReleasePackages/README.md) are rollback references; CAB installation remains unvalidated.

## First use: initialize the node in Android

Complete this **before the PDA's first connection**, using the Android app for
the protocol installed on your node:

1. Connect the node in **MeshCore Android** or **Meshtastic Android**.
2. Finish the initial setup. Verify the intended radio/network configuration,
   configured channels and their keys, and the node's BLE PIN/pairing settings.
   Set its name and, if desired, fixed/GPS position and sharing policy. Check the
   node works in that app; the M5 bridge does not create this configuration for you.
3. **Disconnect Android from the node** and release its BLE connection. Merely
   putting Android in the background may leave it connected.
4. Only then connect the **PDA → M5 → node**, selecting the same protocol and
   matching bridge mode. Scan/select the correct node and supply its BLE PIN.

The node BLE PIN differs from the PDA/M5 Classic SPP PIN. Preserve the configured
keys, settings and bonds; the PDA reads the prepared node's contacts/channels.
If you later edit the node in Android, disconnect the PDA first, then disconnect
Android before reconnecting the PDA.

## Choose the firmware and mode

The M5 supports four selectable modes: `WiFi>Bridge>TCP`, `BT>Bridge>TCP`, `WiFi>Bridge>BLE`, and `BT>Bridge>BLE`. M5 A cycles modes when unlocked. The app mode in SET must match the M5 mode.

Hold B alone for three seconds to lock/unlock, with `B LOCK` in the header when locked and in the footer at all times. Locked controls cannot switch modes with A/joystick. Start scans using PDA **BLE Scan**; app commands and communication remain available while locked. See [implementation notes](../development/B83_BUTTON_LOCK.md).

The **BLE PIN** field is below the scanned node list. Enter the MeshCore node's six-digit PIN (default123456), then BLE Conn. The PDA remembers it locally by BLE address. Editing opens the system keyboard; Hotovo, Enter or Esc closes it. The focused field moves above the keyboard on QVGA/VGA and portrait/landscape. See [implementation notes](../development/B84_PIN_KEYBOARD.md).

The A87 ZIP contains one Unified firmware built with `m5stickc_plus2_bt_bridge`. Bluedroid serves Classic SPP and BLE/GATT; the same installed image also supports Wi-Fi PDA transport. Button A switches without reflashing or dual boot. Historical NimBLE images are protected rollback references. Existing B84/B86 unified firmware supports the new PDA features; A87 M5 changes version metadata only.

The TCP modes forward to a configured network TCP target instead of a BLE companion. They are for a TCP endpoint configured under SET, not for a directly selected MeshCore BLE node. For node access, choose one of the BLE modes.

## Wi-Fi>Bridge>BLE

Development B110 stops at the first missing profile/mode/select/PIN acknowledgement.
`PMB WARN no_response` means that the command path did not reply; it is not proof
of an incorrect PIN. Confirm actual association to the M5 AP, not merely Wi-Fi power.
If docking disables Wi-Fi, reapply WMDC's allow-data-connections setting. Keep USB
desktop Internet passthrough disabled independently; changing Wi-Fi power does not
require enabling Internet sharing. See [B110 evidence](../development/B110_TELEMETRY_AND_PROFILES.md).

1. Turn on M5 with the Unified firmware and select WiFi>Bridge>BLE using A.
2. Connect Windows Mobile Wi-Fi to `MeshPDA-Bridge`, WPA-PSK/TKIP, factory password `meshpda123`. Bridge IP is `192.168.77.1`; data port 4403, command/status port 4499.
3. Disconnect any Android companion from the node. Start the PDA app; choose MeshCore and WiFi>Bridge>BLE in SET.
4. Press BLE Scan, select the intended node, then BLE Conn. Wait for BLE readiness and the separate PDA data connection/initial sync.
5. Check ON, contacts in CONT and configured channels in CAN. NODE should become BLE OK. Command acceptance alone does not prove that another radio received a message.

## BT>Bridge>BLE

1. Select BT>Bridge>BLE on M5 and PDA. The installed Unified image already supports this and the Wi-Fi modes.
2. In Windows Mobile Bluetooth, pair with `MeshPDA-Bridge` using the Classic SPP factory PIN `1234`; assign an outgoing serial port.
3. Select that PDA port under Mode in SET. COM4 was used on the development PDA; the PC USB port (such as COM3) is unrelated. Do not guess another device's assignment.
4. Disconnect the Android companion. BLE Scan -> select node -> BLE Conn starts node pairing/readiness and the PDA session.

The MeshCore node BLE PIN is separate from the PDA/M5 Classic PIN; this development node uses `123456`. Preserve saved bonds. Restarting does not remove an incompatible bond. Troubleshoot with captured evidence before changing credentials or erasing settings.

## M5 LCD states

| Row | Meaning |
|---|---|
| PDA OFF / WAIT / OK | No associated peer / peer present but waiting for app / verified app communication; Wi-Fi association alone is insufficient |
| LINK WAIT / READY | Incomplete end-to-end path / app lease and node handshake verified; a quiet healthy connection stays READY |
| NODE BLE FOUND | A scan found a candidate; selecting/connecting it is still required |
| NODE BLE OK | BLE companion handshake is ready |
| TX / RX | Transport traffic counters; not proof of mesh delivery |

These health meanings describe the current A116 PDA/M5 pair (retaining B100 bridge behavior);
the retained A87 package has older status behavior. BLE Scan may show BLE FOUND
before selecting a node. Use Disconnect or SET Exit to close the app session.
Wi-Fi association may remain after Exit; PDA should return to WAIT. BLE/session
cleanup and prolonged reconnect behavior still need hardware validation; a
persistent WAIT/OK mismatch should be captured rather than assumed healthy.

## Channels and current limits

CAN reads configured node channels and displays saved local shortcuts. Add creates a real hashtag/private channel in a free node slot with readback; Reload refreshes current slots. If configured in Android, disconnect Android before reconnecting the PDA. Missing/unconfigured/ambiguous selections are blocked before sending. See [channels and Rooms](CHANNELS_AND_CHAT.md). Do not assume typing a hashtag in the message selects a radio channel. [Advert/contact actions](ADVERT_AND_CONTACT_ACTIONS.md) explains the new SET and chat menus.

A82 reads/sets/verifies node UTC from PDA and preserves correct remote timestamps; see [clock and messaging](CLOCK_AND_MESSAGES.md). Clock acceptance checks remain [#18](https://github.com/Iron-panda666/MeshPDA-CE/issues/18). Fresh Public/#test parsing was observed; controlled visible ping/pong remains [#22](https://github.com/Iron-panda666/MeshPDA-CE/issues/22); Android-style overheard retransmission feedback is planned ([#21](https://github.com/Iron-panda666/MeshPDA-CE/issues/21)). Long-running stability, reverse switching, TCP-target modes, exit/reconnect and CAB installation remain separate checks. A74/A76/A77 references are permanently protected.

## Capture a failure

Record exact paired versions, selected mode/port, time, LCD rows and PDA log. M5 UART uses 115200 baud; discover its USB COM port and avoid toggling DTR/RTS during monitoring. Close the owned monitor before flashing. Never issue competing inbox commands while the PDA owns the companion session. Keep private logs, contact data, channel/identity keys and map tiles local.

This is the current text guide; the illustrated/photo guide remains [Issue #13](https://github.com/Iron-panda666/MeshPDA-CE/issues/13).
