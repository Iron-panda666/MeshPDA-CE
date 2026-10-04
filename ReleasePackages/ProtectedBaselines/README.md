# Protected bridge baselines

User instruction, 2026-10-03: never delete these images, their A74/A76/A77
source ZIPs, or the A76/A77 source snapshots during latest-three cleanup.
They are permanent reference/rollback artifacts, outside rolling retention.
Do not overwrite them with rebuilt binaries. `MANIFEST.json` records their hashes.
Run `py tools/preserve_bridge_baselines.py` to verify them.

- BT-A74.bin: preserved Bluedroid bridge milestone. The reported successful
  field run used preceding B74 firmware; an exact match to this rebuilt A74
  image/source is not established.
- WiFi-A76.bin: NimBLE image with user-confirmed contacts, channels, ON and
  responsive menus. Incoming message delivery was not yet verified.
- WiFi-A77.bin: NimBLE follow-up with observed connection/initial sync.

The A79 unified milestone and its internal B79 candidate must not replace these files.

`SourceReferences` also preserves firmware source/configuration from the
local A76/A77 snapshots and Git BT milestone `79a38fa`, each with a hash.
Their provenance does not prove exact reproduction of the original binaries.

Git preserves the reference files' original CRLF/LF bytes using `.gitattributes`.
Their committed blob hashes match the manifest. Do not normalize or reformat
these snapshots; verification also works on a fresh clone without local `tmp`.
