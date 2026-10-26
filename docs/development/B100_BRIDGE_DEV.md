> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B100 paired bridge health and fixed DEV

PDA **03-B100 / 0.3.100.0** pairs with unified M5 **B100**. Development candidate; A87 remains the working reference. Implements accepted #34 and the fixed DEV portion of #28; settings startup follow-up tracked in #33.

## Shared status semantics

| Row | Red | Yellow | Green |
| --- | --- | --- | --- |
| PDA | OFF, no connected/associated peer | WAIT, association/socket without verified app | OK, verified application lease |
| LINK | ERROR, recent forwarding fault | WAIT, incomplete route | READY, app plus verified node and ready path |
| NODE | NO NODE; NOT FOUND after completed negative scan; ERROR after failed connection | SCANNING / fresh BLE FOUND / CONNECTING / WAIT NODE | BLE OK, services/probe ready |

No scan is not a completed negative scan. Discovery expires after 15 seconds and must match the desired address. Quiet healthy links stay green. M5 shows separate 700 ms TX/RX pulses, forwarded byte totals and last actual data RX age. No prior RX displays `--`.

M5 owns existing MeshCore pinned-node recovery; PDA owns its transport and a fresh node handshake. B100 does not add new Meshtastic radio recovery commands. A successful node send response is not proof of RF delivery.

## Bridge-local PMB v2

The 28-byte snapshot is `F0 PMB 02`, PDA/LINK/NODE codes, token LE32 at 8, node epoch LE32 at 12, forwarded TX/RX LE32 at 16/20 and data RX age milliseconds LE32 at 24. Age `FFFFFFFF` means never received. The 14-byte ping is `F1 PMB 02`, node-verified flag, token LE32 at 6 and epoch LE32 at 10.

Meshtastic wraps these in unknown length-delimited protobuf field 2047 (`FA 7F`, length, body). The bridge consumes this namespace locally, including malformed/stale frames, and never forwards it to BLE/RF. These frames do not increment forwarded byte counters. The PDA sends pings only after capability advertisement; original clients/bridges and generic target TCP routes retain compatibility fallbacks.

Snapshots are sent every 2 seconds; PDA pings are throttled to 3 seconds, including replies, to avoid an ACK feedback loop. M5 app lease expires after 20 seconds; PDA snapshot freshness expires after 12 seconds. Token scopes application sessions and epoch scopes node sessions. LINK READY requires a fresh node handshake, not an old ping. Forwarding errors latch for 5 seconds. Partial writes retain existing framing/backpressure; interrupted commands are not replayed. MC writes share a lock and bounded send timeout; workers cannot close a replacement session.

## Fixed DEV variant 2

No collapsible DEV sections. Order: DEV/Synchronization plus Demo on the right; centered original clickable version/joke; protocol API and credits; actual synchronization; node/connection with colored M5 states, TX/RX and last RX; own advert session summary; Events; RAW; Telemetry/details.

Events retain 12 rows and RAW retains 25 rows. Every retained row wraps in full, including long IDs; the old 42-character screen truncation is removed. Existing redacted SD logging remains unchanged. Telemetry is below both log blocks. Layout measures native fonts, caches wrapping, coalesces visible updates and restores vertical scroll position. No horizontal scrolling is required. A manual initial connect opens DEV; automatic recovery does not steal focus.

MC progress uses real identity/contact/channel phases and known contact totals. MT completion requires the matching configuration nonce; only known node totals receive a phase percentage. Unknown totals remain explicitly unknown. No elapsed-time estimate masquerades as synchronization. Own advert summary records only this session and distinguishes requested mode, node acceptance and unconfirmed outcome; it is not persistent history or a new CONT action.

## Native startup follow-up

Device validation exposed `InvalidCastException` while restoring a string-based map-source dropdown as `OptionItem`. Preferences now persist/restore string lists by index and typed lists by stable option value. Constructor settings failures are logged to the existing bootstrap log. CF core-reference enforcement from B99 remains in place.

## Build and deployment evidence, 2026-10-12

- Genuine CF Release with device-owned Honeywell decoding assembly passes. M5 `m5stickc_plus2_bt_bridge` builds. C# health framing/age/rollover checks and C++ compile-time state assertions pass; existing preference, map and node-state checks pass.
- COM3 flashed B100 with esptool hash verification. Full B96 8 MB backup is private; partition bytes match B100. Serial reports B100, PDA OFF / LINK WAIT / NODE NO_NODE without application communication. COM4/Heltec is untouched.
- Both existing Storage Card2 executable paths updated, transferred binaries read back and hashed. Native bootstrap reaches APP start and periodic RAM logging after persisted settings restore. Actual 240x320 Honeywell DEV header displays Demo right, centered original version, API caption and truthful offline sync without horizontal overflow.
- B98 binaries/notes deleted only from their explicit B98 archive slots, as requested. B95/B99 backups, maps, configuration, contacts, history, SDK/QR dependencies and protected firmware retained. No release package, CAB, tag or GitHub Release created.

Remaining physical acceptance: full scrolled blocks, long IDs, VGA, both themes, MC/MT completion, Wi-Fi/BT leases, quiet links, node power loss/return, M5 loss and interrupted writes. Issues remain open for these checks. Slate theme, SET reorganization and new CONT advert controls remain proposals. Project board tooling is unavailable; no board-status change is claimed.
