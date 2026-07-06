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

Monitor ports:
- MeshCore monitor: 127.0.0.1:4414.
- Meshtastic monitor: 127.0.0.1:4413.
- Monitor clients are read-only. They receive copies of frames without taking
  the main PDA/App connection away.
- For MeshCore passive monitoring run:
  tools\start_meshcore_monitor.bat
  or:
  python tools\meshcore_readonly_probe.py --tcp 127.0.0.1:4414 --passive-only --passive 3600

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
- MeshCore read-only sync is supported. MeshCore public/direct text TX can pass
  through to MeshPDA-CE A19; trace/path, room login and channel-setting writes
  remain guarded until their payloads are confirmed.
- MeshCore BLE uses write-without-response by default, with an automatic retry
  using the opposite GATT write mode if Windows reports a write failure.
- Only one BLE client should hold the MeshCore companion link at a time. Stop
  old proxies and disconnect the phone app before starting a new BLE session.
- If Detect shows no MeshCore BLE candidate, wake the device or reopen
  mobile/BLE companion mode, then run Detect again.
