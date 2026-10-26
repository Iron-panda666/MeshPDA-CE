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
        private readonly Timer telemetryRequestTimer=new Timer();
        private bool telemetryRequestTimerReady;
        private TelemetryRequestMatch telemetryRequestWait;
        private NodeRecord telemetryRequestRecord;
        private ChatMessage telemetryRequestNotice;
        private bool telemetryRequestSelf;
        private int telemetrySelfRetiredSession=-1;
        private int telemetryCommandRetiredSession=-1;

        private void EnsureTelemetryRequestTimer()
        {
            if(telemetryRequestTimerReady)return;
            telemetryRequestTimerReady=true;telemetryRequestTimer.Interval=500;
            telemetryRequestTimer.Tick+=delegate{
                if(telemetryRequestWait==null){telemetryRequestTimer.Enabled=false;return;}
                int session=activeProtocol==ProtocolMeshCore?meshCoreRawSessionId:radio.SessionId;
                if(telemetryRequestWait.Session!=session)FinishTelemetryRequest("Session changed; result unknown. No automatic retry.","UNKNOWN");
                else if(TelemetryBridgeChanged())FinishTelemetryRequest("Bridge/node epoch changed or link lost; telemetry result unknown. No automatic retry.","UNKNOWN");
                else if(telemetryRequestWait.Expired(Environment.TickCount))FinishTelemetryRequest("No telemetry reply before timeout. The peer may be unavailable or deny telemetry.","TIMEOUT");
            };
        }
        private void RequestTelemetryForRecord(NodeRecord record)
        {RequestTelemetryForRecord(record,2);}
        private void RequestTelemetryForRecord(NodeRecord record,int variant)
        {
            if(record==null || record.Node==null)return;
            if(demoMode){MessageBox.Show("Telemetry requests require a real connection.","Telemetry");return;}
            if(telemetryRequestWait!=null){MessageBox.Show("Wait for the current telemetry request to finish.","Telemetry");return;}
            try{
                if(activeProtocol==ProtocolMeshCore && !IsMeshCoreRawReady())throw new InvalidOperationException("Connect to a verified MeshCore node first.");
                if(activeProtocol==ProtocolMeshCore && telemetryCommandRetiredSession==meshCoreRawSessionId)throw new InvalidOperationException("Reconnect before retrying telemetry: the earlier command timed out before acknowledgement.");
                if(CurrentBridgeHealth() && (bridgeHealth.Node!=6 || bridgeHealth.Expired(Environment.TickCount)))throw new InvalidOperationException("Wait for fresh node readiness before requesting telemetry.");
                telemetryRequestSelf=IsOwnCleanupNode(record.Node);
                if(activeProtocol==ProtocolMeshCore && telemetryRequestSelf && telemetrySelfRetiredSession==meshCoreRawSessionId)throw new InvalidOperationException("Reconnect before retrying local telemetry: its untagged timed-out reply cannot be correlated safely in this session.");
                string identity=activeProtocol==ProtocolMeshCore ? (telemetryRequestSelf?localNodeInfo.Id:record.MeshCoreContact==null?"":record.MeshCoreContact.ContactId) : record.Node.NumberText;
                if(identity.Length==0)throw new InvalidOperationException("A full contact identity is required.");
                telemetryRequestRecord=record;
                telemetryRequestWait=new TelemetryRequestMatch(activeProtocol==ProtocolMeshCore?meshCoreRawSessionId:radio.SessionId,identity);
                if(CurrentBridgeHealth()){telemetryRequestWait.BridgeToken=bridgeHealth.Token;telemetryRequestWait.NodeEpoch=bridgeHealth.Epoch;}
                EnsureTelemetryRequestTimer();telemetryRequestTimer.Enabled=true;
                telemetryRequestNotice=AddTelemetryChat(record,"Telemetry request queued","QUEUED");
                if(activeProtocol==ProtocolMeshCore){
                    if(record.MeshCoreContact!=null){record.MeshCoreContact.TelemetryRequestedAt=DateTime.Now;record.MeshCoreContact.HardwareStatus="telemetry queued";MarkMeshCoreContactStoreDirty();}
                    byte[] payload=telemetryRequestSelf?MeshCoreProtocol.CreateSelfTelemetryRequest():MeshCoreProtocol.CreateTelemetryRequest(identity);
                    MeshCoreQueuedCommand command=new MeshCoreQueuedCommand(payload,"telemetry request",5000,null,1);
                    command.IsTelemetryRequest=true;command.TelemetryRequest=telemetryRequestWait;
                    meshCoreCommandQueue.Add(command);meshCoreCommandTimer.Enabled=true;PumpMeshCoreCommandQueue();
                }else{
                    uint tag=radio.RequestTelemetry(record.Node.Number,variant);
                    telemetryRequestWait.Accept(tag,Environment.TickCount,45000);
                    SetChatMessageStatus(telemetryRequestNotice,"REQUESTED");
                }
                AddDevEvent("Telemetry requested; awaiting a matched reply");
            }catch(Exception ex){
                FinishTelemetryRequest("Telemetry request failed: "+SafeExceptionText(ex),"FAILED");
                MessageBox.Show(ex.Message,"Telemetry");
            }
        }
        private ChatMessage AddTelemetryChat(NodeRecord record,string text,string result)
        {
            uint number=record.Node.Number;
            ChatMessage message=AddChatLine("Telemetry -> DM: "+text,number,true);
            message.From=record.Node.DisplayName+" / telemetry";message.Direct=true;message.Status=result;
            // Local presentation only. Never enqueue a text or auto-reply.
            return message;
        }
        private void FinishTelemetryRequest(string result,string state)
        {
            if(telemetryRequestWait==null)return;
            if(activeProtocol==ProtocolMeshCore && telemetryRequestWait.Started && (state=="TIMEOUT" || state=="UNKNOWN")){
                if(telemetryRequestSelf)telemetrySelfRetiredSession=telemetryRequestWait.Session;
                if(!telemetryRequestWait.Accepted)telemetryCommandRetiredSession=telemetryRequestWait.Session;
            }
            for(int i=meshCoreCommandQueue.Count-1;i>=0;i--){MeshCoreQueuedCommand queued=meshCoreCommandQueue[i] as MeshCoreQueuedCommand;if(queued!=null && queued.IsTelemetryRequest && object.ReferenceEquals(queued.TelemetryRequest,telemetryRequestWait))meshCoreCommandQueue.RemoveAt(i);}
            if(telemetryRequestNotice!=null){telemetryRequestNotice.Text=result;SetChatMessageStatus(telemetryRequestNotice,state);}
            if(telemetryRequestRecord!=null && telemetryRequestRecord.MeshCoreContact!=null){telemetryRequestRecord.MeshCoreContact.HardwareStatus="telemetry "+state.ToLower();MarkMeshCoreContactStoreDirty();}
            status.Text=result;AddDevEvent("Telemetry "+state);AppendRawLog("TELEMETRY "+state);
            telemetryRequestWait=null;telemetryRequestRecord=null;telemetryRequestNotice=null;telemetryRequestTimer.Enabled=false;
            nodesCanvas.Invalidate();chatCanvas.Invalidate();
        }
        private static bool IsMeshCoreAsyncRequest(MeshCoreQueuedCommand command)
        {
            return command!=null && (command.CommandCode==MeshCoreProtocol.CommandSendBinaryRequest ||
                command.CommandCode==MeshCoreProtocol.CommandSendTelemetryRequest || command.CommandCode==MeshCoreProtocol.CommandSendPathDiscoveryRequest ||
                command.CommandCode==MeshCoreProtocol.CommandSendLogin || command.CommandCode==0x1B || command.CommandCode==0x35);
        }
        private void CompleteTelemetryCommand(MeshCoreQueuedCommand command,byte response,byte[] payload)
        {
            if(telemetryRequestWait==null || !command.IsTelemetryRequest || !object.ReferenceEquals(command.TelemetryRequest,telemetryRequestWait))return;
            if(response==MeshCoreProtocol.ResponseSent && payload.Length>=10 && !telemetryRequestSelf){
                uint tag=ReadUInt32(payload,2),estimate=ReadUInt32(payload,6);
                if(tag==0){FinishTelemetryRequest("Invalid telemetry request tag","FAILED");return;}
                telemetryRequestWait.Accept(tag,Environment.TickCount,(int)Math.Min(90000u,Math.Max(5000u,estimate)+5000u));
                SetChatMessageStatus(telemetryRequestNotice,"REQUESTED");
                telemetryRequestNotice.Text="Telemetry request accepted by node; waiting for peer response.";
            }else if(response==MeshCoreProtocol.ResponseError){
                int code=payload.Length>1?payload[1]:-1;
                FinishTelemetryRequest(code==2?"Contact missing on this node. Use Add to node first.":"Node rejected telemetry request (error "+code.ToString()+").","FAILED");
            }else if(response!=MeshCoreProtocol.PushTelemetryResponse)FinishTelemetryRequest("Unexpected telemetry acknowledgement; response unverified.","FAILED");
        }
        private bool ParseMeshCoreTelemetryResponse(byte[] payload)
        {
            if(telemetryRequestWait==null || telemetryRequestWait.Session!=meshCoreRawSessionId)return false;
            if(TelemetryBridgeChanged()){FinishTelemetryRequest("Node epoch changed; telemetry result unknown.","UNKNOWN");return false;}
            int offset;
            if(payload[0]==MeshCoreProtocol.PushBinaryResponse){
                if(payload.Length<6 || !telemetryRequestWait.Matches(meshCoreRawSessionId,ReadUInt32(payload,2)))return false;
                offset=6;
            }else if(payload[0]==MeshCoreProtocol.PushTelemetryResponse){
                if(!telemetryRequestSelf || meshCoreCurrentCommand==null || !object.ReferenceEquals(meshCoreCurrentCommand.TelemetryRequest,telemetryRequestWait) || payload.Length<8 || localNodeInfo==null ||
                    MeshCoreProtocol.Hex(payload,2,6)!=localNodeInfo.Id.Substring(5,12))return false;
                offset=8;
            }else return false;
            string error;TelemetryInfo data=MeshCoreTelemetry.Parse(payload,offset,out error);
            if(data==null){FinishTelemetryRequest(error,"INVALID");return true;}
            NodeRecord record=telemetryRequestRecord;
            record.Telemetry.Merge(data);
            if(record.MeshCoreContact!=null){record.MeshCoreContact.LastTelemetryAt=DateTime.Now;MarkMeshCoreContactStoreDirty();}
            AddTelemetryChat(record,"Telemetry received\r\n"+AllTelemetryText(data),"RECEIVED");
            devTelemetry.Text="TELEMETRY / "+record.Node.DisplayName+"\r\n"+AllTelemetryText(data);
            FinishTelemetryRequest("Telemetry received from "+record.Node.DisplayName,"RECEIVED");devLayoutDirty=true;
            return true;
        }
        private void ObserveMeshtasticTelemetry(FromRadioItem item)
        {
            if(telemetryRequestWait!=null && TelemetryBridgeChanged()){FinishTelemetryRequest("Node epoch changed; telemetry result unknown.","UNKNOWN");return;}
            if(telemetryRequestWait==null || activeProtocol!=ProtocolMeshtastic || telemetryRequestRecord==null ||
                item.Number!=telemetryRequestRecord.Node.Number || !telemetryRequestWait.Matches(radio.SessionId,item.RequestId!=0?item.RequestId:item.ReplyId))return;
            AddTelemetryChat(telemetryRequestRecord,"Telemetry received\r\n"+AllTelemetryText(item.Telemetry),"RECEIVED");
            FinishTelemetryRequest("Telemetry received from "+telemetryRequestRecord.Node.DisplayName,"RECEIVED");
        }
        private void ObserveMeshtasticTelemetryRequest(FromRadioItem item)
        {
            if(item.Number==0 || item.Number==radio.LocalNodeNumber || item.ToNode!=radio.LocalNodeNumber)return;
            NodeRecord record=FindNodeRecordByNumber(item.Number);
            if(record==null){record=new NodeRecord();record.Node=new NodeInfo();record.Node.Number=item.Number;}
            AddTelemetryChat(record,"Telemetry request received. The node firmware controls its response and permissions.","REQUEST");
            AddDevEvent("Incoming MT telemetry request observed");
        }
        private bool TelemetryBridgeChanged()
        {
            return telemetryRequestWait!=null && telemetryRequestWait.BridgeChanged(bridgeHealth.Token,bridgeHealth.Epoch,CurrentBridgeHealth() && bridgeHealth.Node==6 && !bridgeHealth.Expired(Environment.TickCount));
        }
        private static string AllTelemetryText(TelemetryInfo data)
        {
            if(data==null || !data.HasAny)return "No received telemetry yet.";
            ArrayList keys=new ArrayList(data.Values.Keys);keys.Sort();StringBuilder text=new StringBuilder();
            foreach(string key in keys)text.Append(key).Append(": ").Append(data.Get(key)).Append("\r\n");
            return text.ToString();
        }
        private void ShowTelemetryDialog(NodeRecord record)
        {
            if(record==null || record.Node==null)return;
            using(Form form=new Form()){
                form.Text="Telemetry";form.BackColor=uiBg;form.ForeColor=uiText;form.Size=new Size(Math.Max(240,ClientSize.Width),Math.Max(300,ClientSize.Height));
                Label title=new Label();title.Font=uiFont;form.Controls.Add(title);
                ListBox list=new ListBox();list.Font=uiFont;list.BackColor=uiPanel;list.ForeColor=uiText;form.Controls.Add(list);
                Panel actions=new Panel();form.Controls.Add(actions);
                Button request=new Button();request.Text="Request";request.Dock=DockStyle.Left;request.Width=100;actions.Controls.Add(request);
                Button close=new Button();close.Text="Close";close.Dock=DockStyle.Right;close.Width=90;actions.Controls.Add(close);
                bool mt=activeProtocol==ProtocolMeshtastic;
                bool traceChosen=false;Button trace=new Button();trace.Text="Trace";trace.Visible=mt;actions.Controls.Add(trace);trace.Click+=delegate{traceChosen=true;form.Close();};
                ComboBox kind=new ComboBox();kind.DropDownStyle=ComboBoxStyle.DropDownList;kind.Font=uiFont;kind.Visible=mt;form.Controls.Add(kind);
                AddOption(kind,"Device",2);AddOption(kind,"Environment",3);AddOption(kind,"Air quality",4);AddOption(kind,"Power",5);AddOption(kind,"Local stats",6);kind.SelectedIndex=0;
                request.Click+=delegate{OptionItem selected=kind.SelectedItem as OptionItem;RequestTelemetryForRecord(record,selected==null?2:selected.Value);};close.Click+=delegate{form.Close();};
                string last="";int lastWidth=0;
                request.Dock=close.Dock=DockStyle.None;
                EventHandler layout=delegate{int head=GetChatLineHeight()*2+8,footer=Math.Max(38,GetChatLineHeight()+16);title.Bounds=new Rectangle(4,2,Math.Max(1,form.ClientSize.Width-8),head-4);kind.Bounds=new Rectangle(4,head,Math.Max(1,form.ClientSize.Width-8),30);if(mt)head+=34;actions.Bounds=new Rectangle(0,Math.Max(head,form.ClientSize.Height-footer),form.ClientSize.Width,footer);list.Bounds=new Rectangle(4,head,Math.Max(1,form.ClientSize.Width-8),Math.Max(1,actions.Top-head));int w=actions.Width/(mt?3:2);request.Bounds=new Rectangle(2,2,Math.Max(1,w-4),footer-4);trace.Bounds=new Rectangle(w+2,2,Math.Max(1,w-4),footer-4);close.Bounds=new Rectangle((mt?2:1)*w+2,2,Math.Max(1,w-4),footer-4);};
                form.Resize+=layout;layout(form,EventArgs.Empty);
                EventHandler refresh=delegate{
                    title.Text=Shorten(record.Node.DisplayName,26)+"\r\nLast RX: "+(record.Telemetry.LastTelemetry==DateTime.MinValue?"none":record.Telemetry.LastTelemetry.ToString("HH:mm:ss"));
                    string content=AllTelemetryText(record.Telemetry);
                    if(content!=last || lastWidth!=list.Width){last=content;lastWidth=list.Width;int selected=list.SelectedIndex;list.Items.Clear();foreach(string line in content.Split(new char[]{'\n'})){foreach(string part in ChatTextLayout.WrapPixels(line.TrimEnd('\r'),Math.Max(1,list.Width-26),new ChatTextLayout.MeasureToken(MeasureChatToken)))list.Items.Add(part);}if(selected>=0 && selected<list.Items.Count)list.SelectedIndex=selected;}
                    request.Enabled=telemetryRequestWait==null && !demoMode;
                };
                using(Timer timer=new Timer()){timer.Interval=1000;timer.Tick+=refresh;refresh(this,EventArgs.Empty);timer.Enabled=true;ShowAlignedDialog(form);timer.Enabled=false;}
                if(traceChosen){selectedNodeRecord=record;NodeDetailTracerouteClick(this,EventArgs.Empty);}
            }
        }
    }
}
