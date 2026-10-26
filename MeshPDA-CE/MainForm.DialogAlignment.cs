using System;
using System.Windows.Forms;
using MeshPDACE.Core;

namespace MeshPDACE
{
    public sealed partial class MainForm
    {
        private static DialogResult ShowAlignedDialog(Form form)
        {
            // CE creates native button windows as the dialog loads. Apply the
            // same caption alignment as the main view after those handles exist.
            EventHandler align = delegate { NativeButtonAlignment.CenterAll(form); };
            form.Load += align;
            try { return form.ShowDialog(); }
            finally { form.Load -= align; }
        }
    }
}
