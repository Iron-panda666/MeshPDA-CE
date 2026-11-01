using System;
using System.Drawing;
using System.Windows.Forms;
using MeshPDACE.Core;

namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private readonly BridgeHealth bridgeHealth = new BridgeHealth();
        private readonly Timer bridgeHealthTimer = new Timer();
        private readonly Label bridgePdaHealthLabel = new Label(), bridgeLinkHealthLabel = new Label(), bridgeNodeHealthLabel = new Label(), bridgeRxHealthLabel = new Label();
        private readonly object meshCoreRawWriteLock = new object();
        private int bridgeHealthSession = -1;
        private bool bridgeHealthMeshCore;
        private volatile bool bridgeHealthSending;
        private int bridgeHealthSentAt;
        private uint bridgeHealthSentToken;
        private bool bridgeHealthSentVerified;

        private void BuildBridgeHealthControls()
        {
            Label[] labels={bridgePdaHealthLabel,bridgeLinkHealthLabel,bridgeNodeHealthLabel,bridgeRxHealthLabel};
            for(int i=0;i<labels.Length;i++){labels[i].Bounds=new Rectangle(8,244+i*20,222,20);devPanel.Controls.Add(labels[i]);}
            RefreshBridgeHealthControls();
        }
        private void InitializeBridgeHealth()
        {
            radio.BridgeHealthReceived += new EventHandler(RadioBridgeHealthReceived);
            bridgeHealthTimer.Interval=3000;
            bridgeHealthTimer.Tick += new EventHandler(BridgeHealthTick);
            bridgeHealthTimer.Enabled=true;
        }
        private void ResetBridgeHealth()
        {bridgeHealth.Reset();bridgeHealthSession=-1;bridgeHealthSentToken=0;RefreshBridgeHealthControls();}
        private bool CurrentBridgeHealth()
        {return bridgeHealth.Supported && !demoMode && bridgeHealthMeshCore==(activeProtocol==ProtocolMeshCore) && bridgeHealthSession==(bridgeHealthMeshCore?meshCoreRawSessionId:radio.SessionId);}
        private void ObserveBridgeHealth(byte[] payload,bool meshCore,int sessionId)
        {
            if(bridgeHealthSession!=sessionId || bridgeHealthMeshCore!=meshCore)bridgeHealth.Reset();
            string before=bridgeHealth.Supported?BridgeHealth.PdaText(bridgeHealth.Pda)+" / "+BridgeHealth.LinkText(bridgeHealth.Link)+" / "+BridgeHealth.NodeText(bridgeHealth.Node):"";
            if(!bridgeHealth.Observe(payload,!meshCore,Environment.TickCount))return;
            string after=BridgeHealth.PdaText(bridgeHealth.Pda)+" / "+BridgeHealth.LinkText(bridgeHealth.Link)+" / "+BridgeHealth.NodeText(bridgeHealth.Node);
            if(before!=after)AddDevEvent("Bridge PDA / LINK / NODE: "+after);
            bridgeHealthSession=sessionId;bridgeHealthMeshCore=meshCore;
            RefreshBridgeHealthControls();UpdateOverviewStatus(status.Text);
            // Answer capability/session announcements right away. The timer keeps
            // quiet sessions alive too; these frames stay between PDA and bridge.
            BridgeHealthTick(this,EventArgs.Empty);
        }
        private void RadioBridgeHealthReceived(object sender,EventArgs e)
        {
            BridgeHealthEventArgs message=e as BridgeHealthEventArgs;if(message==null)return;
            try { BeginInvoke(new EventHandler(delegate(object ignored,EventArgs unused) {
                if(shuttingDown || activeProtocol!=ProtocolMeshtastic || message.SessionId!=radio.SessionId)return;
                ObserveBridgeHealth(message.Payload,false,message.SessionId);
            })); } catch { }
        }
        private void BridgeHealthTick(object sender,EventArgs e)
        {
            if(shuttingDown || !CurrentBridgeHealth()) {RefreshBridgeHealthControls();return;}
            RefreshBridgeHealthControls();UpdateOverviewStatus(status.Text);
            if(bridgeHealthSending)return;
            bool mc=bridgeHealthMeshCore;
            bool verified=mc ? meshCoreRawVerified && !meshCoreWaitingForNode : radio.IsConnected;
            // Throttle replies even if Observe follows our last heartbeat at once.
            // Otherwise we can spend the whole session politely saying hello.
            if(bridgeHealthSentToken==bridgeHealth.Token && bridgeHealthSentVerified==verified && unchecked((uint)(Environment.TickCount-bridgeHealthSentAt))<3000U)return;
            int sessionId=bridgeHealthSession;
            byte[] payload=BridgeHealth.Ping(bridgeHealth.Token,bridgeHealth.Epoch,verified,!mc);
            bridgeHealthSentAt=Environment.TickCount;bridgeHealthSentToken=bridgeHealth.Token;bridgeHealthSentVerified=verified;
            bridgeHealthSending=true;
            System.Threading.Thread worker=new System.Threading.Thread(new System.Threading.ThreadStart(delegate {
                try {
                    if(mc) { lock(meshCoreRawWriteLock) {
                        if(!shuttingDown && sessionId==meshCoreRawSessionId && meshCoreRawStream!=null) {
                            System.IO.Stream stream=meshCoreRawStream;
                            byte[] frame=MeshCoreProtocol.BuildFrame(payload);
                            try {stream.Write(frame,0,frame.Length);stream.Flush();}
                            catch {try{stream.Close();}catch{}throw;}
                        }
                    }} else radio.SendBridgeHealth(payload,sessionId);
                } catch { /* Let reader/session recovery handle this. Retrying could send the write twice. */ }
                finally {bridgeHealthSending=false;}
            }));
            worker.Start();
        }
        private void RefreshBridgeHealthControls()
        {
            bool current=CurrentBridgeHealth(), expired=current && bridgeHealth.Expired(Environment.TickCount);
            bridgePdaHealthLabel.Text="PDA: "+(current?(expired?"OFF":BridgeHealth.PdaText(bridgeHealth.Pda)):"--");
            bridgeLinkHealthLabel.Text="LINK: "+(current?(expired?"ERROR":BridgeHealth.LinkText(bridgeHealth.Link)):"--");
            bridgeNodeHealthLabel.Text="NODE: "+(current?(expired?"UNKNOWN":BridgeHealth.NodeText(bridgeHealth.Node)):"--");
            bridgeRxHealthLabel.Text=current?"TX "+FormatBytes(bridgeHealth.TxBytes)+" / RX "+FormatBytes(bridgeHealth.RxBytes)+"\r\nLast data RX: "+(bridgeHealth.DataRxAge==uint.MaxValue?"--":(((ulong)bridgeHealth.DataRxAge+unchecked((uint)(Environment.TickCount-bridgeHealth.LastTick)))/1000).ToString()+" s"):"Bridge health: awaiting capability";
            bridgePdaHealthLabel.ForeColor=!current?uiMuted:expired || bridgeHealth.Pda==0?uiRed:bridgeHealth.Pda==2?uiGreen:uiYellow;
            bridgeLinkHealthLabel.ForeColor=!current?uiMuted:expired || bridgeHealth.Link==2?uiRed:bridgeHealth.Link==1?uiGreen:uiYellow;
            bridgeNodeHealthLabel.ForeColor=!current?uiMuted:expired || bridgeHealth.Node==0 || bridgeHealth.Node==5 || bridgeHealth.Node==7?uiRed:bridgeHealth.Node==6?uiGreen:uiYellow;
            devLayoutDirty=true;
        }
    }
}
