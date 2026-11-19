# Privacy and A116 packaging maintenance — 2026-10-25

Current working runtime remains A116; unpublished local A117 changes are not part of this publication. Personal BLE-address examples were removed. Private screenshot identities were replaced with existing synthetic/disconnected illustrations, not invented successful connections. Raster and embedded-image metadata were checked; both guides were rebuilt with project metadata and redistributable Bitstream Vera fonts.

The package includes the original accepted PDA EXE (06904ca14f851764bb9e71cba62b3b649ac29908bc585b174f7768471c3cd4af) and M5 application (215878043bbd916e47d896064fc20738f67d2bfc393454bc114e1755c83a1224), read back from the card and COM3 respectively. Reading M5 used its bootloader and returned it to normal operation; no flash/NVS/configuration write was performed. The new CAB embeds the identical EXE and decoder; installation was not tested on a PDA.

The installer/package carries third-party notices, GPL-3.0-only for original project code, copyright/scope and remaining license review, A116 source materials and the reconstructed A116 Arduino/BLE patch sources. New source asset metadata is sanitized; source rebuilds may produce different hashes. Original accepted runtime binaries retain build-environment paths. They are not silently rewritten or described as privacy-neutral rebuilds.

Old ordinary A52/A54/A79/A82/A87 ZIPs leave the current catalog after hash-verified private backup. Version history stays in CHANGELOG/Git/releases. Protected A74/A76/A77 ZIPs, firmware and source references are unchanged. A87 remains privately archived and available in historical releases. No Git history, old release asset, node configuration or user data was rewritten.

New commits use the GitHub noreply identity. Historical author email metadata remains in old commits. Third-party author notices are preserved. A116 working status does not imply completion of every feature/device/RF issue, and the maintainer subsequently selected GPL-3.0-only for original project code. Meshtastic provenance and the Honeywell-linked binary combination still require review; see LICENSE_STATUS.md.
