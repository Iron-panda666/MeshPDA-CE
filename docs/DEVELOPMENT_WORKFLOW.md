# Development workflow

This is the working agreement for MeshPDA-CE. Keep developer-facing documentation and code comments in English, with one intentional exception: maintain `NAVRH-CZ.md` as the Czech-language counterpart to `NAVRH-EN.md`. In-app UI may also be translated.

## Capture and prioritize work

1. Record a reproducible defect with a **Bug report** Issue. Use a **Feature request** Issue for a new capability or design proposal. Keep one independently verifiable outcome per issue.
2. Include the exact PDA/firmware version, device and OS, protocol, steps, expected result, actual result and relevant evidence. Redact private contact data, credentials and keys from logs.
3. Link issues to the GitHub Project board and use its Status field: `Backlog`, `Ready`, `In progress`, `Waiting for device test`, `Done`.
4. Use repository labels to identify the type (`bug`, `enhancement`, `documentation`) and component/protocol (`meshcore`, `meshtastic`, `bridge`, `map-prep`, `shared`, `needs-device-test`). Create missing component labels in GitHub before relying on them.
5. Use a milestone only for a coherent delivery or validation target. Do not use milestone names as substitute version numbers.

## Project board

Maintain one GitHub Project named **MeshPDA-CE Development**. Its default view is a board grouped by `Status`; include Issue title, labels, priority and milestone. Keep Ideas and accepted work in `Backlog`, move only scoped work to `Ready`, and put hardware-dependent work in `Waiting for device test` until the named device has been used.

The Project is a live work view. GitHub Issues remain the durable record of problems and decisions. `TODO.md` is intentionally maintained as a concise, prioritized index of accepted open Issues, not as a second detailed task database. Keep its links and checkboxes synchronized when Issues are created, reprioritized, completed or deferred; a checked entry means its Issue is closed. Do not copy full issue descriptions into `TODO.md`.

Pull requests are for reviewing proposed changes, not for recording TODOs. Every PR should reference the Issue it implements; use a PR when review before merge is useful or required by the work. A small direct-to-`main` change still needs an Issue when it belongs to the accepted backlog, and its `TODO.md` entry is checked only after the Issue is completed/closed.

## Implement and record changes

- Before editing, check branch/status, inspect the relevant code and search for an existing Issue or completed implementation.
- Label work in the issue by affected component and protocol. Shared UI changes must preserve both MeshCore and Meshtastic behavior.
- Add code comments selectively: explain non-obvious protocol assumptions, invariants, retries, concurrency/state transitions, compatibility workarounds and safety guards. Do not narrate straightforward code. Keep comments in English and update them when behavior changes.
- Build affected targets. State compile results separately from physical PDA/bridge validation. Attach sanitized evidence to the Issue and close it only when its acceptance checks are met.
- Use English Conventional Commit subjects. Reference the relevant Issue; use a closing keyword only when the work fully satisfies that Issue.
- Keep `CHANGELOG.md` as the concise, chronological product history. Update `README.md` for current public behavior, `CODEX_HANDOFF.md` for the current technical state, and this workflow/plan only when their guidance changes.

## Versions, tags and downloadable builds

- The PDA display version (for example `Ver. 03-A61` / `0.3.61.0`) and bridge firmware version are independent. Keep them independent in filenames and release notes.
- A release tag identifies the exact source commit used to build that binary. Use annotated tags, for example `pda-v0.3.61` and `bridge-v0.2.19-dev`. Do not tag a version until the binary-to-commit relationship is known. Do not invent retroactive tags for incomplete historical builds.
- Create a GitHub Release from the tag when distributing a build. Mark test builds as prereleases, attach the matching portable ZIP, list the build commit and validation status, and include a CAB only for a stable, device-validated PDA build.
- Source Git normally contains source, small assets and documentation; new EXE/ZIP/CAB packages and map datasets are excluded from source commits. Standing user instruction: when the user says “upni/nahraj vše na Git” after a milestone, also build a ready-to-download PDA EXE + matching M5 firmware ZIP with log/data folder scaffolding and a CAB, then make that package retrievable from GitHub (as a tracked `ReleasePackages/` ZIP or release asset). Clearly label experimental packages and their unverified status. Keep `ReleasePackages/README.md` accurate and label older files as historical.
- Push reviewed source and documentation changes to `main` under the user's standing instruction. Publishing or replacing a binary GitHub Release is a separate release action.

## Historical record

`CHANGELOG.md` is the release/change history; Git commits are the detailed implementation history; tags bind a shipped version to an exact commit; GitHub Releases hold user-downloadable artifacts. If a past version cannot be tied to a particular commit or binary, record the gap as unknown rather than guessing.

## Current baseline (2026-10-01)

- Packaged PDA baseline is A63 / `0.3.63.0`; the active experimental branch has PDA candidate B71 / `0.3.71.0` (compiled, not yet tested on device).
- Bridge `0.2.20-dev` remains the packaged/default firmware baseline. The experimental B64 environment builds `0.2.72-meshcore-cccd-auth`; B70 PDA logs confirmed pairing and BLE scan over COM4 but BLECONNECT timed out. B71 increases the PDA wait to 30 seconds; verify on hardware before claiming end-to-end operation.
- MeshCore is the primary development focus; Meshtastic remains supported and requires regression checks.
- Bridge tag/release `bridge-v0.2.20-dev` exists; do not tag unverified B71 or experimental firmware until each binary is tied to its exact source commit. Historical numbering gaps remain tracked in Issue #4.
- The current accepted backlog is summarized in [`TODO.md`](../TODO.md). Open Issues #1–#14 cover field validation, Map Prep, focused comments, release history/tags, Project setup, MeshCore flow, Meshtastic telemetry, persisted settings, legacy backlog, bridge validation, GPS/privacy behavior, the photo guide and BLE scan performance.
- The GitHub Project and first milestone are not created yet. The authenticated GitHub connector available in this environment can create Issues but not Projects/Milestones; complete setup from the signed-in GitHub UI.
