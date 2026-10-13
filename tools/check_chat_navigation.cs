using System;
using System.Collections;
using MeshPDACE.Core;

class CheckChatNavigation
{
    static void Check(bool value, string message) { if (!value) throw new Exception(message); }
    static ChatScrollRow Row(object key, string text) { return new ChatScrollRow(key, ChatTextLayout.Wrap(text, 24).Count * 14 + 34); }
    static int Maximum(ArrayList rows, int page) { int h = 20; foreach (ChatScrollRow r in rows) h += r.Height; return DevScrollMath.Maximum(h, page); }
    static void Main()
    {
        Check(ChatScrollPosition.CanNavigate(false, true, true), "History focus navigates with an untouched draft");
        Check(ChatScrollPosition.CanNavigate(true, false, false), "Empty closed editor must not steal HW arrows");
        Check(!ChatScrollPosition.CanNavigate(true, true, false), "Focused draft retains caret keys");
        Check(!ChatScrollPosition.CanNavigate(true, false, true), "Open keyboard retains editor keys");
        Check(ChatScrollPosition.DragThumb(0, -83, 342, 83) == 342, "Dragging thumb up reaches oldest history");
        Check(ChatScrollPosition.DragThumb(342, 83, 342, 83) == 0, "Dragging thumb down reaches latest");
        Check(ChatScrollPosition.DragThumb(20, 99999, 342, 83) == 0, "Drag overshoot clamps bottom");
        Check(ChatScrollPosition.DragThumb(20, -99999, 342, 83) == 342, "Drag overshoot clamps top");
        Check(ChatScrollPosition.DragThumb(0, int.MinValue, 2000000, 100) == 2000000, "Long travel does not overflow");
        Check(ChatScrollPosition.DragThumb(20, 1, 0, 0) == 0, "Short history has no phantom movement");

        ArrayList multiline = ChatTextLayout.Wrap("one\r\ntwo\rthree\n\nfive", 24);
        Check(multiline.Count == 5 && (string)multiline[3] == "", "Explicit/blank lines contribute to scroll extent");
        Check(ChatTextLayout.Wrap(new string('x', 73), 24).Count == 4, "Long unbroken text remains reachable");
        Check(ChatTextLayout.Wrap(null, 24).Count == 1, "Empty message retains one row");
        ArrayList emoji = ChatTextLayout.Wrap(new string('x', 23) + "\uD83D\uDE00tail", 24);
        Check(((string)emoji[0]).Length == 23 && ((string)emoji[1]).StartsWith("\uD83D\uDE00"), "Pictogram survives wrap boundary");

        object latest = new object(), reading = new object(), oldest = new object(), arriving = new object();
        ArrayList rows = new ArrayList();
        rows.Add(Row(latest, "latest")); rows.Add(Row(reading, "reading\nsecond line")); rows.Add(Row(oldest, "oldest"));
        rows.Add(Row(new object(), "even older"));
        int offset = 60; // Reading is 12px into the second message from bottom.
        ChatScrollPosition position = ChatScrollPosition.Capture(rows, offset);
        Check(object.ReferenceEquals(position.Identity, reading), "Anchor uses actual message identity");
        int beforeMaximum = Maximum(rows, 80);
        Check(position.Restore(rows, offset, beforeMaximum) == offset, "Ordinary repaints do not jump");
        ChatScrollRow fresh = Row(arriving, "new\nmatching\nmessage"); rows.Insert(0, fresh);
        int afterMaximum = Maximum(rows, 80);
        Check(position.Restore(rows, offset, afterMaximum) == offset + fresh.Height, "RX preserves exact reading pixels");
        Check(ChatScrollPosition.Capture(rows, 0) == null, "Latest view keeps live-follow behavior");
        rows.RemoveAt(rows.Count - 1);
        Check(position.Restore(rows, offset, Maximum(rows, 80)) == offset + fresh.Height, "Trimming older history does not shift retained anchor");

        // Each selected protocol/channel/private/Room supplies only its own
        // filtered rows. An inactive view carries its anchor across a switch.
        ArrayList other = new ArrayList(); other.Add(Row(new object(), "other channel"));
        Check(position.Restore(rows, offset, Maximum(rows, 80)) == offset + fresh.Height, "Unrelated traffic excluded from view cannot shift it");
        ChatScrollPosition otherPosition = ChatScrollPosition.Capture(other, 12);
        Check(object.ReferenceEquals(position.Identity, reading) && !object.ReferenceEquals(otherPosition.Identity, reading), "Two conversations retain separate anchors");
        rows.RemoveAt(2); // Remove the anchored message itself.
        Check(position.Restore(rows, offset, Maximum(rows, 80)) == Math.Min(offset, Maximum(rows, 80)), "Evicted anchor safely clamps retained history");
        Check(Maximum(new ArrayList(), 80) == 0, "Empty channel has no scroll range");
        foreach(int fontHeight in new int[]{14,19,26})
        foreach(int top in new int[]{0,24,78}){
            int page=220-top,total=20;
            int rowHeight=ChatTextLayout.RowHeight(8,fontHeight);
            for(int n=0;n<20;n++)total+=rowHeight;
            int bottom=top+page-10+DevScrollMath.Maximum(total,page);
            int oldestTop=bottom-20*rowHeight;
            Check(oldestTop==top+10,"Oldest sender/body starts below actual docked headers at every font size");
        }
        Console.WriteLine("MSG focus, touch/thumb bounds, multiline and per-view RX/trim anchors passed.");
    }
}
