using System;
using System.Collections;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private Button devVersionButton, devDemoButton;
        private Label devCreditsLabel, devRawTitleLabel;
        private readonly Label devHeaderLabel=new Label(), devSyncLabel=new Label(), devNodeTitle=new Label(), devEventsTitle=new Label(), devEventsLog=new Label(), devTelemetryTitle=new Label(), devAdvertSummary=new Label();
        private readonly Panel devSyncBar=new Panel();
        private readonly Timer devLayoutTimer=new Timer();
        private readonly Hashtable devWrapCache=new Hashtable();
        private readonly ArrayList devEventLines=new ArrayList();
        private bool devLayoutDirty=true, devLayoutBusy, devInitialConnectPending;
        private int devMtSession=-1, devProgressPercent=-1;
        private string devSyncLastSource="";
        private sealed class DevWrap {public string Source, Display; public int Width, Height;public Font Font;}

        private void BuildFixedDevControls()
        {
            devHeaderLabel.Text="DEV / Synchronization";devNodeTitle.Text="Node and connection";devEventsTitle.Text="Events";devTelemetryTitle.Text="Telemetry / details";
            foreach(Control control in new Control[]{devHeaderLabel,devSyncLabel,devNodeTitle,devEventsTitle,devEventsLog,devTelemetryTitle,devAdvertSummary,devSyncBar})devPanel.Controls.Add(control);
            devSyncBar.Paint += delegate(object sender,PaintEventArgs e) {
                e.Graphics.Clear(uiPanel);int width=devSyncBar.Width;
                if(devProgressPercent>=0)using(Brush brush=new SolidBrush(uiBlue))e.Graphics.FillRectangle(brush,0,0,width*devProgressPercent/100,devSyncBar.Height);
            };
            devPanel.Resize += delegate {devLayoutDirty=true;};
            devPanel.Paint += delegate {if(devLayoutDirty && !devLayoutBusy)RefreshFixedDevLayout();};
            devLayoutTimer.Interval=750;
            devLayoutTimer.Tick += delegate {if(devPanel.Visible)RefreshFixedDevLayout();};
            devLayoutTimer.Enabled=true;
            devLayoutDirty=true;
        }
        private void AddDevEvent(string message)
        {
            devEventLines.Add(DateTime.Now.ToString("HH:mm:ss")+" "+RedactSensitiveLogText(message));
            while(devEventLines.Count>12)devEventLines.RemoveAt(0);
            StringBuilder text=new StringBuilder();foreach(string row in devEventLines){if(text.Length>0)text.Append("\r\n");text.Append(row);}
            devEventsLog.Text=text.ToString();devLayoutDirty=true;
        }
        private string DevSyncText()
        {
            devProgressPercent=-1;
            if(demoMode)return "Demo data - no node synchronization";
            if(CurrentBridgeHealth() && (bridgeHealth.Expired(Environment.TickCount) || bridgeHealth.Node!=6))return "Synchronization: waiting for node / bridge";
            if(activeProtocol==ProtocolMeshCore)
            {
                if(meshCoreRawStream==null)return "Synchronization: offline";
                if(!meshCoreRawVerified)return "Synchronization: verifying node identity";
                if(meshCoreContactSyncActive)
                {
                    if(meshCoreExpectedContacts>0){devProgressPercent=Math.Min(100,meshCoreSyncedContacts*100/meshCoreExpectedContacts);return "Contacts "+meshCoreSyncedContacts+" / "+meshCoreExpectedContacts+" - "+devProgressPercent+"% contacts";}
                    return "Contacts: loading / awaiting completion";
                }
                if(!meshCoreNodeContactSnapshotComplete)return "Contacts: incomplete / awaiting verified snapshot";
                if(meshCoreLoadedChannels.Count<meshCoreMaxChannels)return "Channels "+meshCoreLoadedChannels.Count+" / "+meshCoreMaxChannels;
                devProgressPercent=100;return "Synchronization: complete\r\nIdentity / contacts / channels received";
            }
            if(meshtasticConfigurationLoaded && radio.Status=="Connected") {devProgressPercent=100;return "Synchronization: complete\r\nMatching configuration completion received";}
            if(radio.Status.IndexOf("Connected")<0)return "Synchronization: "+radio.Status;
            if(meshtasticNodeDbReported>0){devProgressPercent=Math.Min(100,meshtasticNodeDbParsed*100/meshtasticNodeDbReported);return "Nodes "+meshtasticNodeDbParsed+" / "+meshtasticNodeDbReported+" - "+devProgressPercent+"% node records\r\nConfiguration completion still pending";}
            return "Loading configuration / nodes\r\nTotal unknown - awaiting completion";
        }
        private DevWrap WrapDev(Label label,string source,int width)
        {
            DevWrap cached=devWrapCache[label] as DevWrap;
            if(cached!=null && source==cached.Display)source=cached.Source;
            if(cached!=null && source==cached.Source && width==cached.Width && object.ReferenceEquals(label.Font,cached.Font))return cached;
            DevWrap result=new DevWrap();result.Source=source;result.Width=width;result.Font=label.Font;
            StringBuilder display=new StringBuilder();int lines=0;
            using(Graphics graphics=devPanel.CreateGraphics())
            {
                foreach(string original in (source??"").Replace("\r","").Replace("\t","    ").Split('\n'))
                {
                    string row="";
                    foreach(string word in original.Split(' '))
                    {
                        string candidate=row.Length==0?word:row+" "+word;
                        if(row.Length>0 && graphics.MeasureString(candidate,label.Font).Width>width){display.Append(row).Append("\r\n");lines++;row="";}
                        if(graphics.MeasureString(word,label.Font).Width>width)
                        {
                            foreach(char letter in word){if(row.Length>0 && graphics.MeasureString(row+letter,label.Font).Width>width){display.Append(row).Append("\r\n");lines++;row="";}row+=letter;}
                        }
                        else row=row.Length==0?word:row+" "+word;
                    }
                    display.Append(row).Append("\r\n");lines++;
                }
                result.Height=Math.Max(20,(int)Math.Ceiling(graphics.MeasureString("Ag",label.Font).Height+2)*lines+4);
            }
            result.Display=display.ToString().TrimEnd('\r','\n');devWrapCache[label]=result;return result;
        }
        private void PutDev(Label label,string source,int width,ref int y,bool centered)
        {
            DevWrap wrapped=WrapDev(label,source,width);label.Bounds=new Rectangle(8,y,width,wrapped.Height);label.Text=wrapped.Display;
            label.TextAlign=centered?ContentAlignment.TopCenter:ContentAlignment.TopLeft;y+=wrapped.Height+6;
        }
        private void RefreshFixedDevLayout()
        {
            if(devLayoutBusy || devVersionButton==null)return;
            string sync=DevSyncText();if(!devLayoutDirty && sync==devSyncLastSource)return;
            devSyncLastSource=sync;
            devLayoutBusy=true;devLayoutDirty=false;
            int scroll=Math.Abs(devPanel.AutoScrollPosition.Y);
            try {devPanel.AutoScrollPosition=new Point(0,0);}catch{}
            try {
                int width=Math.Max(180,devPanel.ClientSize.Width-32),y=8;
                devHeaderLabel.Font=uiFontBold;DevWrap heading=WrapDev(devHeaderLabel,"DEV / Synchronization",width-72);int headerHeight=Math.Max(32,heading.Height);
                devHeaderLabel.Bounds=new Rectangle(8,y,width-72,headerHeight);devHeaderLabel.Text=heading.Display;
                devDemoButton.Bounds=new Rectangle(8+width-68,y+(headerHeight-32)/2,68,32);y+=headerHeight+6;
                devVersionButton.Bounds=new Rectangle(8,y,width,32);y+=38;
                PutDev(devApiLabel,devApiLabel.Text,width,ref y,true);PutDev(devCreditsLabel,devCreditsLabel.Text,width,ref y,true);
                PutDev(devSyncLabel,sync,width,ref y,false);devSyncBar.Bounds=new Rectangle(8,y,width,10);devSyncBar.Invalidate();y+=18;
                PutDev(status,status.Text,width,ref y,false);
                devNodeTitle.Font=uiFontBold;PutDev(devNodeTitle,"Node and connection",width,ref y,false);
                PutDev(bridgePdaHealthLabel,bridgePdaHealthLabel.Text,width,ref y,false);PutDev(bridgeLinkHealthLabel,bridgeLinkHealthLabel.Text,width,ref y,false);PutDev(bridgeNodeHealthLabel,bridgeNodeHealthLabel.Text,width,ref y,false);PutDev(bridgeRxHealthLabel,bridgeRxHealthLabel.Text,width,ref y,false);
                PutDev(localNode,localNode.Text,width,ref y,false);PutDev(devAdvertSummary,DevAdvertText(),width,ref y,false);
                if(reconnectPanel.Visible){reconnectPanel.Bounds=new Rectangle(8,y,width,58);y+=64;}
                devEventsTitle.Font=uiFontBold;PutDev(devEventsTitle,"Events",width,ref y,false);PutDev(devEventsLog,devEventsLog.Text.Length==0?"No session events yet.":devEventsLog.Text,width,ref y,false);
                devRawTitleLabel.Font=uiFontBold;PutDev(devRawTitleLabel,"RAW / COMM LOG (last 25 rows)",width,ref y,false);PutDev(devRawLog,devRawLog.Text,width,ref y,false);
                devTelemetryTitle.Font=uiFontBold;PutDev(devTelemetryTitle,"Telemetry / details",width,ref y,false);PutDev(devTelemetry,devTelemetry.Text,width,ref y,false);PutDev(devLocalInfo,devLocalInfo.Text,width,ref y,false);
            } finally {try{if(scroll>0)devPanel.AutoScrollPosition=new Point(0,scroll);}catch{}devLayoutBusy=false;}
        }
    }
}
