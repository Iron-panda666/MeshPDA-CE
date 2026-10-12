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
        private readonly ArrayList devCards=new ArrayList();
        private sealed class DevViewport : Panel
        {
            // The completed bitmap covers every pixel; erasing first exposes a
            // blank frame on CE and causes the reported update flicker.
            protected override void OnPaintBackground(PaintEventArgs e) { }
        }
        private readonly DevViewport devCanvas=new DevViewport();
        private readonly VScrollBar devScroll=new VScrollBar();
        private readonly HScrollBar devRawScroll=new HScrollBar();
        private readonly VScrollBar devRawVertical=new VScrollBar();
        private readonly ArrayList devRawRecords=new ArrayList();
        private readonly ArrayList devRows=new ArrayList();
        private Bitmap devCanvasBuffer;
        private Bitmap devRawLineBuffer;
        private Bitmap devRawWindowBuffer;
        private Rectangle devRawScrollBounds;
        private Rectangle devRawViewport,devRawVerticalBounds;
        private bool devRawFocused;
        private int devDragRail,devDragStart,devDragValue;
        private int devRawContentWidth;
        private Font devHeadingFont;
        private bool devReconnectShown;
        private sealed class DevRow {public Rectangle Bounds;public string Text;public Font Font;public Color Color;public bool Center,Heading,CenterY,Raw;public int Action,RawIndex;public Label Key;}
        private sealed class DevCard {public Rectangle Bounds; public Color Background;}
        private sealed class DevWrap {public string Source, Display; public int Width, Height;public Font Font;}

        private void BuildFixedDevControls()
        {
            devHeaderLabel.Text="DEV / Synchronization";devNodeTitle.Text="Node and connection";devEventsTitle.Text="Events";devTelemetryTitle.Text="Telemetry / details";
            foreach(Control control in new Control[]{devHeaderLabel,devSyncLabel,devNodeTitle,devEventsTitle,devEventsLog,devTelemetryTitle,devAdvertSummary,devSyncBar})devPanel.Controls.Add(control);
            devSyncBar.Paint += delegate(object sender,PaintEventArgs e) {
                e.Graphics.Clear(uiBorder);int width=devSyncBar.Width;
                if(devProgressPercent>=0)using(Brush brush=new SolidBrush(uiBlue))e.Graphics.FillRectangle(brush,0,0,width*devProgressPercent/100,devSyncBar.Height);
            };
            devPanel.Resize += delegate {devLayoutDirty=true;};
            // One buffered viewport avoids CF native AutoScroll moving child
            // windows while their heights change. Labels remain data sources.
            devPanel.AutoScroll=false;
            foreach(Control control in devPanel.Controls)control.Visible=false;
            devPanel.Controls.Add(devCanvas);devPanel.Controls.Add(devScroll);
            devCanvas.Controls.Add(devRawScroll);devCanvas.Controls.Add(devRawVertical);
            // Retain bounded value models, but paint all three rails in the same
            // completed frame as the content. Native rails otherwise flash.
            devScroll.Visible=false;devRawScroll.Visible=false;devRawVertical.Visible=false;
            devCanvas.BringToFront();
            devCanvas.Paint+=new PaintEventHandler(PaintDevCanvas);
            devCanvas.MouseDown+=delegate(object sender,MouseEventArgs e){
                devRawFocused=DevRawHit(e.X,e.Y);
                if(BeginDevRailDrag(e.X,e.Y))return;
                Point hit=new Point(e.X,e.Y+devScroll.Value);
                foreach(DevRow row in devRows)if(row.Action>0 && row.Bounds.Contains(hit)){
                    if(row.Action==1)VersionClick(sender,EventArgs.Empty);
                    else if(row.Action==2)DemoClick(sender,EventArgs.Empty);
                    else CloseReconnectClick(sender,EventArgs.Empty);
                    break;
                }
            };
            devCanvas.MouseMove+=delegate(object sender,MouseEventArgs e){MoveDevRailDrag(e.X,e.Y);};
            devCanvas.MouseUp+=delegate{devDragRail=0;devCanvas.Capture=false;};
            devScroll.ValueChanged+=delegate{PositionDevRawScroll();devCanvas.Invalidate();};
            devRawScroll.ValueChanged+=delegate{devCanvas.Invalidate();};
            devRawVertical.ValueChanged+=delegate{devCanvas.Invalidate();};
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
            DevWrap wrapped=WrapDev(label,source,width);
            DevRow row=new DevRow();row.Bounds=new Rectangle(12,y,width,wrapped.Height);row.Text=wrapped.Display;row.Font=label.Font;row.Color=label.ForeColor;row.Center=centered;row.Key=label;devRows.Add(row);y+=wrapped.Height+6;
        }
        private void DevHeading(Label label,string text,int width,ref int y)
        {
            label.Font=uiFontBold;PutDev(label,text,width,ref y,false);
            ((DevRow)devRows[devRows.Count-1]).Heading=true;
        }
        private void FinishDevCard(int top,int bottom,int width)
        {
            DevCard card=new DevCard();card.Bounds=new Rectangle(6,top,width+12,bottom-top);
            card.Background=IsLightTheme()?Color.White:uiPanel;devCards.Add(card);
        }
        private static void SetDevBoundsIfChanged(Control control,Rectangle bounds)
        {if(control.Bounds!=bounds)control.Bounds=bounds;}
        private static void SetDevScrollRange(ScrollBar scrollbar,int extent,int page,int step)
        {
            // Native CE scrollbars repaint even when the assigned range is the
            // same. Ordinary status/log updates must not touch these setters.
            int maximum=Math.Max(page,extent)-1;
            if(scrollbar.Minimum!=0)scrollbar.Minimum=0;
            if(scrollbar.LargeChange!=page)scrollbar.LargeChange=page;
            if(scrollbar.SmallChange!=step)scrollbar.SmallChange=step;
            if(scrollbar.Maximum!=maximum)scrollbar.Maximum=maximum;
        }
        private void PutDevRaw(int width,ref int y)
        {
            // Use record boundaries, not embedded diagnostic newlines. The SD
            // log retains its original text; only this table flattens newlines.
            string[] lines=new string[Math.Max(1,devRawLines.Count)];
            if(devRawLines.Count==0)lines[0]="No RAW data yet.";
            else for(int index=0;index<devRawLines.Count;index++)lines[index]=((string)devRawLines[index]).Replace("\r\n"," / ").Replace("\r"," / ").Replace("\n"," / ");
            int rail=DevRailWidth;int textWidth=Math.Max(1,width-rail-5);
            int top=y;devRawContentWidth=textWidth;devRawRecords.Clear();
            using(Graphics graphics=devPanel.CreateGraphics()){
                int height=Math.Max(18,(int)Math.Ceiling(graphics.MeasureString("Ag",devRawLog.Font).Height)+6);
                for(int index=0;index<lines.Length;index++){
                    string text=lines[index].Replace("\t","    ");
                    devRawContentWidth=Math.Max(devRawContentWidth,(int)Math.Ceiling(graphics.MeasureString(text,devRawLog.Font).Width)+12);
                    DevRow row=new DevRow();row.Bounds=new Rectangle(0,index*height,textWidth,height);row.Text=text;row.Font=devRawLog.Font;row.Color=devRawLog.ForeColor;row.Raw=true;row.RawIndex=index;devRawRecords.Add(row);
                }
                int page=Math.Min(lines.Length,smallDisplayProfile?6:10)*height;
                devRawViewport=new Rectangle(12+rail+5,top,textWidth,page);
                devRawVerticalBounds=new Rectangle(12,top,rail,page);
                SetDevScrollRange(devRawVertical,lines.Length*height,Math.Max(1,page),height);
                int maxV=DevScrollMath.Maximum(lines.Length*height,page);if(devRawVertical.Value>maxV)devRawVertical.Value=maxV;
                DevRow viewport=new DevRow();viewport.Bounds=devRawViewport;viewport.Action=-2;viewport.Key=devRawLog;devRows.Add(viewport);
                y=top+page;
            }
            y+=3;devRawScrollBounds=new Rectangle(devRawViewport.X,y,textWidth,rail);y+=rail+6;
            SetDevScrollRange(devRawScroll,devRawContentWidth,textWidth,24);
            int maximum=Math.Max(0,devRawScroll.Maximum-devRawScroll.LargeChange+1);
            if(devRawScroll.Value>maximum)devRawScroll.Value=maximum;
        }
        private void PositionDevRawScroll()
        {
            // Rails are painted with the viewport; no child-window movement.
        }
        private void RefreshFixedDevLayout()
        {
            if(devLayoutBusy || devVersionButton==null)return;
            string sync=DevSyncText();if(!devLayoutDirty && sync==devSyncLastSource)return;
            devSyncLastSource=sync;
            devLayoutBusy=true;devLayoutDirty=false;
            int oldScroll=devScroll.Value;Label anchor=null;int insideAnchor=0;
            foreach(DevRow row in devRows)if(row.Key!=null && row.Bounds.Top<=oldScroll+8 && row.Bounds.Bottom>oldScroll+8){anchor=row.Key;insideAnchor=oldScroll-row.Bounds.Top;break;}
            devCards.Clear();devRows.Clear();
            try {
                SetDevBoundsIfChanged(devCanvas,new Rectangle(0,0,Math.Max(190,devPanel.ClientSize.Width),devPanel.ClientSize.Height));
                int width=devCanvas.Width-DevRailWidth-24,y=12,cardTop=6;
                if(devHeadingFont==null || devHeadingFont.Size!=uiFontBold.Size+1){if(devHeadingFont!=null)devHeadingFont.Dispose();devHeadingFont=new Font(uiFontBold.Name,uiFontBold.Size+1,FontStyle.Bold);}
                devHeaderLabel.Font=devHeadingFont;int headerY=y;PutDev(devHeaderLabel,"DEV / Synchronization",width-72,ref y,false);
                DevRow header=(DevRow)devRows[devRows.Count-1];header.Bounds=new Rectangle(header.Bounds.X,headerY,header.Bounds.Width,Math.Max(36,header.Bounds.Height));header.CenterY=true;y=headerY+header.Bounds.Height+6;
                AddDevButton("Demo",new Rectangle(12+width-68,headerY+(header.Bounds.Height-32)/2,68,32),2);
                AddDevButton(devVersionButton.Text,new Rectangle(12,y,width,32),1);y+=38;
                PutDev(devApiLabel,devApiLabel.Text,width,ref y,true);PutDev(devCreditsLabel,devCreditsLabel.Text,width,ref y,true);
                PutDev(devSyncLabel,sync,width,ref y,false);DevRow progress=new DevRow();progress.Bounds=new Rectangle(12,y,width,10);progress.Action=-1;devRows.Add(progress);y+=18;
                PutDev(status,status.Text,width,ref y,false);
                FinishDevCard(cardTop,y,width);cardTop=y+6;y+=12;
                DevHeading(devNodeTitle,"Node and connection",width,ref y);
                PutDev(bridgePdaHealthLabel,bridgePdaHealthLabel.Text,width,ref y,false);PutDev(bridgeLinkHealthLabel,bridgeLinkHealthLabel.Text,width,ref y,false);PutDev(bridgeNodeHealthLabel,bridgeNodeHealthLabel.Text,width,ref y,false);PutDev(bridgeRxHealthLabel,bridgeRxHealthLabel.Text,width,ref y,false);
                PutDev(localNode,localNode.Text,width,ref y,false);PutDev(devAdvertSummary,DevAdvertText(),width,ref y,false);
                if(devReconnectShown){PutDev(reconnectText,reconnectText.Text,width,ref y,false);AddDevButton("Dismiss notice",new Rectangle(12,y,width,28),3);y+=34;}
                FinishDevCard(cardTop,y,width);cardTop=y+6;y+=12;
                DevHeading(devEventsTitle,"Events",width,ref y);PutDev(devEventsLog,devEventsLog.Text.Length==0?"No session events yet.":devEventsLog.Text,width,ref y,false);
                FinishDevCard(cardTop,y,width);cardTop=y+6;y+=12;
                DevHeading(devRawTitleLabel,"RAW / COMM LOG (last 25 rows)",width,ref y);PutDevRaw(width,ref y);
                FinishDevCard(cardTop,y,width);cardTop=y+6;y+=12;
                DevHeading(devTelemetryTitle,"Telemetry / details",width,ref y);PutDev(devTelemetry,devTelemetry.Text,width,ref y,false);PutDev(devLocalInfo,devLocalInfo.Text,width,ref y,false);
                FinishDevCard(cardTop,y,width);
                SetDevScrollRange(devScroll,y+6,Math.Max(1,devCanvas.Height),20);
                int maximum=Math.Max(0,devScroll.Maximum-devScroll.LargeChange+1);
                if(anchor!=null)foreach(DevRow row in devRows)if(row.Key==anchor){oldScroll=row.Bounds.Top+insideAnchor;break;}
                oldScroll=Math.Max(0,oldScroll);
                if(devScroll.Value!=Math.Min(oldScroll,maximum))devScroll.Value=Math.Min(oldScroll,maximum);
                PositionDevRawScroll();
                devCanvas.Invalidate();
            } finally {devLayoutBusy=false;}
        }
        private void AddDevButton(string text,Rectangle bounds,int action)
        {DevRow row=new DevRow();row.Bounds=bounds;row.Text=text;row.Font=uiFontBold;row.Color=uiText;row.Center=true;row.Action=action;devRows.Add(row);}
        private void PaintDevCanvas(object sender,PaintEventArgs e)
        {
            if(devCanvas.Width<=0 || devCanvas.Height<=0)return;
            if(devCanvasBuffer==null || devCanvasBuffer.Width!=devCanvas.Width || devCanvasBuffer.Height!=devCanvas.Height){if(devCanvasBuffer!=null)devCanvasBuffer.Dispose();devCanvasBuffer=new Bitmap(devCanvas.Width,devCanvas.Height);}
            using(Graphics graphics=Graphics.FromImage(devCanvasBuffer)){
                graphics.Clear(uiBg);int offset=devScroll.Value;
                foreach(DevCard card in devCards){Rectangle bounds=card.Bounds;bounds.Y-=offset;if(bounds.Bottom<0 || bounds.Top>devCanvas.Height)continue;
                    using(Brush fill=new SolidBrush(card.Background))graphics.FillRectangle(fill,bounds);
                    using(Pen border=new Pen(uiBorder))graphics.DrawRectangle(border,bounds.X,bounds.Y,bounds.Width-1,bounds.Height-1);
                    using(Pen accent=new Pen(uiBlue))graphics.DrawLine(accent,bounds.X,bounds.Y,bounds.Right-1,bounds.Y);
                }
                foreach(DevRow row in devRows){Rectangle bounds=row.Bounds;bounds.Y-=offset;if(bounds.Bottom<0 || bounds.Top>devCanvas.Height)continue;
                    if(row.Action==-2){PaintDevRawWindow(graphics,bounds);continue;}
                    if(row.Action==-1){using(Brush track=new SolidBrush(uiBorder))graphics.FillRectangle(track,bounds);if(devProgressPercent>=0)using(Brush fill=new SolidBrush(uiBlue))graphics.FillRectangle(fill,bounds.X,bounds.Y,bounds.Width*devProgressPercent/100,bounds.Height);continue;}
                    if(row.Heading || row.Action>0){using(Brush fill=new SolidBrush(row.Heading?(IsLightTheme()?Color.FromArgb(224,237,251):Color.FromArgb(24,43,64)):uiPanel))graphics.FillRectangle(fill,bounds);}
                    if(row.Action>0)using(Pen border=new Pen(uiBorder))graphics.DrawRectangle(border,bounds.X,bounds.Y,bounds.Width-1,bounds.Height-1);
                    using(StringFormat format=new StringFormat())using(Brush ink=new SolidBrush(row.Color)){
                        format.Alignment=row.Center?StringAlignment.Center:StringAlignment.Near;format.LineAlignment=row.Action>0 || row.Heading || row.CenterY?StringAlignment.Center:StringAlignment.Near;
                        if(row.Heading){bounds.X+=5;bounds.Width-=10;}
                        graphics.DrawString(row.Text??"",row.Font??uiFont,ink,new RectangleF(bounds.X,bounds.Y,bounds.Width,bounds.Height),format);
                    }
                }
                PaintDevRail(graphics,devScroll,DevRailRect(1),false);
                PaintDevRail(graphics,devRawVertical,DevRailRect(2),false);
                PaintDevRail(graphics,devRawScroll,DevRailRect(3),true);
            }
            e.Graphics.DrawImage(devCanvasBuffer,0,0);
        }
        private void PaintDevRawWindow(Graphics destination,Rectangle bounds)
        {
            if(devRawWindowBuffer==null || devRawWindowBuffer.Width!=bounds.Width || devRawWindowBuffer.Height!=bounds.Height){if(devRawWindowBuffer!=null)devRawWindowBuffer.Dispose();devRawWindowBuffer=new Bitmap(bounds.Width,bounds.Height);}
            using(Graphics graphics=Graphics.FromImage(devRawWindowBuffer)){
                graphics.Clear(IsLightTheme()?Color.White:uiPanel);
                foreach(DevRow row in devRawRecords){Rectangle line=row.Bounds;line.Y-=devRawVertical.Value;if(line.Bottom<=0 || line.Top>=bounds.Height)continue;PaintDevRawLine(graphics,row,line);}
            }
            destination.DrawImage(devRawWindowBuffer,bounds.X,bounds.Y);
        }
        private int DevRailWidth {get{return smallDisplayProfile?9:18;}}
        private Rectangle DevRailRect(int rail)
        {
            if(rail==1)return new Rectangle(devCanvas.Width-DevRailWidth-3,2,DevRailWidth,Math.Max(1,devCanvas.Height-4));
            Rectangle bounds=rail==2?devRawVerticalBounds:devRawScrollBounds;bounds.Y-=devScroll.Value;return bounds;
        }
        private ScrollBar DevRailModel(int rail){return rail==1?(ScrollBar)devScroll:rail==2?(ScrollBar)devRawVertical:devRawScroll;}
        private Rectangle DevRailThumb(ScrollBar model,Rectangle track,bool horizontal)
        {
            int length=horizontal?track.Width:track.Height;
            int thumb=DevScrollMath.ThumbLength(length,model.LargeChange,model.Maximum+1,18);
            int offset=DevScrollMath.ThumbOffset(model.Value,DevScrollMath.Maximum(model.Maximum+1,model.LargeChange),length-thumb);
            return horizontal?new Rectangle(track.X+offset,track.Y,thumb,track.Height):new Rectangle(track.X,track.Y+offset,track.Width,thumb);
        }
        private void PaintDevRail(Graphics graphics,ScrollBar model,Rectangle track,bool horizontal)
        {
            if(track.Width<=0 || track.Height<=0 || track.Bottom<=0 || track.Top>=devCanvas.Height)return;
            using(Brush fill=new SolidBrush(uiBg))graphics.FillRectangle(fill,track);
            using(Pen border=new Pen(uiBorder))graphics.DrawRectangle(border,track.X,track.Y,track.Width-1,track.Height-1);
            Rectangle thumb=DevRailThumb(model,track,horizontal);thumb.Inflate(-1,-1);
            using(Brush fill=new SolidBrush(uiBlue))graphics.FillRectangle(fill,thumb);
        }
        private bool DevRawHit(int x,int y)
        {Rectangle bounds=devRawViewport;bounds.X=devRawVerticalBounds.X;bounds.Width+=DevRailWidth+5;bounds.Height+=DevRailWidth+3;bounds.Y-=devScroll.Value;return bounds.Contains(x,y);}
        private bool BeginDevRailDrag(int x,int y)
        {
            for(int rail=1;rail<=3;rail++){
                Rectangle track=DevRailRect(rail);Rectangle hit=track;hit.Inflate(4,0);if(!hit.Contains(x,y))continue;
                if(rail!=1)devRawFocused=true;else devRawFocused=false;
                ScrollBar model=DevRailModel(rail);bool horizontal=rail==3;Rectangle thumb=DevRailThumb(model,track,horizontal);
                int coordinate=horizontal?x:y;
                if(thumb.Contains(x,y)){devDragRail=rail;devDragStart=coordinate;devDragValue=model.Value;devCanvas.Capture=true;}
                else SetDevOffset(model,(long)model.Value+(coordinate<(horizontal?thumb.Left:thumb.Top)?-model.LargeChange:model.LargeChange));
                return true;
            }
            devCanvas.Invalidate();return false;
        }
        private void MoveDevRailDrag(int x,int y)
        {
            if(devDragRail==0)return;
            ScrollBar model=DevRailModel(devDragRail);Rectangle track=DevRailRect(devDragRail);bool horizontal=devDragRail==3;
            Rectangle thumb=DevRailThumb(model,track,horizontal);int travel=horizontal?track.Width-thumb.Width:track.Height-thumb.Height;
            SetDevOffset(model,DevScrollMath.Drag(devDragValue,(horizontal?x:y)-devDragStart,DevScrollMath.Maximum(model.Maximum+1,model.LargeChange),travel));
        }
        private void SetDevOffset(ScrollBar model,long target)
        {int next=DevScrollMath.Clamp(target,DevScrollMath.Maximum(model.Maximum+1,model.LargeChange));if(model.Value!=next)model.Value=next;}
        private bool HandleDevArrow(Keys key)
        {
            ScrollBar vertical=devRawFocused?(ScrollBar)devRawVertical:devScroll;
            if(key==Keys.Up || key==Keys.Down){SetDevOffset(vertical,(long)vertical.Value+(key==Keys.Up?-vertical.SmallChange:vertical.SmallChange));return true;}
            if(key==Keys.Left || key==Keys.Right){SetDevOffset(devRawScroll,(long)devRawScroll.Value+(key==Keys.Left?-24:24));return true;}
            return false;
        }
        private void PaintDevRawLine(Graphics destination,DevRow row,Rectangle bounds)
        {
            // Clip each unwrapped line to its own small reusable bitmap so a
            // long packet cannot paint across the card or main scrollbar.
            if(devRawLineBuffer==null || devRawLineBuffer.Width!=bounds.Width || devRawLineBuffer.Height!=bounds.Height){if(devRawLineBuffer!=null)devRawLineBuffer.Dispose();devRawLineBuffer=new Bitmap(bounds.Width,bounds.Height);}
            using(Graphics graphics=Graphics.FromImage(devRawLineBuffer)){
                Color stripe=IsLightTheme()?(row.RawIndex%2==0?Color.White:Color.FromArgb(240,242,245)):(row.RawIndex%2==0?uiPanel:Color.FromArgb(32,40,50));
                graphics.Clear(stripe);
                float height=graphics.MeasureString("Ag",row.Font).Height;
                using(Brush ink=new SolidBrush(row.Color))graphics.DrawString(row.Text,row.Font,ink,5-devRawScroll.Value,(bounds.Height-height)/2);
            }
            destination.DrawImage(devRawLineBuffer,bounds.X,bounds.Y);
        }
    }
}
