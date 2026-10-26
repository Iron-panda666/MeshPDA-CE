using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using MeshPDACE.Core;
namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private delegate void CheckedRouteReply(byte code,byte[] data);
        private delegate void RouteStep();
        private sealed class RoutePreference
        {
            public int Mode,HashBytes=2;
            public string Scope="",Repeaters="";
        }
        private readonly Hashtable routePreferences=new Hashtable();
        private readonly Button chatRouteButton=new Button();
        private readonly Timer deliveryTimer=new Timer();
        private MeshCoreDeviceInfo routeDeviceInfo;
        private int routeFirmwareCode;
        private bool routeOperationBusy;
        private ChatMessage routePendingMessage;
        private bool routeTextSubmitted;

        private string MessageRouteKey(ChatMessage message)
        {return MeshCoreProtocol.Hex(ChannelKey.Hash(System.Text.Encoding.UTF8.GetBytes(Fields(message.From,message.Text,DateToStore(message.Time),message.PeerNode.ToString(),message.Outgoing.ToString()))),0,32);}
        private void SaveMessageRouteHistory()
        {
            if(activeProtocol!=ProtocolMeshCore)return;
            Hashtable modes=new Hashtable();for(int i=Math.Max(0,chatHistory.Count-500);i<chatHistory.Count;i++){ChatMessage message=(ChatMessage)chatHistory[i];if(message.RadioRoute.Length==0)continue;string key=MessageRouteKey(message),old=modes[key] as string;modes[key]=old==null?message.RadioRoute:old==message.RadioRoute?old:"";}
            ArrayList rows=new ArrayList();foreach(DictionaryEntry item in modes)if(((string)item.Value).Length>0)rows.Add(Fields((string)item.Key,(string)item.Value));
            WriteStore(ProtocolStorePath("chat-radio-routes.tsv"),"MeshPDA message routes 1",rows);
        }
        private void RestoreMessageRouteHistory()
        {
            if(activeProtocol!=ProtocolMeshCore)return;
            Hashtable routes=new Hashtable();foreach(string row in ReadStore(ProtocolStorePath("chat-radio-routes.tsv"),"MeshPDA message routes 1",500)){string[] f=ReadFields(row);if(f.Length==2 && (f[1]=="Direct" || f[1]=="Flood"))routes[f[0]]=f[1];}
            foreach(ChatMessage message in chatHistory){string route=routes[MessageRouteKey(message)] as string;if(route!=null)message.RadioRoute=route;}
        }
        private void ResetRoutingSession()
        {
            if(routePendingMessage!=null && routePendingMessage.Status!="ACK" && routePendingMessage.Status!="SENT" && routePendingMessage.Status!="NO ACK")SetChatMessageStatus(routePendingMessage,routeTextSubmitted?"UNKNOWN":"NOT SENT");
            routeOperationBusy=false;routeFirmwareCode=0;routeDeviceInfo=null;routePendingMessage=null;
        }

        private void BuildRoutingControls()
        {
            chatRouteButton.Text="Route / Region";chatRouteButton.Height=24;chatRouteButton.Dock=DockStyle.Top;
            chatRouteButton.Click+=delegate{ShowRouteSettings();};chatRouteButton.Visible=false;chatPanel.Controls.Add(chatRouteButton);
            deliveryTimer.Interval=1000;deliveryTimer.Tick+=delegate{
                bool waiting=PollMeshtasticDelivery();
                foreach(ChatMessage message in chatHistory)if(message.MeshCoreAckHash!=0 && message.Status=="SENT"){
                    if(MeshCoreRouting.DeliveryExpired(Environment.TickCount,message.DeliveryStartedTick,message.DeliveryWaitMs))SetChatMessageStatus(message,"NO ACK");else waiting=true;
                }
                deliveryTimer.Enabled=waiting;
            };
            Disposed+=delegate{deliveryTimer.Dispose();};
        }
        private void RecordRouteAcceptance(ChatMessage message,byte[] response)
        {
            message.RadioRoute=response[1]==1?"Flood":"Direct";
            message.DeliveryStartedTick=Environment.TickCount;
            message.DeliveryWaitMs=MeshCoreRouting.DeliveryWait(ReadUInt32(response,6));
            deliveryTimer.Enabled=message.MeshCoreAckHash!=0;
            protocolStoreDirty=true;
        }
        private string DeliveryText(ChatMessage message)
        {
            string status=message.Status=="ACK"?"DELIVERED":message.Status;
            return (message.RadioRoute.Length>0?message.RadioRoute+" · ":"")+(status==null?"":status);
        }
        private bool HasDeliveryRow(ChatMessage message)
        {return message.Outgoing && message.Direct && (activeProtocol==ProtocolMeshCore || activeProtocol==ProtocolMeshtastic);}
        private string RouteStoreKey(string target)
        {
            if(localNodeInfo==null || localNodeInfo.Id.Length==0)throw new InvalidOperationException("Connect to a node before editing its route preferences.");
            return localNodeInfo.Id+"|"+target;
        }
        private RoutePreference GetRoutePreference(string key)
        {RoutePreference value=routePreferences[key] as RoutePreference;return value??new RoutePreference();}
        private void UpdateRouteButton()
        {
            try{if(activeProtocol!=ProtocolMeshCore || (activeChatTab!=0 && activeChatTab!=1))return;string target=ActiveRouteTarget();RoutePreference p=GetRoutePreference(RouteStoreKey(target));
                string mode=target.StartsWith("channel:") || p.Mode==1?"Flood":p.Mode==2?"Direct":p.Mode==3?"Manual":"Auto";
                string text=mode+" / "+(p.Scope.Length==0?"Default region":p.Scope=="*"?"Unscoped":p.Scope);
                if(chatRouteButton.Text!=text)chatRouteButton.Text=text;
            }catch{chatRouteButton.Text="Route / Region";}
        }
        private void LoadRoutePreferences()
        {
            routePreferences.Clear();if(activeProtocol!=ProtocolMeshCore)return;
            try{foreach(string line in ReadStore(ProtocolStorePath("routes.tsv"),"MeshPDA routes 1",2048)){
                string[] f=ReadFields(line);if(f.Length!=5)continue;
                int mode=StoreInt(f[1]),hash=StoreInt(f[2]);if(mode<0 || mode>3 || hash<1 || hash>3)continue;
                RoutePreference p=new RoutePreference();p.Mode=mode;p.HashBytes=hash;p.Scope=f[3];p.Repeaters=f[4];
                MeshCoreRouting.Scope(p.Scope,12);routePreferences[f[0]]=p;
            }}catch(Exception ex){LogStoreFailure("load routes",ex);}
        }
        private void SaveRoutePreferences()
        {
            ArrayList rows=new ArrayList();foreach(DictionaryEntry item in routePreferences){RoutePreference p=(RoutePreference)item.Value;rows.Add(Fields((string)item.Key,p.Mode.ToString(),p.HashBytes.ToString(),p.Scope,p.Repeaters));}
            WriteStore(ProtocolStorePath("routes.tsv"),"MeshPDA routes 1",rows);
        }
        private string ActiveRouteTarget()
        {
            if(activeChatTab==0)return "channel:"+RequireMeshCoreChannelIndex(meshCorePublicHashtag).ToString();
            NodeRecord node=FindNodeRecordByNumber(directChatNode);
            if(node==null || node.MeshCoreContact==null)throw new InvalidOperationException("Select a MeshCore contact first.");
            return node.MeshCoreContact.ContactId;
        }
        private ArrayList KnownRepeaters()
        {
            ArrayList result=new ArrayList();foreach(DictionaryEntry item in nodeItemsByNumber){
                ListViewItem row=item.Value as ListViewItem;NodeRecord node=row==null?null:row.Tag as NodeRecord;
                if(node!=null && node.MeshCoreContact!=null && node.MeshCoreContact.AdvertType==2 && MeshCoreProtocol.FullPublicKey(node.MeshCoreContact.ContactId)!=null)result.Add(node);
            }return result;
        }
        private void ValidateManualRoute(string[] keys,int size)
        {
            MeshCoreRouting.RepeaterPath(keys,size);ArrayList known=KnownRepeaters();
            foreach(string key in keys){bool found=false;byte[] wanted=MeshCoreProtocol.FullPublicKey(key);
                foreach(NodeRecord node in known){string other=node.MeshCoreContact.ContactId;if(other==key)found=true;
                    byte[] bytes=MeshCoreProtocol.FullPublicKey(other);bool same=true;for(int i=0;i<size;i++)if(bytes[i]!=wanted[i])same=false;
                    if(same && other!=key)throw new InvalidOperationException("Ambiguous repeater hash. Choose a larger hash size.");
                }if(!found)throw new InvalidOperationException("The stored route contains a repeater missing from your contact list.");
            }
        }
        private static string[] RouteKeys(string text)
        {return text.Length==0?new string[0]:text.Split(new char[]{','});}
        private void QueueChecked(byte[] frame,byte response,string key,CheckedRouteReply reply)
        {
            int session=meshCoreRawSessionId;
            MeshCoreQueuedCommand command=new MeshCoreQueuedCommand(frame,"route/config step",5000,null,1);
            command.CheckedResponse=response;command.CheckedContactKey=key;
            command.CheckedReply=delegate(byte code,byte[] data){if(session==meshCoreRawSessionId && IsMeshCoreRawReady())reply(code,data);else routeOperationBusy=false;};
            // Continuations precede ordinary polls and sends: scope is node-global.
            meshCoreCommandQueue.Insert(0,command);meshCoreCommandTimer.Enabled=true;PumpMeshCoreCommandQueue();
        }
        private void FailCheckedRouteCommand(MeshCoreQueuedCommand command,string reason)
        {
            if(command==null || command.CheckedReply==null)return;
            AppendRawLog("MESHCORE "+reason);command.CheckedReply(255,new byte[0]);
        }
        private static bool ReplyOK(byte response){return response==MeshCoreProtocol.ResponseOk;}
        private void QueueRoutedText(MeshCoreContactInfo contact,byte[] text,ChatMessage message,string target)
        {
            if(!IsMeshCoreRawReady())throw new InvalidOperationException("Connect to a MeshCore node first.");
            if(routeDeviceInfo==null)throw new InvalidOperationException("Wait for DeviceInfo synchronization before sending.");
            if(routeOperationBusy)throw new InvalidOperationException("Route/config preparation is busy. Wait, then send again.");
            RoutePreference p=GetRoutePreference(RouteStoreKey(target));
            string scope=p.Scope;int mode=p.Mode,size=p.HashBytes;string[] keys=RouteKeys(p.Repeaters);
            if(mode==3){if(routeFirmwareCode<10 && size>1)throw new InvalidOperationException("This node has not advertised extended path-hash support.");ValidateManualRoute(keys,size);}
            if(scope.Length>0)MeshCoreRouting.Scope(scope,routeFirmwareCode);
            routeOperationBusy=true;routePendingMessage=message;routeTextSubmitted=false;
            RouteStep fail=delegate{routeOperationBusy=false;SetChatMessageStatus(message,"NOT SENT");AddMeshCoreChatNotice(message,"Route/scope preparation failed; message not sent.");};
            RouteStep transmit=delegate{
                RouteStep reset=delegate{
                    if(routeFirmwareCode>=8)QueueChecked(new byte[]{54,0},0,null,delegate(byte code,byte[] data){routeOperationBusy=false;if(!ReplyOK(code)){AppendRawLog("MESHCORE scope reset unverified; next send reasserts scope.");}});
                    else routeOperationBusy=false;
                };
                RouteStep send=delegate{
                    MeshCoreQueuedCommand cmd=new MeshCoreQueuedCommand(text,"routed text",7000,message,1);
                    routeTextSubmitted=true;
                    cmd.CheckedResponse=MeshCoreProtocol.ResponseSent;
                    cmd.CheckedReply=delegate(byte code,byte[] data){reset();};
                    meshCoreCommandQueue.Insert(0,cmd);meshCoreCommandTimer.Enabled=true;PumpMeshCoreCommandQueue();
                };
                if(routeFirmwareCode>=8)QueueChecked(MeshCoreRouting.Scope(scope,routeFirmwareCode),0,null,delegate(byte code,byte[] data){if(ReplyOK(code))send();else{reset();SetChatMessageStatus(message,"NOT SENT");AddMeshCoreChatNotice(message,"Flood scope not accepted; message not sent.");}});
                else send();
            };
            if(contact==null){transmit();return;}
            string id=contact.ContactId;
            QueueChecked(MeshCoreProtocol.CreateGetContactByKey(id),3,id,delegate(byte response,byte[] snapshot){
                if(response!=3){fail();if(response==1 && snapshot.Length>1 && snapshot[1]==2)AddMeshCoreChatNotice(message,"Contact is missing on this node. Use Add to node, then Send again.");return;}
                if(mode==2 && snapshot[35]==255){routeOperationBusy=false;SetChatMessageStatus(message,"NOT SENT");AddMeshCoreChatNotice(message,"No learned Direct route. Select Auto/Flood or build a manual route.");return;}
                if(mode==0 || mode==2){transmit();return;}
                byte[] update=MeshCoreRouting.SetPath(snapshot,mode==1?new byte[0]:MeshCoreRouting.RepeaterPath(keys,size),size,mode==1);
                QueueChecked(update,0,null,delegate(byte writeResponse,byte[] data){
                    if(!ReplyOK(writeResponse)){fail();return;}
                    QueueChecked(MeshCoreProtocol.CreateGetContactByKey(id),3,id,delegate(byte readResponse,byte[] readback){
                        if(readResponse!=3 || !MeshCoreRouting.PathMatches(readback,update)){fail();return;}
                        transmit();
                    });
                });
            });
        }
        private Control RouteLabel(Panel body,string text,ref int y)
        {Label label=new Label();label.Text=text;label.ForeColor=uiText;label.BackColor=uiBg;label.Bounds=new Rectangle(8,y,body.Width-24,22);body.Controls.Add(label);y+=24;return label;}
        private static void RouteControl(Panel body,Control control,int height,ref int y)
        {control.Bounds=new Rectangle(8,y,body.Width-24,height);body.Controls.Add(control);y+=height+6;}
        private Form RouteDialog(string title,out Panel body,out Panel footer)
        {
            Form form=new Form();form.Text=title;form.Bounds=Screen.PrimaryScreen.WorkingArea;form.BackColor=uiBg;
            footer=new Panel();footer.Height=38;footer.Dock=DockStyle.Bottom;form.Controls.Add(footer);
            body=new Panel();body.Dock=DockStyle.Fill;body.AutoScroll=true;body.BackColor=uiBg;form.Controls.Add(body);
            body.Width=form.ClientSize.Width;return form;
        }
        private void ShowRouteSettings()
        {
            try{
                string target=ActiveRouteTarget(),storeKey=RouteStoreKey(target);bool channel=target.StartsWith("channel:");
                RoutePreference current=GetRoutePreference(storeKey);ArrayList repeaters=KnownRepeaters(),chosen=new ArrayList(RouteKeys(current.Repeaters));
                Panel body,footer;using(Form form=RouteDialog(channel?"Flood region":"Route / Region",out body,out footer)){
                    int y=8;RouteLabel(body,channel?"Channel Flood scope":"Private route (repeater order)",ref y);
                    ComboBox mode=new ComboBox();mode.DropDownStyle=ComboBoxStyle.DropDownList;
                    foreach(string name in new string[]{"Auto (node route)","Flood","Direct (learned route)","Manual repeaters"})mode.Items.Add(name);
                    mode.SelectedIndex=channel?0:current.Mode;mode.Enabled=!channel;RouteControl(body,mode,28,ref y);
                    RouteLabel(body,"Flood region: empty = node default; * = Unscoped",ref y);
                    TextBox scope=new TextBox();scope.Text=current.Scope;RouteControl(body,scope,28,ref y);
                    ComboBox regions=new ComboBox();regions.DropDownStyle=ComboBoxStyle.DropDownList;regions.Items.Add("Default");regions.Items.Add("Unscoped");
                    foreach(DictionaryEntry item in routePreferences){RoutePreference saved=(RoutePreference)item.Value;if(saved.Scope.StartsWith("#") && !regions.Items.Contains(saved.Scope))regions.Items.Add(saved.Scope);}
                    regions.SelectedIndex=0;regions.SelectedIndexChanged+=delegate{scope.Text=regions.SelectedIndex==0?"":regions.SelectedIndex==1?"*":(string)regions.SelectedItem;};RouteControl(body,regions,28,ref y);
                    RouteLabel(body,"Named public region: exact #name used by local repeaters.",ref y);
                    ComboBox hashes=new ComboBox();hashes.DropDownStyle=ComboBoxStyle.DropDownList;hashes.Items.Add("1B");hashes.Items.Add("2B");hashes.Items.Add("3B");hashes.SelectedIndex=current.HashBytes-1;RouteControl(body,hashes,28,ref y);
                    ListBox path=new ListBox();RouteControl(body,path,80,ref y);
                    RouteStep refresh=delegate{path.Items.Clear();foreach(string key in chosen){string name=ShortContactId(key);foreach(NodeRecord r in repeaters)if(r.MeshCoreContact.ContactId==key)name=r.Node.DisplayName;path.Items.Add((path.Items.Count+1)+". "+name);}};refresh();
                    ComboBox choices=new ComboBox();choices.DropDownStyle=ComboBoxStyle.DropDownList;
                    foreach(NodeRecord r in repeaters)choices.Items.Add(r.Node.DisplayName+" ["+ShortContactId(r.MeshCoreContact.ContactId)+"]");if(choices.Items.Count>0)choices.SelectedIndex=0;RouteControl(body,choices,28,ref y);
                    Button add=new Button();add.Text="Add repeater";add.Click+=delegate{if(choices.SelectedIndex>=0){chosen.Add(((NodeRecord)repeaters[choices.SelectedIndex]).MeshCoreContact.ContactId);mode.SelectedIndex=3;refresh();}};RouteControl(body,add,30,ref y);
                    Button remove=new Button();remove.Text="Remove selected hop";remove.Click+=delegate{if(path.SelectedIndex>=0){chosen.RemoveAt(path.SelectedIndex);refresh();}};RouteControl(body,remove,30,ref y);
                    Button map=new Button();map.Text="Select repeaters on map";map.Click+=delegate{ShowRouteMap(repeaters,chosen);mode.SelectedIndex=3;refresh();};RouteControl(body,map,32,ref y);
                    choices.Enabled=add.Enabled=remove.Enabled=map.Enabled=hashes.Enabled=path.Enabled=!channel;
                    Label note=(Label)RouteLabel(body,"Saved locally; applied and verified when you press Send. Zero manual hops = Direct without repeaters.",ref y);note.Height=44;y+=24;
                    Button save=new Button();save.Text="Save";save.Dock=DockStyle.Left;save.Width=body.Width/2;footer.Controls.Add(save);
                    Button cancel=new Button();cancel.Text="Cancel";cancel.Dock=DockStyle.Fill;cancel.Click+=delegate{form.Close();};footer.Controls.Add(cancel);
                    save.Click+=delegate{
                        try{RoutePreference value=new RoutePreference();value.Mode=channel?0:mode.SelectedIndex;value.HashBytes=hashes.SelectedIndex+1;value.Scope=scope.Text.Trim();
                            MeshCoreRouting.Scope(value.Scope,routeFirmwareCode);string[] keys=(string[])chosen.ToArray(typeof(string));if(value.Mode==3)ValidateManualRoute(keys,value.HashBytes);value.Repeaters=string.Join(",",keys);
                            RoutePreference previous=routePreferences[storeKey] as RoutePreference;routePreferences[storeKey]=value;
                            try{SaveRoutePreferences();}catch{if(previous==null)routePreferences.Remove(storeKey);else routePreferences[storeKey]=previous;throw;}
                            UpdateRouteButton();form.Close();
                        }catch(Exception ex){MessageBox.Show(ex.Message,"Route / Region");}
                    };
                    ShowAlignedDialog(form);
                }
            }catch(Exception ex){MessageBox.Show(ex.Message,"Route / Region");}
        }
        private void ShowRouteMap(ArrayList repeaters,ArrayList chosen)
        {
            using(Form form=new Form()){
                form.Text="Map: stored repeater positions";form.Bounds=Screen.PrimaryScreen.WorkingArea;
                Button done=new Button();done.Text="Done";done.Height=36;done.Dock=DockStyle.Bottom;done.Click+=delegate{form.Close();};form.Controls.Add(done);
                Panel map=new Panel();map.Dock=DockStyle.Fill;form.Controls.Add(map);ArrayList positioned=new ArrayList();Hashtable hits=new Hashtable();
                double minLat=90,maxLat=-90,minLon=180,maxLon=-180;
                foreach(NodeRecord r in repeaters)if(r.Node.HasPosition){positioned.Add(r);double lat=r.Node.LatitudeI/10000000.0,lon=r.Node.LongitudeI/10000000.0;minLat=Math.Min(minLat,lat);maxLat=Math.Max(maxLat,lat);minLon=Math.Min(minLon,lon);maxLon=Math.Max(maxLon,lon);}
                map.Paint+=delegate(object sender,PaintEventArgs e){hits.Clear();e.Graphics.Clear(uiBg);
                    if(positioned.Count==0){using(Brush ink=new SolidBrush(uiText))e.Graphics.DrawString("No repeater positions. Use the list.",uiFont,ink,8,8);return;}
                    foreach(NodeRecord r in positioned){int x=15+(int)((r.Node.LongitudeI/10000000.0-minLon)/Math.Max(0.001,maxLon-minLon)*Math.Max(1,map.Width-45));int y=15+(int)((maxLat-r.Node.LatitudeI/10000000.0)/Math.Max(0.001,maxLat-minLat)*Math.Max(1,map.Height-45));hits[r]=new Rectangle(x-10,y-10,20,20);
                        int step=chosen.IndexOf(r.MeshCoreContact.ContactId);using(Brush brush=new SolidBrush(step>=0?uiBlue:uiPanel))e.Graphics.FillEllipse(brush,x-7,y-7,14,14);using(Brush ink=new SolidBrush(uiText))e.Graphics.DrawString((step>=0?(step+1)+" ":"")+Shorten(r.Node.DisplayName,12),uiFont,ink,x+8,y-7);
                    }
                    Point previous=new Point();bool havePrevious=false;foreach(string key in chosen)foreach(NodeRecord r in positioned)if(r.MeshCoreContact.ContactId==key && hits.Contains(r)){Rectangle hit=(Rectangle)hits[r];Point p=new Point(hit.X+10,hit.Y+10);if(havePrevious)using(Pen pen=new Pen(uiBlue))e.Graphics.DrawLine(pen,previous.X,previous.Y,p.X,p.Y);previous=p;havePrevious=true;}
                };
                map.MouseDown+=delegate(object sender,MouseEventArgs e){NodeRecord nearest=null;int best=401;foreach(DictionaryEntry item in hits){Rectangle r=(Rectangle)item.Value;int dx=e.X-r.X-10,dy=e.Y-r.Y-10,d=dx*dx+dy*dy;if(d<best){best=d;nearest=(NodeRecord)item.Key;}}if(nearest!=null){string key=nearest.MeshCoreContact.ContactId;if(chosen.Contains(key))chosen.Remove(key);else chosen.Add(key);map.Invalidate();}};
                ShowAlignedDialog(form);
            }
        }
        private void ShowMeshCoreNetwork()
        {
            try{
                if(!IsMeshCoreRawReady() || routeDeviceInfo==null)throw new InvalidOperationException("Connect and synchronize MeshCore first.");
                Panel body,footer;using(Form form=RouteDialog("Radio / Flood regions",out body,out footer)){
                    int y=8;RouteLabel(body,"MC radio presets (offline snapshot)",ref y);
                    ComboBox preset=new ComboBox();preset.DropDownStyle=ComboBoxStyle.DropDownList;
                    preset.Items.Add("Custom / current");foreach(MeshCoreRadioPreset p in MeshCoreRadioPresets.Items)preset.Items.Add(p.Name);preset.SelectedIndex=0;RouteControl(body,preset,28,ref y);
                    RouteLabel(body,"Frequency MHz / Bandwidth kHz",ref y);TextBox freq=new TextBox(),bw=new TextBox();freq.Text="869.618";bw.Text="62.5";RouteControl(body,freq,28,ref y);RouteControl(body,bw,28,ref y);
                    RouteLabel(body,"Spreading factor / Coding rate",ref y);TextBox sf=new TextBox(),cr=new TextBox();sf.Text="8";cr.Text="8";RouteControl(body,sf,28,ref y);RouteControl(body,cr,28,ref y);
                    preset.SelectedIndexChanged+=delegate{if(preset.SelectedIndex<1)return;MeshCoreRadioPreset p=MeshCoreRadioPresets.Items[preset.SelectedIndex-1];freq.Text=p.Frequency;bw.Text=p.Bandwidth;sf.Text=p.SF.ToString();cr.Text=p.CR.ToString();};
                    Label info=(Label)RouteLabel(body,"Read current first. Presets are suggestions; use the settings of your local mesh. Repeat/hash/PIN/keys are preserved.",ref y);info.Height=54;y+=34;
                    Button read=new Button();read.Text="Read current radio";RouteControl(body,read,34,ref y);
                    Button apply=new Button();apply.Text="Apply radio settings";apply.Enabled=false;RouteControl(body,apply,34,ref y);
                    read.Click+=delegate{if(routeOperationBusy)return;routeOperationBusy=true;apply.Enabled=false;
                        QueueChecked(MeshCoreProtocol.CreateDeviceQuery(),13,null,delegate(byte deviceResponse,byte[] deviceData){
                            if(deviceResponse!=13){routeOperationBusy=false;info.Text="DeviceInfo read failed.";return;}
                            QueueChecked(MeshCoreProtocol.CreateAppStart("MeshPDA-CE"),5,null,delegate(byte code,byte[] data){routeOperationBusy=false;if(code==5 && data.Length>=58){freq.Text=(ReadUInt32(data,48)/1000.0).ToString("0.###",System.Globalization.CultureInfo.InvariantCulture);bw.Text=(ReadUInt32(data,52)/1000.0).ToString("0.###",System.Globalization.CultureInfo.InvariantCulture);sf.Text=data[56].ToString();cr.Text=data[57].ToString();info.Text="Current radio read from node.";apply.Enabled=true;}else info.Text="Radio read failed.";});
                        });
                    };
                    apply.Click+=delegate{try{
                        if(routeOperationBusy)throw new InvalidOperationException("A node operation is still pending.");
                        double frequency,bandwidth;int spreading,coding;if(!TryParseDouble(freq.Text,out frequency)||!TryParseDouble(bw.Text,out bandwidth)||!TryParseInt32(sf.Text,out spreading)||!TryParseInt32(cr.Text,out coding))throw new ArgumentException("Enter numeric radio settings.");
                        if(routeDeviceInfo.ClientRepeat<0)throw new InvalidOperationException("Client-repeat setting is unknown; read DeviceInfo before changing radio parameters.");
                        byte[] write=MeshCoreRouting.Radio((uint)Math.Round(frequency*1000),(uint)Math.Round(bandwidth*1000),spreading,coding,routeDeviceInfo.ClientRepeat==1);
                        if(MessageBox.Show("Apply these radio parameters to the connected node? Other nodes must use matching settings.","Radio",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
                        routeOperationBusy=true;info.Text="Writing / verifying...";QueueChecked(write,0,null,delegate(byte code,byte[] data){if(!ReplyOK(code)){routeOperationBusy=false;info.Text="Radio write unverified; read current before retrying.";return;}
                            QueueChecked(MeshCoreProtocol.CreateAppStart("MeshPDA-CE"),5,null,delegate(byte result,byte[] actual){routeOperationBusy=false;bool matches=result==5&&actual.Length>=58;for(int i=0;matches && i<10;i++)if(actual[48+i]!=write[1+i])matches=false;info.Text=matches?"Radio settings verified.":"Radio readback mismatch; read current before retrying.";});
                        });
                    }catch(Exception ex){MessageBox.Show(ex.Message,"Radio");}};
                    RouteLabel(body,"Flood regions are selected in MSG → Route / Region. Names must match repeater configuration; this does not change radio frequency.",ref y).Height=52;
                    y+=34;RouteLabel(body,"Node default Flood region (#name / empty = none)",ref y);TextBox defaultScope=new TextBox();RouteControl(body,defaultScope,28,ref y);
                    Button readScope=new Button();readScope.Text="Read default Flood region";RouteControl(body,readScope,32,ref y);
                    Button writeScope=new Button();writeScope.Text="Apply default Flood region";writeScope.Enabled=false;RouteControl(body,writeScope,32,ref y);
                    readScope.Click+=delegate{if(routeOperationBusy)return;routeOperationBusy=true;writeScope.Enabled=false;QueueChecked(new byte[]{64},28,null,delegate(byte code,byte[] data){routeOperationBusy=false;if(code==28 && (data.Length==1 || data.Length>=48)){string name=data.Length==1?"":MeshCoreProtocol.ReadUtf8Z(data,1,31);defaultScope.Text=name.Length==0?"":name.StartsWith("#")?name:"#"+name;writeScope.Enabled=true;info.Text="Default Flood region read from node.";}else info.Text="Default Flood scope API unavailable or read failed.";});};
                    writeScope.Click+=delegate{try{
                        if(routeOperationBusy)throw new InvalidOperationException("A node operation is pending.");
                        byte[] wanted=MeshCoreRouting.DefaultScope(defaultScope.Text.Trim());
                        if(MessageBox.Show("Change the node default Flood region? Chats using Default will inherit it.","Flood region",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
                        routeOperationBusy=true;info.Text="Writing default region...";QueueChecked(wanted,0,null,delegate(byte code,byte[] data){if(!ReplyOK(code)){routeOperationBusy=false;info.Text="Default region write unverified.";return;}
                            QueueChecked(new byte[]{64},28,null,delegate(byte result,byte[] actual){routeOperationBusy=false;bool matches=result==28 && (wanted.Length==1?actual.Length==1:actual.Length>=48);for(int i=1;matches && i<wanted.Length;i++)if(actual[i]!=wanted[i])matches=false;info.Text=matches?"Default Flood region verified.":"Default region readback mismatch.";});
                        });
                    }catch(Exception ex){MessageBox.Show(ex.Message,"Flood region");}};
                    Button done=new Button();done.Text="Done";done.Dock=DockStyle.Fill;done.Click+=delegate{if(routeOperationBusy){MessageBox.Show("Wait for the pending node operation.","Radio");return;}form.Close();};footer.Controls.Add(done);
                    form.Closing+=delegate(object sender,System.ComponentModel.CancelEventArgs e){if(routeOperationBusy)e.Cancel=true;};ShowAlignedDialog(form);
                }
            }catch(Exception ex){MessageBox.Show(ex.Message,"Radio / Regions");}
        }
    }
}
