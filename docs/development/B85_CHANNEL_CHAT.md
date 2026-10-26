> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B85: channel navigation and per-conversation state

Date: 2026-10-04. Local candidate: PDA `03-B85` / `0.3.85.0`, unified M5 identifier B85. A82 remains the published release. User requested implementation of the agreed CAN/MSG design.

## Implementation

- Replace MSG Public with Channels (CAN if the tab is narrow). Keep Contacts and Room. Reuse the existing title strip as a button, so the chat does not gain another vertical row.
- Contextual `<` / `>` and hardware Left/Right cycle configured, loaded MeshCore slots or private conversations. Channel order is ascending slot with wraparound. Room never switches into a DM through these arrows. Hide `x` outside selected private conversations and reclaim its width on QVGA.
- Title picker uses a native scrollable ListBox, Open/Cancel and Enter/Esc. Its bounds recalculate on resize for QVGA/VGA/landscape. It snapshots the loaded choices and unread counters when opened; selection revalidates the slot before opening. It issues no companion commands.
- Keep an explicit channel slot for picker/arrow selection. TX and message filtering use this slot, so duplicate names are not routed to an arbitrary channel. Legacy CAN shortcuts still resolve by name and retain the ambiguity/unconfigured guard.
- Count received messages by actual channel slot; keep a separate legacy name counter for unindexed local history. Read clearing affects only the selected slot, not every channel. CAN name rows aggregate matching slots; the picker displays per-slot counts. Update the overview total from these counters.
- Preserve draft/scroll state using a displayed-view key independent of the currently mutated recipient/tag. This ensures a caller can select the next recipient before SetChatTab without saving the old text into the new room. Store only nonempty drafts/nonzero scroll positions; do not copy chat history or add a runtime file. State is session-only.
- CAN row taps open MSG directly. Existing CAN local Add/Delete behavior remains; real channel configuration is tracked separately.
- Background DMs keep the selected recipient unless the user enabled automatic opening. Contacts returns to the last selected private room. Opening a contact no longer clears its restored draft. Room/empty private selection cannot accidentally send through Public.
- PDA title, assembly/native resource and both bridge build overrides use B85. M5 executable source is unchanged; its version metadata alone advances. Existing B84 bridge firmware is compatible, and no node firmware change is needed.

## Acceptance boundary

Compile the PDA with legacy .NET Compact Framework 3.5 MSBuild and the unified M5 with its pinned PlatformIO environment. Compilation and CAB byte identity are build evidence only. No automated tests were requested/run, and no B85 SD update, flash, RF send, GitHub push or release publication is part of this request.

Physical acceptance remains: #test/#praha wraparound; title picker and unread clearing; drafts and scroll restore across channel/contact/CAN/MSG switches; background DM recipient stability; editor key behavior; one/no channel; QVGA/VGA portrait/landscape and modal-list reception. Keep protected A74 BT/A76/A77 Wi-Fi baselines and deployed B84 candidates intact.

## Local build record

- Exact build source: `e8caa802f303789e0df86c60baa2af275548a4b0`. PDA Release compiled without platform warnings after retaining resize handling on the supported Panel event. File/assembly version is `0.3.85.0`.
- Unified PLUS2 PlatformIO compile succeeded in49.49s: static RAM65,024 bytes and flash1,839,157 bytes. This is compile-time size, not measured runtime heap. Its functional firmware source remains identical to B84.
- EXE605,184 bytes, SHA256 `54fba36c674002bd2b154bebed53ae131ed1738c5730ca629d4f21ccc977e8e9`. CAB606,890 bytes, SHA256 `4a63764c943389a5b29db5cbe836efc5970e1481d11645f1e00e847fcc0f6ec6`; extraction contains exactly one identical EXE.
- M5 application BIN1,845,728 bytes, SHA256 `aa0674c4c56dc96298ae6c589f6776ced63373c838b33e633f6fa4d0b4b6d30f`.
- Local candidate: ignored `tmp/B85-channel-chat/candidate-e8caa80`, including EXE/CAB/BIN/ELF/source ZIP and BUILD_RECORD. App ZIP `MeshPDA-CE-Ver-03-B85-ChannelChat-Candidate-e8caa80.zip`,1,976,003 bytes, SHA256 `f1c98b74b5b2ea8353981fa31d401d30e8a33552e892c8d32cc69abc4f3b17f0`. It includes empty scaffold folders and channel/chat instructions, no personal stores or map tiles.
- No automated tests run; physical UI acceptance is pending. No B85 SD write, M5/node flash or GitHub publication performed.
