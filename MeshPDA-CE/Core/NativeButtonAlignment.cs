using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MeshPDACE.Core
{
    public static class NativeButtonAlignment
    {
        [DllImport("coredll.dll", EntryPoint = "GetWindowLongW")]
        private static extern int GetWindowLong(IntPtr window, int index);
        [DllImport("coredll.dll", EntryPoint = "SetWindowLongW")]
        private static extern int SetWindowLong(IntPtr window, int index, int value);

        public static void Center(Button button)
        {
            if (Environment.OSVersion.Platform != PlatformID.WinCE) return;
            try
            {
                PropertyInfo handle = typeof(Control).GetProperty("Handle");
                if (handle == null) return;
                IntPtr window = (IntPtr)handle.GetValue(button, null);
                // BS_CENTER | BS_VCENTER, preserving unrelated native styles.
                int style = GetWindowLong(window, -16);
                int centered = (style & ~0xF00) | 0xF00;
                if (style != centered) SetWindowLong(window, -16, centered);
                button.Invalidate();
            }
            catch { } // Keep native defaults on devices without this API.
        }
    }
}
