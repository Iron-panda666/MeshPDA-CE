# Release packages

This index describes release artifacts prepared on the development PC. Package folders and executable binaries are ignored by source Git; a fresh clone will not contain them. Portable ZIPs and CAB installers are distributed as GitHub Release assets, not committed with source code.

## Current PDA package

- **Test:** `MeshPDA-CE-Ver-03-A61-SdLogAndContactStoreDiagnostics-Test`
- **Version:** Ver. 03-A61 / `0.3.61.0`
- **Contents:** portable `MeshPDACE.exe`, release README, version notes, and explanatory placeholder folders for logs, data, backup and maps.
- **Maps:** no map tiles are included. The `maps` folder contains instructions only; users must supply licensed offline raster tiles.
- **Validation:** A61 executable build exists; start-up logging, RAM checkpoints and contact-store retry still require validation on the PDA. No CAB is issued for this test build.
- **Local package:** [`MeshPDA-CE-Ver-03-A61-SdLogAndContactStoreDiagnostics-Test.zip`](MeshPDA-CE-Ver-03-A61-SdLogAndContactStoreDiagnostics-Test.zip) in this checkout. It is a local release artifact, ignored by source Git, and has not been published as a GitHub Release asset.

## Previous test packages

These local artifacts are retained for rollback and comparison. They are not the current package:

- `MeshPDA-CE-Ver-03-A60-MapMarkerHoldAndLegendFixes-Test`
- `MeshPDA-CE-Ver-03-A59-MapContactPreviewBubble-Test`
- `MeshPDA-CE-Ver-03-A58-ContactDetailHardwareNavigation-Test`
- `MeshPDA-CE-Ver-03-A57-AccurateMeshCoreLastAdvert-Test`
- `MeshPDA-CE-Ver-03-A56-OneStepMeshCoreBridgeConnect-Test`
- `MeshPDA-CE-Ver-03-A55-BatchedStartupContactCache-Test`
- Older ZIPs: A50, A51, A52 and A54; older CABs: B26, B27 and B28.

## Portable ZIP structure

Each current test ZIP contains the contents of one `MeshPDA-CE` install folder. Extract it into `\Storage Card\MeshPDA-CE` (or choose another folder and configure the data paths accordingly):

- `MeshPDACE.exe`
- `README.txt` with copy/run instructions
- `RELEASE_NOTES.txt` with the exact build and validation status
- `maps/README.txt` describing the required raster tile layout, without tile data
- placeholder `MeshPDA-CE/logs`, `data`, and `backup` trees, with short instructions

The executable, `maps`, `logs`, `data` and `backup` folders sit side by side. Do not replace an existing `maps`, `data`, `backup` or `logs` folder containing user files. Add only missing folders and replace the executable only when the user intends to update it.

## CAB and stable releases

Create a CAB only after a build is stable and validated on target hardware. The GitHub Release entry must identify whether it is a test/prerelease or stable release, list the exact artifacts and tested hardware, and include the matching portable ZIP. Test builds do not get a CAB by default.

## Map preparation

MeshPDA-CE reads local 256×256 raster tiles in `maps/{z}/{x}/{y}.jpg` or `.png`. Do not bundle personal or licensed map datasets in the app ZIP or source repository. The proposed PC map-preparation GUI is currently at the design stage; it will accept local MBTiles or already-downloaded raster tile files, and will not bulk-download public tile servers. See [`NAVRH-EN.md`](../NAVRH-EN.md#map-preparation-tool-tool) and [`docs/MAP_DATA_SOURCES.md`](../docs/MAP_DATA_SOURCES.md) for the proposed workflow and reviewed source links.
