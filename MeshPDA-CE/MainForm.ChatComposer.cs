using System;
using System.Drawing;
using System.Windows.Forms;
using MeshPDACE.Core;
namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private readonly DevViewport chatComposer=new DevViewport();
        private readonly Timer chatComposerTimer=new Timer();
        private ComposerLayout composerLayout;
        private Font composerFont;
        private Font composerMetricsFont;
        private ComposerMetrics composerMetrics;
        private int composerWidth,composerScroll,composerAnchor,composerSelection=-1,composerLength=-1,composerTicks;
        private bool composerDragging,composerCaret=true;
        private Bitmap composerBuffer;
        private void BuildChatComposer()
        {
            // Keep a real native edit control focused for SIP/HW input and
            // clipboard shortcuts. Only its presentation is replaced; there
            // is one draft, caret and selection, not a second proxy string.
            chatInput.Bounds=new Rectangle(-1000,-1000,100,28);
            chatInputPanel.Controls.Add(chatComposer);
            chatComposer.Paint+=PaintChatComposer;
            chatComposer.MouseDown+=delegate(object sender,MouseEventArgs e){
                int at=GetComposerLayout().Hit(e.X-4,e.Y-4+composerScroll);
                composerAnchor=at;composerDragging=true;chatComposer.Capture=true;
                activeTextBox=chatInput;chatInput.Focus();SetComposerSelection(at,0);ShowTextKeyboard();
            };
            chatComposer.MouseMove+=delegate(object sender,MouseEventArgs e){if(!composerDragging)return;int at=GetComposerLayout().Hit(e.X-4,e.Y-4+composerScroll);SetComposerSelection(Math.Min(at,composerAnchor),Math.Abs(at-composerAnchor));};
            chatComposer.MouseUp+=delegate{composerDragging=false;chatComposer.Capture=false;};
            chatInput.TextChanged+=delegate{composerLayout=null;RefreshChatComposer();};
            chatInput.GotFocus+=delegate{chatComposerTimer.Enabled=true;RefreshChatComposer();};
            chatInput.LostFocus+=delegate{chatComposer.Invalidate();};
            chatInput.KeyPress+=delegate(object sender,KeyPressEventArgs e){
                if(e.KeyChar=='\b'){DeleteComposer(true);e.Handled=true;}
                else if(e.KeyChar>=' ' || e.KeyChar=='\r' || e.KeyChar=='\t'){InsertComposer(e.KeyChar=='\r'?"\r\n":e.KeyChar.ToString());e.Handled=true;}
            };
            chatInput.KeyUp+=delegate{RefreshChatComposer();};
            chatComposerTimer.Interval=120;
            chatComposerTimer.Tick+=delegate{
                if(!chatPanel.Visible || shuttingDown){chatComposerTimer.Enabled=false;return;}
                if(chatInput.SelectionStart!=composerSelection || chatInput.SelectionLength!=composerLength){RefreshChatComposer();return;}
                if(++composerTicks>=4 && chatInput.Focused){composerTicks=0;composerCaret=!composerCaret;chatComposer.Invalidate();}
            };
        }
        private ComposerLayout GetComposerLayout()
        {
            int width=Math.Max(1,chatComposer.Width-8);GetChatLineHeight();
            if(composerLayout==null || composerLayout.Text!=chatInput.Text || composerWidth!=width || composerFont!=uiFont){
                composerWidth=width;composerFont=uiFont;
                composerLayout=new ComposerLayout(chatInput.Text,width,GetComposerMetrics().LineHeight,MeasureChatToken);
            }
            return composerLayout;
        }
        private ComposerMetrics GetComposerMetrics()
        {
            if(composerMetrics==null || composerMetricsFont!=uiFont){
                int textHeight=Math.Max(1,GetChatLineHeight()-2),baseline=textHeight;
                // CF does not expose native font ascent. Measure the rendered
                // capital's ink baseline once per font, matching DrawString.
                using(Bitmap sample=new Bitmap(64,Math.Max(32,textHeight+8))){
                    using(Graphics g=Graphics.FromImage(sample))using(Brush ink=new SolidBrush(Color.White)){g.Clear(Color.Black);g.DrawString("M",uiFont,ink,0,0);}
                    bool found=false;for(int y=sample.Height-1;y>=0&&!found;y--)for(int x=0;x<sample.Width;x++)if((sample.GetPixel(x,y).ToArgb()&0xFFFFFF)!=0){baseline=y+1;found=true;break;}
                }
                composerMetrics=new ComposerMetrics(textHeight,baseline,16);composerMetricsFont=uiFont;
            }
            return composerMetrics;
        }
        private void RefreshChatComposer()
        {composerSelection=chatInput.SelectionStart;composerLength=chatInput.SelectionLength;composerCaret=true;composerTicks=0;chatComposer.Invalidate();}
        private void SetComposerSelection(int start,int length)
        {chatInput.SelectionStart=start;chatInput.SelectionLength=length;RefreshChatComposer();}
        private void SetComposerText(string text,int caret)
        {chatInput.Text=text;SetComposerSelection(caret,0);}
        private void InsertComposer(string text)
        {
            int caret;string value=ChatComposer.Replace(chatInput.Text,chatInput.SelectionStart,chatInput.SelectionLength,text,out caret);
            if(chatInput.MaxLength>0 && value.Length>chatInput.MaxLength)return;
            SetComposerText(value,caret);
        }
        private void DeleteComposer(bool back)
        {int caret;string value=ChatComposer.Delete(chatInput.Text,chatInput.SelectionStart,chatInput.SelectionLength,back,out caret);SetComposerText(value,caret);}
        private bool HandleComposerKey(Keys key)
        {
            if(!chatInput.Focused || CanNavigateChatHistory())return false;
            Keys plain=key & Keys.KeyCode;
            if(plain==Keys.Delete){DeleteComposer(false);return true;}
            if((key & Keys.Control)!=0 || (key & Keys.Alt)!=0)return false;
            int caret=chatInput.SelectionStart,length=chatInput.SelectionLength,next=caret;
            bool shift=(key & Keys.Shift)!=0;
            int head=length>0 && composerAnchor==caret?caret+length:caret;
            if(plain==Keys.Left || plain==Keys.Right){
                int direction=plain==Keys.Left?-1:1;
                next=!shift && length>0?(direction<0?caret:caret+length):ChatComposer.Move(chatInput.Text,head,direction);
            }else if(plain==Keys.Up || plain==Keys.Down || plain==Keys.Home || plain==Keys.End){
                ComposerLayout layout=GetComposerLayout();int x,y;layout.Caret(head,out x,out y);
                if(plain==Keys.Up || plain==Keys.Down)next=layout.Hit(x,y+(plain==Keys.Up?-layout.LineHeight:layout.LineHeight));
                else next=layout.Hit(plain==Keys.Home?0:int.MaxValue,y);
            }else return false;
            if(shift){if(length==0)composerAnchor=caret;SetComposerSelection(Math.Min(next,composerAnchor),Math.Abs(next-composerAnchor));}
            else SetComposerSelection(next,0);
            return true;
        }
        private void PaintChatComposer(object sender,PaintEventArgs e)
        {
            int width=chatComposer.Width,height=chatComposer.Height;if(width<1 || height<1)return;
            if(composerBuffer==null || composerBuffer.Width!=width || composerBuffer.Height!=height){if(composerBuffer!=null)composerBuffer.Dispose();composerBuffer=new Bitmap(width,height);}
            ComposerLayout layout=GetComposerLayout();int cx,cy,head=chatInput.SelectionStart;
            if(chatInput.SelectionLength>0 && composerAnchor==head)head+=chatInput.SelectionLength;
            layout.Caret(head,out cx,out cy);
            int visible=Math.Max(1,height-8);
            if(cy<composerScroll)composerScroll=cy;else if(cy+layout.LineHeight>composerScroll+visible)composerScroll=cy+layout.LineHeight-visible;
            composerScroll=Math.Max(0,Math.Min(composerScroll,Math.Max(0,layout.Height-visible)));
            using(Graphics g=Graphics.FromImage(composerBuffer))using(Region clip=new Region(new Rectangle(3,3,Math.Max(1,width-6),Math.Max(1,height-6)))){
                g.Clear(uiInputBg);g.Clip=clip;
                int start=chatInput.SelectionStart,end=start+chatInput.SelectionLength;
                using(Brush text=new SolidBrush(uiInputText))using(Brush selectedText=new SolidBrush(IsLightTheme()?Color.White:uiInputText))using(Brush selected=new SolidBrush(uiSoftSelected)){
                    foreach(ComposerGlyph glyph in layout.Glyphs){
                        int x=glyph.X+4,y=glyph.Y+4-composerScroll;if(y+layout.LineHeight<0 || y>height)continue;
                        bool highlighted=glyph.Start<end && glyph.Start+glyph.Length>start;
                        if(highlighted)g.FillRectangle(selected,x,y,Math.Max(3,glyph.Width),layout.LineHeight);
                        ComposerMetrics metrics=GetComposerMetrics();
                        if(glyph.Asset.Length>0){Image icon=GetPictogram(glyph.Asset);if(icon!=null)g.DrawImage(icon,new Rectangle(x,y+metrics.IconTop,16,16),new Rectangle(0,0,icon.Width,icon.Height),GraphicsUnit.Pixel);}
                        else if(glyph.Width>0)g.DrawString(glyph.Text,uiFont,highlighted?selectedText:text,x,y+metrics.TextLeading);
                    }
                }
                if(chatInput.Focused && composerCaret && chatInput.SelectionLength==0)using(Pen caret=new Pen(uiInputText))g.DrawLine(caret,cx+4,cy+4-composerScroll,cx+4,cy+4-composerScroll+layout.LineHeight-2);
                g.ResetClip();using(Pen border=new Pen(chatInput.Focused?uiBlue:uiBorder))g.DrawRectangle(border,0,0,width-1,height-1);
            }
            e.Graphics.DrawImage(composerBuffer,0,0);
        }
    }
}
