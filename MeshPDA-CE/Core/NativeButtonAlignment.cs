using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MeshPDACE.Core
{
    public static class NativeButtonAlignment
    {
        private const int WindowStyleIndex = -16;
        private const int ButtonAlignmentMask = 0x0F00;
        private const int ButtonCentered = 0x0F00;

        [DllImport("coredll.dll", EntryPoint = "GetWindowLongW")]
        private static extern int GetWindowLong(IntPtr window, int index);
        [DllImport("coredll.dll", EntryPoint = "SetWindowLongW")]
        private static extern int SetWindowLong(IntPtr window, int index, int value);

        public static void Center(Button button)
        {
            if (button == null) return;
            if (Environment.OSVersion.Platform != PlatformID.WinCE) return;
            try
            {
                PropertyInfo handle = typeof(Control).GetProperty("Handle");
                if (handle == null) return;
                IntPtr window = (IntPtr)handle.GetValue(button, null);
                // BS_CENTER | BS_VCENTER, preserving unrelated native styles.
                int style = GetWindowLong(window, WindowStyleIndex);
                int centered = (style & ~ButtonAlignmentMask) | ButtonCentered;
                if (style != centered) SetWindowLong(window, WindowStyleIndex, centered);
                button.Invalidate();
            }
            catch { } // Keep native defaults on devices without this API.
        }

        public static void CenterAll(Control container)
        {
            if (container == null) return;
            Button button = container as Button;
            if (button != null) Center(button);
            foreach (Control child in container.Controls) CenterAll(child);
        }
    }
}
