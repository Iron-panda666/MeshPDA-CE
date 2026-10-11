using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using ZXing;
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
        private readonly ComboBox scanSource = new ComboBox();
#if HONEYWELL_SCANNER_SDK
        private bool scanSessionArmed;
        private bool scanInProgress;
        private DecodeAssembly decoder;
#endif

        public string QrText { get { return qrText.Text; } }

        public MeshCoreContactQrImportDialog()
        {
            Text = "Import MeshCore contact";
            Width = 238; Height = 286;
            MinimizeBox = false;
            KeyPreview = true;

            Label hint = new Label();
            hint.Left = 8; hint.Top = 6; hint.Width = 210; hint.Height = 28;
            hint.Text = "Scan with Auto, or paste QR text below:";
            Controls.Add(hint);

            scanSource.Left = 8; scanSource.Top = 34; scanSource.Width = 210; scanSource.Height = 22;
            scanSource.DropDownStyle = ComboBoxStyle.DropDownList;
            scanSource.Items.Add("Auto");
            scanSource.Items.Add("Honeywell scanner");
            scanSource.Items.Add("Camera");
            scanSource.SelectedIndex = 0;
            Controls.Add(scanSource);

            qrText.Left = 8; qrText.Top = 60; qrText.Width = 210; qrText.Height = 84;
            qrText.Multiline = true; qrText.ScrollBars = ScrollBars.Vertical;
            Controls.Add(qrText);

            scanButton.Left = 8; scanButton.Top = 150; scanButton.Width = 100; scanButton.Height = 28;
            scanButton.Text = "Scan QR";
            scanButton.Click += new EventHandler(EnableScanClick);
            Controls.Add(scanButton);

            scanStatus.Left = 8; scanStatus.Top = 182; scanStatus.Width = 210; scanStatus.Height = 34;
#if HONEYWELL_SCANNER_SDK
            scanStatus.Text = "Auto selects an available scanner, then the camera.";
#else
            scanStatus.Text = "Honeywell SDK not included; Auto will try the camera.";
#endif
            Controls.Add(scanStatus);

            Button import = new Button();
            import.Left = 8; import.Top = 222; import.Width = 100; import.Height = 28;
            import.Text = "Import"; import.DialogResult = DialogResult.OK;
            Controls.Add(import);
            Button cancel = new Button();
            cancel.Left = 118; cancel.Top = 222; cancel.Width = 100; cancel.Height = 28;
            cancel.Text = "Cancel"; cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);
        }

        private void EnableScanClick(object sender, EventArgs e)
        {
            int source = scanSource.SelectedIndex;
            bool honeywellError = false;
            string honeywellMessage = "";
            if (source == 0 || source == 1)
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
                    scanButton.Text = "Scanner ready";
                    return;
                }
                catch (Exception ex)
                {
                    scanSessionArmed = false;
                    honeywellError = true;
                    honeywellMessage = ex.Message;
                    ReleaseDecoder();
                    if (source == 1)
                    {
                        scanStatus.Text = "Honeywell scanner is unavailable.";
                        MessageBox.Show("Honeywell scanner is unavailable:\r\n" + ex.Message, "MeshPDA-CE");
                        return;
                    }
                }
#else
                if (source == 1)
                {
                    scanStatus.Text = "This build has no Honeywell scanner SDK.";
                    MessageBox.Show("This build does not include the Honeywell scanner SDK. Select Auto or Camera.", "MeshPDA-CE");
                    return;
                }
