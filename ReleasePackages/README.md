# Release packages

This folder contains downloadable MeshPDA-CE ZIP packages for convenient PDA transfer.

The ZIP packages are intentionally separate from normal source/build output folders.
Each current ZIP can include the portable `.exe`; selected stable builds can also include a Windows Mobile `.cab` installer.

Current packages:

Only the latest three ZIP packages are kept in this folder.

- `MeshPDA-CE-Ver-03-A13-MeshCoreContactDemo-Portable.zip` - latest preview/test build, separates MeshCore demo contacts from Meshtastic demo nodes.
- `MeshPDA-CE-Ver-03-A12-MeshCoreReadOnlyFoundation-Portable.zip` - latest preview/test build, adds MeshCore read-only sync foundation and hides MeshCore auto-reply from normal UI.
- `MeshPDA-CE-Ver-03-A11-ProxyStartUX-Portable.zip` - latest preview/test build, adds Start PC/USB proxy button and local Direct TCP auto-start.

Contents:

- `MeshPDACE.exe`
- `MeshPDACE_icon_simple_32.ico`
- optional matching `.ARM.CAB`
- optional `README.md`
- optional `CHANGELOG.md`
- optional `maps/README.txt`

Portable use: copy the extracted folder to the PDA or SD/CF card and run `MeshPDACE.exe`. This is the recommended/live mode and does not require installation.

Installer use: copy the `.cab` to the PDA and run it from File Explorer.

Maps should normally stay on SD/CF storage. Do not put large map datasets into internal PDA memory.

Current source note:

- `Ver. 03-A15 - MeshCore contact cache` is present in source, but no A15 release ZIP has been generated yet.

