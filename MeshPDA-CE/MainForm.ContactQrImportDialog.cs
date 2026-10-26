using System;
using System.Drawing;
using System.Windows.Forms;
using MeshPDACE.Core;
using ZXing;

namespace MeshPDACE
{
    internal delegate MeshCoreQrImportData MeshCoreQrParser(string text);

    internal sealed class MeshCoreContactQrImportDialog : Form
    {
        private readonly MeshCoreQrParser parser;
        private readonly ScanTextSession session = new ScanTextSession();
        private readonly BarcodeDecoder decoder = new BarcodeDecoder();
        private readonly TextBox qrText = new TextBox();
        private readonly ComboBox sourceChoice = new ComboBox();
        private readonly Label status = new Label();
        private readonly Button start = new Button();
        private readonly Button import = new Button();
        private readonly Timer quiet = new Timer();
        private IScanSource active;
        private bool applyingSource;
        private bool closed;
        private bool initialized;

        public string QrText { get { return session.Text; } }
        public int QuietIntervalMilliseconds
        {
            get { return quiet.Interval; }
            set
            {
                if (value < 1) throw new ArgumentOutOfRangeException("value");
                quiet.Interval = value;
            }
        }
        public MeshCoreContactQrImportDialog(MeshCoreQrParser parse)
        {
            parser = parse;
            Text = "Import MeshCore contact";
            Width = 238; Height = 300;
            MinimizeBox = false;
            KeyPreview = true;
            AutoScroll = true;
            Label hint = new Label();
            hint.Bounds = new Rectangle(8, 4, 208, 30);
            hint.Text = "Paste text, or use a source below. Enter checks; Import confirms.";
            Controls.Add(hint);
            sourceChoice.Bounds = new Rectangle(8, 36, 208, 22);
            sourceChoice.DropDownStyle = ComboBoxStyle.DropDownList;
            sourceChoice.Items.Add("Text / ScanWedge");
            sourceChoice.Items.Add("Clipboard");
            sourceChoice.Items.Add("Image file (QR)");
            sourceChoice.Items.Add("Camera (if available)");
            sourceChoice.SelectedIndex = 0;
            sourceChoice.SelectedIndexChanged += new EventHandler(SourceChanged);
            Controls.Add(sourceChoice);
            qrText.Bounds = new Rectangle(8, 62, 208, 62);
            qrText.Multiline = true;
            qrText.ScrollBars = ScrollBars.Vertical;
            // One extra sentinel character makes oversize input reject, not silently validate a truncated prefix.
            qrText.MaxLength = ScanTextSession.MaximumTextLength + 1;
            qrText.TextChanged += new EventHandler(TextChangedByUser);
            qrText.KeyPress += new KeyPressEventHandler(TextKeyPress);
            Controls.Add(qrText);
            start.Bounds = new Rectangle(8, 130, 100, 28);
            start.Text = "Check text";
            start.Click += new EventHandler(StartSource);
            Controls.Add(start);
            Button clear = new Button();
            clear.Bounds = new Rectangle(116, 130, 100, 28);
            clear.Text = "New / clear";
            clear.Click += delegate { StopSource(); qrText.Text = ""; qrText.Focus(); };
            Controls.Add(clear);
            status.Bounds = new Rectangle(8, 162, 208, 62);
            status.Text = "Enable ScanWedge outside this app, focus this field, then scan.";
            Controls.Add(status);
            import.Bounds = new Rectangle(8, 230, 100, 28);
            import.Text = "Import";
            import.Enabled = false;
            import.Click += new EventHandler(ConfirmImport);
            Controls.Add(import);
            Button cancel = new Button();
            cancel.Bounds = new Rectangle(116, 230, 100, 28);
            cancel.Text = "Cancel";
            cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);
            quiet.Interval = 200;
            quiet.Tick += new EventHandler(QuietTick);
            initialized = true;
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            if (initialized && !closed && active == null) qrText.Focus();
        }

