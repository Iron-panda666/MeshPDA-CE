MeshPDA-CE Ver. 03-A51 - ResilientRuntimeLiveDebug

Portable PDA test build.

What changed:
- Compact Framework compatibility: avoids Thread.IsBackground, which is missing on some Windows Mobile 5/6 .NET CF 3.5 devices.
- Recovery: records suspend/deactivate and raw transport loss, then performs a conservative automatic reconnect after activation.
- CONTACTS: defers background SD snapshots during a large MeshCore sync so scrolling is less likely to pause on storage writes.
- DEV log: records RAM/contact/cache/map/queue counts and live MeshCore RX/TX/ACK/retry/timeout state.
- KAN/MAP: channel controls reflow for real QVGA/VGA width; marker/cluster role colors keep local, repeater/room, stale and weak-signal priority.

Copy this folder to PDA/SD card and run MeshPDACE.exe. Protocol chooser art
and pictograms are embedded in MeshPDACE.exe. MeshPDA-LinkTool.exe is a
Windows PC helper, not a PDA executable.

Maps are intentionally not included. Keep large map tiles on SD/CF storage.
