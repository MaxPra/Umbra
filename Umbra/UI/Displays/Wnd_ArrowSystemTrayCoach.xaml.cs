using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;

namespace Umbra.UI.Displays
{
    public partial class Wnd_ArrowSystemTrayCoach : Window
    {
        public Wnd_ArrowSystemTrayCoach()
        {
            InitializeComponent();
            BtnOk.Click += (_, __) => Close();
            Loaded += (_, __) => PositionNearSystemTray();
        }

        [DllImport("shell32.dll")] private static extern uint SHAppBarMessage(uint dwMessage, ref APPBARDATA pData);
        private const uint ABM_GETTASKBARPOS = 0x00000005;
        private enum ABE : uint { Left = 0, Top = 1, Right = 2, Bottom = 3 }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        private struct APPBARDATA
        {
            public uint cbSize;
            public IntPtr hWnd;
            public uint uCallbackMessage;
            public ABE uEdge;
            public RECT rc;
            public int lParam;
        }

        private (Rect taskbarDip, ABE edge) GetTaskbarRectDip()
        {
            var abd = new APPBARDATA { cbSize = (uint)Marshal.SizeOf<APPBARDATA>() };
            SHAppBarMessage(ABM_GETTASKBARPOS, ref abd);
            var dpi = VisualTreeHelper.GetDpi(this);
            double ToDip(int px, double scale) => px / scale;
            var rectDip = new Rect(
                ToDip(abd.rc.Left, dpi.DpiScaleX),
                ToDip(abd.rc.Top, dpi.DpiScaleY),
                ToDip(abd.rc.Right - abd.rc.Left, dpi.DpiScaleX),
                ToDip(abd.rc.Bottom - abd.rc.Top, dpi.DpiScaleY)
            );
            return (rectDip, abd.uEdge);
        }

        private void PositionNearSystemTray()
        {
            var (tb, edge) = GetTaskbarRectDip();
            const double margin = 16;
            const double sidePad = 24;
            double x = tb.Right - Width - sidePad;
            double y = tb.Top - Height - margin;
            SetTail(bottom: true, rightSide: true);

            switch (edge)
            {
                case ABE.Bottom:
                    x = tb.Right - Width - sidePad;
                    y = tb.Top - Height - margin;
                    SetTail(true, true);
                    break;
                case ABE.Top:
                    x = tb.Right - Width - sidePad;
                    y = tb.Bottom + margin;
                    SetTail(false, true);
                    break;
                case ABE.Left:
                    x = tb.Right + margin;
                    y = tb.Bottom - Height - sidePad;
                    SetTailLeft();
                    break;
                case ABE.Right:
                    x = tb.Left - Width - margin;
                    y = tb.Bottom - Height - sidePad;
                    SetTailRight();
                    break;
            }

            var wa = SystemParameters.WorkArea;
            x = Math.Max(wa.Left + 8, Math.Min(x, wa.Right - Width - 8));
            y = Math.Max(wa.Top + 8, Math.Min(y, wa.Bottom - Height - 8));

            Left = x;
            Top = y;
        }

        private void SetTail(bool bottom, bool rightSide)
        {
            Tail.HorizontalAlignment = rightSide ? HorizontalAlignment.Right : HorizontalAlignment.Left;
            Tail.VerticalAlignment = bottom ? VerticalAlignment.Bottom : VerticalAlignment.Top;
            if (Tail.RenderTransform is RotateTransform rt)
                rt.Angle = bottom ? 0 : 180;
        }

        private void SetTailLeft()
        {
            Tail.HorizontalAlignment = HorizontalAlignment.Left;
            Tail.VerticalAlignment = VerticalAlignment.Bottom;
            if (Tail.RenderTransform is RotateTransform rt)
                rt.Angle = -90;
        }

        private void SetTailRight()
        {
            Tail.HorizontalAlignment = HorizontalAlignment.Right;
            Tail.VerticalAlignment = VerticalAlignment.Bottom;
            if (Tail.RenderTransform is RotateTransform rt)
                rt.Angle = 90;
        }
    }
}
