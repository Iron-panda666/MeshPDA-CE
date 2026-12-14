# Connection flow before legacy publication

2026-12-14. Source-level follow-up for [issue #69](https://github.com/Iron-panda666/MeshPDA-CE/issues/69), based on the A119 candidate. These edits do not replace the already packaged A119 binaries or establish new hardware acceptance.

## Changes

- Both protocol choices continue to open CON after restoring their separate profiles. Offline contacts, messages and maps remain accessible through the existing navigation.
- The normal BLE routes expose **BLE Scan -> select node -> Connect**. The second generic Connect button is hidden inside the shared layout routine, so another layout pass cannot reveal it. Expert TCP/proxy routes retain their generic Connect action.
- Disconnect stays available. In a BLE route it fills the action row vacated by the duplicate Connect button; its node-release command is unchanged.
- CON shows bridge progress and protocol/session status. Connection and asynchronous Connected notifications no longer force DEV or interrupt a user who has already opened offline content. DEV remains accessible deliberately through existing status/settings controls.
- The BLE PIN editor's completion caption is English `Done`, matching its other controls.
- M5 Wi-Fi setup and image-decoding workers no longer call `Thread.IsBackground`, which is unavailable on some deployed Compact Framework runtimes. Their existing bounded commands, cancellation and ownership rules are retained.

## Verification

`tools/check_connection_flow.py` checks the actual source for both startup paths, saved-profile restoration, canonical action labels, layout visibility, retained Disconnect, in-context progress and absence of forced diagnostic navigation. These are source guards, not simulated UI acceptance.

The real Compact Framework 3.5 Release target is built separately into an isolated output directory. The A118 setup/channel synthetic suite remains applicable because transport and packet code are unchanged by this follow-up.

## Remaining device acceptance

Keep issue #69 open with native acceptance pending. On QVGA and VGA/landscape, check both first/returning launches, long progress text, SIP/HW navigation, scan cancellation/no results, selected and saved node profiles, both BLE routes and the Expert TCP/proxy routes. Verify that tapping Disconnect actually releases the node before another scan. Check unavailable M5, busy node, wrong PIN and reconnect with the related issue #49. No physical tests, radio messages, node reconfiguration or deployment are performed by the source checks.
