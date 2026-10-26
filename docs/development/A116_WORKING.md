> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# A116 working milestone

On 2026-10-14 the user confirmed the deployed A116 pair is the working A-series and requested replacing A87 as the primary reference. A116 is now the working source on main: PDA **03-A116 / 0.3.116.0** and unified M5 **A116**. A87 remains a historical rollback with its existing files/tags unchanged.

This promotion reconciles documentation and main source; it does not change PDA/M5 code or installed binaries. Code matches installed source `307c9896775ea76a127c369004b84672de1f94ac` by tree comparison; the complete source SHA is recorded in the private deployment build record and [paired deployment evidence](A116_PAIRED_BUILD.md).

PDA SHA256: `06904CA14F851764BB9E71CBA62B3B649AC29908BC585B174F7768471C3CD4AF`.
M5 application SHA256: `215878043BBD916E47D896064FC20738F67D2BFC393454BC114E1755C83A1224`.

Generic/Honeywell Compact Framework and M5 builds pass; PDA start/chooser, both EXE readbacks and M5 flash/hash/UART are verified. Internal settings/history/maps remain preserved. Working designation records the user's confirmation, while untested feature/device/RF acceptance stays open in TODO/Issues, including explicit list-removal testing.

No new CAB, ZIP, version tag or GitHub Release is created by this promotion. Downloads marked A87 are older rollback artifacts, not A116 binaries. No device writes, data cleanup or automatic RF messages occur here.

Publication review also omits one inherited historical contact-position capture and its preview because numeric GPS coordinates were visible. Other historical illustrations remain available.
