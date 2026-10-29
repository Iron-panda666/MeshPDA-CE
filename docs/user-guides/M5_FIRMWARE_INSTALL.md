# M5StickC PLUS2 firmware: first installation and update

First flashing and updating an existing bridge are different procedures. Pick the matching section below and identify the board before writing anything. The offset is one number worth getting right, even when the rest of the setup looks familiar.

Use an **M5StickC PLUS2**, a USB data cable and the **Unified A116** firmware/source
identified in the [package catalog](../../ReleasePackages/README.md). The separate QR
candidate contains no firmware. This guide doesn't instruct a full-chip erase.

## 1. Identify the device and the installation case

Find the M5's actual USB serial port in Windows Device Manager. Close any serial monitor
that owns it. `COM3` below is only an example; it isn't the PDA's Bluetooth COM assignment.
Back up existing firmware/settings before changing a working device. Do not flash a
MeshCore/Meshtastic node with M5 bridge firmware.

The commands below use A116 filenames. For A118/A119, use the matching BIN and recorded source from that paired package, after checking the same layout requirements.

## 2A. Update an already compatible MeshPDA bridge

The A116 ZIP supplies:

```text
MeshPDA-CE/firmware/Unified/MeshPDA-Bridge-FW-A116-M5StickC-PLUS2-Unified.bin
```

This is an **application-only image at `0x10000`**, not a merged full-flash image.
Use it only after checking that the existing bootloader and partition table match the
bridge's `huge_app.csv` layout. Preserve NVS, bonds and settings. If the layout is blank
or unknown, use 2B instead; do not write an application BIN at `0x0`.

For a compatible layout, the esptool 4.x command form is:

```powershell
py -m pip install "esptool==4.8.1"
py -m esptool --chip esp32 --port COM3 write_flash 0x10000 "MeshPDA-CE/firmware/Unified/MeshPDA-Bridge-FW-A116-M5StickC-PLUS2-Unified.bin"
```

Run from the extracted package directory and substitute the real port. esptool verifies
written data; stop if verification fails. This command is an application update, not a
first-installation recipe. It is documented here, not executed on the user's hardware.

## 2B. First installation or unknown flash layout

Use matching release source with **PlatformIO**. It is the project-maintained path because
it carries board settings, dependencies, build flags and the pre-build framework patch.
For the A116 source reference, the main promotion commit is
`be134e88abf8aafd59f3a5b681f062f0b3bf66ce`; the archive also supplies its recorded source materials.
Rebuilding produces new binary bytes and requires its own acceptance, even when the version matches.

```powershell
git clone https://github.com/Iron-panda666/MeshPDA-CE.git
cd MeshPDA-CE
git switch --detach be134e88abf8aafd59f3a5b681f062f0b3bf66ce
py -m pip install platformio
cd MeshPDA-Bridge-FW
py -m platformio run -e m5stickc_plus2_bt_bridge
py -m platformio run -e m5stickc_plus2_bt_bridge -t upload --upload-port COM3
```

Substitute the actual M5 USB port. The PlatformIO upload includes the environment's
bootloader/partition/application layout. A change of partition table can invalidate an
old installation's stored data layout; inspect/back up an unknown working device first.
The first-install command is source/configuration-verified here; blank-device acceptance
remains separate from the recorded A116 application-update acceptance.

The pinned configuration uses Arduino-ESP32 **2.0.17**, ESP32 platform **7.0.1**,
M5Unified **0.2.18**, M5GFX revision **ad9b814264d4e2000e9f30070002310bbccaffc9**
and `huge_app.csv`. Environment: `m5stickc_plus2_bt_bridge`.

## Can Arduino IDE be used?

ESP32 generally supports Arduino IDE, but **this repository doesn't provide a validated
Arduino IDE sketch/install procedure**. Its firmware is a PlatformIO C++ project with
`src/main.cpp`, pinned dependencies, compile definitions and
`scripts/instrument_bt_gap.py`. Installing ESP32 in Arduino IDE alone doesn't reproduce
that environment or run the pre-build patch. Use PlatformIO for the documented procedure;
an Arduino IDE port would need separate preparation and verification.

References: [Espressif Arduino installation](https://docs.espressif.com/projects/arduino-esp32/en/latest/installing.html),
[PlatformIO ESP32 configuration](https://docs.platformio.org/en/latest/platforms/espressif32.html),
[esptool 4.x write_flash](https://docs.espressif.com/projects/esptool/en/release-v4/esp32/esptool/basic-commands.html).

## 3. Check the result and select the route

After the tool reports successful verification/reboot, check the M5 display identifies
A116. The same image provides `WiFi>Bridge>BLE`, `BT>Bridge>BLE`, `WiFi>Bridge>TCP`
and `BT>Bridge>TCP`. Button A cycles modes; hold B alone for three seconds to lock/unlock.
Switching Wi-Fi/Bluetooth routes doesn't require reflashing.

Choose one BLE route for the ordinary PDA workflow, then continue with
[Windows Mobile/PDA setup](INSTALLATION_AND_FIRST_START.md#3-set-up-windows-mobiles-connection-to-m5).
Initialize the node in Android and release its BLE connection before the first PDA connection.
Preserve protected A74/A76/A77 rollback references and the matching package checksums.