#endif
            }

            CaptureCameraQr(honeywellError ? honeywellMessage : "");
        }

        private void CaptureCameraQr(string honeywellMessage)
        {
#if HONEYWELL_SCANNER_SDK
            scanSessionArmed = false;
            ReleaseDecoder();
#endif
            object camera = null;
            string imagePath = null;
            try
            {
                Type cameraType = Type.GetType("Microsoft.WindowsMobile.Forms.CameraCaptureDialog, Microsoft.WindowsMobile.Forms", false);
                if (cameraType == null)
                    throw new InvalidOperationException("Windows Mobile CameraCaptureDialog is not installed on this device.");

                camera = Activator.CreateInstance(cameraType);
                SetCameraProperty(cameraType, camera, "Title", "Scan MeshCore contact QR");
                SetCameraProperty(cameraType, camera, "InitialDirectory", Path.GetTempPath());
                SetCameraProperty(cameraType, camera, "DefaultFileName", "MeshPDAContactQR.jpg");
                PropertyInfo modeProperty = cameraType.GetProperty("Mode");
                if (modeProperty != null && modeProperty.PropertyType.IsEnum)
                    modeProperty.SetValue(camera, Enum.Parse(modeProperty.PropertyType, "Still", true), null);

                MethodInfo showDialog = cameraType.GetMethod("ShowDialog", Type.EmptyTypes);
                if (showDialog == null)
                    throw new InvalidOperationException("The Windows Mobile camera dialog does not expose ShowDialog().");
                object dialogResult = showDialog.Invoke(camera, null);
                if (dialogResult == null || dialogResult.ToString() != "OK")
                {
                    scanStatus.Text = "Camera capture cancelled.";
                    return;
                }

                PropertyInfo fileNameProperty = cameraType.GetProperty("FileName");
                imagePath = fileNameProperty == null ? null : fileNameProperty.GetValue(camera, null) as string;
                if (String.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
                {
                    string fallbackPath = Path.Combine(Path.GetTempPath(), "MeshPDAContactQR.jpg");
                    if (File.Exists(fallbackPath)) imagePath = fallbackPath;
                }
                if (String.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
                    throw new InvalidOperationException("The camera did not return a captured image file.");

                scanStatus.Text = "Decoding QR image...";
                using (Bitmap image = new Bitmap(imagePath))
                {
                    BarcodeReader reader = new BarcodeReader();
                    reader.Options.PossibleFormats = new List<BarcodeFormat>();
                    reader.Options.PossibleFormats.Add(BarcodeFormat.QR_CODE);
                    Result result = reader.Decode(image);
                    if (result == null || String.IsNullOrEmpty(result.Text))
                    {
                        scanStatus.Text = "No QR code found. Try again or paste text.";
                        MessageBox.Show("No QR code was found in the photo. Make the QR larger and keep it in focus, then try again.", "MeshPDA-CE");
                        return;
                    }
                    ApplyDecodedQr(result.Text.Trim());
                }
            }
            catch (Exception ex)
            {
                Exception actual = ex is TargetInvocationException && ex.InnerException != null ? ex.InnerException : ex;
                scanStatus.Text = "Camera scan is unavailable.";
                string message = actual.Message;
                if (!String.IsNullOrEmpty(honeywellMessage))
                    message = "Honeywell scanner unavailable: " + honeywellMessage + "\r\n\r\nCamera: " + message;
                MessageBox.Show("Could not scan a QR code:\r\n" + message + "\r\n\r\nYou can still paste QR text manually.", "MeshPDA-CE");
            }
            finally
            {
                if (camera is IDisposable)
                {
                    try { ((IDisposable)camera).Dispose(); } catch { }
                }
                if (!String.IsNullOrEmpty(imagePath))
                {
                    try { if (File.Exists(imagePath)) File.Delete(imagePath); } catch { }
                }
                scanButton.Text = "Scan QR";
            }
        }

        private static void SetCameraProperty(Type cameraType, object camera, string name, object value)
        {
            PropertyInfo property = cameraType.GetProperty(name);
            if (property != null && property.CanWrite && property.PropertyType.IsInstanceOfType(value))
                property.SetValue(camera, value, null);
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

#endif
        private void ApplyDecodedQr(string decoded)
        {
            qrText.Text = decoded;
            scanStatus.Text = decoded.Length == 0 ? "No QR data was returned." : "QR captured. Tap Import to continue.";
#if HONEYWELL_SCANNER_SDK
            scanSessionArmed = false;
            scanInProgress = false;
#endif
            scanButton.Text = "Scan QR";
        }

#if HONEYWELL_SCANNER_SDK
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
