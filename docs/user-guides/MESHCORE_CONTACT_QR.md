# MeshCore contact QR

For the current SDK-free import, select MeshCore -> SET -> CONTACTS -> Import contact. Use My contact in the same section to share your node's public contact. The older A116 scanner controls are described separately below.

The contact QR tools are available from `SET -> CONTACTS` when MeshCore is selected.

## Share your own contact

1. Connect the PDA to a MeshCore node.
2. Open the MeshCore contact tools and choose **My Contact**.
3. Show the QR to another MeshCore client and let that client add the contact.

The code contains the public name, public key and contact type. It doesn't expose the private identity key. Treat the QR as a public identifier: anyone who scans it can save the contact and attempt to message it.

## Import a contact

> [!WARNING]
> **MeshCore contact QR scanning is experimental.** Built-in scanners and cameras vary by PDA/MDA model and driver. Scanning may fail or be unavailable on your device. If that happens, paste the contact text instead.

1. Select MeshCore, then **SET -> CONTACTS -> Import contact**.
2. In A118/A119 choose **Text / ScanWedge**, **Clipboard**, **Image file (QR)** or **Camera (if available)**. For a Honeywell reader, enable ScanWedge outside MeshPDA and focus the dialog's text field. MeshPDA doesn't start the scan engine itself.
3. Finish text input with Enter or **Check text**. For an image or camera source, choose **Read source**. Inspect the returned text and contact preview, then tap **Import** and confirm. Later edits invalidate the preview; a pause in typing never imports anything.
4. A confirmed public contact is saved locally. With a node connected, the app checks its contact list, adds the contact if needed and verifies the public key by reading it back. Otherwise, connect later, open the contact's direct chat and choose **Add to node**.

For file-size limits, cancellation and camera availability, see [contact import](CONTACT_IMPORT.md). Oversized images are refused before loading a full bitmap. The camera path removes its requested temporary image; imported image files remain yours. Camera and ScanWedge operation on each PDA still need device checks.

Current `meshcore://contact/add` QRs, full 64-character public keys and older `meshcore://` hexadecimal advert-packet QRs use the existing parser. Legacy packet QRs need a connected MeshCore node to verify/import the advert.

### Historical A116 scanner controls

The original A116 dialog has **Auto**, **Honeywell scanner**, **Camera** and **Scan QR**. Auto tries the vendor scanner before falling back to camera; the hardware scan key is handled while that dialog is open. These are the old SDK-based controls, not the A118/A119 ScanWedge workflow. Pasting contact text remains an option. Historical Honeywell-linked binaries retain their separate license-review notes.

## Full node contact list

When a connected node reports a full contact list, the PDA may offer one stale repeater for removal. It checks the complete node contact snapshot and excludes favorites, contacts with unread messages, contacts with direct-message history, and repeaters heard within the last 30 days. The PDA asks before removing anything. Removal affects only the node's contact list; the local PDA record is retained.

## Honeywell setup note

The Honeywell scanning path requires a build made with the locally installed Honeywell DecodeAssembly SDK and a compatible decoder runtime on the device. The vendor SDK DLL isn't included in the Git repository. Camera decoding uses the included ZXing.Net CE 3.5 assembly. Physical scan behavior and camera availability remain device-specific.
