using System;

namespace MeshPDACE.Core
{
    // A quiet period is only a preview hint, never proof of a completed scan.
    internal sealed class ScanTextSession
    {
        public const int MaximumTextLength = 4096;
        private string text = "";
        private string validated;
        private int revision;
        public int Revision { get { return revision; } }
        public bool CanImport { get { return validated != null && validated == text; } }
        public string Text { get { return text; } }
        public void Change(string value)
        {
            text = value == null ? "" : value;
            validated = null;
            revision++;
        }
        public void Accept(int checkedRevision)
        {
            if (checkedRevision != revision || text.Length == 0 || text.Length > MaximumTextLength)
                throw new InvalidOperationException("The scan changed. Check the current text again.");
            validated = text;
        }
        public bool Matches(int checkedRevision, string checkedText)
        {
            return CanImport && checkedRevision == revision && text == checkedText;
        }
    }
}
