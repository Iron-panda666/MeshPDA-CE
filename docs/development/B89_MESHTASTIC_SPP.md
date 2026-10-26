> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B89 — Meshtastic SPP receive reliability candidate

Date: 2026-10-06. Internal B-series candidate; physical acceptance is pending.

## Evidence and diagnosis

The PDA SD DEV log recorded `PMB OK data_started` and entered the Meshtastic
binary COM4 session, but showed no subsequent framed RX/TX data. The M5 log
showed `PMB_DATA_START`, start of the Meshtastic BT data tunnel, and then the
PDA SPP client disconnecting. BLE setup and security had already succeeded.
This places the observed failure after bridge BLE setup, at or immediately
after the SPP command-to-binary stream handoff.

## Change

The Meshtastic stream transport sets a 500 ms serial read timeout and reads
through `SerialPort.ReadByte`/`SerialPort.Read`, rather than relying on the
COM port's `BaseStream` timeout behavior. Idle timeouts are treated as polls;
the `94 C3` frame parser keeps its partial header state, and payload reads
keep their offset until the rest of the frame arrives. TCP remains on its
existing blocking stream path. MeshCore does not use this Meshtastic frame
reader and is unchanged.

## Wi-Fi impact

Meshtastic over Wi-Fi does not use this SPP/COM receive path, so this specific
serial timeout issue should not affect it. Both routes share the 94 C3 frame
codec and the M5 BLE-to-node data path. The Meshtastic Wi-Fi route has not yet
been physically checked, so overall Wi-Fi compatibility is not claimed from
this change.

## Validation and deployment

- Compile the PDA, unified M5 firmware identifier and ARM CAB; verify the CAB
  contains the byte-identical portable EXE and package hashes.
- Prepare PDA B89 on SD H: with backup copies of both existing B88 EXEs and
  existing B88 notes retained. Do not flash M5: its B88 functional firmware
  is unchanged and compatible with this PDA-side modification.
- Physical acceptance pending: connect via BT>Bridge>BLE to a Meshtastic node,
  confirm the PDA stays online, receives initial configuration and fresh
  messages, and survives an idle period. Then independently check
  WiFi>Bridge>BLE with the same node. Recheck MeshCore BT and Wi-Fi routes.
- B89 is a local/internal candidate, not a public stable release. B88 remains
  the known M5 rollback image; A87 and protected A74/A76/A77 artifacts remain
  unchanged.
