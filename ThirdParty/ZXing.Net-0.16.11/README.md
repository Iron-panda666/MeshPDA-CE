# ZXing.Net for MeshPDA-CE

The portable contact-import candidate uses the **unmodified official** `ce3.5/zxing.ce3.5.dll` from [ZXing.Net v0.16.11.0](https://github.com/micjahn/ZXing.Net/releases/tag/v0.16.11.0). This is a Windows CE / .NET Compact Framework 3.5 assembly, not a modern .NET Standard package.

| Item | Verified value |
|---|---|
| Assembly/version | `zxing.ce3.5`, `0.16.11.0` |
| DLL bytes | 532,992 |
| DLL SHA-256 | `7efcfadfb62068257783dc09f4ecbc34cf2e9da682c816bb51819240ad4c866d` |
| PublicKeyToken | `4e88037ac681fe60` |
| Official ZIP SHA-256 | `260890da6c39815f41ea9d8ed5053dfb2bf37d0ba5f4cb9f6a013c0ae0056606` |
| Source revision | `fd58f3c4a5d80ccf45ef1237899a65b0ba5b83a0` |
| License | Apache-2.0, original upstream `COPYING` retained as [LICENSE.txt](LICENSE.txt) |

The official ZIP digest was checked against GitHub release-asset metadata and the DLL compared byte for byte. See [provenance.json](provenance.json). Source headers retain **ZXing authors** and **ZXing.Net authors**; assembly metadata names **ZXing.Net Development** and `Copyright © 2012`. The .NET port derives from the [original ZXing project](https://github.com/zxing/zxing); preserve original notices rather than replacing them with the application author's name.

Independent upstream recheck (2026-10-26): [download asset `ZXing.Net.0.16.11.0.zip`](https://github.com/micjahn/ZXing.Net/releases/download/v0.16.11.0/ZXing.Net.0.16.11.0.zip), [GitHub asset metadata / published SHA-256](https://api.github.com/repos/micjahn/ZXing.Net/releases/assets/308945978), and [tag reference](https://api.github.com/repos/micjahn/ZXing.Net/git/ref/tags/v0.16.11.0). The published archive digest matches the downloaded ZIP; extracting `ce3.5/zxing.ce3.5.dll` gives exactly the repository bytes and DLL hash above. The DLL hash is computed from that extracted member; it is not a separately published upstream DLL checksum. See the machine-readable [verification evidence](upstream-release-evidence.json). This is release-asset verification, not a claim of bit-for-bit reproducible compilation.

No standalone NOTICE was found in the checked official binary ZIP or corresponding source root. Apache's conditional NOTICE requirement still applies if a future input includes one. The checked license text matches the previous included Apache text after newline normalization.

`ZXing.Net-0.16.11-CF-source.zip` contains the unchanged `Source/lib/` files from that exact revision, COPYING, the upstream README and rebuild instructions. Demo images, unrelated build outputs and signing keys are omitted. Build using VS2008/CF 3.5 with `/p:SignAssembly=false`; rebuilding changes signing identity and requires the application's references to be rebuilt. The source ZIP hash is recorded in provenance.json. New candidate distributions carry these corresponding sources, attribution and license in ZIP/CAB materials.

## Historical A116 boundary

Earlier A116 packages contain a different, locally built/signed DLL: 532,480 bytes, SHA-256 `6dbfe6e4e385c0448da5d0481026190ce782e12aceaad73f68c9147f6b9ef0fc`, token `830ae994e36ac27d`. Its exact rebuild/signing provenance was not established by comparing version names. Those accepted historical binaries and packages remain unchanged; the verified official-binary statement above applies to the new candidate only.
