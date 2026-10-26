using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MeshPDACE.Core
{
    // Keeps channel secrets visible only while editing and clears the text on close.
    internal sealed class MeshtasticChannelEditorDialog : Form
    {
        private sealed class PskChoice
        {
            public string Label;
            public int Kind;
            public byte Value;
            public int KeyBytes;
            public override string ToString() { return Label; }
        }

        private readonly Panel fields = new Panel();
        private readonly Panel footer = new Panel();
        private readonly Label nameLabel = new Label();
        private readonly TextBox name = new TextBox();
        private readonly Label pskLabel = new Label();
        private readonly Label pskHexLabel = new Label();
        private readonly ComboBox pskKind = new ComboBox();
        private readonly TextBox psk = new TextBox();
        private readonly Button generate = new Button();
        private readonly Label hint = new Label();
        private readonly Button save = new Button();
        private readonly Button cancel = new Button();
        private readonly Button done = new Button();
        private readonly Timer sipTimer = new Timer();
        private bool initializing;
        private readonly bool allowEmptyName;
        private byte[] resultPsk;

        public string ChannelName { get { return name.Text; } }
        public byte[] ChannelPsk { get { return resultPsk; } }

        public MeshtasticChannelEditorDialog(ChannelInfo existing, string newName)
        {
            Text = existing == null ? "Add Meshtastic channel" : "Edit Meshtastic channel";
            allowEmptyName = existing != null && existing.Index == 0;
            Rectangle area = Screen.PrimaryScreen.WorkingArea;
            Bounds = new Rectangle(area.Left, area.Top, Math.Min(360, area.Width), Math.Min(310, area.Height));
            fields.Dock = DockStyle.Fill;
            fields.AutoScroll = true;
            Controls.Add(fields);
            footer.Dock = DockStyle.Bottom;
            footer.Height = 36;
            Controls.Add(footer);
            footer.BringToFront();

            nameLabel.Text = allowEmptyName ? "Channel name (0-11 UTF-8 bytes):" : "Channel name (1-11 UTF-8 bytes):";
            nameLabel.Left = 8; nameLabel.Top = 5; nameLabel.Width = 300; nameLabel.Height = 20;
            fields.Controls.Add(nameLabel);
            name.Left = 8; name.Top = 24; name.Height = 22;
            name.Text = existing == null ? (newName == null ? "" : newName) : existing.Name;
            fields.Controls.Add(name);

            pskLabel.Text = "Encryption:";
            pskLabel.Left = 8; pskLabel.Top = 52; pskLabel.Width = 300; pskLabel.Height = 20;
            fields.Controls.Add(pskLabel);
            pskHexLabel.Text = "Shared PSK (hex):";
            pskHexLabel.Left = 8; pskHexLabel.Top = 96; pskHexLabel.Width = 300; pskHexLabel.Height = 20;
            fields.Controls.Add(pskHexLabel);
            psk.Left = 8; psk.Top = 114; psk.Height = 22;
            fields.Controls.Add(psk);
            pskKind.Left = 8; pskKind.Top = 70; pskKind.Height = 24;
            pskKind.DropDownStyle = ComboBoxStyle.DropDownList;
            AddChoice("No encryption", 0, 0, 0);
            AddChoice("Default key", 1, 1, 0);
            int i;
            for (i = 2; i <= 10; i++) AddChoice("Simple key " + i.ToString(), 2, (byte)i, 0);
            AddChoice("AES-128 (16 bytes)", 3, 0, 16);
            AddChoice("AES-256 (32 bytes)", 3, 0, 32);
            fields.Controls.Add(pskKind);

            generate.Text = "Generate";
            generate.Top = 142; generate.Height = 28;
            fields.Controls.Add(generate);
            hint.Left = 8; hint.Top = 175; hint.Height = 78;
            hint.Text = "Copy or record this shared key before saving. Every participating node must use the same PSK. The PDA does not save it to the channel cache or log.";
            fields.Controls.Add(hint);

            save.Text = existing == null ? "Add" : "Save";
            cancel.Text = "Cancel";
            done.Text = "Done";
            footer.Controls.Add(save); footer.Controls.Add(cancel); footer.Controls.Add(done);
            save.Click += new EventHandler(SaveClick);
            cancel.Click += delegate { NativeInputPanel.TryShow(false); DialogResult = DialogResult.Cancel; Close(); };
            done.Click += delegate { NativeInputPanel.TryShow(false); save.Focus(); };
            generate.Click += new EventHandler(GenerateClick);

            initializing = true;
            int initial = existing == null ? FindChoice(3, 16, 0) : FindChoiceFor(existing.Psk);
            if (initial < 0) throw new InvalidOperationException("This channel uses a PSK format that the editor cannot safely preserve.");
            pskKind.SelectedIndex = initial;
            if (existing != null && existing.Psk != null && existing.Psk.Length == 16 ||
                existing != null && existing.Psk != null && existing.Psk.Length == 32)
                psk.Text = ChannelKey.Hex(existing.Psk);
            initializing = false;
            UpdatePskControls(false);
            if (existing == null) GenerateClick(this, EventArgs.Empty);

            pskKind.SelectedIndexChanged += delegate { if (!initializing) UpdatePskControls(true); };
            name.GotFocus += delegate { NativeInputPanel.TryShow(true); };
            psk.GotFocus += delegate { if (psk.Enabled) NativeInputPanel.TryShow(true); };
            name.LostFocus += delegate { NativeInputPanel.TryShow(false); };
            psk.LostFocus += delegate { NativeInputPanel.TryShow(false); };
            KeyEventHandler editKeys = delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Escape)
                { NativeInputPanel.TryShow(false); done.Focus(); e.Handled = true; }
            };
            name.KeyDown += editKeys; psk.KeyDown += editKeys;
            Resize += delegate { Arrange(); };
            sipTimer.Interval = 200;
            sipTimer.Tick += delegate
            {
                bool visible; Rectangle desktop;
                if (NativeInputPanel.TryGetVisibleDesktop(out visible, out desktop))
                {
                    Rectangle target = new Rectangle(desktop.Left, desktop.Top,
                        Math.Min(360, desktop.Width), Math.Min(310, desktop.Height));
                    if (Bounds != target) Bounds = target;
                }
            };
            Load += delegate { NativeButtonAlignment.CenterAll(this); };
            Arrange(); sipTimer.Enabled = true;
        }

        private void AddChoice(string label, int kind, byte value, int keyBytes)
        {
            PskChoice choice = new PskChoice();
            choice.Label = label; choice.Kind = kind; choice.Value = value; choice.KeyBytes = keyBytes;
            pskKind.Items.Add(choice);
        }

        private int FindChoice(int kind, int keyBytes, byte value)
        {
            int i;
            for (i = 0; i < pskKind.Items.Count; i++)
            {
                PskChoice choice = pskKind.Items[i] as PskChoice;
                if (choice != null && choice.Kind == kind && choice.KeyBytes == keyBytes && choice.Value == value) return i;
            }
            return 0;
        }

        private int FindChoiceFor(byte[] key)
        {
            if (key == null || key.Length == 0) return FindChoice(0, 0, 0);
            if (key.Length == 1)
            {
                if (key[0] == 0) return FindChoice(0, 0, 0);
                if (key[0] == 1) return FindChoice(1, 0, 1);
                if (key[0] >= 2 && key[0] <= 10) return FindChoice(2, 0, key[0]);
                return -1;
            }
            if (key.Length == 16) return FindChoice(3, 16, 0);
            if (key.Length == 32) return FindChoice(3, 32, 0);
            return -1;
        }

        private void UpdatePskControls(bool clearPrevious)
        {
            PskChoice choice = pskKind.SelectedItem as PskChoice;
            bool custom = choice != null && choice.KeyBytes > 0;
            psk.Enabled = custom;
            psk.Visible = custom;
            generate.Enabled = custom;
            generate.Visible = custom;
            pskHexLabel.Visible = custom;
            if (!custom || clearPrevious) psk.Text = "";
            Arrange();
        }

        private void GenerateClick(object sender, EventArgs e)
        {
            PskChoice choice = pskKind.SelectedItem as PskChoice;
            if (choice == null || choice.KeyBytes == 0) return;
            try
            {
                psk.Text = ChannelKey.Generate(choice.KeyBytes);
                NativeInputPanel.TryShow(false);
            }
            catch (Exception ex) { MessageBox.Show("Key generation failed: " + ex.Message, Text); }
        }

        private byte[] ReadPsk()
        {
            PskChoice choice = pskKind.SelectedItem as PskChoice;
            if (choice == null) throw new ArgumentException("Select an encryption option.");
            if (choice.KeyBytes == 0)
            {
                if (choice.Kind == 0) return new byte[0];
                return new byte[] { choice.Value };
            }
            byte[] result = ChannelKey.ParseMeshtastic(psk.Text);
            if (result.Length != choice.KeyBytes)
                throw new ArgumentException("Enter exactly " + (choice.KeyBytes * 2).ToString() + " hexadecimal characters.");
            return result;
        }

        private void SaveClick(object sender, EventArgs e)
        {
            try
            {
                string value = name.Text;
                if ((!allowEmptyName && value.Length == 0) || value != value.Trim() || Encoding.UTF8.GetByteCount(value) > 11)
                    throw new ArgumentException(allowEmptyName ? "Channel name must contain 0-11 UTF-8 bytes, without leading or trailing spaces." : "Channel name must contain 1-11 UTF-8 bytes, without leading or trailing spaces.");
                int i;
                for (i = 0; i < value.Length; i++) if (Char.IsControl(value[i])) throw new ArgumentException("Channel name contains a control character.");
                resultPsk = ReadPsk();
                NativeInputPanel.TryShow(false);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, Text); }
        }

        private void Arrange()
        {
            int width = Math.Max(120, fields.ClientSize.Width - 24);
            name.Width = width; pskKind.Width = width; psk.Width = width;
            nameLabel.Width = width; pskLabel.Width = width; pskHexLabel.Width = width; hint.Width = width;
            generate.Left = 8; generate.Width = Math.Min(width, 104);
            footer.Controls[0].Bounds = new Rectangle(4, 3, Math.Max(24, (footer.ClientSize.Width - 16) / 3), 28);
            int buttonWidth = Math.Max(24, (footer.ClientSize.Width - 16) / 3);
            footer.Controls[1].Bounds = new Rectangle(6 + buttonWidth, 3, buttonWidth, 28);
            footer.Controls[2].Bounds = new Rectangle(8 + buttonWidth * 2, 3, buttonWidth, 28);
        }

        protected override void OnClosed(EventArgs e)
        {
            sipTimer.Enabled = false; sipTimer.Dispose();
            NativeInputPanel.TryShow(false); psk.Text = "";
            base.OnClosed(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            { NativeInputPanel.TryShow(false); DialogResult = DialogResult.Cancel; Close(); e.Handled = true; }
            else base.OnKeyDown(e);
        }
    }
}
