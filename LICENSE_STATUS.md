# Distribution review, 2026-12-14

## Release channels

| Version | Status | Evidence |
| --- | --- | --- |
| **A116** | **Stable** | Last confirmed PDA and M5 pair. New builds need separate testing. |
| **A119** | **Experimental** | M5 route switching tested. Full PDA sync and radio delivery pending. |

Active development of the functional C# edition is paused while work moves to C++ for tighter memory use and more control over rendering on older handhelds. The successor remains private until functional.

## Source distribution

Use fresh source snapshots without Git history, private issues, archived downloads or screenshots. Original work is GPL-3.0-only. Preserve LICENSE, COPYRIGHT.md, LICENSES, THIRD_PARTY_NOTICES.md and nested notices. No vendor SDK, runtime, node firmware, maps or compiled releases are offered here.

The handwritten C# codec and reader were present early in the repository. No generated Meshtastic assembly is required. Credit the [Meshtastic schema](https://github.com/meshtastic/protobufs), [firmware](https://github.com/meshtastic/firmware) and [MeshCore companion](https://github.com/meshcore-dev/MeshCore) as protocol references. Repository history cannot establish whether earlier code was adapted outside Git. Before public release the author should confirm the origin of the codec and original artwork and supply any missing notices. Preserve the Noto Emoji attribution and Apache license.

## Internal archive findings

| Archive | SHA-256 | Source revision |
| --- | --- | --- |
| A116 Working | 76a4c6045c0384b76950a155e730b6de78c2308b84814a5998500d5eface1e03 | 307c9896775ea76a127c369004b84672de1f94ac |
| A119 Candidate | 66409e9ac6fb0c736139c1853e5482b985da238bddc05652c6c2676219cc5faa | bbc1cfb0b4dcaae693738a868314cf3d730710c5 |

The embedded application and bridge .cs, .csproj, .cpp, .h, .ini and .py files were compared with the listed revisions ignoring CRLF differences. Archive CRC checks passed. This does not establish reproducibility of compiled files.

Both top-level EXEs reference mscorlib, System, System.Drawing, System.Windows.Forms and zxing.ce3.5. Neither lists Honeywell DecodeAssembly as a direct assembly reference. A116 can enable it when the SDK is installed. No claim is made about dynamic loading, CAB contents or vendor redistribution rights. Use an SDK-free build.

A116's original ZXing DLL has unverified build provenance. A119 matches the pinned official DLL and includes decoder sources. See THIRD_PARTY_NOTICES.md for both hashes. Keep the historical A116 DLL private. Rebuilding with the official DLL requires new hardware testing.

## Binary distribution on hold

Both archives include modified Arduino-ESP32 library source (633 and 634 archive entries respectively), application source and build configuration. Neither archive by itself demonstrates a complete tested relink with replacement libraries. Verify the precise M5Unified, M5GFX, ESP-IDF and toolchain inputs, their notices and any required source, then rebuild and relink with a changed library before offering firmware. Source may suffice for relinking. Absence of object files alone does not determine compliance.

For new binaries provide matching build scripts, corresponding source and notices alongside downloads. Check [GPLv3 sections 4-6](https://www.gnu.org/licenses/gpl-3.0.html), [LGPL 2.1 section 6](https://www.gnu.org/licenses/old-licenses/lgpl-2.1.html) and [Apache 2.0 section 4](https://www.apache.org/licenses/LICENSE-2.0). Historical files, other versions and private repository history are outside this source release.
