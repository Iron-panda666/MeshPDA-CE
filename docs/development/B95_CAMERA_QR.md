> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B95: Windows Mobile camera QR import

Date: 2026-10-08. B95 is a development candidate. A87 remains the retained working milestone; no public release or GitHub release is created by this change.

## Behavior

- The MeshCore contact import dialog has a source list: **Auto**, **Honeywell scanner**, and **Camera**. Auto attempts to connect the Honeywell DecodeAssembly backend when it was available at build time. If its device decoder cannot connect, Auto opens the Windows Mobile still-camera dialog. Selecting a specific source forces that backend.
- The Honeywell trigger remains scoped to the import dialog. After tapping **Scan QR**, the user holds the Honeywell scan key. A successful scan fills the same text field that manual import uses.
- The Camera option late-binds `Microsoft.WindowsMobile.Forms.CameraCaptureDialog` so desktop builds do not require the device-only Windows Mobile Forms assembly. It requests a still image, reads the dialog's JPEG path, decodes it locally with ZXing.Net, and removes the temporary JPEG after decode. It stores no photo.
- ZXing.Net runs with QR-only decode hints. The result enters the existing MeshCore QR parser and contact import flow; it cannot silently bypass the parser or node key verification.
- If the camera API, camera device, decoder, or image is unavailable, the dialog reports the failure and the manual QR text path remains available.

## Size and memory

- The new `zxing.ce3.5.dll` dependency is 532,480 bytes (about 520 KiB). B95's built 687,616-byte EXE plus the 33,480-byte Honeywell SDK assembly and 532,480-byte ZXing decoder total 1,253,576 bytes. B94's EXE plus Honeywell assembly totalled 717,000 bytes, so the deployed payload grows by 536,576 bytes (about 75%).
- Camera capture temporarily allocates the JPEG bitmap plus decoder working memory. The decoder assembly is loaded only when the app resolves its QR scanner class, but the camera path can still need several megabytes depending on the image resolution. Low-memory PDA camera behavior needs physical acceptance; B95 does not claim that all camera models can decode reliably.
- Auto detects whether the Honeywell decoder connects, then falls back to the camera. It does not pre-enumerate OEM camera capabilities; an absent camera is reported after the native dialog attempt.

## Dependency

The decoder assembly is built for Windows CE / .NET Compact Framework 3.5 from ZXing.Net tag `v0.16.11.0`, commit `fd58f3c4a5d80ccf45ef1237899a65b0ba5b83a0`. Its Apache 2.0 license and build provenance are in [ThirdParty/ZXing.Net-0.16.11](../../ThirdParty/ZXing.Net-0.16.11/README.md).

The Windows Mobile camera dialog is provided by the platform's `Microsoft.WindowsMobile.Forms` assembly. Microsoft's legacy documentation describes still capture as JPEG and the capture dialog's `FileName` result: [CameraCaptureDialog](https://learn.microsoft.com/en-us/previous-versions/ms886405%28v%3Dmsdn.10%29), [mobile imaging overview](https://learn.microsoft.com/en-us/archive/msdn-magazine/2006/december/make-a-mobile-imaging-app-with-the-net-compact-framework-2-0).

## Validation boundary

- Release compile and dependency staging are the software build checks for B95.
- Built Release artifact hashes: `MeshPDACE.exe` 687,616 bytes / SHA-256 `8EC6A0A501909208484A312C3348BC5D44728B31A48BD122B5E68128C4AFAA9F`; `zxing.ce3.5.dll` 532,480 bytes / `6DBFE6E4E385C0448DA5D0481026190CE782E12ACEAAD73F68C9147F6B9EF0FC`; Honeywell DecodeAssembly 33,480 bytes / `5B41BF66276B92E7D2ED0A0E388A45B9F6CF29399399423C8F25EDC68ED7474E`.
- No camera is available on the build PC. Physical acceptance is still required on a Windows Mobile device with a camera: open Camera, capture a MeshCore contact QR, confirm the URI appears in the import field, import and verify public key, then verify the temporary image is removed.
- Also retest Honeywell scanning and manual text import to ensure the new source picker did not change those workflows.
- No M5 or node firmware changes are included.
