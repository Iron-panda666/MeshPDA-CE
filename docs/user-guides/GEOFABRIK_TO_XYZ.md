# Geofabrik to PDA maps: Windows step by step

Do the heavy lifting on the PC and give the PDA finished images. Start with a small area - rendering half a continent is a fairly expensive way to find a missing road label. The steps below cover download, styling, export and copying to the card.

MeshPDA-CE uses standard **raster XYZ tiles**, not a proprietary map format: Web Mercator (EPSG:3857), **256 x 256 pixels**, `zoom/x/y.png` or `.jpg`. Its current zoom range is **1-18**. PBF, vector GeoPackage, vector MBTiles and ZIP archives can't be opened directly by the PDA.

This workflow uses **QGIS on the PC** to turn vectors into styled images. QGIS 3.44.11 and its command-line exporter were exercised for this guide. No QGIS/GDAL/Python dependency is added to Windows Mobile.

```mermaid
flowchart LR
  PBF[Geofabrik .osm.pbf] --> IMPORT[Import to vector GeoPackage]
  GPKG[Geofabrik .gpkg.zip] --> UNZIP[Extract vector GeoPackage]
  IMPORT --> QGIS[QGIS layers and map style]
  UNZIP --> QGIS
  QGIS --> XYZ[256 px raster XYZ tiles]
  XYZ --> SD[SD card map dataset]
  SD --> PDA[SET - MAPS]
```

## 1. Choose a small extract and record its source

