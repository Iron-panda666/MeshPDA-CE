> Historical version note. For current installation/status see [CURRENT_STATUS.md](CURRENT_STATUS.md).

# B94: MeshCore contact QR and Honeywell scan

Date: 2026-10-08. B94 is an internal PDA development candidate; A87 remains the retained working milestone.

## Behavior

- `SET > CONTACTS` can display the connected MeshCore identity as a QR contact URI. The QR contains the public contact name, 32-byte public key and contact type; it does not contain the private identity key.
- Import accepts the current `meshcore://contact/add` URI, a complete 64-character public key, or the legacy `meshcore://<hex advert packet>` format. A public-key URI is saved in the PDA contact store. When a MeshCore companion session is active, the PDA queries the node, adds the contact if absent, then reads it back by key before reporting success. Legacy advert-packet imports are delegated to the node's `CMD_IMPORT_CONTACT` command and followed by a contact refresh.
- Honeywell DecodeAssembly is compiled in only when its locally installed SDK assembly is present. The scanner is opened only in the contact import dialog. The user must tap **Enable scan** before the Honeywell scan key starts a decode; closing the dialog releases the decoder. Without the SDK, manual text/key import remains available.
- If node storage is full, removal is offered only from a complete contact snapshot. The candidate must be a non-favorite repeater, last advertised at least 30 days ago, with no unread messages and no recorded direct-message history. The user confirms the removal. Only the node's copy is removed; the PDA's saved contact record remains. If the complete snapshot or a safe candidate is unavailable, nothing is deleted.

## Build and distribution

- PDA version: `03-B94` / `0.3.94.0`.
- Build: Release, VS2008/.NET Compact Framework 3.5-compatible MSBuild; Honeywell DecodeAssembly reference resolved from the local Honeywell Windows Embedded Handheld SDK installation.
- The vendor SDK assembly is not committed to Git. `HSM.Embedded.Decoding.DecodeAssembly.dll` is copied beside the Release executable for this local SD deployment. A device still needs the compatible Honeywell decoding runtime installed.
- The B94 executable and decoder assembly are copied to both the root of SD volume `H:` and the existing `H:\MeshPDA-CE` app folder. A pre-update copy of each old executable is retained under `H:\MeshPDA-CE\backup\Before-B94-Deployment-20261008`.
- `H:\maps` contains 528,528 tile files (5,016,221,408 bytes). Recursive deletion was attempted after resolving the exact path but rejected by the local file-operation guard; the tiles remain. `HoneywellSoftwareDownloaderDMSetup.zip`, settings, app data, logs, backups, and `H:\MeshPDA-CE\maps\README.txt` remain intact.
- No M5 firmware was changed. No B94 product ZIP, CAB, Git tag or GitHub Release was created. The source and documentation are pushed on the development branch.
- Compiled source commit: `155f36993b23937e628220672db2d889f25321c8` on `codex/meshcore-mtu-compatibility`. Deployed EXE SHA-256: `B89B208545B7118177E20413F444BEB516DF55AE964931C95E60E1B4348E3533`. Honeywell decode assembly SHA-256: `5B41BF66276B92E7D2ED0A0E388A45B9F6CF29399399423C8F25EDC68ED7474E`. Both hashes are recorded in `H:\BUILD_RECORD.json` and the SD checksum manifests.

## Validation boundary

- The PDA Release build succeeds with the locally installed Honeywell SDK.
- The Honeywell sample project supplied with SDK r812.2107 confirms the scan-key flow: KeyPreview, key code 42, `ScanBarcode()` on key down and `CancelScanBarcode()` on key up. The implementation follows that flow and confines it to the armed import dialog.
- No automated test suite was added or run. QR encoding/import, node readback and full-table behavior have not yet been physically tested on the PDA. Honeywell scanner runtime availability and QR camera/laser decoding must be confirmed on the device.

## References

- [MeshCore QR code formats](https://github.com/meshcore-dev/MeshCore/blob/main/docs/qr_codes.md)
- [MeshCore companion commands](https://github.com/meshcore-dev/MeshCore/blob/main/docs/companion_protocol.md)
- Honeywell Windows Embedded Handheld SDK r812.2107 sample `Samples/VB/DecodeAssembly/frmMain.vb` (locally installed; vendor SDK binaries are not redistributed in Git).
