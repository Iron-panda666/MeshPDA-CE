# MeshCore contact QR

The contact QR tools are available from `SET > CONTACTS` when MeshCore is selected.

## Share your own contact

1. Connect the PDA to a MeshCore node.
2. Open the MeshCore contact tools and choose **My Contact**.
3. Show the QR to another MeshCore client and let that client add the contact.

The code contains the public name, public key and contact type. It does not expose the private identity key. Treat the QR as a public identifier: anyone who scans it can save the contact and attempt to message it.

## Import a contact

1. Choose **Import Contact**.
2. On a Honeywell device, tap **Enable scan**, then hold the hardware scan key over the other device's contact QR. The button is inert outside this import dialog. On other hardware/builds, paste the MeshCore QR URI or full 64-character public key into the text field.
3. Tap **Import**. A valid public contact is saved in the PDA. With a MeshCore node connected, the PDA checks whether the node already has the contact, adds it if needed and verifies the public key by reading the contact back. Without a node connection, it remains local; after connecting, open that contact's direct chat and tap **Add to node**.

Current `meshcore://contact/add` contact QRs and older `meshcore://` hexadecimal advert-packet QRs are recognized. Legacy packet QRs require a connected MeshCore node because the node imports the advert packet.

## Full node contact list

When a connected node reports a full contact list, the PDA may offer one stale repeater for removal. It checks the complete node contact snapshot and excludes favorites, contacts with unread messages, contacts with direct-message history, and repeaters heard within the last 30 days. The PDA asks before removing anything. Removal affects only the node's contact list; the local PDA record is retained.

## Honeywell setup note

The Honeywell scanning path requires a build made with the locally installed Honeywell DecodeAssembly SDK and a compatible decoder runtime on the device. The vendor SDK DLL is not included in the Git repository. If scanning cannot start, paste the QR text instead and check that the decoder runtime is installed. Physical scan behavior remains device-specific.
