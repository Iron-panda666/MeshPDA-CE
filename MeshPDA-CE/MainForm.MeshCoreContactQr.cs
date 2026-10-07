using System;
using System.Collections;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
#if HONEYWELL_SCANNER_SDK
using HSM.Embedded.Decoding;
#endif
using MeshPDACE.Core;

namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private const int MeshCoreQrStaleRouterDays = 30;
        private void MeshCoreMyContactClick(object sender, EventArgs e)
        {
            try
            {
                if (localNodeInfo == null || localNodeInfo.Id == null || !localNodeInfo.Id.StartsWith("self:"))
                    throw new InvalidOperationException("Connect to a MeshCore node first so the PDA can read its public identity.");
                string publicKey = localNodeInfo.Id.Substring(5).Trim().ToLower();
                if (MeshCoreProtocol.FullPublicKey("mc:" + publicKey) == null || publicKey.Length != 64)
                    throw new InvalidOperationException("The connected node has not provided a complete public key yet.");

                string name = localNodeInfo.LongName == null || localNodeInfo.LongName.Length == 0
                    ? "MeshCore" : localNodeInfo.LongName;
                string qrText = BuildMeshCoreContactQr(name, publicKey, 1);
                using (Form dialog = new Form())
                using (Bitmap image = QrCodeV10L.CreateImage(qrText, 210, 210))
                {
                    dialog.Text = "My MeshCore contact";
                    dialog.Width = 238;
                    dialog.Height = 300;
                    dialog.MinimizeBox = false;
                    PictureBox picture = new PictureBox();
                    picture.Left = 8; picture.Top = 8; picture.Width = 210; picture.Height = 210;
                    picture.SizeMode = PictureBoxSizeMode.CenterImage;
                    picture.Image = (Bitmap)image.Clone();
                    dialog.Controls.Add(picture);
                    Label info = new Label();
                    info.Left = 8; info.Top = 220; info.Width = 210; info.Height = 30;
                    info.Text = name + "\r\n" + ShortContactId("mc:" + publicKey);
                    dialog.Controls.Add(info);
                    Button close = new Button();
                    close.Left = 8; close.Top = 252; close.Width = 210; close.Height = 30;
                    close.Text = "Close"; close.DialogResult = DialogResult.Cancel;
                    dialog.Controls.Add(close);
                    dialog.ShowDialog();
                    picture.Image.Dispose();
                }
                AppendRawLog("MESHCORE own public contact QR displayed");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "MeshPDA-CE"); }
        }

        private void MeshCoreImportContactClick(object sender, EventArgs e)
        {
            MeshCoreContactQrImportDialog dialog = new MeshCoreContactQrImportDialog();
            try
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;
                MeshCoreQrImportData parsed = ParseMeshCoreContactQr(dialog.QrText);
                if (parsed.LegacyPacket != null)
                {
                    if (!IsMeshCoreRawReady())
                        throw new InvalidOperationException("This older MeshCore contact QR needs a connected MeshCore node. Connect first, then scan it again.");
                    QueueMeshCoreLegacyQrImport(parsed.LegacyPacket);
                    SelectProtocol(ProtocolMeshCore);
                    ShowPanel(nodesPanel);
                    return;
                }

                MeshCoreContactInfo contact = parsed.Contact;
                UpsertMeshCoreContact(contact, true);
                FlushMeshCoreContactStoreIfDirty();
                SelectProtocol(ProtocolMeshCore);
                ShowPanel(nodesPanel);
                AppendRawLog("MESHCORE QR contact imported " + Shorten(contact.ContactId, 12));

                if (IsMeshCoreRawReady())
                    BeginMeshCoreQrContactAdd(contact);
                else
                    MessageBox.Show("Contact saved to the PDA:\r\n" + contact.DisplayName +
                        "\r\n\r\nConnect to a MeshCore node to add it to the node's contact list.", "MeshPDA-CE");
            }
            catch (Exception ex) { MessageBox.Show("Contact QR import failed:\r\n" + ex.Message, "MeshPDA-CE"); }
            finally { dialog.Dispose(); }
        }

        private void BeginMeshCoreQrContactAdd(MeshCoreContactInfo contact)
        {
            if (meshCoreContactAddBusy)
            {
                MessageBox.Show("Another MeshCore contact change is already running. The QR contact is saved locally; add it to the node afterward from its contact details.", "MeshPDA-CE");
                return;
            }
            try
            {
                byte[] query = MeshCoreProtocol.CreateGetContactByKey(contact.ContactId);
                meshCoreContactAddBusy = true;
                if (meshCoreContactAddButton != null) meshCoreContactAddButton.Enabled = false;
                QueueMeshCoreContactAddStep(contact, 1, query);
            }
            catch (Exception ex)
            {
                meshCoreContactAddBusy = false;
                if (meshCoreContactAddButton != null) meshCoreContactAddButton.Enabled = true;
                MessageBox.Show("Contact is saved locally, but node sync could not start:\r\n" + ex.Message, "MeshPDA-CE");
            }
        }

        private static string BuildMeshCoreContactQr(string name, string publicKey, int type)
        {
            return "meshcore://contact/add?name=" + MeshCoreQrEncode(name) +
                "&public_key=" + publicKey.ToLower() + "&type=" + type.ToString();
        }

        private static string MeshCoreQrEncode(string value)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(value == null ? "" : value);
            StringBuilder result = new StringBuilder(bytes.Length * 3);
            int i;
            for (i = 0; i < bytes.Length; i++)
            {
                int b = bytes[i] & 0xFF;
                if ((b >= 'a' && b <= 'z') || (b >= 'A' && b <= 'Z') ||
                    (b >= '0' && b <= '9') || b == '-' || b == '_' || b == '.' || b == '~')
                    result.Append((char)b);
                else
                {
                    result.Append('%');
                    result.Append(b.ToString("X2"));
                }
            }
            return result.ToString();
        }

        private static MeshCoreQrImportData ParseMeshCoreContactQr(string value)
        {
            string text = value == null ? "" : value.Trim();
            if (text.Length == 0) throw new InvalidOperationException("Scan a QR code or paste its MeshCore contact text.");
            string lower = text.ToLower();
            const string prefix = "meshcore://contact/add?";
            if (lower.StartsWith(prefix))
            {
                Hashtable query = new Hashtable();
                string queryText = text.Substring(prefix.Length);
                int hash = queryText.IndexOf('#');
                if (hash >= 0) queryText = queryText.Substring(0, hash);
                string[] pairs = queryText.Split('&');
                int i;
                for (i = 0; i < pairs.Length; i++)
                {
                    int equals = pairs[i].IndexOf('=');
                    if (equals <= 0) continue;
                    string key = MeshCoreQrDecode(pairs[i].Substring(0, equals)).ToLower();
                    query[key] = MeshCoreQrDecode(pairs[i].Substring(equals + 1));
                }
                string publicKey = query["public_key"] as string;
                string name = query["name"] as string;
                string typeText = query["type"] as string;
                if (publicKey == null || publicKey.Trim().Length != 64)
                    throw new InvalidOperationException("Contact QR must contain a 64-character public_key.");
                publicKey = publicKey.Trim().ToLower();
                byte[] keyBytes = MeshCoreProtocol.FullPublicKey("mc:" + publicKey);
                if (keyBytes == null) throw new InvalidOperationException("Contact QR public_key is not valid hexadecimal.");
                int type;
                if (!Int32.TryParse(typeText, out type) || type < 1 || type > 4)
                    throw new InvalidOperationException("Contact QR type must be 1 (Companion), 2 (Repeater), 3 (Room Server) or 4 (Sensor).");
                MeshCoreContactInfo contact = new MeshCoreContactInfo();
                contact.ContactId = "mc:" + publicKey;
                contact.Alias = String.IsNullOrEmpty(name) ? "MeshCore " + publicKey.Substring(0, 8) : name.Trim();
                contact.AdvertType = type;
                contact.RouteStatus = "unknown";
                contact.PathSummary = "route unknown";
                contact.HardwareStatus = "pending";
                contact.RawPayload = text;
                contact.ImportedAt = DateTime.Now;
                return new MeshCoreQrImportData(contact, null);
            }

            // Older MeshCore QR cards contain a hexadecimal advert packet and
            // are imported by the node's standard CMD_IMPORT_CONTACT command.
            if (lower.StartsWith("meshcore://"))
            {
                string hex = text.Substring("meshcore://".Length).Trim();
                byte[] packet = ParseQrHex(hex);
                if (packet.Length > 240) throw new InvalidOperationException("Contact QR packet is larger than the companion protocol frame limit.");
                return new MeshCoreQrImportData(null, packet);
            }

            string rawKey = text.StartsWith("mc:", StringComparison.OrdinalIgnoreCase) ? text.Substring(3) : text;
            rawKey = rawKey.Trim();
            if (rawKey.Length == 64 && MeshCoreProtocol.FullPublicKey("mc:" + rawKey) != null)
            {
                MeshCoreContactInfo contact = new MeshCoreContactInfo();
                contact.ContactId = "mc:" + rawKey.ToLower();
                contact.Alias = "MeshCore " + rawKey.Substring(0, 8);
                contact.AdvertType = 1;
                contact.RouteStatus = "unknown";
                contact.PathSummary = "route unknown";
                contact.HardwareStatus = "pending";
                contact.ImportedAt = DateTime.Now;
                contact.RawPayload = text;
                return new MeshCoreQrImportData(contact, null);
            }
            throw new InvalidOperationException("Unsupported QR. Use a MeshCore contact QR or paste a full 64-character public key.");
        }

        private static string MeshCoreQrDecode(string value)
        {
            return Uri.UnescapeDataString((value == null ? "" : value).Replace('+', ' '));
        }

        private static byte[] ParseQrHex(string value)
        {
            string hex = value == null ? "" : value.Trim();
            if (hex.Length == 0 || (hex.Length & 1) != 0) throw new InvalidOperationException("Older contact QR packet is not valid hexadecimal.");
            byte[] bytes = new byte[hex.Length / 2];
            int i;
            for (i = 0; i < bytes.Length; i++)
            {
                try { bytes[i] = Byte.Parse(hex.Substring(i * 2, 2), System.Globalization.NumberStyles.HexNumber); }
                catch { throw new InvalidOperationException("Older contact QR packet is not valid hexadecimal."); }
            }
            return bytes;
        }

        private void QueueMeshCoreLegacyQrImport(byte[] packet)
        {
            byte[] payload = MeshCoreProtocol.CreateImportContactPacket(packet);
            MeshCoreQueuedCommand command = new MeshCoreQueuedCommand(payload, "contact QR import", 7000, null, 1);
            command.IsQrLegacyImport = true;
            meshCoreCommandQueue.Add(command);
            AppendRawLog("MESHCORE q cmd " + command.CommandCode.ToString("X2") + " legacy QR import");
            meshCoreCommandTimer.Enabled = true;
            PumpMeshCoreCommandQueue();
        }

        private bool MeshCoreHasNodeContact(string contactId)
        {
            return contactId != null && meshCoreNodeContactIds.Contains(contactId);
        }

        private MeshCoreContactInfo FindSafeMeshCoreRouterForQrEviction()
        {
            if (!meshCoreNodeContactSnapshotComplete) return null;
            DateTime now = DateTime.Now;
            MeshCoreContactInfo oldest = null;
            DateTime oldestTime = DateTime.MaxValue;
            int i;
            for (i = 0; i < meshCoreNodeContactIds.Count; i++)
            {
                string id = meshCoreNodeContactIds[i] as string;
                MeshCoreContactInfo candidate = id == null ? null : meshCoreContactsById[id] as MeshCoreContactInfo;
                if (candidate == null || candidate.AdvertType != 2 || candidate.Favorite ||
                    candidate.UnreadCount > 0 || candidate.LastMessageAt != DateTime.MinValue) continue;
                DateTime heard = MeshCoreLastAdvertTime(candidate);
                if (heard == DateTime.MinValue || heard > now || (now - heard).TotalDays < MeshCoreQrStaleRouterDays) continue;
                if (heard < oldestTime) { oldest = candidate; oldestTime = heard; }
            }
            return oldest;
        }

        private bool ConfirmMeshCoreQrRouterEviction(MeshCoreContactInfo candidate)
        {
            if (candidate == null) return false;
            DateTime heard = MeshCoreLastAdvertTime(candidate);
            double days = (DateTime.Now - heard).TotalDays;
            string age = Math.Floor(days).ToString() + " days";
            string prompt = "The connected node reports that its contact list is full.\r\n\r\n" +
                "Remove this repeater from the node to make room?\r\n\r\n" + candidate.DisplayName +
                "\r\nLast advert: " + age + " ago\r\n\r\n" +
                "The PDA's locally saved contact record will be kept. This action only removes it from the node.";
            Form dialog = new Form();
            dialog.Text = "Confirm removal";
            dialog.Width = 238; dialog.Height = 230;
            Label text = new Label();
            text.Left = 8; text.Top = 8; text.Width = 210; text.Height = 148;
            text.Text = prompt;
            dialog.Controls.Add(text);
            Button yes = new Button();
            yes.Left = 8; yes.Top = 162; yes.Width = 100; yes.Height = 30;
            yes.Text = "Remove"; yes.DialogResult = DialogResult.Yes;
            dialog.Controls.Add(yes);
            Button no = new Button();
            no.Left = 118; no.Top = 162; no.Width = 100; no.Height = 30;
            no.Text = "Keep"; no.DialogResult = DialogResult.No;
            dialog.Controls.Add(no);
            DialogResult result = dialog.ShowDialog();
            dialog.Dispose();
            return result == DialogResult.Yes;
        }

        private void QueueMeshCoreQrEviction(MeshCoreContactInfo contactToAdd, MeshCoreContactInfo contactToRemove)
        {
            MeshCoreQueuedCommand command = new MeshCoreQueuedCommand(
                MeshCoreProtocol.CreateRemoveContact(contactToRemove.ContactId), "QR make room", 5000, null, 1);
            command.ContactToAdd = contactToAdd;
            command.ContactToRemove = contactToRemove;
            command.ContactAddStage = 4;
            meshCoreCommandQueue.Add(command);
            AppendRawLog("MESHCORE q cmd " + command.CommandCode.ToString("X2") + " QR remove stale repeater");
            meshCoreCommandTimer.Enabled = true;
            PumpMeshCoreCommandQueue();
        }

        private void HandleMeshCoreQrLegacyImport(MeshCoreQueuedCommand command, byte responseCode, byte[] payload)
        {
            if (responseCode == MeshCoreProtocol.ResponseOk)
            {
                AppendRawLog("MESHCORE legacy contact QR imported; refreshing node contacts");
                MessageBox.Show("The contact QR was accepted by the node. Refreshing its contact list now.", "MeshPDA-CE");
                EnqueueMeshCoreCommand(MeshCoreProtocol.CreateContactsQuery(), "QR contact refresh", 7000, null);
            }
            else
            {
                string error = responseCode == MeshCoreProtocol.ResponseError && payload.Length > 1
                    ? payload[1].ToString() : "unexpected response";
                MessageBox.Show("The node rejected this contact QR (" + error + ").", "MeshPDA-CE");
            }
        }
    }

    internal sealed class MeshCoreQrImportData
    {
        public readonly MeshCoreContactInfo Contact;
        public readonly byte[] LegacyPacket;
        public MeshCoreQrImportData(MeshCoreContactInfo contact, byte[] legacyPacket)
        { Contact = contact; LegacyPacket = legacyPacket; }
    }

    internal sealed class MeshCoreContactQrImportDialog : Form
    {
        // Honeywell SDK r812.2107 sample uses key code 42 for the physical scan trigger.
        private const int HoneywellScanKeyCode = 42;
        private readonly TextBox qrText = new TextBox();
        private readonly Label scanStatus = new Label();
        private readonly Button scanButton = new Button();
        private bool scanSessionArmed;
        private bool scanInProgress;
#if HONEYWELL_SCANNER_SDK
        private DecodeAssembly decoder;
#endif

        public string QrText { get { return qrText.Text; } }

        public MeshCoreContactQrImportDialog()
        {
            Text = "Import MeshCore contact";
            Width = 238; Height = 310;
            MinimizeBox = false;
            KeyPreview = true;

            Label hint = new Label();
            hint.Left = 8; hint.Top = 8; hint.Width = 210; hint.Height = 32;
            hint.Text = "Scan a contact QR or paste MeshCore QR text:";
            Controls.Add(hint);

            qrText.Left = 8; qrText.Top = 42; qrText.Width = 210; qrText.Height = 118;
            qrText.Multiline = true; qrText.ScrollBars = ScrollBars.Vertical;
            Controls.Add(qrText);

            scanButton.Left = 8; scanButton.Top = 166; scanButton.Width = 100; scanButton.Height = 30;
            scanButton.Text = "Enable scan";
            scanButton.Click += new EventHandler(EnableScanClick);
            Controls.Add(scanButton);

            scanStatus.Left = 8; scanStatus.Top = 200; scanStatus.Width = 210; scanStatus.Height = 32;
#if HONEYWELL_SCANNER_SDK
            scanStatus.Text = "Tap Enable scan, then hold the Honeywell scan key.";
#else
            scanStatus.Text = "Scanner SDK not found at build time; paste QR text.";
            scanButton.Enabled = false;
#endif
            Controls.Add(scanStatus);

            Button import = new Button();
            import.Left = 8; import.Top = 238; import.Width = 100; import.Height = 30;
            import.Text = "Import"; import.DialogResult = DialogResult.OK;
            Controls.Add(import);
            Button cancel = new Button();
            cancel.Left = 118; cancel.Top = 238; cancel.Width = 100; cancel.Height = 30;
            cancel.Text = "Cancel"; cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);
        }

        private void EnableScanClick(object sender, EventArgs e)
        {
#if HONEYWELL_SCANNER_SDK
            try
            {
                if (decoder == null)
                {
                    decoder = new DecodeAssembly();
                    decoder.Connect();
                    decoder.DecodeEvent += new DecodeAssembly.DecodeEventHandler(DecoderDecodeEvent);
                    decoder.SetDecoderProperty(DecodeAssembly.MatrixCodes.QRCodeEnabled, 1);
                }
                scanSessionArmed = true;
                scanStatus.Text = "Scanner ready. Hold the Honeywell scan key.";
                scanButton.Text = "Scan ready";
            }
            catch (Exception ex)
            {
                scanSessionArmed = false;
                scanStatus.Text = "Scanner could not start.";
                MessageBox.Show("Honeywell scanner is unavailable:\r\n" + ex.Message, "MeshPDA-CE");
                ReleaseDecoder();
            }
#endif
        }

