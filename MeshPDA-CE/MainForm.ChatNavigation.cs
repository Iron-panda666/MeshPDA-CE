using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using MeshPDACE.Core;

namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private ChatScrollPosition chatReadingPosition;
        private bool chatPointerDown, chatPointerMoved, chatPointerOnRail, chatPointerOnThumb;
        private Point chatPointerStart, chatPointerLast;
        private int chatPointerStartOffset, chatPointerMaximum, chatPointerTravel;
        private Font chatMeasuredFont;
        private int chatMeasuredLineHeight = 14;
        private readonly Hashtable chatTokenWidths=new Hashtable();

        private int GetChatLineHeight()
        {
            if (chatMeasuredFont != uiFont)
            {
                using (Bitmap image = new Bitmap(1, 1))
                using (Graphics graphics = Graphics.FromImage(image))
                    chatMeasuredLineHeight = Math.Max(14, (int)Math.Ceiling(graphics.MeasureString("Ag", uiFont).Height) + 2);
                chatMeasuredFont = uiFont;
                chatTokenWidths.Clear();
            }
            return chatMeasuredLineHeight;
        }

        private int MeasureChatToken(string token)
        {
            string key;int length;
            if(TryMatchPictogramToken(token,0,out key,out length) && length==token.Length)return 16;
            object cached=chatTokenWidths[token];if(cached!=null)return (int)cached;
            int width;using(Bitmap image=new Bitmap(1,1))using(Graphics graphics=Graphics.FromImage(image))width=Math.Max(1,MeasureTextWidth(graphics,token,uiFont));
            // Bound the glyph cache independently from message/RAM limits.
            if(chatTokenWidths.Count>=256)chatTokenWidths.Clear();chatTokenWidths[token]=width;return width;
        }
        private ArrayList GetChatMessageLines(ChatMessage message)
        {
            GetChatLineHeight();int width=Math.Max(44,chatCanvas.Width-16-38-14);
            if(message.LayoutLines==null || message.LayoutFont!=uiFont || message.LayoutWidth!=width || message.LayoutText!=message.Text){
                message.LayoutText=message.Text;message.LayoutFont=uiFont;message.LayoutWidth=width;
                message.LayoutLines=ChatTextLayout.WrapPixels(message.Text,width,new ChatTextLayout.MeasureToken(MeasureChatToken));
            }
            return message.LayoutLines;
        }

        private int GetChatCanvasVisibleTop()
        {
            int top = 0;
            // CE can leave Fill behind Top-docked native headers. Count the
            // actual overlap, not just the bottom composer, in the scroll page.
            foreach (Control header in new Control[] { chatTabsPanel, chatChannelInfo, chatTargetPanel,chatRouteButton })
                if (header.Visible && header.Parent == chatCanvas.Parent && header.Top < chatCanvas.Bottom && header.Bottom > chatCanvas.Top)
                    top = Math.Max(top, header.Bottom - chatCanvas.Top);
            return Math.Min(chatCanvas.Height, Math.Max(0, top));
        }

        private ArrayList GetChatScrollRows()
        {
            ArrayList rows = new ArrayList();
            for (int i = chatHistory.Count - 1; i >= 0; i--)
            {
                ChatMessage message = (ChatMessage)chatHistory[i];
                if (ShouldShowChatMessage(message))
                    rows.Add(new ChatScrollRow(message, ChatTextLayout.RowHeight(GetChatMessageLines(message).Count, GetChatLineHeight())+(HasDeliveryRow(message)?GetChatLineHeight():0)));
            }
            return rows;
        }

        private static int ChatRowsHeight(ArrayList rows)
        {
            int height = 20;
            foreach (ChatScrollRow row in rows) height += row.Height;
            return height;
        }

        private void RestoreChatReadingPosition(ArrayList rows, int maximum)
        {
            chatScrollOffset = chatReadingPosition == null ? DevScrollMath.Clamp(chatScrollOffset, maximum) :
                chatReadingPosition.Restore(rows, chatScrollOffset, maximum);
            chatReadingPosition = ChatScrollPosition.Capture(rows, chatScrollOffset);
        }

        private void ResetChatScrollToLatest()
        {
            chatScrollOffset = 0; chatReadingPosition = null;
            chatCanvas.Invalidate();
        }

        private void SetChatScrollOffset(int value)
        {
            ArrayList rows = GetChatScrollRows();
            int maximum = DevScrollMath.Maximum(ChatRowsHeight(rows), GetChatCanvasVisibleHeight());
            chatScrollOffset = DevScrollMath.Clamp(value, maximum);
            chatReadingPosition = ChatScrollPosition.Capture(rows, chatScrollOffset);
            chatSenderHits.Clear(); // Hit rectangles belong to the previous frame.
            chatCanvas.Invalidate();
        }

        private bool CanNavigateChatHistory()
        {
            return chatPanel.Visible && ChatScrollPosition.CanNavigate(chatInput.Focused,
                chatInput.Text.Length > 0, textKeyboardOpen);
        }

        private void FocusChatHistory()
        {
            // A stylus gesture explicitly leaves the editor without erasing its
            // draft. Subsequent HW arrows belong to history, not the caret.
            if (textKeyboardOpen) HideTextKeyboard();
            chatMainTab.Focus();
        }

        private void CancelChatPointer()
        {
            chatCanvas.Capture=false;
            chatPointerDown = false; chatPointerMoved = false;
            CancelChatSenderHold();
        }

        private void BeginChatPointer(MouseEventArgs e)
        {
            CancelChatPointer();
            FocusChatHistory();
            ArrayList rows = GetChatScrollRows();
            int visibleHeight = GetChatCanvasVisibleHeight(), contentHeight = ChatRowsHeight(rows);
            chatPointerMaximum = DevScrollMath.Maximum(contentHeight, visibleHeight);
            RestoreChatReadingPosition(rows, chatPointerMaximum);
            chatPointerDown = true;
            chatCanvas.Capture=true;
            chatPointerStart = chatPointerLast = new Point(e.X, e.Y);
            chatPointerStartOffset = chatScrollOffset;
            chatPointerOnRail = chatPointerMaximum > 0 && e.X >= chatCanvas.Width - 24;
            Rectangle thumb = GetChatScrollThumb(visibleHeight, contentHeight, chatPointerMaximum);
            chatPointerOnThumb = chatPointerOnRail && e.Y >= thumb.Top && e.Y < thumb.Bottom;
            chatPointerTravel = Math.Max(0, visibleHeight - 4 - thumb.Height);
            if (!chatPointerOnRail) BeginChatSenderHold(e);
        }

        private void ChatHistoryMouseMove(object sender, MouseEventArgs e)
        {
            if (!chatPointerDown) return;
            if (!chatPointerMoved && (Math.Abs(e.X - chatPointerStart.X) > 6 || Math.Abs(e.Y - chatPointerStart.Y) > 6))
            {
                chatPointerMoved = true;
                CancelChatSenderHold();
            }
            if (!chatPointerMoved) return;
            if (chatPointerOnThumb)
                SetChatScrollOffset(ChatScrollPosition.DragThumb(chatPointerStartOffset,
                    e.Y - chatPointerStart.Y, chatPointerMaximum, chatPointerTravel));
            else if (!chatPointerOnRail)
                ScrollChatBy(e.Y - chatPointerLast.Y);
            chatPointerLast = new Point(e.X, e.Y);
        }

        private void ChatHistoryMouseUp(object sender, MouseEventArgs e)
        {
            bool tap = chatPointerDown && !chatPointerMoved && !chatPointerOnThumb;
            CancelChatPointer();
            if (tap) ScrollChatAtPoint(e.X, e.Y);
        }
    }
}
