using System;
using System.Drawing;
using System.Windows.Forms;
using MeshPDACE.Core;
namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private readonly Button chatEmojiButton=new Button();
        private void BuildChatEmojiControls()
        {
            chatEmojiButton.Text=":)";chatEmojiButton.Click+=delegate{ShowEmojiPicker();};chatInputPanel.Controls.Add(chatEmojiButton);
            BuildChatComposer();
        }
        private void ShowEmojiPicker()
        {
            int caret=chatInput.SelectionStart,length=chatInput.SelectionLength,selected=0,chosen=-1;
            HideTextKeyboard();
            using(Form form=new Form()){
                Rectangle area=Screen.PrimaryScreen.WorkingArea;
                int initialColumns=EmojiCatalog.PickerColumns(area.Width),cellSize=EmojiCatalog.PickerCellSize(area.Width);
                int desiredHeight=((EmojiCatalog.Items.Length+initialColumns-1)/initialColumns)*cellSize+80;
                int height=Math.Min(area.Height,desiredHeight);
                form.Bounds=new Rectangle(area.Left,area.Top+(area.Height-height)/2,area.Width,height);
                form.Text="Emoji";form.BackColor=uiBg;form.KeyPreview=true;
                Panel footer=new Panel();form.Controls.Add(footer);
                Button cancel=new Button();cancel.Text="Done";cancel.Dock=DockStyle.Fill;cancel.Click+=delegate{form.Close();};footer.Controls.Add(cancel);
                Panel grid=new Panel();form.Controls.Add(grid);
                VScrollBar scroll=new VScrollBar();form.Controls.Add(scroll);
                int columns=initialColumns,offset=0,maximum=0;
                EventHandler layout=delegate{
                    int width=form.ClientSize.Width,page=Math.Max(1,form.ClientSize.Height-36);
                    cellSize=EmojiCatalog.PickerCellSize(width);columns=EmojiCatalog.PickerColumns(width);
                    int extent=((EmojiCatalog.Items.Length+columns-1)/columns)*cellSize;
                    bool needed=extent>Math.Max(1,page-8);
                    int rail=needed?EmojiCatalog.PickerScrollWidth(width):0;
                    if(needed)columns=Math.Max(1,Math.Min(12,(width-rail-8)/cellSize));
                    extent=((EmojiCatalog.Items.Length+columns-1)/columns)*cellSize;
                    maximum=Math.Max(0,extent-Math.Max(1,page-8));
                    int revealOffset=EmojiCatalog.PickerReveal(selected,columns,cellSize,Math.Max(1,page-8),offset,EmojiCatalog.Items.Length);
                    footer.Bounds=new Rectangle(0,page,width,36);
                    grid.Bounds=new Rectangle(0,0,Math.Max(1,width-rail),page);
                    scroll.Visible=needed;scroll.Bounds=new Rectangle(width-rail,0,rail,page);
                    scroll.Minimum=0;scroll.LargeChange=Math.Max(1,page-8);scroll.SmallChange=cellSize;
                    scroll.Maximum=maximum+scroll.LargeChange-1;offset=revealOffset;scroll.Value=offset;
                    grid.Invalidate();
                };
                scroll.ValueChanged+=delegate{offset=scroll.Value;grid.Invalidate();};
                form.Resize+=layout;layout(form,EventArgs.Empty);
                grid.Paint+=delegate(object sender,PaintEventArgs e){
                    e.Graphics.Clear(uiBg);int w=Math.Max(1,(grid.Width-8)/columns);
                    for(int i=0;i<EmojiCatalog.Items.Length;i++){
                        Rectangle cell=new Rectangle(4+(i%columns)*w,4+(i/columns)*cellSize-offset,w-2,cellSize-2);
                        if(cell.Bottom<=0 || cell.Top>=grid.Height)continue;
                        using(Brush fill=new SolidBrush(i==selected?uiSoftSelected:uiPanel))e.Graphics.FillRectangle(fill,cell);
                        using(Pen border=new Pen(i==selected?uiBlue:uiBorder))e.Graphics.DrawRectangle(border,cell);
                        int size=Math.Max(1,Math.Min(cellSize>=48?32:24,Math.Min(cell.Width,cell.Height)-6));
                        Image icon=GetPictogram(EmojiCatalog.Items[i].Asset);if(icon!=null)e.Graphics.DrawImage(icon,new Rectangle(cell.X+(cell.Width-size)/2,cell.Y+(cell.Height-size)/2,size,size),new Rectangle(0,0,icon.Width,icon.Height),GraphicsUnit.Pixel);
                    }
                };
                grid.MouseDown+=delegate(object sender,MouseEventArgs e){
                    int w=Math.Max(1,(grid.Width-8)/columns),col=(e.X-4)/w,contentY=e.Y+offset-4;
                    int row=contentY/cellSize,index=row*columns+col;
                    if(e.X>=4 && contentY>=0 && col>=0 && col<columns && index>=0 && index<EmojiCatalog.Items.Length){chosen=index;form.Close();}
                };
                form.KeyDown+=delegate(object sender,KeyEventArgs e){
                    if(e.KeyCode==Keys.Return){chosen=selected;form.Close();e.Handled=true;return;}
                    if(e.KeyCode==Keys.Escape){form.Close();e.Handled=true;return;}
                    int delta=e.KeyCode==Keys.Left?-1:e.KeyCode==Keys.Right?1:e.KeyCode==Keys.Up?-columns:e.KeyCode==Keys.Down?columns:0;
                    if(delta!=0){
                        selected=Math.Max(0,Math.Min(EmojiCatalog.Items.Length-1,selected+delta));
                        offset=EmojiCatalog.PickerReveal(selected,columns,cellSize,Math.Max(1,grid.Height-8),offset,EmojiCatalog.Items.Length);
                        scroll.Value=offset;grid.Invalidate();e.Handled=true;
                    }
                };
                // The shell keyboard button is redundant inside this modal picker.
                // Restore the main window's fullscreen policy even on an exception.
                form.Activated+=delegate{try{SHFullScreen(form.Handle,SHFS_HIDESIPBUTTON);}catch{}};
                try{ShowAlignedDialog(form);}
                finally{try{SHFullScreen(Handle,screenFullScreenApplied?SHFS_HIDESIPBUTTON:SHFS_SHOWSIPBUTTON);}catch{}}
            }
            if(chosen<0)return;
            int after;string text=ChatComposer.Replace(chatInput.Text,caret,length,EmojiCatalog.Items[chosen].Unicode,out after);
            if(chatInput.MaxLength>0 && text.Length>chatInput.MaxLength){MessageBox.Show("The message input is full.","Emoji");return;}
            SetComposerText(text,after);activeTextBox=chatInput;chatInput.Focus();
        }
    }
}
