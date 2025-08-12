using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace HydroPostureAid.Services
{
    internal static class TaskbarFlasher
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct FLASHWINFO
        {
            public uint cbSize;
            public IntPtr hwnd;
            public uint dwFlags;
            public uint uCount;
            public uint dwTimeout;
        }

        private const uint FLASHW_TRAY = 0x00000002;
        private const uint FLASHW_TIMERNOFG = 0x0000000C;

        [DllImport("user32.dll")]
        private static extern bool FlashWindowEx(ref FLASHWINFO pwfi);

        public static void Flash(Window window, uint count = 5)
        {
            if (window == null) return;
            var hwnd = new WindowInteropHelper(window).Handle;
            var info = new FLASHWINFO
            {
                cbSize = (uint)Marshal.SizeOf(typeof(FLASHWINFO)),
                hwnd = hwnd,
                dwFlags = FLASHW_TRAY | FLASHW_TIMERNOFG,
                uCount = count,
                dwTimeout = 0
            };
            FlashWindowEx(ref info);
        }
    }
}