Start at [Geofabrik](https://download.geofabrik.de/) and select a region, not the whole planet/continent. The [Central Bohemian region page](https://download.geofabrik.de/europe/czech-republic/stredocesky.html) is an example with both formats; availability varies by region.

| Download | Contents | Next step |
|---|---|---|
| `.gpkg.zip` from Geofabrik | Zipped **vector** GIS layers, already grouped into themes | Extract ZIP; add the `.gpkg` layers to QGIS. Recommended first route. |
| `.osm.pbf` | Raw OSM objects/tags; not image tiles | Convert/import to GeoPackage first, then style in QGIS. |
| Existing raster MBTiles | Already rendered tile images, if the package is actually raster | A different extraction workflow; see [offline map formats](OFFLINE_MAPS.md#2-prepare-the-files-on-a-pc). |

GeoPackage is a container which can hold vectors or raster tiles. **Geofabrik's `.gpkg.zip` export is vector data**; unzipping it doesn't produce images. Renaming a PBF/GPKG to PNG can't convert it.

Record the exact download URL, filename/date, attribution and data license. Use a working folder such as `C:\MeshMaps`; keep input data, QGIS project and exported map in separate directories. Preserve the original input. Do not commit map data to the project repository.

## 2. Install QGIS on Windows

Install [QGIS Desktop](https://qgis.org/download/). This guide was checked with **3.44.11 LTR**; choose the correct paths for your installation. QGIS supplies its own GIS/Python environment. **The GUI and native CMD export below do not require a separate system `py` installation.**

The QGIS installer and map extracts can be large. Keep adequate free space for the input, vector database, raster tiles and backups. Start with one region and a tiny output area before estimating a full pack.

## 3A. Recommended: load a Geofabrik `.gpkg.zip`

1. Extract the ZIP on the PC. Keep any supplied notices.
2. Open QGIS and create a new project.
3. In the Browser panel open the extracted GeoPackage and add the relevant layers. Alternatively use **Layer > Add Layer > Add Vector Layer** and choose the `.gpkg` file.
4. Add useful themes such as land/forest, water, buildings, roads/paths and settlements where provided. Open attribute tables to identify the name/class fields in this particular export.
5. Set the project CRS, using the lower-right CRS control, to **EPSG:3857 - WGS 84 / Pseudo-Mercator**. QGIS can reproject source layers; do not merely relabel their source CRS.
6. Continue to styling below. Loading vectors alone will not reproduce the familiar OpenStreetMap website appearance.

## 3B. Alternative: convert the existing `.osm.pbf`

GDAL recommends importing larger PBF extracts into a GIS database instead of repeatedly reading them interactively. See the [GDAL OSM driver](https://gdal.org/en/stable/drivers/vector/osm.html).

Open **Command Prompt (CMD)**. The following is CMD syntax, not PowerShell. Adjust the input and QGIS paths; choose a new output filename:

```bat
set "QGIS_BIN=C:\Program Files\QGIS 3.44.11\bin"
call "%QGIS_BIN%\o4w_env.bat"
ogr2ogr -f GPKG -progress "C:\MeshMaps\region.gpkg" "C:\MeshMaps\region.osm.pbf"
```

Wait for successful completion. Do not add `-overwrite` to replace your only copy. If a geometry/import error occurs, keep the log and resolve it before treating the database as complete; do not silently skip failed features.

Open `region.gpkg` in QGIS. The GDAL OSM driver exposes geometry-based layers such as points, lines and multipolygons. These are different from Geofabrik's thematic GeoPackage export; fields and ready-made styling rules are not interchangeable. Some OSM tags may be retained in `other_tags` rather than separate columns. Inspect the attributes before choosing filters/labels.

## 4. Make a readable map style

1. Arrange layers: land fills at the bottom, then water, buildings, roads/paths and points/labels. QGIS draws higher layers over lower ones.
2. In **Layer Properties > Symbology**, use contrasting fills/lines and distinguish major roads from minor roads/paths using the available attributes. Keep paths visible against land fills.
3. In **Labels**, select the appropriate name field. Try roughly 9-11 pt labels at 96 DPI as a starting point, then inspect the actual 256-pixel result. Desktop readability isn't PDA acceptance.
4. Set scale-dependent layer/label visibility: overview levels should show settlements and major roads; local levels can add smaller roads, paths, buildings and points of interest. See [QGIS visibility scale controls](https://docs.qgis.org/3.44/en/docs/user_manual/introduction/general_tools.html#visibility-scale-selector).
5. Remove online XYZ/WMS/vector-tile basemaps before offline export. Render from local data. Do not export an area by scraping the public OSM standard tile service.
6. Save the styled project as `C:\MeshMaps\region.qgz`. Preserve its local data files and styles too; `.qgz` is a project, not automatically a self-contained copy of every data source.

Styling is a real step. A default polygon colour and one road layer are only a technical preview, not a finished navigation map. Higher zoom doesn't invent missing roads, contours or elevation data. Geofabrik OSM extracts are not an aerial-imagery or elevation package.

## 5. Choose zoom levels and estimate size

The following are **starting recommendations**, dependent on your chosen style/data. Ground dimensions are approximate at **latitude 50 degrees**, with 256-pixel tiles; they are not a fixed paper scale or GPS accuracy claim.

| Zoom | Approx. metres/pixel | Ground width of one tile | Useful starting purpose |
|---|---:|---:|---|
| 8 | 393 | 101 km | Broad regional overview |
| 10 | 98 | 25 km | Region and main connections |
| 12 | 24.6 | 6.3 km | Local mesh-node overview |
| 14 | 6.1 | 1.57 km | Town/road neighbourhood |
| 15 | 3.1 | 786 m | Streets and smaller roads |
| 16 | 1.54 | 393 m | Local paths/buildings if styled |
| 17 | 0.77 | 197 m | Small detailed area |
| 18 | 0.38 | 98 m | Selected sites only; high file count |

The app uses the same ground-resolution relationship: `metres_per_pixel = 156543.03392 * cos(latitude) / 2^zoom`. A displayed ratio such as 1:25,000 depends on physical display size/DPI; use zoom and the app's scale bar instead of promising one universal ratio.

- **First test:** one small area at Z12-Z14.
- **Reusable base pack:** Z8-Z12 for broad coverage.
- **Regional detail:** Z13-Z15 only where useful.
- **Detailed sites/corridors:** Z16-Z17; add Z18 only for a very small area.

For the same area, another zoom level needs roughly **four times as many tiles**. For example, a square about 20 x 20 km at this latitude needs roughly 2,600-2,800 tiles at Z16, 10,400-10,700 at Z17 and 41,600-42,100 at Z18, depending on grid alignment. At an assumed 20 KiB/tile, Z17 alone is about 203-209 MiB and Z18 about 813-822 MiB **before filesystem overhead**. Actual image sizes vary; these are estimates, not measured sizes of the user's map set. FAT/exFAT allocation units and many small files can increase storage and copying time.

Keep each output tile at **256 x 256**, including on the VGA hx4700. Do not use 512-pixel exports as a substitute for higher zoom.

Compressed image size mainly affects card storage and loading time. Decoded image memory depends on pixel count: a 256-pixel square at 32 bits/pixel is 256 KiB, while 512 x 512 requires four times as much. The current app caps its tile cache at 18 images; a 32-bit pixel-only estimate is 4.5 MiB before other graphics/OS overhead. Actual CF pixel formats and runtime memory must be checked on the PDA.

## 6A. Export in QGIS Desktop

1. Zoom to a small test area and save the project.
2. Open **Processing > Toolbox**, search **Generate XYZ tiles (Directory)** (`native:tilesxyzdirectory`).
3. For **Extent**, select **Use map canvas extent** or draw the intended area. Avoid using the entire region by accident.
4. Set minimum/maximum zoom, initially **12 / 14**.
5. Use **256 / 256** tile width/height, **96 DPI**, antialiasing on, metatile size **2** initially (4 is also available on a suitably equipped PC).
6. Choose **PNG** first, with an opaque light background. JPG at quality around **85** can save space but can soften map text/line edges. Check its appearance before creating a large pack.
7. Leave **Use inverted tile Y axis (TMS conventions)** **off**. The PDA needs **XYZ**, not TMS.
8. Choose a new output folder such as `C:\MeshMaps\xyz\region-z12-14`. Run and inspect the result. Leave the optional HTML output unset; an HTML attribution field alone would not add credit to the PDA display.

Expected result: numeric zoom directories containing numeric X directories and numeric Y PNG/JPG files. The [official algorithm documentation](https://docs.qgis.org/3.44/en/docs/user_manual/processing_algs/qgis/rastertools.html#generate-xyz-tiles-directory) describes the controls.

## 6B. Repeat the export from CMD

Use the saved local styled project. Substitute **your** export extent; do not copy the synthetic verification extent as your map area. The order is **west,east,south,north** for geographic bounds, followed by `[EPSG:4326]`. Do not confuse it with west,south,east,north.

```bat
set "QGIS_BIN=C:\Program Files\QGIS 3.44.11\bin"
call "%QGIS_BIN%\qgis_process-qgis-ltr.bat" --no-python --skip-loading-plugins run native:tilesxyzdirectory --PROJECT_PATH="C:\MeshMaps\region.qgz" -- "EXTENT=WEST,EAST,SOUTH,NORTH [EPSG:4326]" ZOOM_MIN=12 ZOOM_MAX=14 DPI=96 TILE_WIDTH=256 TILE_HEIGHT=256 TILE_FORMAT=0 TMS_CONVENTION=false METATILESIZE=2 ANTIALIAS=true BACKGROUND_COLOR=white HTML_OSM=false "OUTPUT_DIRECTORY=C:\MeshMaps\xyz\region-z12-14"
```

Replace `WEST,EAST,SOUTH,NORTH` with decimal-dot numbers. QGIS's extent selector offers a safer GUI alternative when uncertain about coordinates/CRS. Verify every source layer is local and still visible. `--no-python` uses the native exporter without loading Python; `--skip-loading-plugins` avoids user plugins. Neither flag can make a project with online data offline automatically.

For help on the installed version:

```bat
call "%QGIS_BIN%\qgis_process-qgis-ltr.bat" help native:tilesxyzdirectory
```

This is the native QGIS CLI, not a newly shipped MeshPDA converter. See [QGIS command-line processing](https://docs.qgis.org/3.44/en/docs/user_manual/processing/standalone.html).

### Optional: QGIS Python Console

If you prefer Python, open **Plugins > Python Console** in QGIS with the styled project loaded. Use QGIS's included Python, not an unrelated system `py` environment:

```python
import processing
processing.run("native:tilesxyzdirectory", {
    "EXTENT": "WEST,EAST,SOUTH,NORTH [EPSG:4326]",
    "ZOOM_MIN": 12, "ZOOM_MAX": 14,
    "DPI": 96, "TILE_WIDTH": 256, "TILE_HEIGHT": 256,
    "TILE_FORMAT": 0, "TMS_CONVENTION": False,
    "METATILESIZE": 2, "ANTIALIAS": True,
    "BACKGROUND_COLOR": "white", "HTML_OSM": False,
    "OUTPUT_DIRECTORY": "C:/MeshMaps/xyz/region-z12-14"
})
```

The CMD route was exercised. GUI controls were checked against installed algorithm help and documentation; a manual GUI walkthrough was not performed. This equivalent console example uses the same parameters but was not separately executed and isn't a reconstruction of the user's historical script.

## 7. Record attribution and copy to the PDA

Keep `ATTRIBUTION.txt` beside the numbered zoom directories. For OSM-derived data, a starting record is:

```text
Data: (c) OpenStreetMap contributors
Data license: Open Database License (ODbL) 1.0
https://www.openstreetmap.org/copyright
https://opendatacommons.org/licenses/odbl/1-0/
Source: [exact Geofabrik extract URL and download date]
Rendering/style: [author, origin and applicable terms]
Additional data/fonts/symbols: [source and applicable terms, if used]
```

This file records provenance; it doesn't alone satisfy every public map-display requirement. Read [map-use licensing and optional attribution support](MAP_DATA_SOURCES.md#license-scope-and-optional-attribution-support).

Copy the dataset as `maps/region-z12-14/{z}/{x}/{y}.png`, preserving existing map sets. In **SET -> MAPS**, select **OSM tiles - storage**, choose the dataset, then **Test map folder**. Open MAP at a covered location and an exported zoom. A valid directory can still show a blank map outside its area/zoom.

## Verification boundary

On 2026-10-26, QGIS 3.44.11/GDAL converted a tiny **synthetic OSM XML** fixture to GeoPackage, loaded three styled local layers from a saved project, and exported Z12/Z13 through the actual CMD command. Both output files were 256 x 256 PNGs with non-uniform rendered content and XYZ numbering. A second actual CMD export at JPG quality 85 produced two valid non-uniform 256 x 256 JPEG tiles too. No real map tiles are committed. A full Geofabrik-region render, cartographic completeness, font readability and a new PDA/SD runtime round trip remain unverified. This doesn't identify how an older map pack was originally built.
