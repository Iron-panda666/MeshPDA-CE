# Installation and first start

Follow this guide to prepare the M5StickC PLUS2, copy MeshPDA-CE to a Windows Mobile PDA, and reach the illustrated connection guides. The current download is A87; always check the [release package catalog](../../ReleasePackages/README.md) when selecting a package.

## 1. Prepare the NODE in Android

Configure the NODE with its Android companion application first. MeshPDA-CE does not currently initialize the NODE. Record its current six-digit BLE PIN; if you changed it, use that changed value. Disconnect the NODE from Android before attempting to connect it through the M5.

## 2. Download and extract the complete package

Download the current complete ZIP from [ReleasePackages](../../ReleasePackages/README.md). In this private repository, sign in and use the file page's download button or the linked GitHub Release.

Extract the ZIP on your PC first. The application, firmware, folders and supporting instructions are already organized inside it. You do not need to create the PDA folder structure manually. Map tiles and personal data are not included.

## 3. Install or update the M5 firmware

Use an **M5StickC PLUS2** and the Unified firmware. One firmware supports both Bluetooth and Wi-Fi routes; switching modes does not require reflashing.

### Update an M5 already running a compatible bridge layout

1. Connect the M5 to the PC with a USB data cable. Identify its USB COM port; it is separate from the outgoing Bluetooth COM port on the PDA.
2. Close any serial monitor using that USB port. Preserve a backup of the existing device contents/settings before updating.
3. Locate the packaged application image:

   `MeshPDA-CE/firmware/Unified/MeshPDA-Bridge-FW-A87-M5StickC-PLUS2-Unified.bin`

4. In your ESP32 flashing tool, select the M5's USB port and write this **application image at `0x10000`**. Verify the write and restart the M5. Preserve the bootloader, partition table, NVS, saved bonds and settings; a full-chip erase is not part of this update.
5. Check the version on the device. Select **BT>Bridge>BLE** for the Bluetooth walkthrough. Button A changes modes when unlocked; hold B alone for three seconds to unlock if needed.

### First installation or an unknown existing firmware layout

The ZIP's BIN is **not a merged full-flash image**. It does not supply a complete bootloader and partition table, so uploading it alone is not a universal first-install procedure.

Use the matching release source and its PlatformIO configuration to build/upload the correct firmware layout:

1. Install Python and PlatformIO on the PC, and obtain the source for the chosen release (A87 uses tag `meshpdace-A87`).
2. Open a terminal in `MeshPDA-Bridge-FW` within that source checkout.
3. Identify the M5's USB COM port and run the documented Unified environment:

   ```powershell
   py -m platformio run -e m5stickc_plus2_bt_bridge
   py -m platformio run -e m5stickc_plus2_bt_bridge -t upload --upload-port COM3
   ```

   Replace `COM3` with your actual PC USB port. These are PC commands, not PDA settings.

4. Wait for upload verification and reboot, then check the displayed firmware and select the desired mode. The configuration uses the `huge_app.csv` partition layout.

See the [firmware instructions](../../MeshPDA-Bridge-FW/README.md) for build dependencies and device controls. The recorded device work establishes application updates; a complete first installation on an unprepared M5 remains a separate device check.

## 4. Copy the prepared package to the PDA

For the portable method, copy the **contents of the extracted ZIP to the root of the PDA's SD card**, keeping the existing layout. Do not copy only the EXE, and avoid an extra ZIP-name folder around the contents.

```text
SD card root/
  MeshPDACE.exe
  maps/
  MeshPDA-CE/
    maps/
    logs/
    data/
    backup/
    UART/
    CAB/
      MeshPDA-CE-A87.ARM.CAB
    firmware/
      Unified/
        MeshPDA-Bridge-FW-A87-M5StickC-PLUS2-Unified.bin
      logs/
    docs/
    README-A87.txt
    RELEASE_NOTES-A87.txt
    BUILD_RECORD.json
    SHA256SUMS.txt
```

The root `MeshPDACE.exe`, root `maps/` and `MeshPDA-CE/` directory belong together. The SD card's name/path in Windows Mobile varies by device. Keep the names and relative layout supplied by the ZIP. Maps, logs, data and backup folders may initially be empty.

When updating, back up and preserve populated maps, logs, data and backup folders. Do not replace your existing personal data with an empty scaffold.

The ARM CAB is an alternative to the portable EXE, not an additional required step. CAB compilation is verified; installation on the PDA remains unvalidated. Choose one method and do not run both copies.

## 5. Launch and choose a profile

On the PDA, open File Explorer, navigate to the SD card root and run `MeshPDACE.exe`. On the startup screen, tap **MeshCore** or **Meshtastic** in the figure's open hands. The screen does not close automatically. Choose **MeshCore** for the illustrated guides below.

## 6. Pair the PDA with the bridge

Follow the [illustrated Windows Mobile Bluetooth pairing and outgoing COM-port guide](bluetooth-serial-port/README.md) ([PDF](bluetooth-serial-port/MeshPDA-CE-Bluetooth-Setup.pdf)). Record the assigned PDA port; COM4 is an example, not a universal setting.

## 7. Connect inside MeshPDA-CE

Continue with the [illustrated application connection guide](application-connection/README.md) ([PDF](application-connection/MeshPDA-CE-Application-Connection.pdf)). It covers SET → CONNECTION → CONNECT, the bridge mode, serial port, NODE scan, current NODE BLE PIN, BLE Conn and confirmation of communication.

Pairing alone does not connect the application. BLE Conn also starts the application connection; no separate Connect press is required afterward. Initial contact/data loading may cause a short pause, about 15 seconds observed on a PDA with less RAM.

For Wi-Fi routes and broader bridge behavior, use [PDA and M5 bridge setup](BRIDGE_SETUP.md). Windows Mobile 5 compatibility has not been verified.
