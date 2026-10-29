# Clear PDA and connected-node lists

Choose which copy you want to clean before pressing Clear: the PDA's list, the node's list or both. Removing an entry from one doesn't automatically remove the other. Backups are kept so cleanup doesn't become an unexpected archaeology project.

Open **SET -> DATA -> Clear lists** and choose **PDA list only**, **Connected node only**, or **Node + PDA lists**.

PDA-only cleanup applies to the active MC/MT cache, retains favorites and the own node, stages a checked kept-row snapshot before changing lists/maps, and retains private rollback files. The other protocol and message history remain. Wait for complete local restore; incomplete/unreadable data and Demo block cleanup.

Connected-node cleanup requires synchronization and an explicit confirmation. It preserves favorites in both the PDA and node, own identity, channels, keys/PINs, radio settings and chat history. MC reads each full-key contact, checks its actual favorite flag, saves a private snapshot, removes it and verifies NOT_FOUND. MT reads a fresh bounded NodeDB, saves actual NodeInfo frames privately, obtains a current secure session key, removes only unprotected node numbers and checks a fresh NodeDB. No factory reset or automatic retries occur; node data and configuration are separate.

Node + PDA runs local cleanup only after the remote operation is verified, with the usual local confirmation. A failure/session change reports partial or unverified removal and keeps the PDA copy. Live adverts can repopulate either list. Reconnect/Refresh retrieves the node list again. Historical messages remain even if their sender is removed; removed Room entries lose local join state rather than deleting their chat history.

Backups live in the active protocol's internal data directory, not a distributable package. Keep them while validating cleanup. Every user prepares their own node/router/Room/channel lists and favorites. Deployment doesn't clear our internal lists.

Wire references: [official Meshtastic AdminMessage](https://github.com/meshtastic/protobufs/blob/master/meshtastic/admin.proto) (remove_by_nodenum 38, secure session_passkey 101), [NodeInfo](https://github.com/meshtastic/protobufs/blob/master/meshtastic/mesh.proto) (is_favorite 10), and [firmware admin handler](https://github.com/meshtastic/firmware/blob/master/src/modules/AdminModule.cpp). The broad NodeDB/factory reset is deliberately not used.
