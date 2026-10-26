> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B88: contact refresh and receive-silence investigation

## Observed defect

The inspected SD contained 364 cached contacts plus the local node. The displayed
365 was not evidence of a hard limit. Known-contact `PUSH_ADVERT` (0x80) carried a
full public key, but PDA logged it without fetching the updated name, advert
timestamp, position or route. New full `0x8A` adverts were already handled.

## Implementation

- Queue read-only GET_CONTACT_BY_KEY (0x1E), including when the node has
  auto-added a key that PDA has not cached yet.
- Coalesce repeated keys, preserve FIFO ordering, cap pending keys at 128,
  allow one active command and at most one new request per second. A fresh
  advert during a read can schedule one follow-up. Overflow is counted/logged;
  that key waits for a future advert rather than causing a full sync storm.
- User/startup commands, contact sync and due inbox polls take priority.
- Match the full 32-byte key and require a complete contact reply (>=144 bytes).
  Ignore mismatched/truncated replies. Absolute five-second timeout cannot be
  extended by unrelated RF pushes. Errors/timeouts back off ten seconds and
  keep cached data; no automatic full resync, node write or reconnect.
- Clear pending refreshes on session shutdown. Existing notes, favorites,
  unread state and message metadata survive the contact merge. Persist in the
  existing delayed contact snapshot path, including new `0x8A` adverts.

## Checks

PDA compiles using .NET Compact Framework 3.5. Offline checks:

```powershell
& C:\Windows\Microsoft.NET\Framework\v3.5\csc.exe /nologo /out:tmp\check_advert_refresh.exe tools\check_advert_refresh.cs MeshPDA-CE\Core\AdvertRefreshQueue.cs MeshPDA-CE\Core\MeshCoreProtocol.cs MeshPDA-CE\Core\ChannelKey.cs MeshPDA-CE\Models.cs
& .\tmp\check_advert_refresh.exe
```

Passing checks cover 10,000 repeated adverts, capacity overflow, duplicate at
capacity, tick wrap, backoff, FIFO, session clearing and full-key reply validation.
Physical acceptance: receive an updated known advert, confirm contact/map fields
and local notes/favorite, keep channel/DM reception responsive, reconnect to
another node and confirm no queued requests from the previous session.

## Separate radio investigation

The long receive gap also lacked raw RF events while inbox queries continued.
This contact fix does not establish a cause or cure for that gap. The separate
private Heltec Dual candidate adds cumulative RF/inbox counters, last raw receive
time, receive errors and a software radio state/latched IRQ snapshot to USB
status. It does not change AGC, the radio preset or recovery policy. Compare
simultaneous local traffic on two nodes before claiming the radio fault fixed.

Personal SD logs, contacts and flash backups remain outside Git and packages.
