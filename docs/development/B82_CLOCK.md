> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B82: PDA UTC and M5 backup RTC

Internal candidate, 2026-10-04. Public A79 and protected A74/A76/A77 images remain unchanged. B81 chat/contact features are retained.

## Clock authority

1. A fresh valid GPS time has priority on nodes implementing that policy.
2. Without fresh GPS time, the PDA supplies UTC on every verified Companion connection.
3. M5 BM8563 stores a copy of PDA UTC as a backup. It never independently overwrites a node clock.

The PDA's clock must be correct. BM8563 drift does not enter the node time calculation. A retained BM8563 date means readable plausible registers, not proven accuracy. A low-voltage flag or failed read invalidates it. Complete removal of power is not claimed to preserve the clock.

## Standard node protocol

Verified against [MeshCore Companion protocol](https://github.com/meshcore-dev/MeshCore/blob/main/docs/companion_protocol.md) and the [inspected upstream handler](https://github.com/meshcore-dev/MeshCore/blob/a366955cb2f67b8e6842d4f00d2b6a554dddd88a/examples/companion_radio/MyMesh.cpp):

- Read: `05`; response `09` followed by four little-endian bytes of UNIX UTC seconds.
- Set: `06` followed by four little-endian bytes of UNIX UTC seconds; standard OK/ERR response.
- PDA sequence: read, set, read back. UTC is sampled at actual SET transmission. Only readback within three seconds is reported as verified.
- Native Windows Mobile `GetSystemTime` supplies UTC. Local display uses PDA local time. No stale-node offset is added to outgoing message timestamps.
- Invalid PDA dates outside 2020–2099 prevent SET and outgoing timestamps; the reason is visible. Read failures, write failures, malformed replies, timeout and disconnect do not report success.
- Upstream refuses a client time earlier than the current node time with ERR6. B82 preserves this guard and reports it. It does not silently rewind ordinary nodes or hide a refusal.

Ordinary MeshCore nodes need no custom firmware to receive the standard time command. Their own firmware controls GPS priority. The additional shared GPS guard lives only in the separate private Heltec repository; it is not a requirement for M5/PDA compatibility.

## SET controls

`CLOCK / UTC` shows synchronization status and provides:

- `Sync node`: repeat read/set/readback on the active MeshCore session.
- `SNTP PDA`: one explicit SNTP query, correct PDA UTC, then synchronize the connected node when available. Default server: `time.cloudflare.com`; editable. Internet is required; the M5 access point normally provides none.

SNTP uses a worker, IPv4 UDP/123, bounded DNS wait and five-second reply wait. Validate version/mode, leap status, stratum, echoed origin and receive/transmit timing. NTP era rollover is supported for the accepted date range. SNTP is unauthenticated; it is not an authenticated clock service. Native `SetSystemTime` errors remain visible. Command timeout duration uses monotonic ticks, and application wall-clock schedules are rebased after a correction. No automatic Internet polling is added.

References: [Windows CE GetSystemTime](https://learn.microsoft.com/en-us/previous-versions/ms908459(v=msdn.10)), [SetSystemTime](https://learn.microsoft.com/en-us/previous-versions/ms961527(v=msdn.10)), [SNTP RFC4330](https://www.rfc-editor.org/rfc/rfc4330), [Cloudflare NTP](https://developers.cloudflare.com/time-services/ntp/).

## Chat times

User clarification, 2026-10-04: displayed times of messages from other people were correct; the incorrect times belonged to our own messages. Do not replace correct remote timestamps with PDA receipt times as a clock repair.

Incoming channel/DM bubbles show the sender's timestamp, falling back to PDA receipt time only when no sender timestamp is present. New local send/error bubbles use PDA local time, and outgoing protocol timestamps use native PDA UTC without adding the stale node offset. Messages remain appended in reception order; no sender-time sorting is introduced. PDA receipt time remains separate internal metadata and contact last-message activity uses it. Old sender stamps are not rewritten.

## M5 BM8563

One unified PLUS2 B82 Bluedroid image retains four A-button modes and B80 MTU/security/queue behavior. For either BLE bridge route, after forwarding a complete standard SET_TIME successfully, M5 writes the same PDA UTC to BM8563 and reads it back. The node's own acceptance is separately verified by PDA. BM8563 synchronization is independent of node acceptance or GPS priority.

Registers are polled at most once per second from the main loop. UTC conversion avoids timezone and 32-bit `time_t` rollover. No RTC I/O is added to notification callbacks. PMB/UART exposes `rtc_present`, `rtc_valid`, `rtc_utc`, `rtc_source`, `rtc_sync`, `rtc_error` and persistent last-write `rtc_sync_error`. Source after startup is `retained` or `unset`, becoming `pda` after a verified mirror. Count is per boot. Errors/low voltage are visible; no automatic M5-to-node time command is generated.

Hardware reference: [M5StickC PLUS2](https://docs.m5stack.com/en/core/StickC-Plus2); pinned M5Unified 0.2.18 RTC API is used.

## Private GPS policy

Shared `MyMesh::handleCmdFrame`, not BLE/USB-specific code, checks `LocationProvider::getAuthoritativeTime`. The MicroNMEA provider requires enabled GPS, valid fix, plausible checksum-valid RMC UTC and an advancing timestamp received within 15 seconds. Cached coordinates alone cannot block PDA UTC.

With fresh GPS, the shared handler corrects node RTC from GPS if drift exceeds two seconds (including backwards), then rejects a client SET with ERR4/BAD_STATE. PDA reports the refusal and reads actual node UTC; ERR4 on arbitrary stock firmware is described as clock-policy refusal, not proof of GPS. Without fresh GPS, upstream forward-only client SET behavior is retained. Existing periodic GPS RTC correction also requires freshness and can repair a future clock backwards.

The current Wireless Stick Lite has no onboard GPS. Its no-GPS build compiles; fresh/stale GPS and backward GPS correction require a GPS-equipped target before being claimed verified. USB observer remains read-only and does not compete for the BLE inbox.

## Validation and deployment

PDA and one unified M5 target compile; private Heltec no-GPS target compiles. EXE/CAB/ZIP hashes and source inputs are recorded in the local candidate package. No automated tests were run. Physical time synchronization, native SNTP, BM8563 register writes, both BLE routes after this change and GPS behavior remain pending.

Preparation belongs on H: with maps, contacts and logs preserved. Archive superseded preparation; retain working images. Firmware flashing is a separate deployment step and must retain identity/NVS/SPIFFS/bonds/settings. Standard nodes need no reinitialization. Do not publish B82 or private Heltec artifacts as a proven release.
