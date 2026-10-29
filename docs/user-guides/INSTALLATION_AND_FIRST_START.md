# Installation and first start

I put these guides together in short bursts, when I have the time and feel like writing. The app can get ahead of the screenshots, so a label or button position may differ. Check your build number and the text below before following an old picture. That caveat doesn't replace the firmware-layout checks or the list of untested hardware paths.

Use this order for an M5StickC PLUS2 and a Windows Mobile PDA. The current device-accepted
reference is **PDA A116 / M5 A116**. Select the prepared ZIP in the
[package catalog](../../ReleasePackages/README.md), which records its open historical
binary-license review. The older QR 0.3.116.1 was a PDA-only candidate with no M5 firmware; it is now historical, rather than a current download. The **A119 candidate** includes A118/A117 fixes and a matching M5; evaluate it in a separate folder. A119 switches Wi-Fi off in BT>Bridge>BLE and restores it in the other routes without reboot.

## Before first connection: prepare the node in Android

1. Use MeshCore Android or Meshtastic Android, matching the firmware on the node.
2. Finish initial setup: name, radio/region, channel names/keys, position-sharing choices
   and the current BLE PIN. Verify the node works there.
3. Disconnect Android from the node before the PDA/M5 connection. Putting Android in
   the background may leave BLE connected. Configure in Android again when needed,
   disconnecting the other client first.

This initial configuration is still required. The M5 forwards communication; it doesn't
replace Android's node initialization. The node BLE PIN is separate from the M5's SPP PIN.

## 1. Install or update the M5 firmware

Follow [M5 firmware first installation and update](M5_FIRMWARE_INSTALL.md). One Unified
firmware provides both Wi-Fi and Classic Bluetooth routes; do not install separate images
when changing the connection mode.

- Already-compatible M5: the A116 application BIN can be updated at `0x10000`, after
  checking the existing partition layout and preserving settings/bonds.
- Blank/unknown M5: use matching source and the documented PlatformIO build/upload path
  so bootloader and partitions are supplied. The application BIN alone is insufficient.
- Arduino IDE isn't a validated drop-in procedure for this project; the guide explains why.

Button A cycles modes when unlocked. Hold B alone for three seconds to lock/unlock.
For the ordinary PDA workflow choose `BT>Bridge>BLE` or `WiFi>Bridge>BLE`.

## 2. Copy the PDA application

Extract the selected ZIP on the PC. Keep **MeshPDACE.exe and zxing.ce3.5.dll together**.
Copy the supplied layout to the storage card, using a card reader or the PC/PDA file-transfer
method that already works on your system. No Visual Studio build is needed for a prepared ZIP.

Paired builds use this layout (A116 names shown; the A119 candidate uses A119):

```text
storage-card root/
  MeshPDACE.exe
  zxing.ce3.5.dll
  maps/
  MeshPDA-CE/
    maps/  logs/  data/  backup/  UART/
    CAB/MeshPDA-CE-A116.ARM.CAB
    firmware/Unified/MeshPDA-Bridge-FW-A116-M5StickC-PLUS2-Unified.bin
    sources/  docs/  BUILD_RECORD.json
```

Keep the remaining license/notices/source files supplied in the ZIP too. Map tiles and
personal records are not included. When updating, back up and preserve existing maps,
settings, contacts, history and backups; do not replace populated directories with empty ones.

For the QR candidate, follow its own README-CANDIDATE.txt and use a separate evaluation
folder. It includes its own EXE/DLL/CAB/license/source layout and **no M5 firmware**.
Do not copy that entire evaluation package over the accepted portable installation.

The CAB is an alternative installation method, not another mandatory step. Candidate CAB
installs to a separate evaluation folder; actual installer acceptance remains pending.
Run only one application copy. The PDA requires **.NET Compact Framework 3.5**; modern
desktop .NET isn't a replacement. Historical A116 scanner support requires a separately
licensed vendor runtime; no Honeywell DLL is redistributed.

## 3. Set up Windows Mobile's connection to M5

Choose one route and use the same mode on M5 and in MeshPDA-CE.

### Bluetooth SPP

1. Select `BT>Bridge>BLE` on M5.
2. On the PDA, enable Bluetooth and pair with your MeshPDA-Bridge using its actual SPP PIN.
3. Enable its Serial Port service and create an outgoing COM port. Record the assigned port.
4. Follow the [illustrated Windows Mobile guide](bluetooth-serial-port/README.md)
   ([PDF](bluetooth-serial-port/MeshPDA-CE-Bluetooth-Setup.pdf)).

The illustrated COM4 is only an example. The M5's USB COM port on the PC is a different
port and isn't the value to copy into the PDA blindly.

### Wi-Fi

1. Select `WiFi>Bridge>BLE` on M5.
2. On the PDA, join the M5 access point. Factory values and required security mode are in
   [the Wi-Fi instructions](BRIDGE_SETUP.md#wifi-bridge-ble); use changed values when configured.
3. Confirm actual Wi-Fi association, not merely Wi-Fi power. USB docking/WMDC can affect
   whether the PDA keeps a data connection; this is separate from Internet passthrough.

## 4. First connection in MeshPDA-CE

1. Run the selected portable EXE and choose MeshCore or Meshtastic on the existing chooser.
2. A118/A119 open **CON** for either protocol. In A116, MeshCore first opens CONT while Meshtastic opens CON; open CON manually there. SET -> CONNECTION -> Open connection setup is also available.
3. Select the route matching M5. For Bluetooth choose the outgoing PDA COM port from step 3.
4. Verify the BLE profile matches the chosen protocol, press BLE Scan and wait for completion.
5. Select your node and enter its current six-digit BLE PIN from Android.
6. Press **BLE Conn once**. It prepares M5-to-node BLE and starts the PDA data session too;
   do not press a second Connect button afterward.
7. Wait for initial synchronization. Inspect actual status and loaded contacts/nodes/channels.

The [illustrated application guide](application-connection/README.md)
([PDF](application-connection/MeshPDA-CE-Application-Connection.pdf)) shows the MeshCore /
Windows Mobile 6.5 setup controls. It uses historical, privacy-safe setup references, not
new screenshots of every A116/MT/device combination.

## 5. Verify and continue

Check the [PDA/LINK/NODE meanings](BRIDGE_SETUP.md#m5-lcd-states) and open DEV for details.
BLE discovery, Bluetooth pairing and a successful node handshake are different stages.
TX/RX activity is transport evidence; it doesn't prove another mesh device received a text.

Use CONT/NODE for people/devices, CAN for configured channels, MSG for conversations and
MAP for separately supplied offline tiles. MeshCore Room servers and Meshtastic channels
remain distinct. Meshtastic chat currently transmits on primary index 0; editing another
channel in CAN doesn't select it for chat. See [channels and chat](CHANNELS_AND_CHAT.md).

If no node appears or connection times out, use the [step-specific troubleshooting](BRIDGE_SETUP.md#troubleshooting).
Do not guess that an unanswered command means a wrong PIN or erase saved bonds as a routine step.
Windows Mobile 5, other PDAs, CAB installation and complete MC/MT/RF acceptance remain
separate device checks; the WM6.5 illustrations do not establish them.
