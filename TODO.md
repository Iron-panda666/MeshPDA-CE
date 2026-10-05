# MeshPDA-CE TODO

This is the concise, human-readable priority list. GitHub Issues hold the full task scope, discussion and acceptance checks. Keep this list synchronized when an Issue is created, reprioritized, completed or deferred; a checked box means the linked Issue is closed. The GitHub Project board is intended to show live status once it is created.

Last reviewed: 2026-10-05. A87 is the working milestone at the user's request, including B83-B86 work and adverts/chat actions. Individual physical acceptance checks remain below. MeshCore is the primary development focus; Meshtastic remains supported.

## Current MeshCore defects

B88 work: Meshtastic transport/storage changes are implemented and
compile; protocol handoff, security, complete 512-byte frames and MeshCore
regression still need device acceptance. Publication/deployment is now authorized.
[Candidate notes](docs/development/B88_MESHTASTIC_PROTOCOL_STORAGE.md).
- [ ] Physically verify known-advert refresh (`0x80`) in B88; bounded key readback
  is implemented and offline checks pass. [Details](docs/development/B88_ADVERT_REFRESH.md).
- [ ] Diagnose prolonged raw RF silence with dual-node cumulative counters and
  a second nearby node; 365 entries was not a confirmed contact capacity limit.

- [ ] [Investigate missing Public and #test replies on PDA](https://github.com/Iron-panda666/MeshPDA-CE/issues/22)
- [ ] [Reload configured node channels after Android changes](https://github.com/Iron-panda666/MeshPDA-CE/issues/20) — B86 adds explicit Reload, advertised capacity and slot reconciliation; verify Android handoff, renamed/removed slots and capacity above eight on PDA.
- [ ] [Stop using a stale node clock for chat timestamps](https://github.com/Iron-panda666/MeshPDA-CE/issues/18) — A82 adds PDA UTC read/set/readback for our timestamps, retains correct remote sender timestamps and arrival order, and adds manual SNTP/M5 backup RTC; physical clock/RTC/GPS validation remains pending.
- [ ] [Make CAN Add configure a real node channel](https://github.com/Iron-panda666/MeshPDA-CE/issues/19) — B86 implements hashtag/private keys, protected free-slot selection and write/readback; validate storage/error paths and another client's reception.

## Device validation

- [ ] [Validate Room server login and separate conversations on PDA](https://github.com/Iron-panda666/MeshPDA-CE/issues/24) — B86 compiles; permissions, selected-contact addition, two Rooms, posts, keepalive/Leave and native keyboard need device evidence.
- [ ] [Validate M5 B-button lock and app-only scanning](https://github.com/Iron-panda666/MeshPDA-CE/issues/23) — local B83 candidate; three-second lock/unlock, protected A/joystick and uninterrupted forwarding need physical checks.
- [ ] [Validate A61 logging, RAM telemetry and contact persistence on PDA](https://github.com/Iron-panda666/MeshPDA-CE/issues/1)
- [ ] [Validate MeshCore connection, messaging and map flow on PDA](https://github.com/Iron-panda666/MeshPDA-CE/issues/7) — include A82 chat scrolling, selected-contact transfer/readback and direct-send failure/ACK routing.
- [ ] [Validate current bridge firmware on physical M5 hardware](https://github.com/Iron-panda666/MeshPDA-CE/issues/10)

## Product work

- [ ] [Show overheard retransmissions for channel messages](https://github.com/Iron-panda666/MeshPDA-CE/issues/21)
- [ ] [Build the bilingual Map Prep tool with licensed source links](https://github.com/Iron-panda666/MeshPDA-CE/issues/2)
- [ ] [Show parsed environmental telemetry in Meshtastic node details](https://github.com/Iron-panda666/MeshPDA-CE/issues/8)
- [ ] [Persist separate MeshCore and Meshtastic settings profiles](https://github.com/Iron-panda666/MeshPDA-CE/issues/9)
- [ ] [Add local-only T1000-E GPS updates and position privacy controls](https://github.com/Iron-panda666/MeshPDA-CE/issues/12)
- [ ] [Reduce BLE discovery time without losing reliability](https://github.com/Iron-panda666/MeshPDA-CE/issues/14)
- [ ] [Add MeshCore self-advert and contact sharing](https://github.com/Iron-panda666/MeshPDA-CE/issues/17) — A87 implements Zero Hop/Flood through the standard node command; device acceptance and local contact-code/QR sharing remain.

## Documentation

- [ ] [Rewrite the MeshPDA-CE photo connection guide](https://github.com/Iron-panda666/MeshPDA-CE/issues/13)

## Project and release hygiene

- [ ] [Add focused comments to critical code paths](https://github.com/Iron-panda666/MeshPDA-CE/issues/3)
- [ ] [Reconstruct missing historical release entries](https://github.com/Iron-panda666/MeshPDA-CE/issues/4)
- [ ] [Create the GitHub development board and first milestone](https://github.com/Iron-panda666/MeshPDA-CE/issues/5)
- [ ] [Tie shipped builds to annotated tags and GitHub Releases](https://github.com/Iron-panda666/MeshPDA-CE/issues/6)
- [ ] [Triage the legacy handoff and bridge backlog](https://github.com/Iron-panda666/MeshPDA-CE/issues/11)

Do not add every design thought or completed change here. Create or update a GitHub Issue first, then add one concise linked entry when the work is accepted into the backlog. Keep experimental and conditional ideas in planning notes until they are ready to track.
