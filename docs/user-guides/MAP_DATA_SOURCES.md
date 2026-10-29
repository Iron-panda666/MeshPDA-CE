# Map data sources and licensing

Choose the map source before choosing a conversion command. A download may contain vectors, rendered images or both, and its own terms still apply. The table below tells you what needs rendering and where to check the conditions.

Geofabrik regional formats, OSM licensing/tile policy and the external QGIS workflow were rechecked on 2026-10-26. Other provider entries remain alternatives whose current package-specific terms must be checked. They are starting points, not a legal guarantee. Before downloading or distributing a map, check the current license for the exact dataset, file format, geographic extract, attribution and intended use.

## Candidate sources

| Source | What it provides | MeshPDA-CE Map Prep compatibility | License notes |
|---|---|---|---|
| [Geofabrik OpenStreetMap extracts](https://download.geofabrik.de/) | Regional `.osm.pbf` and, where offered, vector `.gpkg.zip` GIS exports | Not directly readable on PDA. The [QGIS guide](GEOFABRIK_TO_XYZ.md) covers external styling/rendering to raster XYZ. | Extract pages identify OpenStreetMap contributors and ODbL 1.0. Preserve attribution and follow ODbL requirements for derivative databases. |
| [OpenMapTiles downloads and docs](https://openmaptiles.org/) | Downloadable OSM-derived vector tiles and tools/schema for rendering tiles | Vector tiles are not the raster XYZ/TMS format MeshPDA-CE currently reads. They require compatible rendering/export. | Check the specific dataset package and schema terms. OSM attribution and the OpenMapTiles attribution/license may both apply. |
| [MapTiler data downloads](https://www.maptiler.com/on-prem-datasets/planet/) | Downloadable regional/planet datasets in vector/raster tile and GIS formats, depending on dataset | Potentially compatible when a licensed download is raster MBTiles or raster XYZ/TMS. Vector packages need rendering. | Terms vary by product and plan. Offline/self-hosted rights, usage limits and attribution must be checked for the exact download; some data is commercial. |

## Do not use the public OSM standard tile server for offline packs

The standard raster tiles at `tile.openstreetmap.org` are for interactive viewing under the [OSMF Tile Usage Policy](https://operations.osmfoundation.org/policies/tiles/). Its policy prohibits prefetching/bulk downloading and offline archives. The application must not fetch a region or zoom range from that server to create an offline pack.

OpenStreetMap map data is available under the [ODbL](https://www.openstreetmap.org/copyright), but this doesn't grant permission to bulk-download OSM Foundation's rendered tile service. Data rights and tile-service terms are separate.

## License scope and optional attribution support

**Repository scope:** MeshPDA-CE is a generic viewer for user-provided tiles. This repository and the application downloads contain no map datasets. A preparation tutorial and provider links do not, by themselves, require an OSM data-licence display inside the viewer or apply ODbL to its source code. Users can choose other lawful map sources. The conditions below concern actual use/distribution of a selected dataset, not the release of this dataset-free application.

The application license **GPL-3.0-only doesn't relicense map data**. Choosing a different conversion command doesn't remove source obligations. Identify the exact data, rendering style, fonts/symbols and any additional layers used.

- Geofabrik OSM extracts use **ODbL 1.0**. Keep OpenStreetMap contributor credit, the source and the licence link. Public use of a derivative database, including a map produced from it, can require share-alike and corresponding database/alteration access; rendered images are a different category of output, not automatically application GPL code. See the [ODbL text, especially 4.2-4.6](https://opendatacommons.org/licenses/odbl/1-0/).
- For a publicly used browsable OSM map, display credit and make licence information accessible as described in the [OSMF attribution guidelines](https://osmfoundation.org/wiki/Licence/Attribution_Guidelines#Interactive_maps). Internal/private use is treated separately in that guidance. An `ATTRIBUTION.txt` record alone isn't a substitute for required public-display credit.
- QGIS/GDAL are PC preparation software, installed separately rather than bundled into the PDA. Their software licences do not replace the data/style terms. Check the chosen style and extra sources too; do not assume that every provider's offline download is free or redistributable.

**Optional convenience feature:** [issue #76](https://github.com/Iron-panda666/MeshPDA-CE/issues/76) proposes displaying user-supplied dataset credits/licence links. It isn't a mandatory fix or a compliance blocker for releasing the generic viewer without map data. No native UI implementation is started here. Attribution for publicly used OSM maps doesn't mean displaying the entire ODbL licence text in the map view. Keep appropriate source records and satisfy the chosen dataset's requirements when actually using/sharing it; the guide doesn't certify a user's map pack.

## Planned Map Prep behavior

The following retains the proposed PC tool scope, not implemented controls. Historical issue #2 is closed; the current repository doesn't ship that bilingual GUI. The new guide uses external QGIS rather than claiming a built-in converter. For the current PDA folder picker and SD workflow, see [Preparing offline maps](OFFLINE_MAPS.md).

- Provide a **Map data sources & licenses** help panel with links to provider pages and their current terms.
- Show input-format compatibility before opening a download link: `raster MBTiles / XYZ / TMS` is the initial supported path; `.osm.pbf` and vector MBTiles are marked **not supported yet** unless a future renderer is added.
- Never scrape, bulk-download, or prefetch public tile servers from MeshPDA Map Prep.
- Store the provider name, dataset URL, license/attribution note and a user-entered download date in an optional export report. Do not claim that the app has legally certified a user's use.
- Include the Map Prep interface in English and Czech. Keep this guide and developer documentation in English; `NAVRH-CZ.md` is the maintained Czech-language planning exception.
