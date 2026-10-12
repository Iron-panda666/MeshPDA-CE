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

        private ArrayList GetChatScrollRows()
        {
            ArrayList rows = new ArrayList();
            for (int i = chatHistory.Count - 1; i >= 0; i--)
            {
                ChatMessage message = (ChatMessage)chatHistory[i];
                if (ShouldShowChatMessage(message))
                    rows.Add(new ChatScrollRow(message, WrapChatText(message.Text, 24).Count * 14 + 34));
            }
            return rows;
        }

        private static int ChatRowsHeight(ArrayList rows)
        {
            int height = 10;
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
