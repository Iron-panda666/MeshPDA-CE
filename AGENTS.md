# Repository rules for AI contributors

Read `docs/development/WORKFLOW.md` before making changes.

## Privacy and clean publication

- Never commit or upload actual logs, raw captures, chat history, node/router/contact/Room lists, favorites, channel configurations/keys, stored app settings, BLE PINs, bonds, credentials or device backups. These are internal runtime data; every user builds their own lists and configuration.
- Never copy a PDA storage-card tree into a distributable build. Use explicit build-artifact allowlists. Source defaults and clearly synthetic protocol test fixtures are allowed; real device records are not.
- No published image, screenshot, diagram or banner may display precise numeric GPS coordinates, even in an illustrative screenshot. Approximate positions on a map are acceptable. Hide coordinate fields before capture or create a safe illustrative asset; do not publish raw captures.
- Run `python tools/audit_publication.py` before staging/pushing source or uploading build artifacts. Visually check new images too; a text audit cannot verify pixels.
- Preserve the user's maps and internal records/settings when deploying or cleaning the PDA. Keep the latest two rollback archives; back up and hash-verify older artifacts on the PC before removing them.

## Versions and device ownership

- The current deployed paired label is A116 for PDA/M5, from codex/node-reconnect (PR #30). Main retains A87 application source until explicitly merged. A87 remains a retained rollback reference. Keep source/build/deployment identity and hardware acceptance separate.
- COM3 is the M5StickC PLUS2 bridge; COM4 is the Heltec Dual node. Verify device identity before flashing; never flash the Dual as the M5.
- Preserve M5 NVS, bonds, PINs and network configuration during firmware updates. Do not reset node configuration or send test radio messages automatically.
- Local PDA list cleanup and connected-node list cleanup must be distinct, explicit user actions. Preserve favorites and own-node identity; report partial/unverified removals. Incoming adverts can repopulate lists.
