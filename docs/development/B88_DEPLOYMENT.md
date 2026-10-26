> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B88 deployment checkpoint — 2026-10-05

The user explicitly lifted the local-only restriction before this deployment.

| Component | Exact candidate | Result |
|---|---|---|
| PDA SD H: | B88 / 0.3.88.0, source `1bc8960361edf9fd8cb807ae21b98acb6d00e762` | Both launchable EXEs byte-identical; matching CAB prepared |
| M5 COM3 | B88, same source | App-only flash at 0x10000 verified; live status B88 / BT_BLE |
| Heltec COM5 | `1.17.1-dual+254df8`, source `254df8cb54c15cdb2f7c0ce35c67abef40789901` | App-only flash verified; extended USB status and raw RF RX observed |

PDA EXE SHA256: `fcb73874d225a14082d05dbd81fdcca6c531d6064f4d0ce3879341f38461480b`.
Paired ZIP SHA256: `d2cf33262f543796c19b49247191e71f113c86eb861629b0867040f441d5d037`.

Before writing, full 4 MiB M5 and 8 MiB Heltec backups were saved privately.
Both partition tables matched the build; valid OTA selector identified app0.
Only application flash was written, without erase, partition/NVS/filesystem
replacement or configuration commands. Existing node setup is retained; Android
reinitialization is not required. Flashing intentionally restarts each device.

SD preparation backed up 110 non-map files privately. All 98 existing runtime,
backup and PIN files checked after installation kept identical hashes. No maps
were written/deleted. Old CAB/README files remain historical; use the B88 pair.

Checks: native resource/MSBuild3.5 PDA build; PlatformIO unified M5 and normal
WSL3 dual builds; CAB contains the exact portable EXE; package CRC/hashes;
offline advert queue/protocol and dual-monitor status/framing checks.

Post-flash Heltec status showed boot `365f3c94`, 75 seconds uptime, free heap
95008 bytes, seven raw RF receptions, zero radio receive errors and zero inbox
drops. BLE/PDA was not connected during this capture. The node's UTC was stale;
the PDA's existing UTC read/set/readback is needed after reconnect (no new USB
time write was added). M5 boot/status passed, but no complete PDA path was tested.

This is **B-series development**, not a new A working milestone. Still required:
known-advert field refresh on PDA, MeshCore both BLE routes, prolonged RF receive
comparison, protocol switching and Meshtastic complete configuration/large
frames/TCP routes. Seven packets do not prove the prolonged silence fixed.

Private raw evidence/backups: local `tmp/deploy-B88`, sibling
`local-backups/B88-diagnostics` and `captures/B88-after.jsonl`. These files are
excluded from Git and downloadable packages. A87/A74/A76/A77 remain protected.
