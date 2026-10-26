using System;
using System.Collections;
namespace MeshPDACE.Core
{
    // Keep offsets in the real UTF-16 draft, even when drawing visual tokens.
    // Store the actual Unicode and keep each emoji in one piece when editing.
    public static class ChatComposer
    {
        public static int TokenLength(string text,int index)
        {
            string asset;int length;
            if(EmojiCatalog.Match(text,index,out asset,out length))return length;
            if(text[index]=='\r' && index+1<text.Length && text[index+1]=='\n')return 2;
            length=index+1<text.Length && text[index]>='\uD800' && text[index]<='\uDBFF' && text[index+1]>='\uDC00' && text[index+1]<='\uDFFF'?2:1;
            if(index+length<text.Length && text[index+length]=='\uFE0F')length++;
            if(index+length+1<text.Length && text[index+length]=='\uD83C' && text[index+length+1]>='\uDFFB' && text[index+length+1]<='\uDFFF')length+=2;
            return length;
        }
        public static int Boundary(string text,int index,bool forward)
        {
            text=text??"";index=Math.Max(0,Math.Min(index,text.Length));
            for(int i=0;i<text.Length;){int next=i+TokenLength(text,i);if(index==i)return i;if(index<next)return forward?next:i;i=next;}
            return text.Length;
        }
        public static string Replace(string text,int start,int length,string inserted,out int caret)
        {
            text=text??"";inserted=inserted??"";int original=Math.Max(0,Math.Min(start,text.Length));
            int end=(int)Math.Min(text.Length,(long)original+Math.Max(0,length));
            start=Boundary(text,original,false);end=length>0?Boundary(text,end,true):start;
            caret=start+inserted.Length;return text.Substring(0,start)+inserted+text.Substring(end);
        }
        public static string Delete(string text,int start,int length,bool back,out int caret)
        {
            text=text??"";start=Math.Max(0,Math.Min(start,text.Length));
            if(length>0)return Replace(text,start,length,"",out caret);
            int end=Boundary(text,start,true);start=Boundary(text,start,false);
            if(start==end){if(back)start=Boundary(text,start-1,false);else end=Boundary(text,end+1,true);}
            caret=start;return text.Substring(0,start)+text.Substring(end);
        }
        public static int Move(string text,int caret,int direction)
        {return Boundary(text,caret+direction,direction>0);}
    }
    public sealed class ComposerGlyph
    {
        public int Start,Length,X,Y,Width;
        public string Text,Asset;
    }
    public sealed class ComposerMetrics
    {
        public readonly int TextLeading,LineHeight,IconTop;
        public ComposerMetrics(int textHeight,int inkBaseline,int iconHeight)
        {
            TextLeading=Math.Max(0,iconHeight-inkBaseline);
            IconTop=TextLeading+inkBaseline-iconHeight;
            LineHeight=Math.Max(20,textHeight+TextLeading+2);
        }
    }
    public sealed class ComposerLayout
    {
        public readonly ArrayList Glyphs=new ArrayList();
        public readonly string Text;
        public readonly int LineHeight;
        public int EndX,EndY,Height;
        public ComposerLayout(string text,int width,int lineHeight,ChatTextLayout.MeasureToken measure)
        {
            Text=text??"";width=Math.Max(1,width);LineHeight=Math.Max(1,lineHeight);int x=0,y=0;
            for(int i=0;i<Text.Length;){
                int length=ChatComposer.TokenLength(Text,i);string token=Text.Substring(i,length),asset;int used;
                bool icon=EmojiCatalog.Match(Text,i,out asset,out used),newline=Text[i]=='\r'||Text[i]=='\n';
                int size=newline?0:Math.Max(1,measure(token));
                if(!newline && x>0 && x+size>width){x=0;y+=LineHeight;}
                Glyphs.Add(new ComposerGlyph{Start=i,Length=length,X=x,Y=y,Width=size,Text=token,Asset=icon?asset:""});
                if(newline){x=0;y+=LineHeight;}else x+=size;i+=length;
            }
            EndX=x;EndY=y;Height=y+LineHeight;
        }
        public void Caret(int index,out int x,out int y)
        {
            index=ChatComposer.Boundary(Text,index,false);
            foreach(ComposerGlyph glyph in Glyphs)if(glyph.Start==index){x=glyph.X;y=glyph.Y;return;}
            x=EndX;y=EndY;
        }
        public int Hit(int x,int y)
        {
            int row=Math.Max(0,y)/LineHeight*LineHeight,last=0;
            foreach(ComposerGlyph glyph in Glyphs){
                if(glyph.Y<row){last=glyph.Start+glyph.Length;continue;}
                if(glyph.Y>row)return glyph.Start;
                if(glyph.Width==0)return glyph.Start;
                if(x<glyph.X+glyph.Width/2)return glyph.Start;
                if(x<glyph.X+glyph.Width)return glyph.Start+glyph.Length;
                last=glyph.Start+glyph.Length;
            }
            return last;
        }
    }
}
