# Preparing offline maps for MeshPDA-CE

The PDA reads ready-made image tiles from the card. Downloading a file with 'map' in its name is only the start; its format and directory layout still have to match. If you already have suitable raster XYZ tiles, skip straight to copying them.

## What is available now

MeshPDA-CE reads prepared raster tiles from storage. **SET -> MAPS** already provides a folder picker, **EXE**, **Test map folder** and a **Map dataset** selector. It doesn't download maps, render vectors or open MBTiles directly. Use the new [step-by-step Geofabrik/QGIS guide](GEOFABRIK_TO_XYZ.md) for vector preparation, styling, GUI/CMD export and zoom/storage recommendations. No custom Python map converter or bilingual Map Prep GUI is shipped in this tree. Historical [issue #2](https://github.com/Iron-panda666/MeshPDA-CE/issues/2) is closed; its status isn't evidence of a delivered converter.

The source choices are **OSM tiles - storage**, **Disabled**, **MBTiles - later** and **Online HTTP - later**. The last two are future options, not working import/download features. “OSM tiles” is the current UI label for image tiles; it isn't a built-in dataset or permission to download a particular service.

## 1. Obtain a suitable source

Use your own imagery or a dataset whose current terms allow your intended offline use and copying to the PDA. Keep its attribution and licensing requirements. See [source links and format notes](MAP_DATA_SOURCES.md).

- [Geofabrik](https://download.geofabrik.de/) provides `.osm.pbf` and, for supported regions, vector `.gpkg.zip` extracts. Both need styling/rendering; follow the [Windows guide](GEOFABRIK_TO_XYZ.md).
- [OpenMapTiles](https://openmaptiles.org/) provides vector-tile tools/data. Vector MBTiles also require rendering before the PDA can use them.
- [MapTiler datasets](https://www.maptiler.com/on-prem-datasets/planet/) may provide a suitable raster product, depending on the download and its terms. Check format and offline rights before choosing it; do not assume every package is free or raster.
- If you already have licensed **raster XYZ tiles**, no conversion is necessary when their projection, size and paths match the requirements below.

Do not build offline packs from `tile.openstreetmap.org`. The [OSMF standard tile policy](https://operations.osmfoundation.org/policies/tiles/) prohibits bulk/prefetch/offline use of that service. OSM data availability and rendered-service access are separate.

## 2. Prepare the files on a PC

The target is Web Mercator **XYZ** raster image tiles, **256 × 256 pixels**, named `{z}/{x}/{y}.jpg` or `.png`:

```text
maps/
  12/
    2205/
      1376.jpg
```

The numbers are zoom, tile column and tile row. They are not arbitrary folder names. Preserve the actual geographic coordinates and choose a small area/limited zoom range first.

| Input | Preparation needed |
|---|---|
| Raster XYZ folder | Check image size/projection and copy the existing z/x/y structure. |
| Raster TMS folder | Convert the row numbering to XYZ; verify size/projection. |
| Raster MBTiles | Extract image blobs to z/x/y files and convert MBTiles/TMS rows to XYZ. |
| Geofabrik vector `.gpkg.zip` | Unzip, load/style local layers in QGIS and render XYZ; it isn't a ready raster pack. |
| Vector MBTiles or `.osm.pbf` | Render using a map style and compatible renderer, then export raster XYZ tiles. Renaming/extraction alone can't turn vectors into images. |

A Python script can extract **raster MBTiles** using SQLite and write the image files. Standard MBTiles rows use TMS numbering, so use `y_xyz = (2 ** z - 1) - y_tms`; see the [MBTiles specification](https://github.com/mapbox/mbtiles-spec/blob/master/1.3/spec.md). Preserve JPEG/PNG data and check sample images, zoom coverage and attribution. WebP tiles need image conversion; vector PBF needs rendering. This describes raster MBTiles extraction, **not a bundled or device-validated converter command**. The [tested external QGIS workflow](GEOFABRIK_TO_XYZ.md#verification-boundary) instead renders vector data to XYZ directly; no separate system Python installation is required for its GUI/native CMD path.

Do not overwrite the only copy of an existing map set. Prepare a separate output directory on the PC and inspect a few sample tiles before copying it to SD.

## 3. Copy to the SD card

The release ZIP supplies empty map folders, not geographic map data. For the portable SD-root installation, the simplest layout is:

```text
SD card root/
  MeshPDACE.exe
  maps/
    12/
      2205/
        1376.jpg
  MeshPDA-CE/
    logs/
    data/
    backup/
```

Copy the prepared `maps` contents without inserting another `maps/maps` layer. Keep required attribution/license files with the dataset and satisfy any display requirements. Do not add private map tiles to the Git repository or application release ZIP.

The alternative default searched by the application is `\Storage Card\MeshPDA-CE\maps`. SD names differ by PDA; a different path can be selected in the app. There is no need to rename your SD card to match that literal name.

Multiple sets can be stored in named subdirectories such as `maps/region-a/{z}/{x}/{y}.png` and `maps/region-b/{z}/{x}/{y}.jpg`. The app discovers directories with image tiles for the **Map dataset** list; names/regions are not hard-coded. Confirm the detected root with the test below.

## 4. Select and test in the application

These control names and behavior were checked against current source; a screenshot walkthrough can be added separately.

1. Open **SET -> MAPS**.
2. Keep **Map source: OSM tiles - storage** for local image tiles.
3. Tap **EXE** to use `maps` beside the running EXE, or tap **…** beside **Insert / choose from storage** to select your folder.
4. Choose the required detected **Map dataset**, if several sets are present. **Auto / first valid** selects the first detected valid set; inspect it before relying on it.
5. Tap **Test map folder** and read the result.
6. Open **MAP** and navigate to the covered area and a zoom level included in the dataset. A valid folder can still lack the tiles for the currently displayed location/zoom.

The app first searches beside the EXE for valid tiles, then the Storage Card fallback. Explicit selection is useful when more than one dataset or location exists. The selector doesn't download or convert anything.

## If the map is blank

Check the selected folder/dataset, z/x/y layout, 256-pixel JPEG/PNG files, geographic coverage and zoom level. Raw `.mbtiles`, `.osm.pbf` and ZIP files are not directly readable as the map directory. Reversed TMS/XYZ row numbering can place tiles in the wrong location.

Windows Mobile 5 compatibility and a complete new-source conversion/SD/device round trip remain separate validation work. Do not infer that every candidate download is usable merely because its filename contains “map”.

## Zoom, storage and map licensing

Start with a small Z12-Z14 area; use Z8-Z12 for broad overview and Z16-Z17 only for selected detailed areas. The app reads Z1-Z18 and 256-pixel images. Higher zoom roughly quadruples tile count for the same area; it doesn't automatically add missing map features. See [zoom/detail/size recommendations](GEOFABRIK_TO_XYZ.md#5-choose-zoom-levels-and-estimate-size).

Map data isn't covered by the app's GPL grant. For actual map use/sharing, follow the [dataset conditions and optional attribution support](MAP_DATA_SOURCES.md#license-scope-and-optional-attribution-support).
