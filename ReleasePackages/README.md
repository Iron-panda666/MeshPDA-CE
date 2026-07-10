# Release packages

This folder contains downloadable MeshPDA-CE ZIP packages for convenient PDA transfer.

The ZIP packages are intentionally separate from normal source/build output folders.
Each current ZIP can include the portable `.exe`; selected stable builds can also include a Windows Mobile `.cab` installer.

Current packages:

Only the latest three ZIP packages are kept in this folder.

- `MeshPDA-CE-Ver-03-A20-MeshCoreChannelChatPolish-Portable.zip` - latest preview/test build, makes `#test`/KAN chats look like normal channels while keeping the internal Public-prefix TX.
- `MeshPDA-CE-Ver-03-A19-MeshCoreChannelTxLinkFix-Portable.zip` - preview/test build, enables `#test`/KAN Public-prefix TX and fixes MeshCore BLE write mode in LinkTool.
- `MeshPDA-CE-Ver-03-A18-MeshCoreHashtagChannels-Portable.zip` - preview/test build, adds a dedicated KAN tab for MeshCore Public hashtag channels.

Contents:

- `MeshPDACE.exe`
- optional `MeshPDA-LinkTool.exe` universal PC helper
- optional `Assets/Pictograms/` local emoji/pictogram PNG assets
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

