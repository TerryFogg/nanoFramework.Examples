using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Threading;
using System;
using System.Drawing;
using System.Threading;
using Terry;

namespace GraphicsDiagnostics
{
    public sealed class OscilloscopeControl : Panel
    {
        private const int HeaderHeight = 84;
        private const int PlotTop = 132;
        private const int PlotBottomMargin = 16;
        private const int FrameIntervalMilliseconds = 100;

        private static readonly Color[] SignalColors = new Color[]
        {
            Color.Lime, Color.Yellow, Color.Cyan
        };

        private readonly int _screenLeft;
        private readonly int _panelWidth;
        private readonly int _panelHeight;
        private readonly Pen _gridPen = new Pen(Color.FromArgb(36, 72, 56));
        private readonly Pen _axisPen = new Pen(Color.FromArgb(96, 128, 112));
        private readonly Pen[] _signalPens = new Pen[]
        {
            new Pen(Color.Lime, 2), new Pen(Color.Yellow, 2), new Pen(Color.Cyan, 2)
        };
        private Timer _frameTimer;
        private bool _isRunning;
        private bool _frameQueued;
        private double _phase;

        public OscilloscopeControl(int screenLeft, int panelWidth, int panelHeight)
        {
            _screenLeft = screenLeft;
            _panelWidth = panelWidth;
            _panelHeight = panelHeight;
            Width = panelWidth;
            Height = panelHeight;
            Visibility = Visibility.Collapsed;
        }

        public void Start()
        {
            if (_isRunning)
            {
                return;
            }

            _phase = 0;
            _isRunning = true;
            Visibility = Visibility.Visible;
            Invalidate();
            _frameTimer = new Timer(OnFrameTimer, null, FrameIntervalMilliseconds, FrameIntervalMilliseconds);
        }

        public void Stop()
        {
            _isRunning = false;
            _frameQueued = false;
            if (_frameTimer != null)
            {
                _frameTimer.Dispose();
                _frameTimer = null;
            }

            Visibility = Visibility.Collapsed;
        }

        protected override void MeasureOverride(int availableWidth, int availableHeight, out int desiredWidth, out int desiredHeight)
        {
            desiredWidth = _panelWidth;
            desiredHeight = _panelHeight;
        }

        protected override void ArrangeOverride(int arrangeWidth, int arrangeHeight)
        {
        }

        public override void OnRender(DrawingContext dc)
        {
            dc.DrawRectangle(new SolidColorBrush(Color.Black), new Pen(Color.Black),
                0, 0, _panelWidth, _panelHeight);
            DiagnosticSample.DrawHeader(dc.Bitmap, _screenLeft, _panelWidth,
                "13 - OSCILLOSCOPE", "Simulated input signals", "Sine / square / mixed");
            dc.Bitmap.DrawText("LIVE  |  10 samples/sec", Program.SmallFont, Color.Cyan,
                _screenLeft + 8, HeaderHeight + 4);

            int plotBottom = _panelHeight - PlotBottomMargin;
            int plotHeight = plotBottom - PlotTop;
            int plotWidth = _panelWidth - 24;
            int plotLeft = 12;
            if (plotHeight <= 0 || plotWidth <= 1)
            {
                return;
            }

            dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(4, 12, 10)),
                new Pen(_axisPen.Color), plotLeft, PlotTop, plotWidth, plotHeight);
            DrawGrid(dc, plotLeft, PlotTop, plotWidth, plotHeight);

            for (int signal = 0; signal < SignalColors.Length; signal++)
            {
                DrawSignal(dc, signal, plotLeft, PlotTop, plotWidth, plotHeight);
            }

            dc.Bitmap.DrawText("Sine", Program.SmallFont, SignalColors[0], _screenLeft + 14, HeaderHeight + 25);
            dc.Bitmap.DrawText("Square", Program.SmallFont, SignalColors[1], _screenLeft + 62, HeaderHeight + 25);
            dc.Bitmap.DrawText("Mixed", Program.SmallFont, SignalColors[2], _screenLeft + 120, HeaderHeight + 25);
        }

        private void OnFrameTimer(object state)
        {
            if (_isRunning && !_frameQueued)
            {
                _frameQueued = true;
                Dispatcher.BeginInvoke(new DispatcherOperationCallback(RenderFrame), null);
            }
        }

        private object RenderFrame(object state)
        {
            _frameQueued = false;
            if (!_isRunning)
            {
                return null;
            }

            _phase += 0.2;
            if (_phase >= 6.283185307179586)
            {
                _phase -= 6.283185307179586;
            }

            Invalidate();
            return null;
        }

        private void DrawGrid(DrawingContext dc, int left, int top, int width, int height)
        {
            for (int row = 1; row < 8; row++)
            {
                int y = top + row * height / 8;
                dc.DrawLine(row == 4 ? _axisPen : _gridPen, left, y, left + width, y);
            }

            for (int column = 1; column < 10; column++)
            {
                int x = left + column * width / 10;
                dc.DrawLine(_gridPen, x, top, x, top + height);
            }
        }

        private void DrawSignal(DrawingContext dc, int signal, int left, int top, int width, int height)
        {
            int centerY = top + height / 2;
            int amplitude = height * 42 / 100;
            int previousX = left;
            int previousY = centerY - (int)(GetSignalValue(signal, 0) * amplitude);

            for (int pixel = 1; pixel <= width; pixel++)
            {
                double t = pixel * 6.283185307179586 * 2 / width;
                int x = left + pixel;
                int y = centerY - (int)(GetSignalValue(signal, t) * amplitude);
                dc.DrawLine(_signalPens[signal], previousX, previousY, x, y);
                previousX = x;
                previousY = y;
            }
        }

        private double GetSignalValue(int signal, double position)
        {
            double angle = position + _phase;
            switch (signal)
            {
                case 0:
                    return System.Math.Sin(angle) * 0.85;
                case 1:
                    return System.Math.Sin(angle * 0.5) >= 0 ? 0.65 : -0.65;
                default:
                    return System.Math.Sin(angle * 1.5) * 0.35 +
                        System.Math.Sin(angle * 4.0) * 0.2 +
                        System.Math.Sin(angle * 13.0) * 0.08;
            }
        }
    }
}
