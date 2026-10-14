# Historical release identity audit

2026-10-14. Git/package evidence is recorded without inventing source tags, binary identity or device acceptance. Actual archives and internal records are not republished.

## A16–A18

The retained Git object history contains three named portable ZIPs first added in commit `27fa449b4e34285e69d5bf3b93628356b1619914` ("Add MeshCore hashtag channel release"). They can be inspected from Git even though they are no longer current package files.

| Package label and filename | EXE assembly version | ZIP SHA256 |
|---|---|---|
| A16 — `MeshPDA-CE-Ver-03-A16-NT-BLE-LiveSync-Portable.zip` | **0.3.15.0** | `767dcdfc1f5d719075860dedeebf713f909405e15efc80437fdeb953043b8091` |
| A17 — `MeshPDA-CE-Ver-03-A17-MeshCoreMsgRoute-Portable.zip` | **0.3.15.0** | `df4e458f8f26273cb74e02b3b3673a39abd3a0daea05024fbc04c4fbbea2a602` |
| A18 — `MeshPDA-CE-Ver-03-A18-MeshCoreHashtagChannels-Portable.zip` | **0.3.18.0** | `e5cbb67541576d76ad5126b23cc831e1812be7316e71d6581261db0aa265f3d2` |

The filename describes the package's intended topic; it does not verify every contained feature. In particular, A16/A17 labels and their embedded EXE metadata differ. An exact source-to-binary mapping for those two builds is not reconstructed. Do not create retrospective validated release tags from the filename alone.

| Extracted application | EXE SHA256 |
|---|---|
| A16 | `0e29aa60cb23cd2a2585cbce381d730ad78b25be38e845b82bab5417f0a6a06b` |
| A17 | `db22c191a6e2c896ff3bd2d58231df7fda04f5e19467e8211349c364cd1bd52f` |
| A18 | `2b1373f81e8ad1cdef0563fac3d8aa014836214688b676fedb1185c53ec0ff0b` |

The changelog in the first archive-add commit still begins with A15; it is not independent proof of A16/A17 implementation identity. A18 source metadata is present in that commit. Later retained tags include A78/A79/A82/A87 and B88, but no A16/A17/A18 tag was found in the inspected refs.

## A53

No A53 package path, retained tag or matching `A53` / `0.3.53.0` / `0,3,53,0` application-metadata change was found in the inspected refs. Its identity and changes remain **unknown**. This does not prove the build was never used; it means the available repository evidence is insufficient.

## Current reference

Main at the start of this work is `be134e88abf8aafd59f3a5b681f062f0b3bf66ce`, the user-confirmed A116 reference. B117 is prepared separately and locally. A116 promotion is not a new downloadable release/tag, and this audit creates none.

Preserve protected BT A74 and WiFi A76/A77 artifacts and source snapshots. Archive retention, source identity, successful compilation, physical installation and feature-specific acceptance are separate facts.
