using System;
using System.Collections;

namespace MeshPDACE.Core
{
    public sealed class ChatScrollRow
    {
        public readonly object Identity;
        public readonly int Height;
        public ChatScrollRow(object identity, int height) { Identity = identity; Height = height; }
    }

    // Rows run newest first, just like MSG paints them from the bottom.
    // Remember the message and its pixel offset so new arrivals and chat
    // switches leave the reader in place, without copying the whole history.
    public sealed class ChatScrollPosition
    {
        public readonly object Identity;
        private readonly int relativeOffset;
        private ChatScrollPosition(object identity, int offset) { Identity = identity; relativeOffset = offset; }

        public static ChatScrollPosition Capture(ArrayList rows, int offset)
        {
            if (offset <= 0) return null; // Follow live traffic only at the bottom.
            int newerHeight = 0;
            foreach (ChatScrollRow row in rows)
            {
                if (newerHeight + row.Height > offset)
                    return new ChatScrollPosition(row.Identity, offset - newerHeight);
                newerHeight += row.Height;
            }
            return null;
        }

        public int Restore(ArrayList rows, int fallback, int maximum)
        {
            long newerHeight = 0;
            foreach (ChatScrollRow row in rows)
            {
                if (object.ReferenceEquals(row.Identity, Identity))
                    return DevScrollMath.Clamp(newerHeight + relativeOffset, maximum);
                newerHeight += row.Height;
            }
            // The RAM limit may have trimmed our anchor message. Clamp to the
            // history we still have; scrolling is not a resurrection service.
            return DevScrollMath.Clamp(fallback, maximum);
        }

        public static bool CanNavigate(bool editorFocused, bool hasDraft, bool keyboardOpen)
        { return !editorFocused || (!hasDraft && !keyboardOpen); }

        public static int DragThumb(int start, int delta, int maximum, int travel)
        {
            // The scrollbar counts from the top; MSG counts from the bottom.
            return travel <= 0 ? DevScrollMath.Clamp(start, maximum) : DevScrollMath.Clamp((long)start - (long)delta * maximum / travel, maximum);
        }
    }

    public static class ChatTextLayout
    {
        public delegate int MeasureToken(string token);
        public static int RowHeight(int lines, int lineHeight)
        { return Math.Max(1, lines) * Math.Max(14, lineHeight) + 2 * Math.Max(14, lineHeight) + 6; }

        public static ArrayList WrapPixels(string text,int maximum,MeasureToken measure)
        {
            ArrayList lines=new ArrayList();maximum=Math.Max(1,maximum);
            foreach(string paragraph in (text??"").Replace("\r\n","\n").Replace('\r','\n').Split(new char[]{'\n'})){
                int start=0,index=0,width=0,lastSpace=-1;
                while(index<paragraph.Length){
                    string key;int length;
                    if(!EmojiCatalog.Match(paragraph,index,out key,out length))length=index+1<paragraph.Length && paragraph[index]>='\uD800' && paragraph[index]<='\uDBFF' && paragraph[index+1]>='\uDC00' && paragraph[index+1]<='\uDFFF'?2:1;
                    int next=measure(paragraph.Substring(index,length));
                    if(width+next>maximum && index>start){
                        int cut=lastSpace>=start?lastSpace:index;lines.Add(paragraph.Substring(start,cut-start));
                        start=cut;while(start<paragraph.Length && paragraph[start]==' ')start++;
                        index=start;width=0;lastSpace=-1;continue;
                    }
                    if(paragraph[index]==' ')lastSpace=index;
                    width+=next;index+=length;
                }
                lines.Add(paragraph.Substring(start));
            }
            return lines;
        }

        public static ArrayList Wrap(string text, int maxChars)
        {
            if (maxChars < 1) throw new ArgumentOutOfRangeException("maxChars");
            ArrayList lines = new ArrayList();
            // Paint and scroll extent must count explicit line breaks equally.
            string[] paragraphs = (text ?? "").Replace("\r\n", "\n").Replace('\r', '\n').Split(new char[] { '\n' });
            foreach (string paragraph in paragraphs)
            {
                string remaining = paragraph;
                while (remaining.Length > maxChars)
                {
                    int cut = maxChars;
                    int space = remaining.LastIndexOf(' ', maxChars);
                    if (space > 6) cut = space;
                    // Keep both halves of the UTF-16 pair together.
                    if (cut > 1 && remaining[cut - 1] >= '\uD800' && remaining[cut - 1] <= '\uDBFF' &&
                        remaining[cut] >= '\uDC00' && remaining[cut] <= '\uDFFF') cut--;
                    lines.Add(remaining.Substring(0, cut));
                    remaining = remaining.Substring(cut).TrimStart();
                }
                lines.Add(remaining);
            }
            return lines;
        }
    }
}
