using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using MeshPDACE.Core;

namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private int meshtasticChatChannelIndex;
        private string MeshtasticChatChannelName()
        {
            ChannelInfo channel=channelInfosByIndex[meshtasticChatChannelIndex] as ChannelInfo;
            return channel==null?"Channel "+meshtasticChatChannelIndex.ToString():channel.ToString();
        }
        private int RequireMeshtasticChatChannel()
        {
            if(demoMode)return meshtasticChatChannelIndex;
            ChannelInfo channel=channelInfosByIndex[meshtasticChatChannelIndex] as ChannelInfo;
            if(!meshtasticConfigurationLoaded || channel==null || channel.IsCached || (channel.Role!=1&&channel.Role!=2))
                throw new InvalidOperationException("Wait for channel synchronization, then select an enabled node channel.");
            return channel.Index;
        }
        private void PickMeshtasticChatChannel()
        {
            HideTextKeyboard();
            using(Form form=new Form()) {
                form.Text="Chat channel";form.Width=Math.Min(ClientSize.Width,420);form.Height=Math.Min(ClientSize.Height,380);form.BackColor=uiBg;
                ListBox list=new ListBox();list.Font=uiFont;list.BackColor=uiInputBg;list.ForeColor=uiInputText;
                for(int i=0;i<8;i++) {
                    ChannelInfo channel=channelInfosByIndex[i] as ChannelInfo;
                    if(channel==null || channel.IsCached || (channel.Role!=1&&channel.Role!=2))continue;
                    int added=list.Items.Add(channel);if(channel.Index==meshtasticChatChannelIndex)list.SelectedIndex=added;
                }
                if(list.Items.Count==0){MessageBox.Show("Connect and wait for the node's enabled channels to load.","Chat channel");return;}
                if(list.SelectedIndex<0)list.SelectedIndex=0;
                Label info=new Label();info.Text="Select the channel used for this chat. This does not change the node configuration.";info.ForeColor=uiText;
                Button select=new Button();select.Text="Select";select.DialogResult=DialogResult.OK;
                Button cancel=new Button();cancel.Text="Cancel";cancel.DialogResult=DialogResult.Cancel;
                form.Controls.Add(info);form.Controls.Add(list);form.Controls.Add(select);form.Controls.Add(cancel);
                EventHandler layout=delegate {
                    int w=Math.Max(200,form.ClientSize.Width-16),h=Math.Max(180,form.ClientSize.Height);
                    info.Bounds=new Rectangle(8,4,w,38);list.Bounds=new Rectangle(8,46,w,h-88);
                    select.Bounds=new Rectangle(8,h-36,w/2-4,28);cancel.Bounds=new Rectangle(12+w/2,h-36,w/2-4,28);
                };
                form.Resize+=layout;layout(form,EventArgs.Empty);
                if(form.ShowDialog()==DialogResult.OK && list.SelectedItem!=null) {
                    SaveChatViewState();meshtasticChatChannelIndex=((ChannelInfo)list.SelectedItem).Index;
                    SetChatTab(0);UpdateChatChannelInfo();chatCanvas.Invalidate();
                }
            }
        }
    }
}
