# Third-party software and licenses

This inventory distinguishes project code, protocol references, bundled assets and build dependencies. It does not relicense third-party work. Preserve the original copyright notices.

Original MeshPDA-CE application and M5 bridge code is licensed under [GPL-3.0-only](LICENSE); see [copyright and scope](COPYRIGHT.md) and [remaining provenance/distribution review](LICENSE_STATUS.md). MeshCore protocol references are MIT. Meshtastic firmware/protobuf reference projects are GPLv3; this repository uses a handwritten codec, not an imported generated protobuf assembly. A reference is not by itself proof of copied code, and adapted material still needs its provenance established and notices preserved.

| Component | Use | License/source |
|---|---|---|
| Noto Emoji, pinned Unicode 13 PNG revision | Embedded pictograms | [Apache-2.0 and provenance](ThirdParty/NotoEmoji/README.md) |
| ZXing.Net 0.16.11 | Optional camera QR decoder DLL | [Apache-2.0 and provenance](ThirdParty/ZXing.Net-0.16.11/README.md) |
| MeshCore | Companion protocol reference; node firmware is a separate project | [MIT](LICENSES/MeshCore-MIT.txt) |
| Meshtastic firmware/protobufs | Protocol/schema reference; review provenance before licensing copied/generated material | [GPLv3 reference text](LICENSES/Meshtastic-protobufs-GPL-3.0.txt) |
| Honeywell DecodeAssembly | Optional vendor scanner integration; SDK DLL is not redistributed here | Vendor terms, not covered by a project license |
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

## ZXing.Net attribution and redistribution

[ZXing.Net](https://github.com/micjahn/ZXing.Net) is the .NET port of [ZXing](https://github.com/zxing/zxing). Copyright 2007 ZXing authors and 2012 ZXing.Net authors. Assembly attribution includes ZXing.Net Development.

The [Apache License 2.0](LICENSES/ZXing.Net-0.16.11-Apache-2.0.txt) allows commercial and private use without license fees. When redistributing the decoder:

- Include the full license text.
- Preserve applicable copyright, patent, trademark and attribution notices in distributed source. Include relevant upstream NOTICE attributions when required by section 4.
- Mark any modified upstream files prominently.

The A116 Stable ZIP adds documentation and updates checksums. The original DLL bytes are unchanged during repackaging. This does not establish how the original binary was built.

## ZXing decoder identities

The archived A116 package retains its historical decoder (SHA-256
`6dbfe6e4e385c0448da5d0481026190ce782e12aceaad73f68c9147f6b9ef0fc`);
its exact binary build provenance remains unverified. Do not apply the candidate's
official-binary verification to that different historical DLL.

The 0.3.116.1, A118 and A119 candidates use `ce3.5/zxing.ce3.5.dll` from
[ZXing.Net v0.16.11.0](https://github.com/micjahn/ZXing.Net/releases/tag/v0.16.11.0),
source revision `fd58f3c4a5d80ccf45ef1237899a65b0ba5b83a0`.
The release archive SHA-256 is
`260890da6c39815f41ea9d8ed5053dfb2bf37d0ba5f4cb9f6a013c0ae0056606`;
the DLL SHA-256 is
`7efcfadfb62068257783dc09f4ecbc34cf2e9da682c816bb51819240ad4c866d`.
Its package carries the Apache-2.0 text, upstream notices and corresponding sources.
See the candidate's build record and [PR #68](https://github.com/Iron-panda666/MeshPDA-CE/pull/68).
