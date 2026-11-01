using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using MeshPDACE.Core;

namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private void UpdateContactAddVisibility()
        {
            if (activeProtocol == ProtocolMeshCore && activeChatTab == 2) return; // Room Join/Leave owns this button.
            ListViewItem item = nodeItemsByNumber[directChatNode] as ListViewItem;
            NodeRecord record = item == null ? null : item.Tag as NodeRecord;
            bool verified = record != null && record.MeshCoreContact != null && MeshCoreHasNodeContact(record.MeshCoreContact.ContactId);
            meshCoreContactAddButton.Visible = activeProtocol == ProtocolMeshCore && activeChatTab == 1 && directChatNode != 0 && !verified;
        }
        private string FitContactText(Graphics graphics, string text, Font font, int width)
        {
            if (width <= 0) return "";
            while (text.Length > 0 && MeasureTextWidth(graphics, text, font) > width)
                text = text.Substring(0, text.Length - 1);
            return text;
        }
        private void SaveReceptionHistory()
        {
            // The 16-field history remains readable by older rollback builds.
            Hashtable facts = new Hashtable();
            for (int i = Math.Max(0, chatHistory.Count - 500); i < chatHistory.Count; i++)
            {
                ChatMessage message = (ChatMessage)chatHistory[i]; if (message.Reception == null) continue;
                string key = MessageRouteKey(message), value = message.Reception.Store(), old = facts[key] as string;
                facts[key] = old == null ? value : old == value ? old : "";
            }
            ArrayList rows = new ArrayList();
            foreach (DictionaryEntry item in facts) if (((string)item.Value).Length > 0) rows.Add(Fields((string)item.Key, (string)item.Value));
            WriteStore(ProtocolStorePath("chat-reception.tsv"), "MeshPDA message reception 1", rows);
        }
        private void RestoreReceptionHistory()
        {
            Hashtable facts = new Hashtable();
            foreach (string row in ReadStore(ProtocolStorePath("chat-reception.tsv"), "MeshPDA message reception 1", 500))
            {
                string[] f = ReadFields(row); if (f.Length == 2) facts[f[0]] = MessageReceptionInfo.Restore(f[1]);
            }
            foreach (ChatMessage message in chatHistory) message.Reception = facts[MessageRouteKey(message)] as MessageReceptionInfo;
        }
        private static string MessageDate(DateTime value)
        { return value == DateTime.MinValue ? "Not supplied" : value.ToString("dd.MM.yyyy HH:mm:ss"); }
        private void ShowMessageReception(ChatMessage message)
        {
            StringBuilder text = new StringBuilder();
            text.Append("Protocol: ").Append(ActiveProtocolName()).Append("\r\n");
            text.Append("From: ").Append(message.From).Append("\r\n");
            text.Append(message.Outgoing ? "Created: " : "Received: ").Append(MessageDate(message.Time)).Append("\r\n");
            text.Append("Sender time: ").Append(MessageDate(message.SenderTime)).Append("\r\n");
            text.Append("Chat: ").Append(message.RoomId.Length > 0 ? "Room" : message.Direct ? "Private" : "Channel").Append("\r\n");
            if (message.Outgoing) text.Append("Delivery: ").Append(message.Status).Append("\r\nRoute: ").Append(message.RadioRoute.Length == 0 ? "Not supplied" : message.RadioRoute).Append("\r\n");
            MessageReceptionInfo info = message.Reception;
            if (info == null) text.Append("Reception metadata not recorded for this message.\r\n");
            else
            {
                text.Append("RX route: ").Append(info.RouteText).Append("\r\n");
                text.Append("SNR: ").Append(info.HasSnr ? info.Snr.ToString("0.00", CultureInfo.InvariantCulture) + " dB" : "Not supplied").Append("\r\n");
                text.Append("RSSI: ").Append(info.HasRssi ? info.Rssi.ToString() + " dBm" : "Not supplied").Append("\r\n");
                if (info.PacketId != 0) text.Append("Packet ID: ").Append(info.PacketId.ToString("x8")).Append("\r\n");
                if (info.TextType >= 0) text.Append("Text type: ").Append(info.TextType.ToString()).Append("\r\n");
                text.Append("Inbox observations: ").Append(info.InboxObservations.ToString()).Append(" (not delivery receipts)\r\n");
            }
            text.Append("Full repeater route: not supplied by this inbox API.\r\n");
            if (message.RepeatStatus.Length > 0) text.Append("Heard repeats: ").Append(message.RepeatStatus).Append("\r\n");
            text.Append("Signal values describe the receiving node's last radio hop, not end-to-end signal strength.");
            using (Form form = new Form())
            {
                form.Text = "Message details"; form.Bounds = Screen.PrimaryScreen.WorkingArea; form.KeyPreview = true;
                Button done = new Button(); done.Text = "Done"; done.Height = smallDisplayProfile ? 30 : 42; done.Dock = DockStyle.Bottom;
                done.Click += delegate { form.Close(); }; form.Controls.Add(done);
                TextBox body = new TextBox(); body.Multiline = true; body.ReadOnly = true; body.ScrollBars = ScrollBars.Vertical;
                body.Dock = DockStyle.Fill; body.Font = uiFont; body.BackColor = uiInputBg; body.ForeColor = uiText; body.Text = text.ToString(); form.Controls.Add(body);
                form.KeyDown += delegate(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Escape) { e.Handled = true; form.Close(); } };
                ShowAlignedDialog(form);
            }
        }
    }
}
