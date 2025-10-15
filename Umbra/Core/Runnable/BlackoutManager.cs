using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using WF = System.Windows.Forms;

namespace Core.Runnable
{
    public sealed class BlackoutManager : IDisposable
    {
        private readonly List<OverlayWindow> _overlays = new();
        private bool _isActive;
        private bool _useNoise;
        private Dispatcher Dispatcher => Application.Current?.Dispatcher ?? Dispatcher.CurrentDispatcher;

        /// <summary>
        /// Toggle blackout across all monitors. If <paramref name="useNoise"/> is true, uses animated dark-noise.
        /// </summary>
        public void ToggleBlackoutMonitors(bool useNoise = false)
        {
            if (_isActive) DisableBlackout();
            else EnableBlackout(useNoise);
        }

        /// <summary>Turn blackout on for all monitors. TopMost windows, always above everything.</summary>
        public void EnableBlackout(bool useNoise = false)
        {
            _useNoise = useNoise;
            Dispatcher.Invoke(() =>
            {
                if (_isActive) return;

                // Hide cursor globally (robust ShowCursor loop)
                CursorUtil.HideCursorGlobally();

                foreach (var scr in WF.Screen.AllScreens)
                {
                    var wnd = new OverlayWindow(scr, _useNoise);
                    _overlays.Add(wnd);
                    wnd.Show();
                    wnd.ActivateTopMost();
                }
                _isActive = true;
            });
        }

        /// <summary>Turn blackout off and dispose overlays.</summary>
        public void DisableBlackout()
        {
            Dispatcher.Invoke(() =>
            {
                foreach (var w in _overlays) w.SafeClose();
                _overlays.Clear();

                // Restore cursor globally
                CursorUtil.ShowCursorGlobally();

                _isActive = false;
            });
        }

        /// <summary>Whether blackout is currently active.</summary>
        public bool IsBlackoutActive => _isActive;

        public void Dispose() => DisableBlackout();

        // ======== Internal Overlay Window ========
        private sealed class OverlayWindow : Window
        {
            // Noise parameters (keep very dark!)
            private const int NOISE_SIZE = 512;           // tile size
            private const byte MIN_V = 5;                 // min RGB
            private const byte MAX_V = 12;                // max RGB
            private const double DRIFT_PER_TICK = 0.02;   // px per tick @ ~60fps ≈ 1.25 px/s

            private readonly bool _noise;
            private readonly DispatcherTimer? _animTimer;
            private readonly DispatcherTimer? _reseedTimer;
            private ImageBrush? _noiseBrush;
            private double _offX, _offY;

            public OverlayWindow(WF.Screen screen, bool noise)
            {
                _noise = noise;

                WindowStyle = WindowStyle.None;
                ResizeMode = ResizeMode.NoResize;
                ShowInTaskbar = false;
                Topmost = true;
                WindowStartupLocation = WindowStartupLocation.Manual;

                Left = screen.Bounds.Left;
                Top = screen.Bounds.Top;
                Width = screen.Bounds.Width;
                Height = screen.Bounds.Height;

                // Cover everything including taskbar; keep opaque for perf
                AllowsTransparency = false;
                Background = Brushes.Black;

                // Fallback: hide cursor whenever it's over this window
                Cursor = System.Windows.Input.Cursors.None;

                if (_noise)
                {
                    _noiseBrush = new ImageBrush(CreateNoiseBitmap())
                    {
                        TileMode = TileMode.Tile,
                        ViewportUnits = BrushMappingMode.Absolute,
                        Viewport = new Rect(0, 0, NOISE_SIZE, NOISE_SIZE),
                        Stretch = Stretch.None,
                        AlignmentX = AlignmentX.Left,
                        AlignmentY = AlignmentY.Top,
                        Opacity = 1.0
                    };

                    var rect = new System.Windows.Shapes.Rectangle
                    {
                        HorizontalAlignment = HorizontalAlignment.Stretch,
                        VerticalAlignment = VerticalAlignment.Stretch,
                        Fill = _noiseBrush
                    };

                    Content = new Grid { Background = Brushes.Black, Children = { rect } };

                    _animTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
                    _animTimer.Tick += (_, __) => Animate();
                    _animTimer.Start();

                    _reseedTimer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(10) };
                    _reseedTimer.Tick += (_, __) =>
                    {
                        if (_noiseBrush != null) _noiseBrush.ImageSource = CreateNoiseBitmap();
                    };
                    _reseedTimer.Start();
                }
                else
                {
                    Content = new Grid { Background = Brushes.Black };
                }

                PreviewKeyDown += (s, e) =>
                {
                    if (e.Key == System.Windows.Input.Key.Escape) SafeClose();
                };
            }

            public void ActivateTopMost()
            {
                Topmost = true;
                Activate();
            }

            public void SafeClose()
            {
                try
                {
                    _animTimer?.Stop();
                    _reseedTimer?.Stop();
                    Close();
                }
                catch { /* ignore */ }
            }

            private void Animate()
            {
                if (_noiseBrush == null) return;
                _offX = (_offX + DRIFT_PER_TICK) % NOISE_SIZE;
                _offY = (_offY + DRIFT_PER_TICK) % NOISE_SIZE;
                _noiseBrush.Viewport = new Rect(_offX, _offY, NOISE_SIZE, NOISE_SIZE);
            }

            private static BitmapSource CreateNoiseBitmap()
            {
                int w = NOISE_SIZE, h = NOISE_SIZE;
                int stride = w * 4;
                var buffer = new byte[h * stride];
                var rnd = new Random();

                for (int y = 0; y < h; y++)
                {
                    int rowStart = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        byte v = (byte)rnd.Next(MIN_V, MAX_V + 1);
                        int i = rowStart + x * 4;
                        buffer[i + 0] = v;   // B
                        buffer[i + 1] = v;   // G
                        buffer[i + 2] = v;   // R
                        buffer[i + 3] = 255; // A
                    }
                }

                var bmp = BitmapSource.Create(
                    w, h, 96, 96, PixelFormats.Bgra32, null, buffer, stride);
                bmp.Freeze();
                return bmp;
            }
        }

        // ======== Global Cursor Utility ========
        private static class CursorUtil
        {
            [DllImport("user32.dll")]
            private static extern int ShowCursor(bool bShow);

            // Win32 keeps an internal display counter; hide by decrementing to negative,
            // show by incrementing to >=0. We loop defensively to reach the desired state.
            public static void HideCursorGlobally()
            {
                try
                {
                    // Repeatedly call until return value < 0 (hidden)
                    for (int i = 0; i < 32; i++)
                    {
                        int v = ShowCursor(false);
                        if (v < 0) break;
                    }
                }
                catch { /* ignore */ }
            }

            public static void ShowCursorGlobally()
            {
                try
                {
                    // Repeatedly call until return value >= 0 (visible)
                    for (int i = 0; i < 32; i++)
                    {
                        int v = ShowCursor(true);
                        if (v >= 0) break;
                    }
                }
                catch { /* ignore */ }
            }
        }
    }
}
