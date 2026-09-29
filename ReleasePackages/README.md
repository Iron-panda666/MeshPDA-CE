# Release packages

This folder contains downloadable MeshPDA-CE ZIP packages for convenient PDA transfer.

The ZIP packages are intentionally separate from normal source/build output folders.
Each current ZIP can include the portable `.exe`; selected stable builds can also include a Windows Mobile `.cab` installer.

Current packages:

Keep the latest three active ZIP packages in this folder. One older milestone ZIP can remain when it is useful for comparison or rollback. Package folders are ignored by Git, so this index documents local/distributed artifacts and does not mean every listed binary is present in a fresh clone.

- `MeshPDA-CE-Ver-03-A61-SdLogAndContactStoreDiagnostics-Test` - test executable folder; exposes DEV log startup/write errors, retries the executable-folder path and retries failed MeshCore contact-store writes.
- `MeshPDA-CE-Ver-03-A60-MapMarkerHoldAndLegendFixes-Test` - test executable folder; MeshCore markers display contact names, 550 ms hold works from Z12 and hit testing accounts for marker clusters; legend is centered and sized to fit.
- `MeshPDA-CE-Ver-03-A59-MapContactPreviewBubble-Test` - test executable folder; hold a MeshCore marker for 550 ms at zoom 18 to show name, true advert age and role, then open contact detail. Closing map-opened detail returns to MAP.
- `MeshPDA-CE-Ver-03-A58-ContactDetailHardwareNavigation-Test` - test executable folder; Up/Down scrolls the MeshCore contact detail, Left/Right selects Msg/Fav/Tele/Map, Enter activates, and Back/Escape closes.
- `MeshPDA-CE-Ver-03-A57-AccurateMeshCoreLastAdvert-Test` - test executable folder; MeshCore `Last advert` uses the actual advert timestamp, shows `unknown` when absent, and flags future timestamps as `clock?`.
- `MeshPDA-CE-Ver-03-A56-OneStepMeshCoreBridgeConnect-Test` - test executable folder; MeshCore `WiFi>Bridge>BLE` combines selected-target setup, bridge BLE connection and PDA TCP session startup in `BLE Conn`. The bottom `Connect` stays available as a retry/fallback.
- `MeshPDA-CE-Ver-03-A55-BatchedStartupContactCache-Test` - test executable folder; shows the main window before loading saved MeshCore contacts, then processes 24 rows per UI timer tick and skips malformed rows. Validate cold start with a large real SD contact store on Honeywell.
- `MeshPDA-CE-Ver-03-A54-LegacyCfLayoutFix-Portable.zip` - older preview build; legacy .NET CF `ThreadStart` compatibility, compact CAN/channel cleanup and safe long Contact-ID display clipping.
- `MeshPDA-CE-Ver-03-A52-FullChooserContactDetail-Portable.zip` - full-client protocol chooser, canonical bridge mode labels and a light scrollable MeshCore contact detail for large contact stores.
- `MeshPDA-CE-Ver-03-A51-ResilientRuntimeLiveDebug-Portable.zip` - Compact Framework-safe transport startup, automatic reconnect recovery, deferred contact-store writes and live MeshCore RX/TX queue/ACK diagnostics.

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
