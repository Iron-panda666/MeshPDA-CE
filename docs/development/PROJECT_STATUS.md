# Project and documentation status

2026-10-14. Working reference: **A116** on main and the devices. Development candidate: **B117**, local source/build only. See [B117 scope and acceptance](B117_ADVERT_AND_DELIVERY.md) and [historical identity audit](RELEASE_HISTORY_AUDIT.md).

## GitHub tracking

The [MeshPDA-CE Development project](https://github.com/users/Iron-panda666/projects/1) is **private**. Its status options are Backlog, Ready, In Progress, Waiting for device test and Done; Priority uses High, Normal and Low. Labels and milestones remain issue metadata. It imports accepted open repository issues and automatically adds new open issues.

The [B117 advert and delivery validation milestone](https://github.com/Iron-panda666/MeshPDA-CE/milestone/1) covers optional MC advert and existing/new MC/MT delivery acceptance. It references #48/#55/#64/#65; the maintainer has already closed #64/#65. Those states are preserved, and do not establish physical B117 acceptance.

Direct repository API inspection found **23 open issues and 37 closed issues**, excluding pull requests. A concurrent maintainer cleanup closed many issues; TODO follows those current states rather than the earlier 60-open search snapshot. #11 is documentation reconciliation in progress; #42 and #52 require further work/evidence. Hardware-dependent open issues retain explicit device acceptance.

## Critical-path comments

The B117 review adds focused English comments explaining acknowledgement identity, local versus peer receipts, routing NAKs from relays, protobuf field wire types, single submission after uncertain writes, session/history boundaries, monotonic timeout/cooldown, persisted future timestamps, and required versus optional synchronization commands. Straightforward UI statements are not narrated.

## Handoff and publication

Update CHANGELOG, CODEX_HANDOFF and bridge backlog without treating historical deployment statements as current. Runtime support is **Windows Mobile / Pocket PC with .NET Compact Framework 3.5**; generic Windows CE needs separate validation.

Implementation and binaries remain local under the user's B117 restriction. Only version/protocol/project documentation may be published separately. Do not move main's working A116 identifier, generate a development product ZIP/CAB, create a version tag/Release, deploy to PDA/M5, or send RF test traffic as part of this work.

Run the repository publication audit before staging or uploading. Never publish actual logs, contacts, channel keys/configurations, device settings, bonds, backups or precise numeric positions. Preserve all protected baselines and current device/user stores.
