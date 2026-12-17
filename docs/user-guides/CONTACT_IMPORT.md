# Contact import: text, ScanWedge, images and camera

> [!WARNING]
> **MeshCore contact QR scanning is experimental.** Built-in scanners and cameras vary by PDA/MDA model and driver. Scanning may fail or be unavailable on your device. If that happens, paste the contact text instead.

The import button lives in SET, not on the contact-list page. Select MeshCore, open SET -> CONTACTS and tap Import contact. The SDK-free dialog can read text, a QR image or an optional camera photo; a keyboard reader feeds the same text field.

This guide covers the SDK-free portable import in PDA-only candidate **0.3.116.1** and consolidated **A118 / 0.3.118.0** and **A119 / 0.3.119.0**. The earlier QR candidate uses M5 A116; A118/A119 paired downloads include their matching M5 firmware. Device-specific camera/ScanWedge and native UI acceptance remain pending. Historical accepted A116 uses its earlier scanner integration.

1. Select **MeshCore**, open **SET -> CONTACTS** and tap **Import contact**. CONTACTS is hidden when Meshtastic is selected.
2. Paste/type the contact text, or choose Clipboard, Image file (QR) or Camera.
3. For text input, press Enter or **Check text** after all characters have arrived. A pause alone never enables import. For images, inspect the returned text and preview.
4. Check the contact name/type/key in the preview and the original text. Select **Import** and explicitly confirm. Editing any character invalidates that preview. No contact is saved or sent to the node before confirmation.

The existing MeshCore URI, full-public-key and legacy advert parser is preserved. A legacy advert needs a connected node for its existing verification/import flow. Arbitrary QR text and 1D barcodes are rejected as contacts. Image import is QR-only; pasted text and keyboard readers do not report a reliable original symbology, so those inputs validate the contact contents instead.

## Honeywell ScanWedge

Enable the device's separately licensed ScanWedge utility outside MeshPDA and configure QR reading with an **Enter suffix**. In MeshPDA choose Text / ScanWedge and focus the text field. Use New / clear before reading another contact. Verify punctuation such as `:`, `/`, `?`, `&`, `%`, `+` and `=` arrives unchanged. Tab and Enter must not trigger automatic import. The 200 ms quiet indicator is only a hint; with no suffix, use Check text explicitly after the scan finishes.

MeshPDA neither links Honeywell DecodeAssembly nor starts the scanner or changes its driver/settings. ScanWedge and the scanner remain vendor software and are not redistributed. Availability and correct focus/key delivery on the particular Dolphin 6110 still need device testing.

## Image files and PDA memory

JPEG, PNG and BMP headers are checked before loading pixels, including dimensions, encoded file size and malformed header limits. The default estimated working-memory budget is 6 MiB (configurable in BarcodeDecoder), including bitmap, luminance, rotation and retry buffers. It is a conservative limit, not a promise of available memory. Start with a sharp image around 640 × 480 or crop to a single QR with its surrounding quiet border.

This build has no device-verified reduced JPEG decoder: an oversized image is refused before a full Bitmap is allocated. It doesn't load a multi-megapixel image and resize it afterward. A wide/tall image or low free memory may require an even smaller file. Multiple detected codes are rejected; crop to one contact rather than choosing an arbitrary result. The file is locked against writes during header inspection/loading. Two bounded attempts use ZXing luminance, automatic rotation/inversion, TryHarder and optional contrast normalization.

File selection/camera cancellation preserves your current draft. Decode errors and unavailable features offer another input source. Scan results and images are not logged; only the uniquely requested camera temporary image is cleaned up.

## Camera limitations

CameraCaptureDialog is optional and absent on some PDAs/CE variants. MeshPDA requests 640 × 480 when the dialog supports it; manufacturers may ignore that preference. The actual image header is checked again. If capture is unavailable or fails, select Image file, Clipboard or text. Cancelling camera capture doesn't force another dialog. Real camera resolution, low-memory recovery, QVGA/VGA layout and ScanWedge behavior remain device-acceptance items in [issue #67](https://github.com/Iron-panda666/MeshPDA-CE/issues/67).

ZXing.Net is [Apache-2.0](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/a118-connection-setup/ThirdParty/ZXing.Net-0.16.11/LICENSE.txt); see its [verified provenance](https://github.com/Iron-panda666/MeshPDA-CE/blob/codex/a118-connection-setup/ThirdParty/ZXing.Net-0.16.11/README.md). This change doesn't close Meshtastic provenance or certify historical binary-license compliance.
