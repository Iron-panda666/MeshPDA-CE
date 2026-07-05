MeshPDA LinkTool

MeshPDA LinkTool is the PC-side helper for MeshPDA-CE. Use it when the PDA
cannot talk to a radio/client directly.

What it can detect:
- Serial COM ports for USB devices.
- MeshCore BLE companion candidates.
- The best available proxy path for MeshPDA-CE.

Main modes:
- Auto: choose the best visible path.
- MeshCore BLE: MeshCore BLE companion -> TCP 127.0.0.1:4404.
- MeshCore USB: USB COM -> TCP 127.0.0.1:4404.
- Meshtastic USB: USB COM -> TCP 127.0.0.1:4403.

Typical MeshCore BLE setup:
1. Pair the MeshCore device in Windows Bluetooth settings.
2. Keep the MeshCore device awake and in mobile/BLE companion mode.
3. Run MeshPDA-LinkTool.exe or start_meshpda_linktool.bat.
4. Press Detect.
5. Use Auto or MeshCore BLE, then Start.
6. In MeshPDA-CE select:
   MeshCore -> CON -> NT/BLE proxy -> 127.0.0.1:4404 -> Connect.

Notes:
- "BLE companion" is a transport description, not the hardware vendor.
- Hardware/model are confirmed only after MeshCore DEVICE_QUERY replies.
- MeshCore read-only sync is supported. MeshCore TX/send/trace/login remain guarded.
