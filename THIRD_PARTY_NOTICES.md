# Third-party software and licenses

This inventory distinguishes project code, protocol references, bundled assets and build dependencies. It does not relicense third-party work. Preserve the original copyright notices.

Original MeshPDA-CE application and M5 bridge code is licensed under [GPL-3.0-only](LICENSE); see [copyright and scope](COPYRIGHT.md) and [remaining provenance/distribution review](LICENSE_STATUS.md). MeshCore protocol references are MIT. Meshtastic firmware/protobuf reference projects are GPLv3; this repository uses a handwritten codec, not an imported generated protobuf assembly. A reference is not by itself proof of copied code; the selected original-code GPL grant does not establish the exact provenance or remove upstream attribution obligations.

| Component | Use | License/source |
|---|---|---|
| Noto Emoji, pinned Unicode 13 PNG revision | Embedded pictograms | [Apache-2.0 and provenance](ThirdParty/NotoEmoji/README.md) |
| ZXing.Net 0.16.11 | Official CF 3.5 image decoder in the portable import candidate; historical A116 uses a different DLL | [Apache-2.0 and provenance](ThirdParty/ZXing.Net-0.16.11/README.md) |
| MeshCore | Companion protocol reference; node firmware is a separate project | [MIT](LICENSES/MeshCore-MIT.txt) |
| Meshtastic firmware/protobufs | Protocol/schema reference; review provenance before licensing copied/generated material | [GPLv3 reference text](LICENSES/Meshtastic-protobufs-GPL-3.0.txt) |
| Honeywell DecodeAssembly | Removed from the portable import candidate; historical A116 references the vendor assembly. ScanWedge runs separately and is not redistributed | Vendor terms, not covered by a project license |
| Microsoft .NET CF / Windows Mobile | Required platform/runtime | Vendor terms; do not copy SDK/runtime files without redistribution rights |

## Firmware dependencies

Arduino-ESP32 2.0.17 has LGPL-2.1 terms; ESP-IDF 4.4.7 has Apache-2.0 terms and additional component notices. Firmware distribution must account for library modifications and applicable source/relink requirements. M5/other library notices do not replace those requirements. Fonts can carry separate license exceptions; see nested notices.

The A116 source pins M5Unified 0.2.18 and M5GFX commit ad9b814264d4e2000e9f30070002310bbccaffc9 (0.2.25). The table records the current installed build environment; a newer extra M5GFX directory is not evidence that A116 used that version. Optional sensor/display libraries may not be linked into a particular board image. Versions must be tied to the build record for a release.

| Library | Installed version | Reported license | Notice files |
|---|---|---|---|
| M5GFX | 0.2.31 | see included notice/source headers | [notice](LICENSES/dependencies/M5GFX/LICENSE), [notice](LICENSES/dependencies/M5GFX/src/lgfx/Fonts/GFXFF/license.txt) |
| M5GFX@src-5cf58dae3512aca22c07ee4869d5ba85 | 0.2.25 | see included notice/source headers | [notice](LICENSES/dependencies/M5GFX-src-5cf58dae3512aca22c07ee4869d5ba85/LICENSE), [notice](LICENSES/dependencies/M5GFX-src-5cf58dae3512aca22c07ee4869d5ba85/src/lgfx/Fonts/GFXFF/license.txt) |
| M5Unified | 0.2.18 | see included notice/source headers | [notice](LICENSES/dependencies/M5Unified/LICENSE) |

## Packaging and sources

Ship this inventory and LICENSES with binary downloads. Preserve upstream NOTICE requirements and modified-library notices. Source dependencies must remain obtainable at the precise referenced revisions. Retained historic binaries may contain build-environment paths; rebuilding changes their hashes and requires separate verification. Project badges and an INFO label are not substitutes for a license grant. Logos, trademarks and map tiles have separate rights.

Original license sources:

- [MeshCore-MIT.txt](https://raw.githubusercontent.com/meshcore-dev/MeshCore/a366955cb2f67b8e6842d4f00d2b6a554dddd88a/license.txt)
- [Meshtastic-firmware-GPL-3.0.txt](https://raw.githubusercontent.com/meshtastic/firmware/6d41e279f1f51bd59f687b9d441c1bf47b1594fc/LICENSE)
- [Meshtastic-protobufs-GPL-3.0.txt](https://raw.githubusercontent.com/meshtastic/protobufs/master/LICENSE)
- [Arduino-ESP32-2.0.17-LGPL-2.1.md](https://raw.githubusercontent.com/espressif/arduino-esp32/2.0.17/LICENSE.md)
- [ESP-IDF-4.4.7-Apache-2.0.txt](https://raw.githubusercontent.com/espressif/esp-idf/v4.4.7/LICENSE)
- [NimBLE-Arduino-1.4.3-Apache-2.0.txt](https://raw.githubusercontent.com/h2zero/NimBLE-Arduino/1.4.3/LICENSE)

## PDF document fonts

The rebuilt guides embed Bitstream Vera fonts from ReportLab. The original font notice is included in [LICENSES/Bitstream-Vera.txt](LICENSES/Bitstream-Vera.txt). This is separate from the application and firmware licenses.