        private void StopSource()
        {
            IScanSource old = active;
            active = null;
            if (old != null) { old.Stop(); old.Dispose(); }
            start.Enabled = true;
        }
        private void SourceChanged(object sender, EventArgs e)
        {
            StopSource();
            session.Change(qrText.Text);
            import.Enabled = false;
            start.Text = sourceChoice.SelectedIndex == 0 ? "Check text" : "Read source";
            status.Text = sourceChoice.SelectedIndex == 0 ? "Enable ScanWedge, focus the text, then scan. Enter checks the result." : "Choose Read source; your draft stays until a result is available.";
            if (sourceChoice.SelectedIndex == 0) qrText.Focus();
        }
        private void TextChangedByUser(object sender, EventArgs e)
        {
            quiet.Enabled = false;
            session.Change(qrText.Text);
            import.Enabled = false;
            if (!applyingSource) StopSource();
            status.Text = qrText.Text.Length > ScanTextSession.MaximumTextLength ? "Input is too long. Clear it and scan one contact." : "Input changed. Finish with Enter or Check text.";
            quiet.Enabled = true;
        }
        private void QuietTick(object sender, EventArgs e)
        {
            quiet.Enabled = false;
            // Do not arm Import on a valid prefix or a pause inside a slow scan.
            if (!session.CanImport && qrText.Text.Length > 0)
                status.Text = "Input is quiet. Press Enter or Check text when the scan is complete.";
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (qrText.Focused && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab))
            {
                e.Handled = true;
                if (e.KeyCode == Keys.Enter) CheckCurrentText();
                return;
            }
            base.OnKeyDown(e);
        }
        private void TextKeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r' || e.KeyChar == '\n' || e.KeyChar == '\t')
            {
                e.Handled = true;
                if (e.KeyChar != '\t') CheckCurrentText();
            }
        }
        private void StartSource(object sender, EventArgs e)
        {
            StopSource();
            quiet.Enabled = false;
            import.Enabled = false;
            session.Change(qrText.Text);
            switch (sourceChoice.SelectedIndex)
            {
                case 1: active = new ClipboardScanSource(); break;
                case 2: active = new ImageFileScanSource(decoder); break;
                case 3: active = new CameraScanSource(decoder); break;
                default: active = new KeyboardScanSource(delegate { return qrText.Text; }); break;
            }
            active.TextScanned += new EventHandler<ScanTextEventArgs>(Scanned);
            active.Failed += new EventHandler<ScanFailureEventArgs>(Failed);
            active.Cancelled += new EventHandler(Cancelled);
            if (!active.IsAvailable)
            {
                StopSource();
                status.Text = "Camera is unavailable. Select Image file instead.";
                return;
            }
            start.Enabled = false;
            status.Text = "Reading source... Cancel closes this dialog.";
            try { active.Start(); }
            catch (Exception ex) { StopSource(); status.Text = "Could not read this source. " + ex.Message; }
        }
        private void Scanned(object sender, ScanTextEventArgs e)
        {
            PostResult(sender, delegate
            {
                if (e.HasFormat && e.Format != BarcodeFormat.QR_CODE)
                { status.Text = "Contact image import accepts QR codes only."; StopSource(); return; }
                if (e.Text == null || e.Text.Length > ScanTextSession.MaximumTextLength)
                { status.Text = "Input is empty or too long. Scan one contact."; StopSource(); return; }
                applyingSource = true;
                try { qrText.Text = e.Text; }
                finally { applyingSource = false; }
                StopSource();
                CheckCurrentText();
                qrText.Focus();
            });
        }
        private void Failed(object sender, ScanFailureEventArgs e)
        {
            PostResult(sender, delegate { StopSource(); quiet.Enabled = false; status.Text = e.Message; });
        }
        private void Cancelled(object sender, EventArgs e)
        {
            PostResult(sender, delegate { StopSource(); status.Text = "Source cancelled. Your draft is unchanged."; });
        }
        private void PostResult(object sender, EventHandler callback)
        {
            try
            {
                BeginInvoke(new EventHandler(delegate
                {
                    if (!closed && Object.ReferenceEquals(sender, active)) callback(this, EventArgs.Empty);
                }));
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }
        private void CheckCurrentText()
        {
            StopSource();
            quiet.Enabled = false;
            import.Enabled = false;
            try
            {
                int revision = session.Revision;
                if (session.Text.Length > ScanTextSession.MaximumTextLength) throw new InvalidOperationException("Input is too long.");
                MeshCoreQrImportData result = parser(session.Text);
                session.Accept(revision);
                if (result.Contact != null)
                {
                    string key = result.Contact.ContactId;
                    status.Text = result.Contact.DisplayName + "\r\nType " + result.Contact.AdvertType.ToString() + "; " + key.Substring(0, Math.Min(19, key.Length)) + "...\r\nCheck the text, then tap Import.";
                }
                else status.Text = "Legacy MeshCore contact packet: " + result.LegacyPacket.Length.ToString() + " bytes. A connected node will verify it. Tap Import to continue.";
                import.Enabled = true;
            }
            catch (Exception ex) { status.Text = "Scan incomplete or invalid. " + ex.Message; }
        }
        private void ConfirmImport(object sender, EventArgs e)
        {
            if (!session.CanImport) { status.Text = "Finish and check the current scan first."; return; }
            int revision = session.Revision;
            string text = session.Text;
            try
            {
                parser(text);
                if (MessageBox.Show("Import the contact shown in the preview?", "Confirm contact import", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                // A modal confirmation pumps messages: a late wedge edit invalidates the preview.
                if (!session.Matches(revision, text)) { import.Enabled = false; status.Text = "Input changed. Check it again before importing."; return; }
                parser(session.Text);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { import.Enabled = false; status.Text = ex.Message; }
        }
        protected override void Dispose(bool disposing)
        {
            closed = true;
            if (disposing) { quiet.Enabled = false; quiet.Dispose(); StopSource(); }
            base.Dispose(disposing);
        }
    }
}
