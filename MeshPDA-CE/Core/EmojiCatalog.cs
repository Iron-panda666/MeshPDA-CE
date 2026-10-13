using System;
namespace MeshPDACE.Core
{
    public sealed class EmojiChoice
    {
        public readonly string Name,Unicode,Asset;
        public EmojiChoice(string name,string unicode,string asset){Name=name;Unicode=unicode;Asset="emoji_"+asset;}
    }
    public static class EmojiCatalog
    {
        public static readonly EmojiChoice[] Items=new EmojiChoice[]{
            new EmojiChoice("Grin","\uD83D\uDE00","grin"),new EmojiChoice("Smile","\uD83D\uDE42","smile"),new EmojiChoice("Laugh","\uD83D\uDE02","laugh"),new EmojiChoice("Wink","\uD83D\uDE09","wink"),
            new EmojiChoice("Sad","\uD83D\uDE41","sad"),new EmojiChoice("Cry","\uD83D\uDE22","cry"),new EmojiChoice("Cool","\uD83D\uDE0E","cool"),new EmojiChoice("Think","\uD83E\uDD14","think"),
            new EmojiChoice("Heart","\u2764","heart"),new EmojiChoice("Thumb up","\uD83D\uDC4D","thumbup"),new EmojiChoice("Thumb down","\uD83D\uDC4E","thumbdown"),new EmojiChoice("OK","\uD83D\uDC4C","ok"),
            new EmojiChoice("Wave","\uD83D\uDC4B","wave"),new EmojiChoice("Clap","\uD83D\uDC4F","clap"),new EmojiChoice("Party","\uD83C\uDF89","party"),new EmojiChoice("Fire","\uD83D\uDD25","fire"),
            new EmojiChoice("Check","\u2705","check"),new EmojiChoice("Cross","\u274C","cross"),new EmojiChoice("Warning","\u26A0","warning"),new EmojiChoice("Question","\u2753","question"),
            new EmojiChoice("Battery","\uD83D\uDD0B","battery"),new EmojiChoice("Radio","\uD83D\uDCFB","radio"),new EmojiChoice("Map","\uD83D\uDDFA","map"),new EmojiChoice("Antenna","\uD83D\uDCE1","antenna"),
            new EmojiChoice("Happy","\uD83D\uDE04","happy"),new EmojiChoice("Sweat smile","\uD83D\uDE05","sweatsmile"),new EmojiChoice("Heart eyes","\uD83D\uDE0D","hearteyes"),new EmojiChoice("ROFL","\uD83E\uDD23","rofl"),
            new EmojiChoice("Tongue","\uD83D\uDE1C","tongue"),new EmojiChoice("Sleep","\uD83D\uDE34","sleep"),new EmojiChoice("Angry","\uD83D\uDE21","angry"),new EmojiChoice("Eyes","\uD83D\uDC40","eyes"),
            new EmojiChoice("Thanks","\uD83D\uDE4F","thanks"),new EmojiChoice("Rocket","\uD83D\uDE80","rocket"),new EmojiChoice("Satellite","\uD83D\uDEF0","satellite"),new EmojiChoice("Wrench","\uD83D\uDD27","wrench")};
        // Keep compact stylus targets on QVGA and larger physical targets on VGA.
        public static int PickerCellSize(int width) { return width >= 400 ? 48 : 32; }
        public static int PickerScrollWidth(int width) { return width >= 400 ? 20 : 10; }
        public static int PickerColumns(int width)
        {return Math.Max(1,Math.Min(12,(width-8)/PickerCellSize(width)));}
        public static int PickerReveal(int selected,int columns,int cellHeight,int pageHeight,int offset,int count)
        {
            int extent=((count+columns-1)/columns)*cellHeight;
            int top=(selected/columns)*cellHeight,bottom=top+cellHeight;
            if(top<offset)offset=top;
            else if(bottom>offset+pageHeight)offset=bottom-pageHeight;
            return Math.Max(0,Math.Min(Math.Max(0,extent-pageHeight),offset));
        }
        public static bool Match(string text,int index,out string asset,out int length)
        {
            asset="";length=0;if(text==null || index<0 || index>=text.Length)return false;
            foreach(EmojiChoice item in Items){
                string token=item.Unicode;
                if(index+token.Length>text.Length)continue;
                bool same=true;for(int i=0;i<token.Length;i++)if(text[index+i]!=token[i]){same=false;break;}
                // Older Windows collation can ignore supplementary glyphs;
                // emoji identity must compare the actual UTF-16 units.
                if(!same)continue;
                length=token.Length;asset=item.Asset;
                if(index+length<text.Length && text[index+length]=='\uFE0F')length++;
                // Render skin-tone variants with the base pictogram, while
                // preserving every original UTF-16 unit in storage and on air.
                if(index+length+1<text.Length && text[index+length]=='\uD83C' && text[index+length+1]>='\uDFFB' && text[index+length+1]<='\uDFFF')length+=2;
                return true;
            }
            return false;
        }
        public static bool Contains(string text)
        {string key;int length;for(int i=0;text!=null && i<text.Length;i++)if(Match(text,i,out key,out length))return true;return false;}
        public static string Insert(string text,int start,int selectionLength,string unicode,out int caret)
        {
            text=text??"";start=Math.Max(0,Math.Min(start,text.Length));int end=(int)Math.Min((long)text.Length,(long)start+Math.Max(0,selectionLength));
            if(start>0 && start<text.Length && text[start-1]>='\uD800' && text[start-1]<='\uDBFF' && text[start]>='\uDC00' && text[start]<='\uDFFF'){
                start--;if(selectionLength==0)end=start;
            }
            if(end>0 && end<text.Length && text[end-1]>='\uD800' && text[end-1]<='\uDBFF' && text[end]>='\uDC00' && text[end]<='\uDFFF')end++;
            caret=start+unicode.Length;return text.Substring(0,start)+unicode+text.Substring(end);
        }
    }
}
