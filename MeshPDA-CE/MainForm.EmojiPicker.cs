using System;
using System.Drawing;
using System.Windows.Forms;
using MeshPDACE.Core;
namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private readonly Button chatEmojiButton=new Button();
        private readonly Panel chatEmojiPreview=new Panel();
        private void BuildChatEmojiControls()
        {
            chatEmojiButton.Text=":)";chatEmojiButton.Click+=delegate{ShowEmojiPicker();};chatInputPanel.Controls.Add(chatEmojiButton);
            chatEmojiPreview.Paint+=delegate(object sender,PaintEventArgs e){e.Graphics.Clear(uiPanel);DrawPictogramTextLine(e.Graphics,chatInput.Text,4,2,uiText);};
            chatInputPanel.Controls.Add(chatEmojiPreview);chatEmojiPreview.Visible=false;
            chatInput.TextChanged+=delegate{chatEmojiPreview.Visible=EmojiCatalog.Contains(chatInput.Text);LayoutChatInput();chatEmojiPreview.Invalidate();};
        }
        private void ShowEmojiPicker()
        {
            int caret=chatInput.SelectionStart,length=chatInput.SelectionLength,selected=0,chosen=-1;
            HideTextKeyboard();
            using(Form form=new Form()){
                Rectangle area=Screen.PrimaryScreen.WorkingArea;form.Bounds=new Rectangle(area.Left,area.Top,Math.Min(420,area.Width),Math.Min(380,area.Height));
                form.Text="Emoji";form.BackColor=uiBg;form.KeyPreview=true;
                Panel footer=new Panel();form.Controls.Add(footer);
                Button cancel=new Button();cancel.Text="Cancel";cancel.Dock=DockStyle.Fill;cancel.Click+=delegate{form.Close();};footer.Controls.Add(cancel);
                Panel grid=new Panel();form.Controls.Add(grid);
                EventHandler layout=delegate{footer.Bounds=new Rectangle(0,Math.Max(0,form.ClientSize.Height-36),form.ClientSize.Width,36);grid.Bounds=new Rectangle(0,0,form.ClientSize.Width,Math.Max(1,form.ClientSize.Height-36));grid.Invalidate();};
                form.Resize+=layout;layout(form,EventArgs.Empty);
                grid.Paint+=delegate(object sender,PaintEventArgs e){
                    int cols=grid.Width>=300?6:4,rows=(EmojiCatalog.Items.Length+cols-1)/cols;
                    e.Graphics.Clear(uiBg);int w=Math.Max(1,(grid.Width-8)/cols),h=Math.Max(1,(grid.Height-8)/rows);
                    for(int i=0;i<EmojiCatalog.Items.Length;i++){
                        Rectangle cell=new Rectangle(4+(i%cols)*w,4+(i/cols)*h,w-2,h-2);
                        using(Brush fill=new SolidBrush(i==selected?uiSoftSelected:uiPanel))e.Graphics.FillRectangle(fill,cell);
                        using(Pen border=new Pen(i==selected?uiBlue:uiBorder))e.Graphics.DrawRectangle(border,cell);
                        Image icon=GetPictogram(EmojiCatalog.Items[i].Asset);if(icon!=null)e.Graphics.DrawImage(icon,new Rectangle(cell.X+(cell.Width-20)/2,cell.Y+3,20,20),new Rectangle(0,0,icon.Width,icon.Height),GraphicsUnit.Pixel);
                        DrawCenteredCellText(e.Graphics,Shorten(EmojiCatalog.Items[i].Name,8),uiFont,uiText,new Rectangle(cell.X,cell.Y+24,cell.Width,Math.Max(10,cell.Height-24)));
                    }
                };
                grid.MouseDown+=delegate(object sender,MouseEventArgs e){int cols=grid.Width>=300?6:4,rows=(EmojiCatalog.Items.Length+cols-1)/cols,w=Math.Max(1,(grid.Width-8)/cols),h=Math.Max(1,(grid.Height-8)/rows);int col=(e.X-4)/w,row=(e.Y-4)/h;if(e.X>=4 && e.Y>=4 && col>=0 && col<cols && row>=0 && row<rows && row*cols+col<EmojiCatalog.Items.Length){chosen=row*cols+col;form.Close();}};
                form.KeyDown+=delegate(object sender,KeyEventArgs e){
                    if(e.KeyCode==Keys.Return){chosen=selected;form.Close();e.Handled=true;return;}
                    if(e.KeyCode==Keys.Escape){form.Close();e.Handled=true;return;}
                    int cols=grid.Width>=300?6:4;
                    int delta=e.KeyCode==Keys.Left?-1:e.KeyCode==Keys.Right?1:e.KeyCode==Keys.Up?-cols:e.KeyCode==Keys.Down?cols:0;
                    if(delta!=0){selected=Math.Max(0,Math.Min(EmojiCatalog.Items.Length-1,selected+delta));grid.Invalidate();e.Handled=true;}
                };
                form.ShowDialog();
            }
            if(chosen<0)return;
            int after;string text=EmojiCatalog.Insert(chatInput.Text,caret,length,EmojiCatalog.Items[chosen].Unicode,out after);
            if(chatInput.MaxLength>0 && text.Length>chatInput.MaxLength){MessageBox.Show("The message input is full.","Emoji");return;}
            chatInput.Text=text;chatInput.SelectionStart=after;chatInput.SelectionLength=0;activeTextBox=chatInput;chatInput.Focus();
        }
    }
}
