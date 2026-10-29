using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using MeshPDACE.Core;

namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private readonly Button selfAdvertButton = new Button();
        private readonly Label selfAdvertStatus = new Label();
        private bool selfAdvertBusy;
        private readonly ComboBox autoAdvertModeBox = new ComboBox();
        private readonly AutoAdvertGate autoAdvertGate = new AutoAdvertGate();
        private int autoAdvertSessionId;
        private bool autoAdvertSyncFailed;
        private int selfAdvertInfoSession = -1;
        private int selfAdvertLocationPolicy = -1;
        private string devAdvertNode="",devAdvertMode="",devAdvertResult="";
        private DateTime devAdvertRequested=DateTime.MinValue,devAdvertAccepted=DateTime.MinValue;
        private string DevAdvertText()
        {
            if(activeProtocol!=ProtocolMeshCore)return "My advert: Zero Hop / Flood is MeshCore only.";
            RestoreAdvertHistory();
            if(localNodeInfo==null || devAdvertNode!=localNodeInfo.Id || devAdvertRequested==DateTime.MinValue)return "My advert: no request recorded for this node.";
            return "My advert: "+devAdvertMode+" / requested "+devAdvertRequested.ToString("yyyy-MM-dd HH:mm:ss")+"\r\n"+devAdvertResult+(devAdvertAccepted==DateTime.MinValue?"":"\r\nLast node acceptance: "+devAdvertAcceptedMode+" "+devAdvertAccepted.ToString("yyyy-MM-dd HH:mm:ss"));
        }

        private void BuildAdvertSettingsSection(ref int y)
        {
            AddSection("MY ADVERT (MeshCore)", ref y);
            selfAdvertButton.Bounds = new Rectangle(8, y, 210, 30);
            selfAdvertButton.Text = "Advert: Zero Hop / Flood";
            selfAdvertButton.Click += new EventHandler(SelfAdvertClick);
            settingsPanel.Controls.Add(selfAdvertButton);
            y += 36;
            selfAdvertStatus.Bounds = new Rectangle(8, y, 210, 70);
            selfAdvertStatus.Text = "Advert uses the connected node's name, public key and location-sharing setting.";
            settingsPanel.Controls.Add(selfAdvertStatus);
            y += 76;
            Label autoLabel = new Label(); autoLabel.Text = "After sync:";
            autoLabel.Bounds = new Rectangle(8, y, 86, 22); settingsPanel.Controls.Add(autoLabel);
            autoAdvertModeBox.Bounds = new Rectangle(96, y, 122, 22);
            autoAdvertModeBox.DropDownStyle = ComboBoxStyle.DropDownList;
            AddOption(autoAdvertModeBox, "Off (default)", 0); AddOption(autoAdvertModeBox, "Zero Hop", 1); AddOption(autoAdvertModeBox, "Flood", 2);
            SelectOption(autoAdvertModeBox, 0); settingsPanel.Controls.Add(autoAdvertModeBox); y += 30;
        }

        private void ResetSelfAdvertSession()
        {
            if (selfAdvertBusy) FinishSelfAdvert("Advert interrupted: result unknown. No automatic retry.");
            selfAdvertInfoSession = -1;
            selfAdvertLocationPolicy = -1;
        }

        private void FinishSelfAdvert(string result)
        {
            if(selfAdvertBusy){devAdvertResult=result;if(result.StartsWith("Advert accepted by node")){devAdvertAccepted=DateTime.Now;devAdvertAcceptedMode=devAdvertMode;}devLayoutDirty=true;AddDevEvent(result);if(!SaveAdvertHistory())result+=" History was not saved.";}
            selfAdvertBusy = false;
            selfAdvertButton.Enabled = true;
            selfAdvertStatus.Text = result;
            status.Text = result;
            AppendRawLog("MESHCORE " + result);
        }

        private bool CanSendSelfAdvert()
        {
            return IsMeshCoreRawReady() && localNodeInfo != null &&
                selfAdvertInfoSession == meshCoreRawSessionId && localNodeInfo.Id.StartsWith("self:");
        }

        private void SelfAdvertClick(object sender, EventArgs e)
        {
            if (selfAdvertBusy) return;
            if (!CanSendSelfAdvert())
            {
                MessageBox.Show("Connect to a MeshCore node and wait for its own information first.", "My advert");
                return;
            }
            HideTextKeyboard();
            int previewSession = meshCoreRawSessionId;
            bool chosen = false, flood = false;
            using (Form form = new Form())
            {
                form.Text = "My advert"; form.Font = uiFont;
                Rectangle area = Screen.PrimaryScreen.WorkingArea;
                form.Bounds = new Rectangle(area.Left, area.Top, Math.Min(420, area.Width), Math.Min(320, area.Height));
                Panel body = new Panel(); body.Dock = DockStyle.Fill; body.AutoScroll = true; form.Controls.Add(body);
                Label preview = new Label(); preview.Left = 8; preview.Top = 8; preview.Height = 540; body.Controls.Add(preview);
                preview.Text = "Node: " + localNodeInfo.DisplayName + "\r\n" +
                    (selfAdvertLocationPolicy == 0 ? "Location: not shared in advert." : "Location: included by node settings.") +
                    "\r\n\r\nZero Hop: nearby radios only, no repeater forwarding.\r\n\r\nFlood: repeaters may forward it through the network.\r\n\r\nUses this node's public key. Changes no node settings.\r\n\r\n"+DevAdvertText();
                Panel footer = new Panel(); footer.Dock = DockStyle.Bottom; footer.Height = 36;
                form.Controls.Add(footer); footer.BringToFront();
                Button nearby = new Button(); nearby.Text = "Zero Hop"; footer.Controls.Add(nearby);
                Button routed = new Button(); routed.Text = "Flood"; footer.Controls.Add(routed);
                Button cancel = new Button(); cancel.Text = "Cancel"; footer.Controls.Add(cancel);
                nearby.Click += delegate { chosen = true; flood = false; form.Close(); };
                routed.Click += delegate { chosen = true; flood = true; form.Close(); };
                cancel.Click += delegate { form.Close(); };
                EventHandler layout = delegate {
                    preview.Width = Math.Max(80, body.ClientSize.Width - 24);
                    int w = footer.ClientSize.Width / 3;
                    nearby.Bounds = new Rectangle(2, 2, Math.Max(30, w - 4), 30);
                    routed.Bounds = new Rectangle(w + 2, 2, Math.Max(30, w - 4), 30);
                    cancel.Bounds = new Rectangle(w * 2 + 2, 2, Math.Max(30, w - 4), 30);
                };
                form.Resize += layout; layout(form, EventArgs.Empty); ShowAlignedDialog(form);
            }
            // Incoming frames continue while the dialog is open. Never send using
            // a preview from an earlier session or a different connected node.
            if (!chosen) return;
            if (!CanSendSelfAdvert() || previewSession != meshCoreRawSessionId)
            {
                MessageBox.Show("Connection changed. Open My advert again.", "My advert"); return;
            }
            QueueSelfAdvert(flood, false);
        }

        private bool TryAutomaticSelfAdvert()
        {
            if (activeProtocol != ProtocolMeshCore || demoMode || selfAdvertBusy || !CanSendSelfAdvert()) return false;
            int slots = Math.Min(MeshCoreChannelReadLimit, meshCoreMaxChannels > 0 ? meshCoreMaxChannels : 8);
            bool complete = meshCoreNodeContactSnapshotComplete && meshCoreRequestedChannels &&
                meshCoreLoadedChannels.Count == slots && !meshCoreClockSyncBusy;
            RestoreAdvertHistory();
            string reason;
            if (!autoAdvertGate.Take(autoAdvertSessionId, localNodeInfo.Id, GetOptionValue(autoAdvertModeBox),
                complete, autoAdvertSyncFailed, Environment.TickCount, DateTime.Now,
                devAdvertNode == localNodeInfo.Id ? devAdvertRequested : DateTime.MinValue, out reason)) {
                if (reason.Length > 0) { selfAdvertStatus.Text = reason; AddDevEvent(reason); }
                return false;
            }
            QueueSelfAdvert(GetOptionValue(autoAdvertModeBox) == 2, true);
            return true;
        }

        private void MarkAutoAdvertSyncFailure(MeshCoreQueuedCommand command)
        {
            if (command == null) return;
            // Older companions may omit battery/statistics. Their absence must
            // not block identity, contact, channel or clock synchronization.
            byte code = command.CommandCode;
            if (code == MeshCoreProtocol.CommandAppStart || code == MeshCoreProtocol.CommandDeviceQuery ||
                code == MeshCoreProtocol.CommandGetContacts || code == MeshCoreProtocol.CommandGetChannel || command.TimeSyncStage != 0)
                autoAdvertSyncFailed = true;
        }

        private void QueueSelfAdvert(bool flood, bool automatic)
        {
            RestoreAdvertHistory();
            selfAdvertBusy = true; selfAdvertButton.Enabled = false;
            if(devAdvertNode!=localNodeInfo.Id)devAdvertAccepted=DateTime.MinValue;
            devAdvertNode=localNodeInfo.Id;devAdvertMode=flood?"Flood":"Zero Hop";devAdvertRequested=DateTime.Now;devAdvertResult="Queued; remote reception unconfirmed.";devLayoutDirty=true;
            if (!SaveAdvertHistory() && automatic) {
                FinishSelfAdvert("Automatic advert not sent: cooldown history could not be saved."); return;
            }
            selfAdvertStatus.Text = (automatic ? "Automatic advert queued: " : "Advert queued: ") + (flood ? "Flood" : "Zero Hop");
            EnqueueMeshCoreCommand(MeshCoreProtocol.CreateSendSelfAdvert(flood), "self advert " + (flood ? "flood" : "zero hop"), 5000, null);
        }

        private sealed class ChatSenderHit
        {
            public Rectangle Bounds;
            public ChatMessage Message;
        }
        // Only visible sender rectangles are retained, never copies of history.
        private readonly ArrayList chatSenderHits = new ArrayList();
        private readonly Timer chatSenderHoldTimer = new Timer();
        private ChatMessage chatSenderHeld;
        private Point chatSenderStart;
        private int chatSenderStartScroll;
        private ContextMenu chatSenderMenu;

        private void AddChatSenderHit(Graphics graphics, ChatMessage message, int x, int y, int width, int height, int visibleHeight)
        {
            int top = Math.Max(y, GetChatCanvasVisibleTop());
            int bottom = Math.Min(y + height, visibleHeight);
            if (bottom <= top) return;
            ChatSenderHit hit = new ChatSenderHit(); hit.Message = message;
            hit.Bounds = new Rectangle(x, top, width, bottom - top); chatSenderHits.Add(hit);
        }

        private ChatMessage ChatSenderAt(Point point)
        {
            for (int i = 0; i < chatSenderHits.Count; i++)
            {
                ChatSenderHit hit = (ChatSenderHit)chatSenderHits[i];
                if (hit.Bounds.Contains(point.X, point.Y)) return hit.Message;
            }
            return null;
        }

        private bool BeginChatSenderHold(MouseEventArgs e)
        {
            CancelChatSenderHold();
            if (e.X >= chatCanvas.Width - 24) return false;
            chatSenderHeld = ChatSenderAt(new Point(e.X, e.Y));
            if (chatSenderHeld == null) return false;
            chatSenderStart = new Point(e.X, e.Y);
            chatSenderStartScroll = chatScrollOffset;
            chatSenderHoldTimer.Enabled = true; return true;
        }

        private void CancelChatSenderHold()
        {
            chatSenderHoldTimer.Enabled = false; chatSenderHeld = null;
        }

        private void ChatSenderHoldTick(object sender, EventArgs e)
        {
            ChatMessage message = chatSenderHeld;
            bool valid = message != null && chatPointerDown && !chatPointerMoved && chatPanel.Visible &&
                chatScrollOffset == chatSenderStartScroll &&
                object.ReferenceEquals(ChatSenderAt(chatSenderStart), message) && ShouldShowChatMessage(message);
            CancelChatSenderHold();
            if (!valid) return;
            chatPointerDown = false; // Long press must not become a page tap on release.
            chatCanvas.Capture=false;
            if (chatSenderMenu != null) chatSenderMenu.Dispose();
            chatSenderMenu = new ContextMenu();
            MenuItem reception = new MenuItem(); reception.Text = "Message details";
            reception.Click += delegate { ShowMessageReception(message); };
            chatSenderMenu.MenuItems.Add(reception);
            if (activeProtocol != ProtocolMeshCore || message.Outgoing ||
                (message.SenderContactId.Length == 0 && message.SenderKeyPrefix.Length == 0 && message.SenderName.Length == 0))
            { chatSenderMenu.Show(chatCanvas, chatSenderStart); return; }
            MenuItem details = new MenuItem(); details.Text = "Contact details";
            details.Click += delegate { OpenChatSender(message, false); };
            MenuItem direct = new MenuItem(); direct.Text = "Private message / Room";
            direct.Click += delegate { OpenChatSender(message, true); };
            chatSenderMenu.MenuItems.Add(details); chatSenderMenu.MenuItems.Add(direct);
            chatSenderMenu.Show(chatCanvas, chatSenderStart);
        }

        private void OpenChatSender(ChatMessage message, bool sendMessage)
        {
            if (activeProtocol != ProtocolMeshCore) return;
            ArrayList choices = new ArrayList();
            bool byKey = message.SenderContactId.Length > 0 || message.SenderKeyPrefix.Length > 0;
            for (int i = 0; i < meshCoreContactIds.Count; i++)
            {
                MeshCoreContactInfo contact = meshCoreContactsById[meshCoreContactIds[i]] as MeshCoreContactInfo;
                if (contact == null) continue;
                bool match = message.SenderContactId.Length > 0 ? contact.ContactId == message.SenderContactId :
                    (message.SenderKeyPrefix.Length > 0 ? contact.ContactId.StartsWith("mc:" + message.SenderKeyPrefix) :
                    contact.DisplayName == message.SenderName);
                if (match) choices.Add(contact);
            }
            MeshCoreContactInfo chosen = null;
            // A channel's name alone does not authenticate the sender. Always
            // confirm a name match; ambiguous key prefixes also require selection.
            if (byKey && choices.Count == 1) chosen = (MeshCoreContactInfo)choices[0];
            else
            {
                string hint = byKey ? "Select contact: ambiguous or unknown key." : "Channel sender name: select the contact.";
                if (choices.Count == 0)
                {
                    hint = "Sender not found. Choose a contact manually.";
                    for (int i = 0; i < meshCoreContactIds.Count; i++)
                    {
                        MeshCoreContactInfo contact = meshCoreContactsById[meshCoreContactIds[i]] as MeshCoreContactInfo;
                        if (contact != null) choices.Add(contact);
                    }
                }
                chosen = PickChatSenderContact(choices, hint);
            }
            if (chosen == null || activeProtocol != ProtocolMeshCore) return;
            // Do not trust the UI's 32-bit map hash as a full contact identity.
            NodeRecord record = null;
            for (int i = 0; i < nodes.Items.Count; i++)
            {
                NodeRecord candidate = nodes.Items[i].Tag as NodeRecord;
                if (candidate != null && candidate.MeshCoreContact != null && candidate.MeshCoreContact.ContactId == chosen.ContactId)
                { record = candidate; break; }
            }
            if (record == null || record.Node == null) { MessageBox.Show("Contact list changed. Select the contact in CONT.", "Contact"); return; }
            selectedNodeRecord = record;
            if (sendMessage) { NodeMessageClick(this, EventArgs.Empty); return; }
            expandedNodeRecord = record; nodeDetailMode = "Info";
            meshCoreContactDetailScrollOffset = 0; meshCoreContactDetailSelectedAction = 0;
            meshCoreDetailOpenedFromMap = false;
            ShowPanel(nodesPanel); ShowNodeDetails(record.Node); nodesCanvas.Invalidate();
        }

        private MeshCoreContactInfo PickChatSenderContact(ArrayList choices, string hint)
        {
            if (choices.Count == 0) { MessageBox.Show("No contacts stored. Wait for contact sync or an advert.", "Contact"); return null; }
            HideTextKeyboard(); MeshCoreContactInfo selected = null;
            using (Form form = new Form())
            {
                form.Text = "Chat sender"; form.Font = uiFont;
                Rectangle area = Screen.PrimaryScreen.WorkingArea;
                form.Bounds = new Rectangle(area.Left, area.Top, Math.Min(420, area.Width), Math.Min(320, area.Height));
                ListBox list = new ListBox(); list.Dock = DockStyle.Fill; form.Controls.Add(list);
                Label title = new Label(); title.Dock = DockStyle.Top; title.Height = 42; title.Text = hint; form.Controls.Add(title);
                Panel footer = new Panel(); footer.Dock = DockStyle.Bottom; footer.Height = 34; form.Controls.Add(footer); footer.BringToFront(); title.BringToFront();
                Button open = new Button(); open.Text = "Select"; footer.Controls.Add(open);
                Button cancel = new Button(); cancel.Text = "Cancel"; footer.Controls.Add(cancel);
                for (int i = 0; i < choices.Count; i++)
                {
                    MeshCoreContactInfo contact = (MeshCoreContactInfo)choices[i];
                    list.Items.Add(contact.DisplayName + " [" + ShortContactId(contact.ContactId) + "]");
                }
                list.SelectedIndex = 0;
                EventHandler accept = delegate { if (list.SelectedIndex >= 0) { selected = (MeshCoreContactInfo)choices[list.SelectedIndex]; form.Close(); } };
                open.Click += accept; cancel.Click += delegate { form.Close(); };
                list.KeyDown += delegate(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Return) { accept(sender, EventArgs.Empty); e.Handled = true; } else if (e.KeyCode == Keys.Escape) { form.Close(); e.Handled = true; } };
                EventHandler layout = delegate {
                    int w = footer.ClientSize.Width;
                    open.Bounds = new Rectangle(4, 2, Math.Max(30, w / 2 - 8), 28);
                    cancel.Bounds = new Rectangle(w / 2 + 2, 2, Math.Max(30, w / 2 - 8), 28);
                };
                form.Resize += layout; layout(form, EventArgs.Empty); ShowAlignedDialog(form);
            }
            return selected;
        }
    }
}
