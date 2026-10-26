> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B81: chat scrolling and selected contact transfer

Internal candidate, 2026-10-04. EXE and unified M5 build successfully; new PDA behavior has not been checked on hardware. Public A79 and deployed M5 B80 remain separate artifacts.

## Diagnosis

The joint COM3/COM5 capture contains two direct text commands (`02`, 17 bytes, text TEST) targeting prefix `916589325200`. The node returned `01 02` both times. In [the inspected upstream command handler](https://github.com/meshcore-dev/MeshCore/blob/a366955cb2f67b8e6842d4f00d2b6a554dddd88a/examples/companion_radio/MyMesh.cpp), error 2 means NOT_FOUND: SendText looks up the first six bytes of the public key and returns this error before RF transmission if no node contact matches. A PDA cache entry alone is insufficient.

Observed node times 14:32:35/14:35:51 Prague explain the screenshot's errors while actual capture was around 16:23/16:26. The live observer reports RTC approximately 6,637 seconds behind PC. The transport counters show no BLE queue loss or M5 write failure during these attempts. Raw message/contact logs stay in the private local capture folder, outside packages/Git.

The old contact-detail send enqueued without associating a ChatMessage, appended an apparently accepted bubble afterwards, and did not open the recipient chat. Response handling could fall back to the previous pending TX and route errors into Public. B81 creates a QUEUED bubble first, associates it with the command, opens the selected chat, and puts FAIL/TIMEOUT notices in that conversation. A direct asynchronous ACK `82` is matched against the hash in ResponseSent `06`, not the current unrelated command. It is distinct from overheard channel retransmissions and read receipts.

## Using the candidate

1. Connect PDA to a MeshCore companion through M5.
2. Select a stored contact in CONT and open its chat in MSG > Contacts. The target header has `Add to node`.
3. Press it once and wait for the system notice in that chat. Existing contacts are reported as already present; they are not overwritten. Missing contacts are added and read back.
4. After verified success, send the text again manually. The original TEST is not automatically resent. A successful add does not prove the recipient is reachable or that a later message is delivered.

MSG scrolling: Up/Down move through history; PageUp/PageDown move a page; Home/End show oldest/latest. With text already entered and the input focused, keys retain caret editing. Tap the scrollbar above/below its thumb to page; it is not a draggable thumb. New outgoing messages return the current conversation to the latest bubble.

New local outgoing/system timestamps use DateTime.Now from the PDA. Received messages retain explicit remote timestamps. Existing history, node RTC and the timestamp sent in MeshCore commands are unchanged: clock synchronization remains issue #18.

## Protocol and serialization

- Full-key preflight: GetContactByKey decimal30 (`1E`) + 32-byte public key; 33 bytes. A complete 64-hex-character key is required; optional `mc:` prefix is accepted. No private key is used.
- Only preflight ERR2 triggers AddUpdateContact decimal9 (`09`). The 144-byte command carries public key, valid advert type, flags0, path length `FF` and zeroed 64-byte path, a UTF-8 name bounded to31 bytes, last advert and optional GPS. It omits optional lastmod so the node supplies its RTC. A route learned by another companion is not reused.
- ResponseOk triggers another full-key query. All32 bytes must match before readback is merged into the PDA cache and success shown.
- Commands share the existing serialized Companion queue. There is one transfer at a time; captured target remains fixed if the user changes chats. ERR3/full storage, write failure, timeout, malformed/mismatched readback and session reset release the busy state. An uncertain write/timeout requires checking the node before retrying.
- No bulk import, automatic contact eviction, channel change or automatic RF send. Standard upstream Companion commands suffice; Heltec observer firmware needs no modification.
- Add144/readback148 fit the negotiated MTU176 payload173 on the observed Heltec. M5 B81 retains the B80 capacity checks and four modes; only its version metadata changes.

## Pending manual validation

On the PDA, check visible header/button and HW/touch scroll with long Public and direct histories. Try one missing contact, one existing contact, full storage and interrupted connection; verify no unrelated node entry changes. Then use explicitly approved text to check direct SENT versus a real hash-matched ACK. Check both BT/WiFi routes and mode switching separately. CAB installation and long sessions remain unverified. No automated tests were added or run.
