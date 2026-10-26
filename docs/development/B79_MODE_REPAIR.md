> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# Unified bridge repair: internal B79 to A79

Internal B79 is a diagnostic candidate, not a released version line. Its successful source is promoted to the A79 milestone on 2026-10-04. This note retains engineering evidence; concise release history belongs in CHANGELOG.

## Pairing and transfer are separate failures

- Pairing failed in Wi-Fi/BLE with Classic SPP still uninitialized. A local saved peer bond existed. On Oct 4, explicit USB-only removal of that selected bond was followed by fresh authenticated/bonded readiness in 413 ms. Later saved-bond authentication succeeded in 161-162 ms, including with Classic SPP active. No all-NVS/bond erase or security relaxation was used.
- After pairing worked, TCP contact transfer stalled at 04:20:30 UTC: errno 11/EAGAIN, select write-ready 0, 22 of 151 bytes accepted before the five-second send deadline. Internal free/largest heap reached 3088/372 bytes. The 32-frame RX queue rejected 222 notifications. PDA telemetry from the preceding attempt did not establish UI freeze or PDA RAM exhaustion.

## Successful intervention

Keep one Bluedroid host and four A-button modes. Allocate 512 complete RX frames in explicit PSRAM on PLUS2 (132096 bytes), retaining a 32-frame internal fallback. Copy/count in MeshCore notification callbacks; move formatted UART tracing to the main loop and limit it to four lines/second. Retain payload/framing and partial-write offsets.

Wi-Fi attempt at 04:47-04:48 UTC forwarded 369 frames / 53543 bytes with peak queue 56 and zero queue/write losses. At 04:48:36 A switched to BT/BLE without reboot. Classic SPP started, BLE saved-bond authentication succeeded, MTU 247/subscription/AppStart became ready, then another 369 frames / 53601 bytes passed through SPP. Around 04:53 the user confirmed both routes, contacts/channels and menu responsiveness. Final checkpoint: 748 cumulative frames, zero drops/oversize/clear, zero write failures/aborts.

Queue capacity/location and callback logging changed together; their individual contribution is not isolated. A minimum internal heap of 364 bytes was also observed during success, so low-water alone does not establish causality. An Arduino "Config mtu failed" diagnostic followed an explicitly successful MTU exchange; subsequent GATT/probe/data succeeded.

The diagnostic PDA EXE did not change between the failed and successful queue attempts. It adds reader/pending-byte telemetry and session IDs to reject stale RX callbacks. Security waits remain 30 seconds; the PDA command reply budget allows 60 seconds for later GATT/probe work. Increasing a timer alone had not repaired the failures.

## Preservation and remaining checks

Local candidate: `tmp/B79-rx-psram`; BIN SHA-256 `12FF04425D9BEC7C1B14E7517DC9934C511A40ED6D5FFF73107DD8D300B2D449`. Local UART: `tmp/uart/B79-rx-psram-20261004.log` and `B79-transport-diagnostics-20261004.log`. Raw captures are excluded from Git.

A79 rebuild changes public metadata and binary hashes; publication does not update devices. Initial physical evidence is from B79. Prolonged operation, reverse switching, TCP-target routes, exit/reconnect and fresh incoming Public/#test messages remain separate checks. Protected A74/A76/A77 references must not be replaced.
