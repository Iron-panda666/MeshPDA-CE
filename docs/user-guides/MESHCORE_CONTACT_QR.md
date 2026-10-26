# MeshCore contact QR

For the current portable import candidate, use [Contact import](CONTACT_IMPORT.md). The description below records the historical A116 scanner integration; its optional SDK requirement does not apply to the new candidate.


The contact QR tools are available from `SET > CONTACTS` when MeshCore is selected.

## Share your own contact

1. Connect the PDA to a MeshCore node.
2. Open the MeshCore contact tools and choose **My Contact**.
3. Show the QR to another MeshCore client and let that client add the contact.

The code contains the public name, public key and contact type. It does not expose the private identity key. Treat the QR as a public identifier: anyone who scans it can save the contact and attempt to message it.

## Import a contact

1. Choose **Import Contact**.
2. Leave the source on **Auto** to try the Honeywell scan engine first and fall back to the Windows Mobile camera if the scanner is unavailable. Choose **Honeywell scanner** or **Camera** to force one source. For a Honeywell scan, tap **Scan QR**, then hold its hardware scan key over the other device's QR. The scan key is handled only while this import dialog is open. You can also paste a MeshCore QR URI or full 64-character public key into the text field.
3. Tap **Import**. A valid public contact is saved in the PDA. With a MeshCore node connected, the PDA checks whether the node already has the contact, adds it if needed and verifies the public key by reading the contact back. Without a node connection, it remains local; after connecting, open that contact's direct chat and tap **Add to node**.

Camera capture uses the Windows Mobile still-camera dialog. The captured JPEG is decoded on the PDA and removed after the scan. No photo is kept. Camera availability and memory use depend on the device; if the camera API is missing or capture fails, paste the QR text manually.

Current `meshcore://contact/add` contact QRs and older `meshcore://` hexadecimal advert-packet QRs are recognized. Legacy packet QRs require a connected MeshCore node because the node imports the advert packet.

## Full node contact list

When a connected node reports a full contact list, the PDA may offer one stale repeater for removal. It checks the complete node contact snapshot and excludes favorites, contacts with unread messages, contacts with direct-message history, and repeaters heard within the last 30 days. The PDA asks before removing anything. Removal affects only the node's contact list; the local PDA record is retained.

## Honeywell setup note

The Honeywell scanning path requires a build made with the locally installed Honeywell DecodeAssembly SDK and a compatible decoder runtime on the device. The vendor SDK DLL is not included in the Git repository. Camera decoding uses the included ZXing.Net CE 3.5 assembly. Physical scan behavior and camera availability remain device-specific.
