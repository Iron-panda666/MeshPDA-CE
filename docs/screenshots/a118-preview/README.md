# M5 Wi-Fi dialog: preview and where to find it

This is a window in **MeshPDA-CE on the PDA**, available in A118/A119. No separate PC utility is needed. The picture was made by running the same dialog on desktop Windows with sample networks; that is why it has a desktop window frame. It isn't a PDA screenshot or a real Wi-Fi scan, and contains no user records or EXIF/location metadata.

## Open it on the PDA

1. Select **Meshtastic** and open **CON**. You can also use **SET -> CONNECTION -> Open connection setup**.
2. Enable **Expert mode**.
3. Select **WiFi>Bridge>TCP** or **BT>Bridge>TCP**, matching the M5. For Bluetooth, select the PDA's outgoing COM port; for Wi-Fi, join the M5 access point.
4. Disconnect the app's data session and wait for its lease to expire. Leave the PDA-to-M5 link available for setup commands.
5. Tap **Set M5 home Wi-Fi...**. The dialog checks the M5's setup capability before offering scan/save operations; it needs A118/A119 M5 firmware.

The button is hidden in the ordinary BLE routes and in the MeshCore profile. This window configures **M5 -> upstream Wi-Fi**, not **PDA -> Wi-Fi**. For BT>Bridge>BLE you don't need this setup.

Follow the [TCP setup guide](../../user-guides/BRIDGE_TCP_SETUP.md#2-configure-m5-home-wi-fi-in-a118) for scanning, saving and checking association. Use an isolated WLAN/VLAN with the access restrictions described there for TCP routes.

The main README shows the preview at 300 px wide with its portrait proportions preserved.
