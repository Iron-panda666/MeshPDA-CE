# Release packages

This folder contains downloadable MeshPDA-CE ZIP packages for convenient PDA transfer.

The ZIP packages are intentionally separate from normal source/build output folders.
Each current ZIP can include the portable `.exe`; selected stable builds can also include a Windows Mobile `.cab` installer.

Current packages:

Only the latest three ZIP packages are kept in this folder.

- `MeshPDA-CE-Ver-03-A37-MeshCoreRawThreadFix-Portable.zip` - latest preview/test build, fixes MeshCore raw data-session startup after BLE Conn by removing another Compact Framework-incompatible thread property.
- `MeshPDA-CE-Ver-03-A36-BridgeScanThreadIpFix-Portable.zip` - preview/test build, fixes immediate Honeywell `NotSupportedException` by preventing the BLE Scan worker from reading UI controls.
- `MeshPDA-CE-Ver-03-A35-BridgeScanPolling-Portable.zip` - preview/test build, moves Wi-Fi -> Bridge -> BLE discovery to short PDA polling commands while the M5 performs the BLE scan asynchronously.

Contents:

- `MeshPDACE.exe`
- optional `MeshPDA-LinkTool.exe` universal PC helper
- optional embedded or external visual assets; current A24+ builds embed chooser/pictogram PNGs directly into `MeshPDACE.exe`
- optional `tools/` PC helper scripts, fallback proxies and LinkTool source/builder
- optional matching `.ARM.CAB`
- optional `README.md`
- optional `CHANGELOG.md`
- optional `SD_CARD_README.txt`
- optional `maps/README.txt`

Portable use: copy the extracted folder to the PDA or SD/CF card and run `MeshPDACE.exe`. This is the recommended/live mode and does not require installation.

PC helper use: run `MeshPDA-LinkTool.exe` on the notebook/PC to bridge MeshCore BLE, MeshCore USB or Meshtastic USB to the TCP port selected in MeshPDA-CE.

Installer use: copy the `.cab` to the PDA and run it from File Explorer.

Maps should normally stay on SD/CF storage. Do not put large map datasets into internal PDA memory.

Since `Ver. 03-A27`, user-selected `data` and `backup` roots are automatically split into protocol folders:

- `meshtastic`
- `meshcore`
