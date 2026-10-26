> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B101 stable DEV scrolling and diagnostic cards

PDA **03-B101 / 0.3.101.0** retains the **M5 B100** wire contract. This is a PDA-only development candidate, tracked in [#35](https://github.com/Iron-panda666/MeshPDA-CE/issues/35). No bridge flash or radio configuration change is needed.

## Report and fix

The user reported periodic DEV jumping in B100. `RefreshFixedDevLayout` reset `AutoScrollPosition` to zero and restored it on every dirty update, including normal bridge status refresh. Native CE controls could paint the intermediate top-of-page position.

B101 renders the entire DEV viewport into a reusable bitmap and draws that completed viewport as one image. Background erasure is suppressed because the completed image covers every pixel. A separate native scrollbar owns the reading position. Existing labels remain hidden data sources; changing content no longer moves native child windows or participates in AutoScroll. Layout anchors the visible text block when content above changes height and clamps when the document becomes shorter. Resizing disposes/replaces the backing bitmap; closing releases it and the header font. Normal bridge/radio behavior is unchanged.

Two intermediate native-control B101 attempts compiled but failed real CE testing with overlapping/clipped controls, including a WM_SETREDRAW attempt. The user reported both regressions. B100 was restored before replacing the DEV implementation with a single painted viewport. These intermediate EXEs remain private diagnostic artifacts, not published reference builds. B100 rollback copies remain available.

## Presentation

Fixed, non-collapsible section cards group synchronization/identity, node/connection, Events, RAW and telemetry/details. Cards have thin borders and a blue accent; section headers use theme-aware background bands, left inset and vertically centered captions. DEV/Synchronization uses a larger font and is vertically aligned with Demo. Known synchronization phases retain the real progress track; unknown totals show no invented completion. The original clickable version joke remains unchanged.

Status meanings, colors, health heartbeat, forwarded TX/RX, last RX and session own-advert behavior are unchanged from [B100](B100_BRIDGE_DEV.md). Events and RAW retain full wrapping; there are no new log filters or RF commands. Theme-aware cards use simple rectangles without new UI dependencies. Painted Demo/version/dismiss-notice buttons invoke the original handlers; dismissing a reconnect notice does not stop recovery. The ten-tap joke is retained.

## Verification

Genuine CF Release with device-owned Honeywell scan assembly builds. Both existing Storage Card2 executable paths are staged with SHA256 read-back checks, retaining B100 binaries in `_archive-before-B101-20261012`. Maps, preferences, contacts, history and dependencies remain intact. M5 is still B100 and COM4 is untouched.

Native startup and Honeywell 240x320 card/scroll rendering pass. The user confirmed the buffered version looks better and requested further flicker reduction and header alignment; those refinements are implemented. Full live MC/MT updates, VGA, both themes and residual flicker remain acceptance checks. Do not equate a passing compile or one screenshot with verified elimination of all flicker.
