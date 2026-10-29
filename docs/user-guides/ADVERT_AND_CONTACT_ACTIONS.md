# Advert and chat contact actions (A87)

An advert introduces the connected radio to the mesh. It doesn't give the PDA its own radio identity - the M5 hasn't learned that trick either. The steps below cover sending an advert and opening contact actions from a message.

## My advert

1. Connect the PDA to a MeshCore companion through the M5 and wait for synchronization.
2. In SET, open **MY ADVERT (MeshCore)**.
3. Check the connected node's name and whether its location is included.
4. Choose **Zero Hop** for nearby radios without repeater forwarding, or **Flood** for propagation through repeaters. Cancel sends nothing.

This advert describes the connected node: its name, public key and, according to its settings, position. It doesn't advertise the PDA as a separate radio. Position sharing is configured on the node; the dialog reports that setting without changing it. No custom node firmware is needed.

The application queues one standard Companion request. “Accepted by node” means the node accepted it for transmission; it isn't confirmation that another radio received it. Timeout/disconnect leaves the outcome unknown. There is no automatic retry. A changed connection invalidates an open preview.

## Hold a sender name

In MSG, hold the name of an incoming MeshCore sender with the stylus for about **0.7 seconds**. In a channel bubble this is the `name:` at the start of the message; in a DM/Room it is the sender heading.

- **Contact details** opens the existing CONT detail.
- **Private message / Room** opens the contact's private chat, or its Room if the contact is a Room server. Opening a conversation sends nothing.
- Moving the stylus cancels the hold and scrolls the chat. A short tap keeps the existing scroll behavior; hardware chat scrolling remains available.

Direct-message public-key prefixes resolve only when unique. Room authors resolve from their author prefix, not the server's identity. Channel messages contain a sender name, which isn't proof of a public key: confirm the contact in the picker. Duplicate names offer selection; missing senders offer a manual contact choice. An advert/contact import is still needed if the desired contact isn't stored. This action never creates an identity from a nickname or a short display ID.

## Map clusters

Cluster counts are centered horizontally and vertically using the current bold font's measured size. The circle grows when required so `99+` fits. Contact grouping and map positions are unchanged.

## Compatibility

These are PDA features. Existing B84/B86 unified M5 firmware supports them. The A87 package contains an M5 image with the matching A87 identifier and unchanged functional source. Keep the configured channels and BLE PIN on your ordinary MeshCore node.
