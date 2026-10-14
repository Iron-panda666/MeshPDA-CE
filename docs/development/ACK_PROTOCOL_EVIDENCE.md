# Private-message acknowledgements: MeshCore and Meshtastic

Reviewed on 2026-10-14 for the local B117 candidate. A116 remains the working device reference. A protocol receipt establishes a reported delivery outcome; it is never a read receipt.

## Pinned upstream evidence

| Project | Revision and primary sources |
|---|---|
| MeshCore | `a366955cb2f67b8e6842d4f00d2b6a554dddd88a`: [companion protocol](https://github.com/meshcore-dev/MeshCore/blob/a366955cb2f67b8e6842d4f00d2b6a554dddd88a/docs/companion_protocol.md), [MyMesh.cpp](https://github.com/meshcore-dev/MeshCore/blob/a366955cb2f67b8e6842d4f00d2b6a554dddd88a/examples/companion_radio/MyMesh.cpp), [BaseChatMesh.cpp](https://github.com/meshcore-dev/MeshCore/blob/a366955cb2f67b8e6842d4f00d2b6a554dddd88a/src/helpers/BaseChatMesh.cpp), [Mesh.cpp](https://github.com/meshcore-dev/MeshCore/blob/a366955cb2f67b8e6842d4f00d2b6a554dddd88a/src/Mesh.cpp) |
| Meshtastic protobufs | `28f4f5f5c31c0323bfb86d890a1acaff15d1c4c6`: [mesh.proto](https://github.com/meshtastic/protobufs/blob/28f4f5f5c31c0323bfb86d890a1acaff15d1c4c6/meshtastic/mesh.proto) |
| Meshtastic firmware | `6d41e279f1f51bd59f687b9d441c1bf47b1594fc`: [ReliableRouter.cpp](https://github.com/meshtastic/firmware/blob/6d41e279f1f51bd59f687b9d441c1bf47b1594fc/src/mesh/ReliableRouter.cpp), [RoutingModule.cpp](https://github.com/meshtastic/firmware/blob/6d41e279f1f51bd59f687b9d441c1bf47b1594fc/src/modules/RoutingModule.cpp), [MeshModule.cpp](https://github.com/meshtastic/firmware/blob/6d41e279f1f51bd59f687b9d441c1bf47b1594fc/src/mesh/MeshModule.cpp) |

## MeshCore: already implemented in A116

The companion's `RESP_SENT` (`0x06`) supplies actual Direct/Flood mode, a four-byte expected acknowledgement hash and a suggested wait. This is node acceptance, not recipient delivery. The receiving peer derives the acknowledgement from the original timestamp, text/type and sender public key. Its reply can arrive directly or through the learned return path.

The companion matches that hash and exposes `PUSH_CODE_SEND_CONFIRMED` (`0x82`), containing the four-byte hash and round-trip time. MeshPDA-CE matches a pending message's `MeshCoreAckHash`; its `ACK` state renders as `DELIVERED`. The existing suggested wait is bounded to 5–300 seconds. A late matching receipt within the same session may update `NO ACK`.

An overheard channel retransmission is a separate RF observation. It does not prove a particular recipient received or read the message. A node `OK` response alone is not delivery either. B117 retains this MC acknowledgement path.

## Meshtastic: B117 correlation

| Wire item | Interpretation |
|---|---|
| Outgoing `MeshPacket.id`, field 6, fixed32 | Original message identity; use a random process seed and increasing IDs. |
| `MeshPacket.want_ack`, field 10 | Request a routing acknowledgement for a private text message. |
| `Data.want_response`, field 3 | An application response request; private text does not set it merely to request delivery confirmation. |
| `FromRadio.queueStatus`, field 11 | Local queue acceptance/failure. Its `mesh_packet_id`, field 4, is **uint32 varint**, not fixed32. Success is `QUEUED`, not delivery. |
| `ROUTING_APP`, port 5; `Data.request_id`, field 6, fixed32 | Correlates the routing outcome to the original message ID. `reply_id` is a different field and is not used for delivery matching. |
| `Routing.error_reason`, oneof field 3 | Explicit `NONE` (0) is success; a routing packet without this variant is not a delivery acknowledgement. Other values are errors. |

The router can generate a success from the **local node** when it hears a retransmission. B117 labels a correlated local success `LOCAL ACK`. Only a reported success whose sender is the addressed peer, whose destination is the connected local node, and whose request ID and live companion session match becomes `DELIVERED`. A correlated negative result may originate at a relaying router and remains an error.

The wait is five minutes using monotonic ticks. `NO ACK` means no accepted peer receipt within that window; it does not prove non-delivery. Late same-session peer success can upgrade that result. Disconnect ends pending messages as `UNKNOWN`. Restored pending entries have no live correlation token; legacy private `OK` entries become `UNCONFIRMED`.

The app trusts the companion's decoded routing result and peer ID. It does not independently verify the optional PKI `ack_proof`. Do not describe this display as independent cryptographic authentication or as proof that a person read the message.

## Ownership and retry boundaries

The node owns on-air retries. B117 submits a text frame once; an uncertain transport write becomes `UNKNOWN`, with no automatic application replay. Delivery tokens include original packet ID, local node, addressed peer and session. Duplicate IDs in the retained live history are rejected as ambiguous rather than assigned to the newest bubble.

Both protocols need physical peer exchange to validate RF behavior. Codec/state checks and successful compilation cannot establish radio delivery.
