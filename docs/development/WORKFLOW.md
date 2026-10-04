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

- The PDA and paired M5 firmware share one public A-series release identifier: `A##`. The PDA display/file metadata encodes it as `03-A##` / `0.3.##.0`; the M5 display and status response report the same `A##`.
- Temporary B-series IDs are internal, unstable debug builds. Do not publish B-series ZIPs, CABs, firmware or prereleases. Keep only a short failure summary in `CHANGELOG.md`; detailed diagnostics remain in Git history.
- A release tag identifies the exact source commit used to build both binaries. Use one annotated tag for the paired release (for example `meshpdace-A74`). Do not tag until binary-to-commit identity is verified; do not invent tags for incomplete historical builds.
- Create a GitHub Release from the tag when distributing a build. Mark test builds as prereleases, attach the matching portable ZIP, list the build commit and validation status. For this user's milestone workflow, include a CAB in the downloadable ZIP; distinguish CAB compilation from CAB installation validation.
- Standing user instruction: after “upni/nahraj vše na Git” at a milestone, build a downloadable PDA EXE + matching M5 firmware + CAB + empty log/data/backup/maps scaffold + instructions and SHA-256 manifest. Track the complete ZIP in `ReleasePackages/` so it can be downloaded from the repo; update `ReleasePackages/README.md` and the root README in the same change. Never include personal data or map tiles.
- Retain explicitly named feature milestones plus only the latest three A-series paired packages. Remove superseded packages, CAB checkpoints and local scratch folders that are neither milestones nor in the latest-three set.
- Permanent user exception: never delete A74 BT and A76/A77 Wi-Fi ZIPs, baseline images or source references/snapshots. Do not overwrite them with rebuilds; this protection overrides rolling retention.
- Push reviewed source and documentation changes to `main` under the user's standing instruction. Publishing or replacing a binary GitHub Release is a separate release action.

## Historical record

`CHANGELOG.md` is the release/change history; Git commits are the detailed implementation history; tags bind a shipped version to an exact commit; GitHub Releases hold user-downloadable artifacts. If a past version cannot be tied to a particular commit or binary, record the gap as unknown rather than guessing.

## Current baseline (2026-10-04)

- Previous connection milestone is A79: PDA `03-A79` / `0.3.79.0`, one M5 firmware reporting `A79`. Both BLE routes and WiFi-to-BT switching without reboot were initially confirmed in its internal B79 candidate. A79 rebuilds public metadata; this publication does not update devices. Fresh RF reception, prolonged/reverse switching/TCP-target/exit/reconnect and CAB installation remain separate checks.
- Both BLE routes use one Bluedroid host. `m5stickc_plus2_bt_bridge` is the default and the only packaged firmware, supporting all four A-button modes. Historical Wi-Fi-only A76/A77 used NimBLE; retain their protected references.
- Current paired download is A82 (clock/chat/contact update). Retain milestones A52/A54/A74/A79/A82 and latest three A78/A79/A82, plus permanently protected A74/A76/A77 references. Internal B64–B74/B79 are debug history, not published packages; CHANGELOG keeps a short failure summary.
- MeshCore is the primary development focus; Meshtastic remains supported and requires regression checks.
- Use one annotated source tag for the current exact PDA/M5 pair: `meshpdace-A82`; retain `meshpdace-A79` unchanged. Compile/commit RC before `tools/build_release.ps1`; the helper rebuilds EXE, unified BIN and matching CAB from clean committed inputs. The ZIP includes the source commit and input hashes. Do not invent historical source tags.
- The current accepted backlog is summarized in [`../../TODO.md`](../../TODO.md). #17 tracks adverts; #18/#19 track clock/real channel creation; #20 tracks Android-configured channel reload; #21 tracks overheard repeats; #22 tracks missing fresh Public/#test replies. Preserve the functional milestone while investigating these independently.
- The GitHub Project and first milestone are not created yet. The authenticated GitHub connector available in this environment can create Issues but not Projects/Milestones; complete setup from the signed-in GitHub UI.
