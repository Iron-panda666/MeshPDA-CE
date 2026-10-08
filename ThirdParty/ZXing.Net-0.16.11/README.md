# ZXing.Net for MeshPDA-CE

MeshPDA-CE uses the `zxing.ce3.5.dll` Windows CE / .NET Compact Framework 3.5 build to decode camera-captured QR images.

- Upstream project: [ZXing.Net](https://github.com/micjahn/ZXing.Net)
- Source tag: `v0.16.11.0`
- Source commit: `fd58f3c4a5d80ccf45ef1237899a65b0ba5b83a0`
- Upstream license: Apache License 2.0, included as `LICENSE.txt`
- This directory contains the redistributable decoder assembly. It does not contain upstream source or signing keys.

The assembly was built from the upstream `Source/lib/zxing.ce3.5.csproj` using .NET Framework 3.5 MSBuild:

```powershell
MSBuild.exe Source/lib/zxing.ce3.5.csproj /t:Rebuild /p:Configuration=Release /v:minimal
```

The output is `Build/Release/ce3.5/zxing.ce3.5.dll`. MeshPDA-CE only enables `BarcodeFormat.QR_CODE`; the assembly is not used by the Honeywell scanner path.

## Deployed dependency

- File: `zxing.ce3.5.dll`
- Size: 532,480 bytes
- SHA-256: `6DBFE6E4E385C0448DA5D0481026190CE782E12ACEAAD73F68C9147F6B9EF0FC`
