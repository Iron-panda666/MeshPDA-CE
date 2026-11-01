# Portable contact import candidate — 2026-10-26

Tracked by [issue #67](https://github.com/Iron-panda666/MeshPDA-CE/issues/67).
Branch `codex/portable-contact-import` starts at PR #66 head `d09fee9`.
The isolated PDA-only candidate is **0.3.116.1**, based on A116, with **M5 A116 unchanged**.
Local unpublished A117 fixes are not silently included in this candidate. Accepted A116 and
protected A74/A76/A77 packages are unchanged. No device installation, flash or radio test
is part of this implementation.

## Implementation

- `IScanSource` supplies text, with separate error/cancel events and generation-based
  cancellation. Implementations cover focused text/ScanWedge, clipboard, file and optional
  reflection-loaded CameraCaptureDialog. There is no Honeywell assembly reference, vendor
  scanner driver code or vendor DLL in the new build/package.
- The import dialog uses the existing production MeshCore parser. It displays a preview,
  then requires explicit confirmation; editing invalidates the checked snapshot. Validation
  runs again at confirmation and in the existing import path. Image decoding accepts QR
  only. Manual/wedge inputs cannot prove the scanner's original symbology, so validate text.
- An Enter suffix or Check text explicitly completes keyboard input. A 200 ms pause only
  displays a hint: a valid prefix and a slow scanner cannot arm Import automatically. This
  deliberately uses the stricter safe completion rule rather than time alone. Tab is consumed
  in the text field. Native focus/keyboard behavior still needs device testing.
- JPEG/PNG/BMP dimensions and encoded/header limits are checked on the same locked stream
  used for pixel loading. Estimated working memory is `width * height * 16 + 512 KiB`,
  with a configurable 6 MiB default including intermediate buffers. Above-budget files are
  refused before loading pixels. A device-verified reduced JPEG decoder is unavailable;
  no full-size multi-megapixel bitmap is allocated as a precursor to shrinking it.
- Camera capture requests 640x480 where supported and still validates the returned image.
  Failures/missing camera offer file import. Cancellation preserves the draft. Only the
  unique temporary path requested by this app is deleted, never an arbitrary returned file.
- Decode work runs on a background thread, serializes bitmap allocations, suppresses stale
  results, and disposes images. Two bounded attempts use luminance, auto rotation/inversion,
  TryHarder and contrast normalization. Multiple detected codes are refused. Decoder API
  also supports Code 128/39/93, EAN, UPC, ITF, Codabar, Data Matrix, PDF417 and Aztec;
  this does not broaden MeshCore contact acceptance.

## Verification performed

`tools/build_contact_import.ps1` compiles a genuine **Release / .NET Compact Framework 3.5**
target with VS2008 MSBuild and no Honeywell SDK. Assembly inspection verifies Compact
Framework core references, official ZXing identity, and absence of vendor assembly references
or copied DLLs. Candidate builds suppress debug symbols/build-path records.

`tools/check_portable_qr.ps1` passes **166 assertions** on desktop .NET with the actual CF
ZXing DLL and production header/decoder/input/source code. Synthetic cases cover contact QR,
non-contact QR, Code 128/EAN-13 in extended mode and rejection in QR-only mode, JPEG/BMP/PNG,
low contrast, 90-degree rotation, small/blurred images, multiple QR codes, 8-megapixel
preflight rejection, invalid dimensions/truncated files, repeated disposal, cancellation,
chunked input, stale validation and late callbacks after stop/restart/dispose. It invokes the
unchanged parser from the built application; no MainForm, PDA or node is created. Missing
CameraCaptureDialog is tested on the desktop path. Synthetic public keys are fixtures,
not real contact records.

`tools/check_b110.ps1` also passes the existing profile/telemetry/privacy/bridge reply,
position transaction, local/remote cleanup, chat/composer, map, routing/reception/replay,
preferences and bridge-health checks, plus a genuine CF rebuild without a vendor SDK.
Desktop execution is not proof of CE allocation behavior or runtime acceptance.

`tools/package_contact_import.py` validates the EXE/DLL identity, packages only allowlisted
files, creates a separate candidate CAB and portable ZIP, extracts the CAB, and checks
payload bytes, installation paths/counts, ZIP CRC and checksums. GPL/Apache license texts,
upstream notices, exact ZXing provenance, the CF source subset and application corresponding
source are included in both distributions. Source snapshots and their hashes are recorded
in BUILD_RECORD.json. The separate future paired-release builders also copy the decoder
and its notices/source; they are not used to rebuild or publish firmware for this task.

The final candidate SHA-256 is `5de67d75eefe9e5bfdf7e0fa2926bdd709b5c46e17b9ade095f0d733281521f2`,
with source-input commit `9bc8c0fd74c7f3d526c29603e30cc3a6a3cf0a3b`.
All recorded source-input hashes match the nested source ZIP. A fresh extraction of that
ZIP independently rebuilds Release and passes the same 166 checks. Recursive inspection
covers 1,024 ZIP members; all four accepted/protected package hashes still match their
previous checksum entries.

The targeted QR delta is also integrated into the user's local A117 tree. Its existing
dialog-alignment and delivery-test changes, metadata 0.3.117.0, firmware and other unpublished
work are preserved. Genuine CF Release, the same 166 QR checks and 37 A117 transport checks
pass there. A117 is not included in the public candidate or this PR. Nothing was deployed.

## License scope

Original project code remains **GPL-3.0-only**. Current ZXing is **Apache-2.0**, compatible
with GPLv3 ([Apache Software Foundation](https://www.apache.org/licenses/GPL-compatibility.html)).
The official `ce3.5/zxing.ce3.5.dll`, version 0.16.11.0, is byte-matched to its upstream
release; SHA-256 and source revision are in [provenance.json](../../ThirdParty/ZXing.Net-0.16.11/provenance.json).
No standalone upstream NOTICE was found in the checked binary archive or source root;
source copyright headers and an attribution summary are retained. The historical DLL had
a different hash/signing identity; this verification does not relabel historical binaries.
The 2026-10-26 independent upstream recheck records the exact release asset URL, GitHub's
published archive digest, tag commit and extracted-member comparison in
[upstream-release-evidence.json](../../ThirdParty/ZXing.Net-0.16.11/upstream-release-evidence.json).
The DLL checksum is derived from the matched archive member; no reproducible-build claim is made.

Honeywell linking is removed from this candidate. Separately installed ScanWedge is not
redistributed. The independent **Meshtastic provenance**, historical Honeywell-linked A116
and applicable M5/LGPL distribution reviews remain in [LICENSE_STATUS.md](../../LICENSE_STATUS.md).
This record is not a statement that the entire project has received legal clearance.

Historical A116 download links now explicitly state that binary-license review remains open.
The prior candidate ZIP/CAB, A116 and protected baseline bytes are unchanged by this
documentation/packaging-metadata clarification. Future packagers include the additional
upstream evidence file; the existing archives are not rebuilt. Their embedded notices reflect their recorded source
snapshot, which already contains the release/tag, archive/DLL hashes and open review items.

## Device acceptance still required

- Dolphin 6110 ScanWedge: focus, punctuation, Enter suffix, missing suffix, slow/chunked
  scan, long input and a late edit during confirmation; one explicitly confirmed import.
- CameraCaptureDialog on each target PDA: presence, actual resolution, cancel/error paths,
  temporary file cleanup and fall back to file import. hx4700 without a camera uses files/text.
- Real CE low memory, repeated decode/cancel/source switching, UI responsiveness and QVGA/VGA
  layout with the soft keyboard. The synthetic 8MP rejection is not an allocation trace on CE.
- Candidate CAB installation/uninstallation into the separate evaluation folder, preservation
  of existing user data, and contact import with/without an attached MeshCore node as applicable.

Keep #67 open / Waiting for device test until these checks are accepted. No other protocol,
M5 bridge, firmware or node configuration was changed.
