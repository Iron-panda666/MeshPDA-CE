using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MeshPDACE.Core
{
    // A scrollable editor with a footer above SIP, on QVGA/VGA and landscape.
    internal sealed class CompanionEditorDialog : Form
    {
        private readonly Panel fields = new Panel();
        private readonly Panel footer = new Panel();
        private readonly ComboBox kind = new ComboBox();
        private readonly TextBox name = new TextBox();
        private readonly TextBox secret = new TextBox();
        private readonly Label hint = new Label();
        private readonly Button generate = new Button();
        private readonly Button accept = new Button();
        private readonly Button cancel = new Button();
        private readonly Button done = new Button();
        private readonly Timer sipTimer = new Timer();
        private readonly bool room;
        private string resultPassword = "";
        public byte[] ChannelSecret;
        public string ValueName { get { return name.Text; } }
        public string Password { get { return resultPassword; } }

        public CompanionEditorDialog(bool roomLogin, string initialName)
        {
            room=roomLogin;Text=room?"Join room":"Add node channel";
            Rectangle area=Screen.PrimaryScreen.WorkingArea;
            Bounds=new Rectangle(area.Left,area.Top,Math.Min(360,area.Width),Math.Min(310,area.Height));
            fields.Dock=DockStyle.Fill;fields.AutoScroll=true;Controls.Add(fields);
            footer.Dock=DockStyle.Bottom;footer.Height=36;Controls.Add(footer);footer.BringToFront();
            kind.DropDownStyle=ComboBoxStyle.DropDownList;kind.Items.Add("Hashtag (#)");kind.Items.Add("Private key");
            kind.Visible=!room;fields.Controls.Add(kind);
            Label nl=new Label();nl.Text=room?"Room server:":"Exact channel name:";nl.Top=room?8:42;nl.Left=8;nl.Width=290;fields.Controls.Add(nl);
            name.Text=initialName==null?"":initialName;name.ReadOnly=room;name.Top=room?30:64;name.Left=8;fields.Controls.Add(name);
            Label sl=new Label();sl.Text=room?"Password (max 15 UTF-8 bytes):":"Shared key (32 hex characters):";sl.Top=room?60:96;sl.Left=8;sl.Width=290;fields.Controls.Add(sl);
            secret.Top=room?82:118;secret.Left=8;secret.PasswordChar=room?'*':'\0';fields.Controls.Add(secret);
            hint.Left=8;hint.Top=room?114:180;hint.Height=room?96:80;fields.Controls.Add(hint);
            hint.Text=room?"Join adds this selected server to the node only if missing. Blank password uses the server's ACL/guest policy. Password is not saved.":"Hashtag key is derived from the exact name including #. Private: paste the shared key, or generate and copy it to other clients.";
            generate.Text="Generate key";generate.Left=8;generate.Top=148;generate.Height=28;generate.Visible=!room;fields.Controls.Add(generate);
            accept.Text=room?"Join":"Add";cancel.Text="Cancel";done.Text="Done";
            footer.Controls.Add(accept);footer.Controls.Add(cancel);footer.Controls.Add(done);
            cancel.Click+=delegate{DialogResult=DialogResult.Cancel;Close();};
            done.Click+=delegate{NativeInputPanel.TryShow(false);accept.Focus();};
            accept.Click+=delegate {
                try {
                    if(room) { if(secret.Text.IndexOf('\0')>=0||Encoding.UTF8.GetBytes(secret.Text).Length>15)throw new ArgumentException("Room password must be at most 15 UTF-8 bytes; it is never truncated."); }
                    else { ChannelKey.ValidateName(name.Text);if(kind.SelectedIndex==1&&name.Text.StartsWith("#"))throw new ArgumentException("Use Hashtag mode for # names; private names do not start with #.");ChannelSecret=kind.SelectedIndex==0?ChannelKey.Hashtag(name.Text):ChannelKey.Parse(secret.Text); }
                    if(room)resultPassword=secret.Text;
                    NativeInputPanel.TryShow(false);DialogResult=DialogResult.OK;Close();
                }catch(Exception ex){MessageBox.Show(ex.Message,Text);}
            };
            generate.Click+=delegate {try {secret.Text=ChannelKey.Generate();}catch(Exception ex){MessageBox.Show("Key generator unavailable: "+ex.Message,Text);} };
            kind.SelectedIndexChanged+=delegate {
                secret.ReadOnly=kind.SelectedIndex==0;generate.Enabled=kind.SelectedIndex==1;
                // Never carry a public hashtag key into a new private channel.
                if(kind.SelectedIndex==1)secret.Text="";else UpdateHash();
            };
            name.TextChanged+=delegate{UpdateHash();};
            name.GotFocus+=delegate{if(!name.ReadOnly)NativeInputPanel.TryShow(true);};
            secret.GotFocus+=delegate{if(!secret.ReadOnly)NativeInputPanel.TryShow(true);};
            name.LostFocus+=delegate{NativeInputPanel.TryShow(false);};secret.LostFocus+=delegate{NativeInputPanel.TryShow(false);};
            KeyEventHandler editKeys=delegate(object sender,KeyEventArgs e){if(e.KeyCode==Keys.Return||e.KeyCode==Keys.Escape){NativeInputPanel.TryShow(false);done.Focus();e.Handled=true;}};
            name.KeyDown+=editKeys;secret.KeyDown+=editKeys;
            Resize+=delegate{Arrange();};sipTimer.Interval=200;
            sipTimer.Tick+=delegate{bool visible;Rectangle desktop;if(NativeInputPanel.TryGetVisibleDesktop(out visible,out desktop)){Rectangle target=new Rectangle(desktop.Left,desktop.Top,Math.Min(360,desktop.Width),Math.Min(310,desktop.Height));if(Bounds!=target)Bounds=target;}};
            Load+=delegate{NativeButtonAlignment.CenterAll(this);};
            kind.SelectedIndex=0;Arrange();sipTimer.Enabled=true;
        }
        private void UpdateHash(){if(room||kind.SelectedIndex!=0)return;try{byte[] key=ChannelKey.Hashtag(name.Text);secret.Text=MeshCoreProtocol.Hex(key,0,16);}catch{secret.Text="";}}
        private void Arrange()
        {
            int w=Math.Max(100,fields.ClientSize.Width-24);name.Width=w;secret.Width=w;hint.Width=w;
            kind.Left=8;kind.Top=8;kind.Width=w;generate.Width=Math.Min(w,160);
            int bw=Math.Max(24,(footer.ClientSize.Width-16)/3);accept.Bounds=new Rectangle(4,3,bw,28);cancel.Bounds=new Rectangle(6+bw,3,bw,28);done.Bounds=new Rectangle(8+bw*2,3,bw,28);
        }
        protected override void OnClosed(EventArgs e){sipTimer.Enabled=false;sipTimer.Dispose();NativeInputPanel.TryShow(false);secret.Text="";base.OnClosed(e);}
        protected override void OnKeyDown(KeyEventArgs e){if(e.KeyCode==Keys.Escape){NativeInputPanel.TryShow(false);DialogResult=DialogResult.Cancel;Close();e.Handled=true;}else base.OnKeyDown(e);}
    }
}
