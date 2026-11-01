using System;
using System.Collections;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MeshPDACE.Core;

namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private sealed class ChannelWrite
        {
            public string Name;
            public byte[] Secret;
            public int Count, Scan, Empty = -1, Match = -1, Slot = -1;
            public bool NameConflict, Wrote;
        }
        private ChannelWrite channelWrite;
        private void WipeSensitiveCommand(MeshCoreQueuedCommand command)
        {
            if(command!=null&&(command.CommandCode==MeshCoreProtocol.CommandSetChannel||command.CommandCode==MeshCoreProtocol.CommandSendLogin))
                Array.Clear(command.Payload,0,command.Payload.Length);
        }
        private readonly Hashtable roomStates = new Hashtable();
        private string selectedRoomId = "";
        private string roomLoginBusy = "";

        private sealed class RoomState
        {
            public MeshCoreContactInfo Contact;
            public bool Joined, CanWrite, Leaving;
            public int Unread, LastActivityTick, NextPingTick;
            public uint SyncSince;
            public string Status = "Not joined";
            public byte[] LoginPayload;
        }

        private void AddNodeChannel()
        {
            if (!IsMeshCoreRawReady()) { MessageBox.Show("Connect to a MeshCore node first.", "Channels"); return; }
            if (channelWrite != null) return;
            HideTextKeyboard();
            using (CompanionEditorDialog form = new CompanionEditorDialog(false, meshCoreChannelInput.Text))
            {
                form.Font=uiFont;
                if (ShowAlignedDialog(form) != DialogResult.OK) return;
                ChannelWrite op = new ChannelWrite();op.Name=form.ValueName;op.Secret=form.ChannelSecret;
                op.Count=Math.Min(MeshCoreChannelReadLimit,meshCoreMaxChannels);
                if(op.Count<1){Array.Clear(op.Secret,0,op.Secret.Length);MessageBox.Show("Wait for node device information.","Channels");return;}
                channelWrite=op;meshCoreChannelAdd.Enabled=false;
                status.Text="Checking node channel slots...";
                QueueChannelStep(1,MeshCoreProtocol.CreateGetChannel(0));
            }
        }

        private void QueueChannelStep(int stage, byte[] payload)
        {
            MeshCoreQueuedCommand command=new MeshCoreQueuedCommand(payload,"channel add step "+stage.ToString(),5000,null,1);
            command.ChannelWriteStage=stage;
            // Insert after the current request, before unrelated sync commands.
            // Never pump here: completion handlers must return before another send.
            meshCoreCommandQueue.Insert(0,command);meshCoreCommandTimer.Enabled=true;
        }

        private void CompleteChannelStep(MeshCoreQueuedCommand command, byte response, byte[] payload)
        {
            ChannelWrite op=channelWrite;if(op==null)return;
            try {
                if(response==MeshCoreProtocol.ResponseError)throw new InvalidOperationException("Node rejected channel operation (error "+(payload.Length>1?payload[1].ToString():"?")+").");
                if(command.ChannelWriteStage==3) {
                    if(response!=MeshCoreProtocol.ResponseOk)throw new InvalidOperationException("Channel write acknowledgement was invalid.");
                    QueueChannelStep(4,MeshCoreProtocol.CreateGetChannel(op.Slot));return;
                }
                MeshCoreChannelDetails actual=MeshCoreProtocol.ParseChannelInfo(payload);
                int expected=command.ChannelWriteStage==1?op.Scan:op.Slot;
                if(actual==null||actual.Index!=expected)throw new InvalidOperationException("Unexpected channel readback slot.");
                bool empty=actual.Name.Length==0&&!actual.HasSecret;
                if(command.ChannelWriteStage==1) {
                    if(expected>0&&empty&&op.Empty<0)op.Empty=expected;
                    if(String.Compare(actual.Name,op.Name,true)==0) {
                        if(actual.Name==op.Name&&ChannelKey.Same(actual.Secret,op.Secret))op.Match=expected;
                        else op.NameConflict=true;
                    }
                    op.Scan++;
                    if(op.Scan<op.Count){QueueChannelStep(1,MeshCoreProtocol.CreateGetChannel(op.Scan));return;}
                    if(op.NameConflict)throw new InvalidOperationException("A channel with this name but a different key/case already exists. No slot was changed.");
                    if(op.Match>=0){op.Slot=op.Match;FinishChannelWrite(true,"Channel already exists on this node.");return;}
                    if(op.Empty<0)throw new InvalidOperationException("Node channel storage is full. No existing channel was overwritten.");
                    op.Slot=op.Empty;QueueChannelStep(2,MeshCoreProtocol.CreateGetChannel(op.Slot));return;
                }
                if(command.ChannelWriteStage==2) {
                    if(!empty)throw new InvalidOperationException("The free slot changed while adding. Nothing was overwritten; try again.");
                    op.Wrote=true;QueueChannelStep(3,MeshCoreProtocol.CreateSetChannel(op.Slot,op.Name,op.Secret));return;
                }
                if(actual.Name!=op.Name||!ChannelKey.Same(actual.Secret,op.Secret))throw new InvalidOperationException("Channel readback name/key did not match. Check the node before retrying.");
                FinishChannelWrite(true,"Channel added and verified on node.");
            }catch(Exception ex){FinishChannelWrite(false,ex.Message);}
        }

        private void FinishChannelWrite(bool verified, string message)
        {
            ChannelWrite op=channelWrite;channelWrite=null;meshCoreChannelAdd.Enabled=true;
            if(op!=null){Array.Clear(op.Secret,0,op.Secret.Length);if(verified){selectedMeshCoreChannel=op.Name;AddMeshCoreHashtagValue(op.Name);SaveMeshCoreHashtags();RefreshMeshCoreChannelList();OpenMeshCoreChannelSlot(op.Slot);}}
            status.Text=message;AppendRawLog("MESHCORE channel add "+(verified?"verified: ":"unverified: ")+message);
        }

        private RoomState GetRoom(string id)
        {
            return id==null?null:roomStates[id] as RoomState;
        }
        private RoomState EnsureRoom(MeshCoreContactInfo contact)
        {
            RoomState room=GetRoom(contact.ContactId);
            if(room==null){room=new RoomState();roomStates[contact.ContactId]=room;}
            room.Contact=contact;return room;
        }
        private ArrayList GetRoomChoices()
        {
            ArrayList choices=new ArrayList();
            for(int i=0;i<meshCoreContactIds.Count;i++){
                MeshCoreContactInfo contact=meshCoreContactsById[meshCoreContactIds[i]] as MeshCoreContactInfo;
                if(contact!=null&&contact.AdvertType==3)choices.Add(contact);
            }
            return choices;
        }
        private void OpenRoom(MeshCoreContactInfo contact)
        {
            if(contact==null||contact.AdvertType!=3)return;
            RoomState room=EnsureRoom(contact);selectedRoomId=contact.ContactId;room.Unread=0;
            contact.UnreadCount=0;
            SetChatTab(2);ShowPanel(chatPanel);
        }
        private void ShowRoomPicker()
        {
            ArrayList choices=GetRoomChoices();
            if(choices.Count==0){MessageBox.Show("No Room servers in contacts yet. Connect and wait for contact sync or a server advert.","Rooms");return;}
            HideTextKeyboard();
            using(Form form=new Form()){
                form.Font=uiFont;form.Text="Room servers";form.Width=Math.Min(420,ClientSize.Width);form.Height=Math.Min(360,ClientSize.Height);
                ListBox list=new ListBox();list.Dock=DockStyle.Fill;form.Controls.Add(list);
                Panel footer=new Panel();footer.Dock=DockStyle.Bottom;footer.Height=34;form.Controls.Add(footer);footer.BringToFront();
                Button open=new Button();open.Text="Open";footer.Controls.Add(open);
                Button cancel=new Button();cancel.Text="Cancel";footer.Controls.Add(cancel);
                for(int i=0;i<choices.Count;i++){
                    MeshCoreContactInfo contact=(MeshCoreContactInfo)choices[i];RoomState state=GetRoom(contact.ContactId);
                    list.Items.Add(contact.DisplayName+" ["+ShortContactId(contact.ContactId)+"]"+(state!=null&&state.Unread>0?" ("+state.Unread.ToString()+")":""));
                    if(contact.ContactId==selectedRoomId)list.SelectedIndex=i;
                }
                if(list.SelectedIndex<0)list.SelectedIndex=0;
                EventHandler select=delegate{if(list.SelectedIndex>=0){OpenRoom((MeshCoreContactInfo)choices[list.SelectedIndex]);form.Close();}};
                open.Click+=select;cancel.Click+=delegate{form.Close();};
                list.KeyDown+=delegate(object sender,KeyEventArgs e){if(e.KeyCode==Keys.Return){select(sender,EventArgs.Empty);e.Handled=true;}else if(e.KeyCode==Keys.Escape){form.Close();e.Handled=true;}};
                EventHandler layout=delegate{int w=footer.ClientSize.Width;open.Bounds=new Rectangle(4,2,Math.Max(30,w/2-8),28);cancel.Bounds=new Rectangle(w/2+2,2,Math.Max(30,w/2-8),28);};
                form.Resize+=layout;layout(form,EventArgs.Empty);ShowAlignedDialog(form);
            }
        }
        private void MoveRoom(int delta)
        {
            ArrayList choices=GetRoomChoices();if(choices.Count==0)return;int current=-1;
            for(int i=0;i<choices.Count;i++)if(((MeshCoreContactInfo)choices[i]).ContactId==selectedRoomId)current=i;
            OpenRoom((MeshCoreContactInfo)choices[(current<0?(delta<0?choices.Count-1:0):(current+delta+choices.Count)%choices.Count)]);
        }
        private bool CanPostRoom()
        {
            RoomState room=GetRoom(selectedRoomId);
            return room!=null&&room.Joined&&room.CanWrite&&!room.Leaving&&IsMeshCoreRawReady();
        }
        private void RefreshRoomUi()
        {
            if(activeProtocol!=ProtocolMeshCore||activeChatTab!=2)return;
            RoomState room=GetRoom(selectedRoomId);
            chatChannelInfo.Text=room==null?"Rooms - select server v":Shorten(room.Contact.DisplayName,Math.Max(8,(chatChannelInfo.Width-20)/7))+" v";
            chatTargetPanel.Visible=true;chatTargetPanel.Height=24;
            chatTarget.Text=room==null?"Select a Room server":room.Status;
            meshCoreContactAddButton.Visible=true;meshCoreContactAddButton.Text=room!=null&&room.Joined?"Leave":"Join";
            meshCoreContactAddButton.Enabled=roomLoginBusy.Length==0&&room!=null&&!room.Leaving;
            chatSendButton.Enabled=CanPostRoom();
            chatCanvas.Invalidate();
        }
        private void RoomActionClick()
        {
            RoomState room=GetRoom(selectedRoomId);if(room==null){ShowRoomPicker();return;}
            if(room.Joined){LeaveRoom(room);return;}
            BeginRoomLogin(room.Contact);
        }
        private void BeginRoomLogin(MeshCoreContactInfo contact)
        {
            if(!IsMeshCoreRawReady()){MessageBox.Show("Connect to your MeshCore node first.","Rooms");return;}
            if(roomLoginBusy.Length!=0){MessageBox.Show("Wait for the pending Room login.","Rooms");return;}
            if(contact==null||contact.AdvertType!=3)return;
            byte[] key=MeshCoreProtocol.FullPublicKey(contact.ContactId);
            if(key==null||!RoomPrefixUnique(contact)){MessageBox.Show("Room requires an unambiguous full public key.","Rooms");return;}
            HideTextKeyboard();
            using(CompanionEditorDialog form=new CompanionEditorDialog(true,contact.DisplayName)){
                form.Font=uiFont;
                if(ShowAlignedDialog(form)!=DialogResult.OK)return;
                RoomState room=EnsureRoom(contact);room.LoginPayload=MeshCoreProtocol.CreateLogin(key,form.Password);
                room.Joined=false;room.CanWrite=false;room.Status="Checking Room on node...";
                roomLoginBusy=contact.ContactId;OpenRoom(contact);
                QueueRoomStep(room,1,MeshCoreProtocol.CreateGetContactByKey(contact.ContactId));
            }
        }
        private bool RoomPrefixUnique(MeshCoreContactInfo wanted)
        {
            string prefix=wanted.ContactId.Substring(0,15);int count=0;
            for(int i=0;i<meshCoreContactIds.Count;i++)if(meshCoreContactIds[i].ToString().StartsWith(prefix))count++;
            return count==1;
        }
        private void QueueRoomStep(RoomState room,int stage,byte[] payload)
        {
            MeshCoreQueuedCommand command=new MeshCoreQueuedCommand(payload,"room step "+stage.ToString(),stage==2?60000:5000,null,1);
            command.RoomId=room.Contact.ContactId;command.RoomStage=stage;
            meshCoreCommandQueue.Insert(0,command);meshCoreCommandTimer.Enabled=true;
        }
        private void CompleteRoomStep(MeshCoreQueuedCommand command,byte response,byte[] payload)
        {
            RoomState room=GetRoom(command.RoomId);if(room==null)return;
            if(command.RoomStage==1||command.RoomStage==6||command.RoomStage==7){
                if(command.RoomStage==1&&response==MeshCoreProtocol.ResponseError&&payload.Length>=2&&payload[1]==2){
                    // Join explicitly includes adding this one missing server.
                    // Existing node contacts are never rewritten.
                    room.Status="Adding selected Room to node...";
                    QueueRoomStep(room,5,MeshCoreProtocol.CreateAddContact(room.Contact));RefreshRoomUi();return;
                }
                MeshCoreContactFrame actual=response==MeshCoreProtocol.ResponseContact?MeshCoreProtocol.ParseContact(payload):null;
                if(actual==null||actual.ContactId!=command.RoomId||actual.AdvertType!=3){
                    if(command.RoomStage==7){room.Status="Joined - route readback unverified";RefreshRoomUi();return;}
                    FailRoomCommand(command,"Room contact readback failed; no login was sent.");return;
                }
                room.Contact=ParseMeshCoreContactPayload(payload);
                UpsertMeshCoreContact(room.Contact,false);
                if(command.RoomStage==7){RefreshRoomUi();return;}
                room.Status="Waiting for Room server...";QueueRoomStep(room,2,room.LoginPayload);RefreshRoomUi();return;
            }
            if(command.RoomStage==5){
                if(response!=MeshCoreProtocol.ResponseOk){FailRoomCommand(command,"Node rejected selected Room contact addition (storage may be full); no login was sent.");return;}
                QueueRoomStep(room,6,MeshCoreProtocol.CreateGetContactByKey(command.RoomId));return;
            }
            if(command.RoomStage==2){
                if(response!=MeshCoreProtocol.PushLoginSuccess){FailRoomCommand(command,response==MeshCoreProtocol.PushLoginFail?"Room login rejected":"Node rejected Room login");return;}
                room.Joined=true;room.Leaving=false;
                // Modern ACL: low two bits are guest/read-only/read-write/admin.
                // Legacy permissions: 2=guest, 0=read-write, 1=admin.
                room.CanWrite=payload.Length>=13?(payload[12]&3)>=2:payload[1]!=2;
                room.Status=room.CanWrite?"Joined - read/write":"Joined - read only";
                room.LastActivityTick=Environment.TickCount;room.NextPingTick=Environment.TickCount;
                WipeRoomPassword(room);roomLoginBusy="";
                RoomNotice(room,room.Status);StartMeshCoreInboxDrain("room login",12);
                QueueRoomStep(room,7,MeshCoreProtocol.CreateGetContactByKey(command.RoomId));
            }else if(command.RoomStage==4){
                room.Leaving=false;room.Joined=false;room.CanWrite=false;
                room.Status=response==MeshCoreProtocol.ResponseOk?"Left locally; server access expires separately":"Leave unverified; session disabled";
                RoomNotice(room,room.Status);
            }else if(response==MeshCoreProtocol.ResponseError){room.Status="Room refresh rejected; rejoin if needed";}
            RefreshRoomUi();
        }
        private void WipeRoomPassword(RoomState room)
        {
            if(room.LoginPayload!=null){Array.Clear(room.LoginPayload,0,room.LoginPayload.Length);room.LoginPayload=null;}
        }
        private void FailRoomCommand(MeshCoreQueuedCommand command,string reason)
        {
            RoomState room=GetRoom(command.RoomId);if(room==null)return;
            if(command.RoomStage!=3&&command.RoomStage!=7){room.Joined=false;room.CanWrite=false;room.Leaving=false;WipeRoomPassword(room);if(roomLoginBusy==command.RoomId)roomLoginBusy="";}
            room.Status=reason;RoomNotice(room,reason);RefreshRoomUi();
        }
        private void RoomNotice(RoomState room,string text)
        {
            ChatMessage msg=AddChatLine("SYSTEM -> Room: "+text,StableHash(room.Contact.ContactId),true,DateTime.Now);
            msg.RoomId=room.Contact.ContactId;AppendRawLog("MESHCORE room "+text);chatCanvas.Invalidate();
        }
        private void LeaveRoom(RoomState room)
        {
            if(!IsMeshCoreRawReady()){room.Joined=false;room.CanWrite=false;room.Status="Disconnected";RefreshRoomUi();return;}
            room.Leaving=true;room.Status="Leaving locally...";RefreshRoomUi();
            QueueRoomStep(room,4,MeshCoreProtocol.CreateLogout(MeshCoreProtocol.FullPublicKey(room.Contact.ContactId)));
        }
        private bool RoomResponseMatches(MeshCoreQueuedCommand command,byte code,byte[] payload)
        {
            if(command.RoomStage==1||command.RoomStage==6||command.RoomStage==7)return code==MeshCoreProtocol.ResponseError||code==MeshCoreProtocol.ResponseContact;
            if(command.RoomStage==5)return code==MeshCoreProtocol.ResponseError||code==MeshCoreProtocol.ResponseOk;
            if(command.RoomStage==2){
                if(code==MeshCoreProtocol.ResponseError)return true;
                if(code!=MeshCoreProtocol.PushLoginSuccess&&code!=MeshCoreProtocol.PushLoginFail)return false;
                if(payload==null||payload.Length<8)return false;
                RoomState room=GetRoom(command.RoomId);
                return room!=null&&RoomPrefixUnique(room.Contact)&&String.Compare(Hex(payload,2,6),command.RoomId.Substring(3,12),true)==0;
            }
            return code==MeshCoreProtocol.ResponseError||code==MeshCoreProtocol.ResponseOk||code==MeshCoreProtocol.ResponseSent;
        }
        private void RoomLoginSent(MeshCoreQueuedCommand command)
        {
            RoomState room=GetRoom(command.RoomId);if(room==null)return;
            room.Status="Sent - waiting for server login";RefreshRoomUi();
        }
        private void PollJoinedRooms()
        {
            if(!IsMeshCoreRawReady()||roomLoginBusy.Length>0||meshCoreCurrentCommand!=null||meshCoreCommandQueue.Count>0)return;
            int now=Environment.TickCount;
            foreach(DictionaryEntry entry in roomStates){
                RoomState room=(RoomState)entry.Value;
                if(!room.Joined||room.Leaving)continue;
                if(unchecked((uint)(now-room.NextPingTick))<60000)continue;
                room.NextPingTick=now;
                MeshCoreContactInfo current=meshCoreContactsById[room.Contact.ContactId] as MeshCoreContactInfo;
                if(current!=null)room.Contact=current;
                if(room.Contact.PathLength<0)continue; // room keepalive requires a known direct route
                QueueRoomStep(room,3,MeshCoreProtocol.CreateRoomKeepAlive(MeshCoreProtocol.FullPublicKey(room.Contact.ContactId),room.SyncSince));return;
            }
        }
        private bool HasJoinedRooms()
        {
            foreach(DictionaryEntry entry in roomStates)if(((RoomState)entry.Value).Joined)return true;
            return false;
        }
        private void ResetChannelRoomSession()
        {
            if(channelWrite!=null)FinishChannelWrite(false,channelWrite.Wrote?"Session stopped; channel write is unverified. Reload the node before retrying.":"Session stopped before channel addition.");
            foreach(DictionaryEntry entry in roomStates){RoomState room=(RoomState)entry.Value;room.Joined=false;room.CanWrite=false;room.Leaving=false;room.Status="Disconnected - rejoin";WipeRoomPassword(room);}
            roomLoginBusy="";RefreshRoomUi();
        }
        private bool HandleRoomMessage(MeshCoreMessageFrame frame,MeshCoreContactInfo contact)
        {
            if(contact==null||contact.AdvertType!=3)return false;
            RoomState room=EnsureRoom(contact);
            string author=frame.AuthorPrefix;
            if(author.Length>0){string resolved=FindRoomAuthor(author);if(resolved.Length>0)author=resolved;else author="Author "+author;}
            else author=contact.DisplayName;
            ChatMessage received=AddChatLine(author+" -> Room: "+CleanMeshCoreText(frame.Text),StableHash(contact.ContactId),true,DateTime.Now);
            received.Reception=RecordMeshCoreReception(frame);
            received.RoomId=contact.ContactId;if(frame.Timestamp!=0)received.SenderTime=EpochToLocal(frame.Timestamp);
            if(frame.AuthorPrefix.Length>0) received.SenderKeyPrefix=frame.AuthorPrefix;
            else received.SenderContactId=contact.ContactId;
            received.SenderName=author;
            if(frame.Timestamp>room.SyncSince)room.SyncSince=frame.Timestamp;
            room.LastActivityTick=Environment.TickCount;
            bool visible=chatPanel.Visible&&activeChatTab==2&&selectedRoomId==contact.ContactId;
            if(!visible)room.Unread++;else room.Unread=0;
            MarkMeshCoreContactMessage(contact,DateTime.Now,!visible);LayoutChatTabs();RefreshRoomUi();return true;
        }
        private string FindRoomAuthor(string prefix)
        {
            string name="";int matches=0;
            for(int i=0;i<meshCoreContactIds.Count;i++){
                MeshCoreContactInfo contact=meshCoreContactsById[meshCoreContactIds[i]] as MeshCoreContactInfo;
                if(contact!=null&&contact.ContactId.Substring(3).StartsWith(prefix)){matches++;name=contact.DisplayName;}
            }
            return matches==1?name:"";
        }
        private bool SendRoomText(string text)
        {
            if(!CanPostRoom())throw new InvalidOperationException("Join a Room with write permission before posting.");
            RoomState room=GetRoom(selectedRoomId);
            if(!RoomPrefixUnique(room.Contact))throw new InvalidOperationException("Room public-key prefix became ambiguous; no post was sent.");
            if(Encoding.UTF8.GetBytes(text).Length>134)throw new ArgumentException("Room post is too long (max 134 UTF-8 bytes).");
            ChatMessage message=AddOutgoingChatLine("ME -> "+room.Contact.DisplayName+": "+text,StableHash(room.Contact.ContactId),true,"QUEUED");
            message.RoomId=room.Contact.ContactId;
            // A Room post is plain direct text to the Room server, not CLI data.
            SendMeshCoreDirectText(room.Contact,text,message);chatCanvas.Invalidate();return true;
        }

        private void BuildChannelRefreshButton()
        {
            channelRefresh.Text="Reload";channelRefresh.Top=42;channelRefresh.Height=28;
            channelRefresh.Click+=delegate {
                if(!IsMeshCoreRawReady()){MessageBox.Show("Connect first.","Channels");return;}
                if(channelWrite!=null){MessageBox.Show("Wait for channel addition.","Channels");return;}
                meshCoreLoadedChannels.Clear();meshCoreRequestedChannels=false;RequestMeshCoreChannels();
                status.Text="Reloading node channels...";meshCoreChannelsPanel.Invalidate();
            };
            meshCoreChannelsPanel.Controls.Add(channelRefresh);
        }
        private readonly Button channelRefresh=new Button();
    }
}
