> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B108 SET transition and local node cleanup

PDA **03-B108 / 0.3.108.0** retains **M5 B100**. Implements [first SET paint #40](https://github.com/Iron-panda666/MeshPDA-CE/issues/40) and [local cleanup #44](https://github.com/Iron-panda666/MeshPDA-CE/issues/44).

## Video evidence and SET rendering

The user's 5.53-second recording shows native CONNECTION/CLOCK headers over the old CONTACT canvas from about 2.3 to 4.2 seconds; by about 4.6 seconds SET is complete. This is a partial page transition, not contact loss. The video and extracted frames remain private and are not committed.

SET captions and selection styling now prepare before visibility changes. Translation skips unchanged captions. Logical control order is cached after the original layout capture; a reentry guard prevents native AutoScroll/Resize from starting another partial layout. Bounds/header captions change only when necessary. SET paints its full background and refreshes the first completed page, with a first-show duration in the existing private DEV log.

No WM_SETREDRAW workaround, new viewport/scroll model or larger synchronous contact load was introduced. Existing 24-row startup slices, hardware menu selection, B107 chooser and accepted Amber/RAW remain.

## Clear nodes / contacts

Previously ClearNodesClick cleared only the helper node list. MeshCore authoritative contacts/rows and SD storage remained and rebuilt the view; favorites in the helper view were also cleared. MT did not immediately persist that removal.

B108 builds a plan from the active protocol's full local cache. Favorite protection uses either MC contact or view-model flags; own-node identity is also retained. MT uses node favorite/local identity. The existing confirmation shows the removal count and explains that live radio updates can add entries again. The plan is recomputed after the modal dialog so newer favorite changes are respected.

A complete kept-row snapshot is staged before memory/view deletion. Existing serialization/header formats are shared with normal saves, retaining favorite notes, aliases, identity, positions and history metadata. The old primary file moves to a unique `.before-clear-*` backup; failed promotion restores it. If rollback itself fails, the error identifies the retained backup. A failed staging/promotion never reports success or applies the RAM-removal plan.

After primary commit, authoritative MC contacts and row indexes, helper lists, selection, map popup and counts update together. Favorite/router subset exports refresh via their existing format on staging files, then snapshots; subset failure is reported separately from the already saved primary result. MT marks its protocol state for normal later saving. Chat history and radio configuration remain intact; no radio delete/write command is sent.

Cleanup is blocked in Demo, while startup stores are loading, and after detected unreadable/limited restore records, because unloaded favorites cannot be safely classified. Favorite/own rows survive regardless of the active visual filter. Only the active protocol's local database is touched.

## Verification, 2026-10-12

- Genuine CF Release with device-owned Honeywell scan assembly passes.
- `tools/check_local_node_cleanup.cs` passes mixed MC string/MT numeric IDs, favorites and own identity, repeated/empty plans, duplicate-key rejection, metadata retention after reload, complete pre-clear backup, staging failure, locked file, promotion rollback and retained backup when rollback fails. Tests use isolated synthetic files under `tmp`; no real contact cleanup was triggered.
- Dock connectivity returned. Both Storage Card2 EXEs have read-back SHA256 `486A521C4795D4F1884854B8A116F7D018831676D1C4B5047C41B4A75FEA1C72`; B107 rollback is retained in `_archive-before-B108-20261012`. Native bootstrap records chooser ready and APP start, and a QVGA capture shows the protocol choice.
- Native first SET transition and user-confirmed clear/restart behavior remain pending. No real contact clear was automated.
- M5 B100/COM4/maps/settings/history unchanged. No ZIP, CAB, tag or GitHub Release.

## Separate telemetry finding

The user's private B107 MeshCore log records `telemetry request` at 09:34:44, followed by command 0x0A (SyncNextMessage) and inbox-empty. Source confirms that the selected-contact action polls the local inbox rather than sending remote telemetry. PushTelemetryResponse 0x8B is currently generically logged. This does not prove any independent peer-initiated attempt, but confirms that this particular PDA action sent no request to the peer. Track actual request/response/error/timeout work separately in [#45](https://github.com/Iron-panda666/MeshPDA-CE/issues/45); B108 does not fix it. Private names, keys and chat content remain outside Git.
