# Development workflow

This is the working agreement for MeshPDA-CE. Keep developer documentation and code comments in English. The only documentation-language exception is `NAVRH-CZ.md`, which is the Czech counterpart to `NAVRH-EN.md`. In-app UI may also be translated.

## Capture and prioritize work

1. Record reproducible defects as **Bug report** Issues and new capabilities/design proposals as **Feature request** Issues. Keep one independently verifiable outcome per issue.
2. Include the exact PDA/firmware version, device and OS, protocol, steps, expected/actual results and relevant evidence. Redact personal contact data, credentials and keys from logs.
3. Link Issues to the GitHub Project board and use its Status field: `Backlog`, `Ready`, `In progress`, `Waiting for device test` or `Done`.
4. Use labels for type (`bug`, `enhancement`, `documentation`) and component/protocol (`meshcore`, `meshtastic`, `bridge`, `map-prep`, `shared`, `needs-device-test`).
5. Use milestones for coherent delivery or validation targets, not as substitutes for version numbers.

## Project board and TODO

Maintain one GitHub Project named **MeshPDA-CE Development**, grouped by Status and showing Issue, labels, priority and milestone. Keep Ideas and accepted work in Backlog. Put hardware-dependent work in Waiting for device test until the named device has been used.

GitHub Issues are the durable record of scope and decisions. `TODO.md` is a readable, prioritized index of accepted open Issues. Each entry may include the short **What**, **How** and **Done when** description requested by the user; keep the detailed acceptance scope in the linked Issue. Keep links and checkboxes synchronized. A checked entry means the Issue is closed. Do not use TODO as a conversation transcript.

Pull requests are for review, not for recording ideas. Reference the Issue a PR implements. Use a PR when review before merge is useful or required.

## Implement and record changes

- Before editing, inspect the branch, Git status, relevant code and existing Issues or completed work.
- Identify affected components and protocols. Shared UI changes must preserve MeshCore and Meshtastic behavior.
- Add code comments selectively in English. Explain non-obvious protocol assumptions, invariants, retries, concurrency/state transitions, compatibility workarounds and safety guards. Do not narrate straightforward code.
- Build affected targets. Report compilation separately from physical PDA/bridge validation. Close device-dependent Issues only after their acceptance checks pass.
- Use English Conventional Commit subjects, at most 72 characters.
- Keep `CHANGELOG.md` concise and chronological. Update `README.md` for user-visible behavior, `CODEX_HANDOFF.md` for current technical state, and the plan/TODO when priorities change.

## Source updates, versions and product releases

- The current user-confirmed working milestone is **A116**: PDA `03-A116` / `0.3.116.0`, M5 **A116**, source on `main`. A87 remains a historical rollback.
- Keep remaining feature/device acceptance explicit. Working designation does not close untested Issues or create a product package/release automatically.
- B-series labels identify internal development candidates. A B-series source commit and changelog entry may be pushed when requested; this does not make it a product release. For the current B117 task, implementation and binaries remain local; only version/protocol/project information may be published separately.
- Do not create a B-series product ZIP, CAB, firmware download, version tag or GitHub Release unless the user explicitly requests that distribution. Do not install a development candidate to the SD card or flash it to the M5 unless requested.
- A-series release tags bind a validated source commit to the paired binaries. Create tags and GitHub Releases only after the user requests a release and source/binary identity and validation status are recorded.
- For an explicit request to prepare a product package, include the matching PDA EXE, ARM CAB, unified M5 firmware, instructions, checksums and empty data/log/backup/maps scaffolding. Never include personal data or map tiles. Preserve existing packages and protected A74/A76/A77 rollback references.
- A GitHub source push is not a product release. Push to the branch specified by the user/current task; do not switch to or publish a product version on `main` by assumption.

## Historical record and current state

`CHANGELOG.md` records changes, Git commits preserve implementation details, tags identify released source inputs and GitHub Releases hold requested downloads. If a historical build cannot be tied to a source commit or binary, record the identity as unknown instead of guessing.

Current direction (2026-10-14):

- A116 is the working main reference; A87 remains a protected older rollback.
- A116 includes the earlier Meshtastic UI/receive, BLE flow/map, channel-management and MeshCore QR/scanner work. Historical B94 staging is not the current device version. Feature-specific physical acceptance remains explicit in current open issues.
- B117 adds optional MC advert after synchronization and MT private-message receipt correlation locally. See [B117 scope](B117_ADVERT_AND_DELIVERY.md) and [ACK evidence](ACK_PROTOCOL_EVIDENCE.md); no deployment or product release is implied.
- One unified Bluedroid M5 firmware supports four A-button routes. The two normal PDA routes are BT>Bridge>BLE and WiFi>Bridge>BLE; TCP target routes are exposed through the PDA Expert menu.
- MeshCore and Meshtastic have separate protocol state and channel semantics. Check the other protocol after shared UI or transport changes.
- The accepted open work is indexed in `../../TODO.md`. Historical A74 BT and A76/A77 Wi-Fi references are protected and must not be overwritten or deleted.
