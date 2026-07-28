# Release packages

This folder contains downloadable MeshPDA-CE ZIP packages for convenient PDA transfer.

The ZIP packages are intentionally separate from normal source/build output folders.
Each current ZIP can include the portable `.exe`; selected stable builds can also include a Windows Mobile `.cab` installer.

Current packages:

Keep the latest three active ZIP packages in this folder. One older milestone ZIP can remain when it is useful for comparison or rollback.

- `MeshPDA-CE-Ver-03-A49-BridgeUiStability-Portable.zip` - latest preview/test build, keeps CONTACTS/NODE toolbar sticky during scrolling, makes Refresh lighter on large contact lists and pairs with `MeshPDA-Bridge-FW 0.2.16-dev` LCD/mode UI stability fixes.
- `MeshPDA-CE-Ver-03-A48-MeshCoreFavInboxRx-Portable.zip` - preview/test build, adds MeshCore FAV toggle/filter/star markers, compact contact-count toolbar, periodic Public/direct inbox RX polling and MeshCore network-time based message timestamps.
- `MeshPDA-CE-Ver-03-A47-MeshCoreOnlineTx-Portable.zip` - preview/test build, enables guarded MeshCore Public/direct TX wording, visible 3x retry status, sent/ACK bubble updates and more reliable online indication.
- `MeshPDA-CE-Ver-03-A45-ContactStoreImportFlow-Portable.zip` - milestone/rollback build, adds persistent MeshCore contact/favorite/router store, CSV/TSV export, batched contact import flow, unread/new-contact signalling and Meshtastic NodeDB diagnostics.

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

Since `Ver. 03-A45`, MeshCore contacts are also cached incrementally under the `meshcore` data root. Normal portable ZIP packages still do not include large `maps/`, `data/` or `backup/` folders.
