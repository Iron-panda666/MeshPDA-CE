> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B90: Meshtastic UI event delivery candidate

The PDA log `dev-20261007-114424.log` confirms successful BLE authentication,
MTU 247 and `PMB OK data_started` at 11:44:58. It then shows no Meshtastic
status or receive events until application shutdown at 11:59:04. This does
not establish that the radio worker stopped: those records are written by
the UI only after accepting the event arguments.

Both Meshtastic UI callbacks previously passed custom EventArgs through an
EventHandler BeginInvoke. They now capture the original sender and payload
in the callback closure, independently of the arguments supplied by the UI
runtime. Existing protocol and session checks remain in place. This is a
candidate correction for dropped UI events, not a hardware-confirmed cause.

Periodic PDA telemetry also reads the radio worker stage and received-frame
count directly, without relying on the event delivery path. This distinguishes
an inactive worker, transport wait, decode failure and invisible UI data.
The fields are per session and do not take the send lock during UI reads.

The change covers Meshtastic BT and Wi-Fi because both use RadioClient.
MeshCore transport and M5 firmware are unchanged. PDA B90 is compatible with
the currently deployed M5 B88; matching version numbers are not required.

Validation: legacy .NET Compact Framework 3.5 Release compilation. Physical
acceptance remains pending: verify status, node/channel configuration and
incoming traffic over BT, then Wi-Fi; check that MeshCore still connects.
The existing A-series protected baselines are retained. No claim is made
that B89's serial timeout change resolved the issue.
