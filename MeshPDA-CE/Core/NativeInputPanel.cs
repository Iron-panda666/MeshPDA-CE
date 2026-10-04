using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace MeshPDACE.Core
{
    // Native SIP avoids an extra device-only managed assembly in the PC preview.
    internal static class NativeInputPanel
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRect { public int Left, Top, Right, Bottom; }
        [StructLayout(LayoutKind.Sequential)]
        private struct SipInfo
        {
            public uint Size, Flags;
            public NativeRect Desktop, Panel;
            public uint DataSize;
            public IntPtr Data;
        }
        [DllImport("coredll.dll")]
        private static extern bool SipShowIM(uint flags);
        [DllImport("coredll.dll")]
        private static extern bool SipGetInfo(ref SipInfo info);

        public static bool TryShow(bool visible)
        {
            if (Environment.OSVersion.Platform != PlatformID.WinCE) return false;
            try { return SipShowIM(visible ? 1U : 0U); }
            catch (DllNotFoundException) { return false; }
            catch (EntryPointNotFoundException) { return false; }
        }

        public static bool TryGetVisibleDesktop(out bool visible, out Rectangle desktop)
        {
            visible = false;
            desktop = Rectangle.Empty;
            if (Environment.OSVersion.Platform != PlatformID.WinCE) return false;
            try
            {
                SipInfo info = new SipInfo();
                info.Size = (uint)Marshal.SizeOf(typeof(SipInfo));
                if (!SipGetInfo(ref info)) return false;
                visible = (info.Flags & 1U) != 0;
                desktop = new Rectangle(info.Desktop.Left, info.Desktop.Top,
                    Math.Max(0, info.Desktop.Right - info.Desktop.Left),
                    Math.Max(0, info.Desktop.Bottom - info.Desktop.Top));
                return desktop.Width > 0 && desktop.Height > 0;
            }
            catch (DllNotFoundException) { return false; }
            catch (EntryPointNotFoundException) { return false; }
        }
    }
}
