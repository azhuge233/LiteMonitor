using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace LiteMonitor.src.UI.Helpers
{
    /// <summary>
    /// 显示环境（DPI / 分辨率）变化的检测与统一重算入口。
    /// 窗体 DC 与 DeviceDpi 在切换后不刷新，因此 DPI 一律以 GetDpiForWindow 为准。
    /// </summary>
    public static class DpiAdaptor
    {
        // 每个窗口各记一份状态：主面板与任务栏的签名不同，共用一份会互相抵消。
        private static readonly Dictionary<IntPtr, string> _lastSignature = new();
        private static readonly Dictionary<IntPtr, string> _pendingSignature = new();
        private static readonly Dictionary<IntPtr, int> _pendingHits = new();

        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr hwnd);

        /// <summary>窗口当前 DPI 对应的缩放系数；取不到时按所在屏，再不行按主屏，不假定 96。</summary>
        public static float CurrentDpiScale(Control? anchor)
        {
            try
            {
                if (anchor != null)
                {
                    // 构造期句柄可能尚未创建，先取一次 Handle 确保它已就绪；
                    // 否则会落到后面的兜底，使面板宽度与字体取自不同 DPI。
                    IntPtr handle = anchor.Handle;

                    if (handle != IntPtr.Zero)
                    {
                        uint dpi = GetDpiForWindow(handle);
                        if (dpi >= 96) return dpi / 96f;
                    }
                }
            }
            catch { }

            try
            {
                if (anchor != null && anchor.DeviceDpi >= 96) return anchor.DeviceDpi / 96f;
            }
            catch { }

            try
            {
                using var dc = Graphics.FromHwnd(IntPtr.Zero);
                if (dc.DpiX >= 96f) return dc.DpiX / 96f;
            }
            catch { }

            return 1.0f;
        }

        /// <summary>当前环境的可比签名：窗口 DPI 与所在屏边界。</summary>
        public static string CurrentSignature(Control? anchor)
        {
            int dpi = 96;
            Rectangle bounds = Rectangle.Empty;

            try
            {
                if (anchor != null && anchor.IsHandleCreated)
                {
                    uint d = GetDpiForWindow(anchor.Handle);
                    if (d >= 96) dpi = (int)d;
                }
            }
            catch { }

            try
            {
                Screen? screen = (anchor != null && anchor.IsHandleCreated)
                    ? Screen.FromControl(anchor)
                    : Screen.PrimaryScreen;

                if (screen != null) bounds = screen.Bounds;
            }
            catch { }

            return $"{dpi}_{bounds.Width}x{bounds.Height}";
        }

        /// <summary>
        /// 签名连续两次一致才算真正变化，避免显示器切换瞬间的过渡读数引起反复重算。
        /// 首次调用只记录基准。
        /// </summary>
        public static bool HasChanged(Control? anchor)
        {
            IntPtr key = KeyOf(anchor);

            // 句柄尚未就绪时不记账：否则主面板与任务栏会共用同一个键，互相抵消
            if (key == IntPtr.Zero) return false;

            string signature = CurrentSignature(anchor);

            if (!_lastSignature.TryGetValue(key, out var last) || string.IsNullOrEmpty(last))
            {
                _lastSignature[key] = signature;
                _pendingSignature[key] = signature;
                _pendingHits[key] = 0;
                return false;
            }

            if (signature == last)
            {
                _pendingHits[key] = 0;
                return false;
            }

            if (!_pendingSignature.TryGetValue(key, out var pending) || signature != pending)
            {
                _pendingSignature[key] = signature;
                _pendingHits[key] = 1;
                return false;
            }

            int hits = (_pendingHits.TryGetValue(key, out var h) ? h : 0) + 1;
            _pendingHits[key] = hits;
            if (hits < 2) return false;

            _lastSignature[key] = signature;
            _pendingHits[key] = 0;
            return true;
        }

        private static IntPtr KeyOf(Control? anchor)
        {
            try { return (anchor != null && anchor.IsHandleCreated) ? anchor.Handle : IntPtr.Zero; }
            catch { return IntPtr.Zero; }
        }

        /// <summary>把签名基准同步为当前值，避免另一侧重复触发。</summary>
        public static void Sync(Control? anchor)
        {
            IntPtr key = KeyOf(anchor);
            if (key == IntPtr.Zero) return;

            string signature = CurrentSignature(anchor);
            _lastSignature[key] = signature;
            _pendingSignature[key] = signature;
            _pendingHits[key] = 0;
        }
    }
}
