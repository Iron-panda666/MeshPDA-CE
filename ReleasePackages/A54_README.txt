MeshPDA-CE Ver. 03-A54 - LegacyCfLayoutFix
============================================

Contents
--------
MeshPDACE.exe              Portable Windows Mobile 5/6 application.
README.txt                 This file.

What changed
------------
- Fixes the Honeywell crash caused by the unavailable
  System.Threading.ParameterizedThreadStart API.
- The MeshCore raw reader now uses the old WM5/WM6-compatible ThreadStart API.
- Does not set Thread.IsBackground, which is also absent on some .NET CF builds.
- Keeps the A53 verified MeshCore handshake, single-flight reconnect and
  raw-session diagnostic improvements.
- Uses the compact CAN label and removes clipped MeshCore channel helper text.
- Clips only the on-screen middle of long contact IDs. The complete Contact ID
  stays in memory and in the SD contact store/export, so route identity is not
  changed.

Bridge setup
------------
1. Join the PDA to the MeshPDA-Bridge Wi-Fi access point.
2. Start MeshPDACE.exe and choose MeshCore or Meshtastic.
3. For the M5 bridge choose WiFi>Bridge>BLE.
4. BLE Scan -> choose target -> BLE Conn -> Connect.
5. Wait for the status to change from verifying to connected before Refresh.

Storage
-------
Maps remain in \maps and are never modified by this package.
The app stores logs and contact cache in \MeshPDA-CE when running from an SD card.

This is a field-test build for old Windows Mobile/.NET CF devices.
