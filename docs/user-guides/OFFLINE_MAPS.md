# Preparing offline maps for MeshPDA-CE

## Input format supported by MeshPDA-CE

MeshPDA-CE reads 256 × 256 raster tiles in this layout:

```text
maps/
  12/
    2205/
      1376.jpg
```

The path means `zoom/x/y`. Files may use `.jpg` or `.png`. Put `maps` beside `MeshPDACE.exe` or under `\Storage Card\MeshPDA-CE\maps`.

## Prepare your own map data

1. Use map data you created yourself or whose license permits your intended offline use and copying to the PDA.
2. The source must contain raster XYZ/TMS tiles or raster MBTiles. Raw vector `.pbf` data is not a raster tile set and MeshPDA-CE cannot display it directly.
3. Arrange the output as `maps/{z}/{x}/{y}.jpg` or `.png`.
4. Copy the completed `maps` directory to the card. Preserve attribution and license files required by the provider.
5. Start with a small area and a limited zoom range. Higher zoom levels can require much more storage.

## Current limitations

- MeshPDA-CE reads prepared raster tiles; it has no map downloader or tile converter yet.
- Portable application ZIPs include this guide only, not map datasets.
- A desktop preparation tool for MBTiles and raster tile folders is planned. Its interface is at the design stage; vector rendering is a separate future capability.
- Do not bulk-download tiles from public servers unless their current terms explicitly allow offline/prefetch use.

If an archive does not already contain the supported raster layout, keep it on the PC until a compatible conversion workflow is available. Do not copy unverified files over your only map folder.
