# Map data sources and licensing

Provider landing pages and the OSM standard tile policy were rechecked on 2026-10-10. They are starting points, not a legal guarantee. Before downloading or distributing a map, check the current license for the exact dataset, file format, geographic extract, attribution and intended use.

## Candidate sources

| Source | What it provides | MeshPDA-CE Map Prep compatibility | License notes |
|---|---|---|---|
| [Geofabrik OpenStreetMap extracts](https://download.geofabrik.de/) | Regional OpenStreetMap data, commonly `.osm.pbf`, plus selected GIS exports | Not directly usable by MeshPDA-CE. Requires a separate vector-to-raster rendering step; future support only. | Extract pages identify OpenStreetMap contributors and ODbL 1.0. Preserve attribution and follow ODbL requirements for derivative databases. |
| [OpenMapTiles downloads and docs](https://openmaptiles.org/) | Downloadable OSM-derived vector tiles and tools/schema for rendering tiles | Vector tiles are not the raster XYZ/TMS format MeshPDA-CE currently reads. They require compatible rendering/export. | Check the specific dataset package and schema terms. OSM attribution and the OpenMapTiles attribution/license may both apply. |
| [MapTiler data downloads](https://www.maptiler.com/on-prem-datasets/planet/) | Downloadable regional/planet datasets in vector/raster tile and GIS formats, depending on dataset | Potentially compatible when a licensed download is raster MBTiles or raster XYZ/TMS. Vector packages need rendering. | Terms vary by product and plan. Offline/self-hosted rights, usage limits and attribution must be checked for the exact download; some data is commercial. |

## Do not use the public OSM standard tile server for offline packs

The standard raster tiles at `tile.openstreetmap.org` are for interactive viewing under the [OSMF Tile Usage Policy](https://operations.osmfoundation.org/policies/tiles/). Its policy prohibits prefetching/bulk downloading and offline archives. The application must not fetch a region or zoom range from that server to create an offline pack.

OpenStreetMap map data is available under the [ODbL](https://www.openstreetmap.org/copyright), but this does not grant permission to bulk-download OSM Foundation's rendered tile service. Data rights and tile-service terms are separate.

## Planned Map Prep behavior

The following describes the proposed PC tool, not implemented controls. For the current PDA folder picker and SD workflow, see [Preparing offline maps](OFFLINE_MAPS.md).

- Provide a **Map data sources & licenses** help panel with links to provider pages and their current terms.
- Show input-format compatibility before opening a download link: `raster MBTiles / XYZ / TMS` is the initial supported path; `.osm.pbf` and vector MBTiles are marked **not supported yet** unless a future renderer is added.
- Never scrape, bulk-download, or prefetch public tile servers from MeshPDA Map Prep.
- Store the provider name, dataset URL, license/attribution note and a user-entered download date in an optional export report. Do not claim that the app has legally certified a user's use.
- Include the Map Prep interface in English and Czech. Keep this guide and developer documentation in English; `NAVRH-CZ.md` is the maintained Czech-language planning exception.