#if HONEYWELL_SCANNER_SDK
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == (Keys)HoneywellScanKeyCode && scanSessionArmed)
            {
                if (!scanInProgress && decoder != null)
                {
                    try { decoder.ScanBarcode(); scanInProgress = true; scanStatus.Text = "Scanning QR..."; }
                    catch (Exception ex) { scanStatus.Text = "Scan failed."; MessageBox.Show(ex.Message, "MeshPDA-CE"); }
                }
                e.Handled = true;
                return;
            }
            base.OnKeyDown(e);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (e.KeyCode == (Keys)HoneywellScanKeyCode && scanSessionArmed)
            {
                if (scanInProgress && decoder != null)
                {
                    try { decoder.CancelScanBarcode(); } catch { }
                    scanInProgress = false;
                }
                e.Handled = true;
                return;
            }
            base.OnKeyUp(e);
        }

        private void DecoderDecodeEvent(object sender, DecodeAssembly.DecodeEventArgs e)
        {
            if (e.ResultCode == DecodeAssembly.ResultCodes.Success)
            {
                string decoded = e.Message == null ? "" : e.Message.Trim();
                try { BeginInvoke(new EventHandler(ApplyDecodedQrFromEvent), new object[] { decoded, EventArgs.Empty }); }
                catch { }
            }
            else
            {
                string message = e.DecodeException == null ? "No QR read. Try again." : e.DecodeException.Message;
                try { BeginInvoke(new EventHandler(ApplyScanErrorFromEvent), new object[] { message, EventArgs.Empty }); }
                catch { }
            }
        }

        private void ApplyDecodedQrFromEvent(object sender, EventArgs e)
        {
            ApplyDecodedQr(sender as string);
        }

        private void ApplyScanErrorFromEvent(object sender, EventArgs e)
        {
            scanStatus.Text = sender as string;
            scanInProgress = false;
        }

        private void ApplyDecodedQr(string decoded)
        {
            qrText.Text = decoded;
            scanStatus.Text = decoded.Length == 0 ? "No QR data was returned." : "QR captured. Tap Import to continue.";
            scanSessionArmed = false;
            scanInProgress = false;
            scanButton.Text = "Enable scan";
        }

        protected override void OnClosed(EventArgs e)
        {
            scanSessionArmed = false;
            ReleaseDecoder();
            base.OnClosed(e);
        }

        private void ReleaseDecoder()
        {
            if (decoder == null) return;
            try { decoder.DecodeEvent -= new DecodeAssembly.DecodeEventHandler(DecoderDecodeEvent); } catch { }
            try { if (scanInProgress) decoder.CancelScanBarcode(); } catch { }
            try { decoder.Disconnect(); } catch { }
            try { decoder.Dispose(); } catch { }
            decoder = null;
            scanInProgress = false;
        }
#endif
    }
}
