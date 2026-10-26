> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# A116 paired PDA/M5 build

The user requested continuing with A-series labels and matching PDA/M5 versions. PDA is **03-A116 / 0.3.116.0**; unified M5 reports **A116**. A87 remains a protected rollback. Naming is separate from pending native acceptance; no new CAB, ZIP, tag or GitHub Release is created here.

## Behavior and privacy

Retain B116 message details/duplicate fixes and earlier routes, regions, telemetry, profiles, emoji, map and DEV work. M5 changes its label only, retaining B100 four-mode bridge behavior.

SET DATA Clear lists separates PDA-only, connected-node-only and combined cleanup. Preserve local/node favorites, own identity, settings, channels/keys and history. MC requires complete sync and serial full-key read/delete/NOT_FOUND verification with private backup. MT reads a fresh bounded NodeDB, saves its frames privately, obtains a secure session passkey, removes only unprotected numbers and verifies a fresh NodeDB. Session loss/error/timeout stops without replay; combined PDA cleanup follows verified remote completion. Adverts may repopulate lists. Internal lists are not cleared during deployment.

AGENTS.md forbids publishing actual logs/captures, lists, favorites, channels/keys, stored settings and backups. Every user creates their own state. Expanded ignores and tools/audit_publication.py inspect source/archives; staging must use an explicit artifact allowlist, never copy the card tree. No image may display precise numeric GPS coordinates; approximate map positions are acceptable. Two coordinate-bearing historical mock PNGs are replaced by safe synthetic SVGs. Image pixels still require review; text scanning is not an OCR guarantee. Protected historic package hashes are retained; audited runtime folders contain no user records (A74 small README scaffolding is explanatory text).

## Validation and device checkpoint

Generic/Honeywell CF builds and previous feature/admin/composer/routing/reception/receipt/navigation/map/preferences/health cases pass. Fourteen production MT cleanup transaction cases cover protection, backup-before-write, authorization, readback/reappearance, timeout/disconnect and own-node encoding; existing local cleanup rollback checks pass. Native destructive testing remains #63 and must use disposable records, not internal lists.

M5 build succeeded. Existing partition bytes match; application-only COM3 flashing at 0x10000 is hash-verified. Original B100 full 8MB flash/NVS backups are private on PC. Comparing 149 NVS values finds only the boot counter changed; settings/bonds remain. UART confirms fw=A116. Firmware SHA256: 215878043BBD916E47D896064FC20738F67D2BFC393454BC114E1755C83A1224.

Private pre-update PDA history/log capture confirms one pair of identical incoming rows with equal sender timestamp, without establishing RF/transport origin. No history is deleted. PDA A116 is installed at both Storage Card2 EXE paths with staged and final readback SHA256 06904CA14F851764BB9E71CBA62B3B649AC29908BC585B174F7768471C3CD4AF. Native bootstrap records chooser ready and APP start A116. Build metadata identifies source 307c989. Internal data/settings/maps are preserved. Older B111 rollback, old logs and one stale screen capture (52 files, 9,964,372 bytes) were independently PC-backed-up/hash-verified before removal. Exactly two rollbacks remain: before-A116 (B113) and before-B113 (B112). No actual node/PDA list cleanup was executed.

Next-build priorities: regions #57, optional after-sync advert #64, MT delivery confirmation #65. Automatic advert and MT receipts are not implemented in A116. Native feature acceptance and subsequent deployment evidence are recorded separately.
