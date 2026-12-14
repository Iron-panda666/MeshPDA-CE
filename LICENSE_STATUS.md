# License status

## Selected project license

The maintainer selected **GNU GPL version 3 only (`GPL-3.0-only`)** on 2026-10-25 for original MeshPDA-CE application code, M5 bridge code and project-authored tools/documentation. See [LICENSE](LICENSE) for the unmodified license text and [COPYRIGHT.md](COPYRIGHT.md) for the grant and scope. The project-license decision is no longer pending. No blanket MIT grant is made.

Third-party source, assets and libraries retain their own licenses and attribution. See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) and LICENSES. This decision does not relicense Microsoft or Honeywell SDK/runtime components, supplied artwork, trademarks or map data.

## Provenance and binary-distribution review still open

- **Meshtastic:** the repository contains a handwritten `MeshtasticCodec.cs` and `ProtoReader.cs`, rather than a bundled generated protobuf assembly. That observation is not proof of independent authorship. The exact origin of adapted implementation/schema material remains to be established and credited. GPLv3 was selected for original code; it does not waive upstream notices or fix missing attribution. Interoperating with a protocol alone does not establish that GPL applies.
- **Current portable import candidate:** the PDA source/build no longer references Honeywell DecodeAssembly; ScanWedge is an independent user-installed system utility and is not bundled. The new ZXing CF DLL is byte-matched to its official release with recorded hashes, corresponding sources and Apache-2.0 attribution. These two current-build facts are verified; actual device behavior and other license obligations remain separate.
- **Historical Honeywell builds:** A116's accepted EXE was built with optional Honeywell DecodeAssembly support. The proprietary DLL is not bundled. Compatibility of this linked combination with GPLv3 has not been established; absence of the DLL from the package does not settle it. No linking exception or vendor redistribution permission is asserted. Do not describe the historical Honeywell binary or new SDK-enabled distributions as GPL-compliance-cleared until this review is resolved. The generic build avoids this optional dependency but requires separate device validation.
- **M5/Arduino:** preserve exact dependency revisions, modified library sources and the source/object/build materials needed to meet applicable LGPL relinking requirements. The selected project license does not replace these obligations.
- **Historical packages:** runtime bytes and protected rollback archives remain unchanged. A license added today is not evidence that earlier packages or build records were complete.

The current license grant and the remaining provenance/distribution review are separate facts. No physical-device acceptance or new release approval is implied by this documentation change.

## User-provided map data

The repository and application downloads contain no map datasets. The viewer accepts user-supplied image tiles; the map-preparation tutorial and provider links do not themselves require an OSM licence display in the application or apply ODbL to its code. Users may choose other lawful sources.

Actual dataset use/distribution can have separate data/style and attribution requirements; see [map-data scope](docs/user-guides/MAP_DATA_SOURCES.md#license-scope-and-optional-attribution-support). [Issue #76](https://github.com/Iron-panda666/MeshPDA-CE/issues/76) is an optional feature to help show user-provided credits, not an established legal defect or a release prerequisite for the dataset-free viewer. No blanket clearance of a user's chosen maps is asserted.

## Prepared downloads and future packaging

The A116 documentation repack includes its recorded historical source revision,
reconstructed modified Arduino library sources, build records and notices. Its accepted
runtime bytes remain unchanged. This does not close the Honeywell-linked binary or LGPL
distribution review above.

The separate portable contact-import candidate contains an SDK-free PDA build and the
official ZXing.Net CF DLL. Its implementation and packaging-tool changes remain in
[PR #68](https://github.com/Iron-panda666/MeshPDA-CE/pull/68), with PDA acceptance pending.
Main retains A116 native source until the feature PR is merged. The separately labeled A118 and A119 candidates each include the complete local A117 changes and SDK-free import; it does not close the independent reviews above.
Future binary packages must include the corresponding application/modified-dependency
sources, build materials, license texts and notices; a documentation badge is insufficient.
