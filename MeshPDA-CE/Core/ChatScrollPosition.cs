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

    // Rows are newest first, matching MSG's bottom-relative paint order.
    // A message identity plus its pixel offset survives new matching RX and
    // conversation switches without copying the shared history.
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
            // A RAM-limit trim can remove the anchor. Retained history still
            // clamps normally instead of resurrecting an evicted message.
            return DevScrollMath.Clamp(fallback, maximum);
        }

        public static bool CanNavigate(bool editorFocused, bool hasDraft, bool keyboardOpen)
        { return !editorFocused || (!hasDraft && !keyboardOpen); }

        public static int DragThumb(int start, int delta, int maximum, int travel)
        {
            // Thumb motion is top-relative, while MSG's offset is from bottom.
            return travel <= 0 ? DevScrollMath.Clamp(start, maximum) : DevScrollMath.Clamp((long)start - (long)delta * maximum / travel, maximum);
        }
    }

    public static class ChatTextLayout
    {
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
                    // Do not separate the two UTF-16 units of a pictogram.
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
