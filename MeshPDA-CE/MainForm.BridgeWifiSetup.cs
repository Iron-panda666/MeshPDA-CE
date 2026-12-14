using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using MeshPDACE.Core;

namespace MeshPDACE
{
    internal delegate string BridgeWifiCommand(string command);

    internal sealed class BridgeWifiSetupDialog : Form
    {
        private readonly BridgeWifiCommand send;
        private readonly Label hint=new Label(),ssidLabel=new Label(),passwordLabel=new Label(),status=new Label();
        private readonly TextBox ssid=new TextBox(),password=new TextBox();
        private readonly ListBox networks=new ListBox();
        private readonly Button scan=new Button(),save=new Button(),cancelScan=new Button(),close=new Button();
        private readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
        private readonly object sync=new object();
        private bool working,closed,activated,capable,closingPending,scanning,associating;
        private string pendingResult,pendingKind;
        private int operationStarted,nextPoll;

        public BridgeWifiSetupDialog(BridgeWifiCommand command,Color background,Color foreground)
        {
            send=command;Text="M5 home Wi-Fi";Width=238;Height=310;MinimizeBox=false;AutoScroll=true;
            BackColor=background;ForeColor=foreground;
            hint.Text="Configure M5, not PDA Wi-Fi. Personal WPA/WPA2 networks. Disconnect data first.";
            ssidLabel.Text="Network name (SSID):";passwordLabel.Text="Password (not saved on PDA):";
            ssid.MaxLength=32;password.MaxLength=64;password.PasswordChar='*';
            scan.Text="Scan Wi-Fi";save.Text="Save / connect";cancelScan.Text="Cancel scan";close.Text="Close";
            scan.Enabled=false;save.Enabled=false;cancelScan.Enabled=false;
            Controls.Add(hint);Controls.Add(ssidLabel);Controls.Add(passwordLabel);Controls.Add(ssid);Controls.Add(password);
            Controls.Add(networks);Controls.Add(scan);Controls.Add(save);Controls.Add(cancelScan);Controls.Add(close);Controls.Add(status);
            scan.Click+=delegate { networks.Items.Clear();scanning=true;associating=false;operationStarted=Environment.TickCount;Queue("PMB WIFISCAN START","scan-start"); };
            cancelScan.Click+=delegate { if(!working)Queue("PMB WIFISCAN CANCEL","cancel"); };
            save.Click+=new EventHandler(SaveWifi);
            close.Click+=delegate { Close(); };
            networks.SelectedIndexChanged+=delegate {BridgeWifiNetwork n=networks.SelectedItem as BridgeWifiNetwork;if(n!=null)ssid.Text=n.Ssid;};
            Resize+=delegate { LayoutFields(); };
            timer.Interval=150;timer.Tick+=new EventHandler(Poll);timer.Enabled=true;
            status.Text="Checking bridge capability...";nextPoll=Environment.TickCount;LayoutFields();
        }
        private void LayoutFields()
        {
            int w=Math.Max(180,ClientSize.Width-16);
            hint.Bounds=new Rectangle(8,4,w,34);scan.Bounds=new Rectangle(8,40,w/2-4,26);cancelScan.Bounds=new Rectangle(12+w/2,40,w/2-4,26);
            networks.Bounds=new Rectangle(8,70,w,46);ssidLabel.Bounds=new Rectangle(8,120,w,18);ssid.Bounds=new Rectangle(8,140,w,22);
            passwordLabel.Bounds=new Rectangle(8,166,w,18);password.Bounds=new Rectangle(8,186,w,22);
            save.Bounds=new Rectangle(8,214,w/2-4,26);close.Bounds=new Rectangle(12+w/2,214,w/2-4,26);status.Bounds=new Rectangle(8,246,w,48);
        }
        protected override void OnActivated(EventArgs e) {base.OnActivated(e);if(!activated){activated=true;Queue("PMB STATUS","probe");}}
        private void SaveWifi(object sender,EventArgs e)
        {
            try {
                string command=BridgeWifiProtocol.SaveCommand(ssid.Text,password.Text);
                if(MessageBox.Show("Save this Wi-Fi configuration on M5 and connect? Existing M5 Wi-Fi settings will be replaced.","M5 Wi-Fi",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
                associating=false;scanning=false;password.Text="";Queue(command,"save");
            }catch(ArgumentException ex){status.Text=ex.Message;}
        }
        private void Queue(string command,string kind)
        {
            if(closed || working)return;
            working=true;scan.Enabled=false;save.Enabled=false;cancelScan.Enabled=false;
            ssid.Enabled=false;password.Enabled=false;networks.Enabled=false;
            Thread worker=new Thread(delegate() {
                string result;
                try { result=send(command);if(result==null)result="PMB ERR command_failed"; }catch { result="PMB ERR command_failed"; }
                lock(sync){pendingResult=result;pendingKind=kind;}
            });
            // Some deployed Compact Framework runtimes omit IsBackground.
            // The command already has a deadline; use the supported plain worker.
            worker.Start();
        }
        private void Poll(object sender,EventArgs e)
        {
            string result=null,kind=null;
            lock(sync){if(pendingResult!=null){result=pendingResult;kind=pendingKind;pendingResult=null;pendingKind=null;}}
            if(result!=null) {
                working=false;
                try { ApplyResult(kind,result); }catch(ArgumentException ex){scanning=false;associating=false;status.Text=ex.Message;}
                catch {scanning=false;associating=false;status.Text="Invalid bridge Wi-Fi reply.";}
                if(closingPending) {if(scanning){scanning=false;Queue("PMB WIFISCAN CANCEL","cancel");return;}Close();return;}
            }
            if(working)return;
            scan.Enabled=capable&&!scanning&&!associating;save.Enabled=capable&&!scanning&&!associating;
            cancelScan.Enabled=scanning;ssid.Enabled=!scanning&&!associating;password.Enabled=ssid.Enabled;networks.Enabled=ssid.Enabled;
            if(unchecked(Environment.TickCount-nextPoll)<0)return;
            if(scanning) {
                if(unchecked(Environment.TickCount-operationStarted)>20000){Queue("PMB WIFISCAN CANCEL","cancel");status.Text="Scan timed out. Manual entry is available.";}
                else Queue("PMB WIFISCAN STATUS","scan-status");
                nextPoll=unchecked(Environment.TickCount+700);
            } else if(associating) {
                if(unchecked(Environment.TickCount-operationStarted)>25000){associating=false;status.Text="Not connected yet. Check SSID/password and network availability; timeout alone does not identify the cause.";}
                else {Queue("PMB STATUS","association");nextPoll=unchecked(Environment.TickCount+1000);}
            }
        }
        private void ApplyResult(string kind,string result)
        {
            if(kind=="probe") {
                capable=BridgeWifiProtocol.Attribute(result,"wifi_api")=="1";
                status.Text=capable?"Scan or enter the network manually. Passwords stay on M5 only.":"This bridge has no Wi-Fi setup API. A118 M5 firmware is required; no settings were sent.";return;
            }
            if(result.IndexOf("PMB ERR")>=0 || result.IndexOf("PMB WARN")>=0) {
                scanning=false;associating=false;
                status.Text=result.IndexOf("busy")>=0?"Disconnect the data session and wait for its lease to expire before Wi-Fi setup.":"M5 did not confirm this operation. Check connection and retry; settings are unverified.";return;
            }
            if(kind=="save") {
                if(result.IndexOf("PMB OK wifi_saved")<0)throw new ArgumentException("Wi-Fi save was not acknowledged.");
                associating=true;operationStarted=Environment.TickCount;nextPoll=unchecked(operationStarted+1000);status.Text="Saved on M5. Waiting for association and an IP...";return;
            }
            if(kind=="association") {
                string ip=BridgeWifiProtocol.Attribute(result,"sta");
                if(BridgeWifiProtocol.Attribute(result,"wifi_state")=="connected" && ip.Length>0 && ip!="0.0.0.0") {associating=false;status.Text="M5 Wi-Fi connected: "+ip+". Node TCP connectivity is a separate check.";}
                return;
            }
            if(kind=="cancel"){scanning=false;status.Text="Scan cancelled. Manual entry is available.";return;}
            if(kind=="scan-list") {
                ArrayList entries=BridgeWifiProtocol.Networks(result);networks.Items.Clear();
                foreach(BridgeWifiNetwork n in entries)networks.Items.Add(n);
                scanning=false;status.Text=entries.Count==0?"No visible networks. Enter a hidden network manually or retry.":"Select a network, then enter its password.";return;
            }
            string state=BridgeWifiProtocol.Attribute(result,"wifi_scan");
            if(state=="done") {Queue("PMB WIFISCAN LIST","scan-list");return;}
            if(state!="running"){scanning=false;status.Text="Scan did not complete. Manual entry is available.";return;}
            status.Text="Scanning with M5...";
        }
        protected override void OnClosing(CancelEventArgs e)
        {
            if(working){closingPending=true;e.Cancel=true;status.Text="Finishing the pending command...";return;}
            if(scanning){closingPending=true;e.Cancel=true;scanning=false;Queue("PMB WIFISCAN CANCEL","cancel");return;}
            closed=true;password.Text="";timer.Enabled=false;base.OnClosing(e);
        }
        protected override void Dispose(bool disposing) {if(disposing)timer.Dispose();base.Dispose(disposing);}
    }

    public sealed partial class MainForm
    {
        private readonly ArrayList connectWifiSetupControls=new ArrayList();
        private Button bridgeGenericConnectButton;
        private void BuildBridgeWifiSetup(ref int y)
        {
            Button button=new Button();button.Bounds=new Rectangle(8,y,210,30);button.Text="Set M5 home Wi-Fi...";
            button.Click+=new EventHandler(OpenBridgeWifiSetup);connectPanel.Controls.Add(button);RegisterConnectControl(connectWifiSetupControls,button);y+=36;
        }
        private static string BridgeReplyLogText(string command,string response)
        {
            return command=="PMB WIFISCAN LIST" ? "[Wi-Fi network list redacted]" : response;
        }
        private void RecordBridgeReply(string command,string response)
        {
            // A failed diagnostic write must not invalidate an accepted command,
            // including calls from the Wi-Fi setup worker.
            try { AppendRawLogFileOnly("BRIDGE reply " + RedactBridgeCommand(command) + "\r\n" + BridgeReplyLogText(command,response)); } catch { }
        }
        private void OpenBridgeWifiSetup(object sender,EventArgs e)
        {
            if(radio.IsConnected || meshCoreRawStream!=null || bridgeBleScanBusy){MessageBox.Show("Disconnect the app data session before M5 Wi-Fi setup.","M5 Wi-Fi");return;}
            int mode=GetConnectMode();string ip=BridgeCommandIp();
            if(mode!=1 && mode!=2)return;
            using(BridgeWifiSetupDialog form=new BridgeWifiSetupDialog(delegate(string command){return SendBridgeCommandForMode(mode,ip,command,1800,false);},uiBg,uiText)) {
                form.Width=Math.Min(ClientSize.Width,440);form.Height=Math.Min(ClientSize.Height,440);form.ShowDialog();
            }
        }
    }
}
