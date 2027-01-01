using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Threading;
using System;
using System.Drawing;
using System.Threading;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Oscilloscope", 11)]
    public sealed class OscilloscopeControl : Panel, IDiagnosticTest

    {
        // ------------------------------------------------------------
        // Layout and timing
        // ------------------------------------------------------------

        private const int HeaderHeight = 84;
        private const int PlotTop = 132;
        private const int PlotBottomMargin = 16;

        private const int FrameIntervalMilliseconds = 100;
        private const int SampleStep = 3;

        private const double TwoPi = 6.283185307179586;
        private const double FourPi = 12.566370614359172;

        // ------------------------------------------------------------
        // Signal colours
        // ------------------------------------------------------------

        private static readonly Color[] SignalColors = new Color[]
        {
            Color.Lime,
            Color.Yellow,
            Color.Cyan
        };

        // ------------------------------------------------------------
        // Dimensions
        // ------------------------------------------------------------

        private readonly int _screenLeft;
        private readonly int _panelWidth;
        private readonly int _panelHeight;

        // ------------------------------------------------------------
        // Cached drawing resources
        // ------------------------------------------------------------

        private readonly SolidColorBrush _backgroundBrush =
            new SolidColorBrush(Color.Black);

        private readonly Pen _backgroundPen =
            new Pen(Color.Black);

        private readonly SolidColorBrush _plotBrush =
            new SolidColorBrush(Color.FromArgb(4, 12, 10));

        private readonly Pen _gridPen =
            new Pen(Color.FromArgb(36, 72, 56));

        private readonly Pen _axisPen =
            new Pen(Color.FromArgb(96, 128, 112));

        private readonly Pen[] _signalPens = new Pen[]
        {
            new Pen(Color.Lime, 2),
            new Pen(Color.Yellow, 2),
            new Pen(Color.Cyan, 2)
        };

        // ------------------------------------------------------------
        // Animation state
        // ------------------------------------------------------------

        private Timer _frameTimer;

        private bool _isRunning;
        private bool _frameQueued;

        private double _phase;

        // ------------------------------------------------------------
        // Construction
        // ------------------------------------------------------------

        public OscilloscopeControl(
            int screenLeft,
            int panelWidth,
            int panelHeight)
        {
            _screenLeft = screenLeft;
            _panelWidth = panelWidth;
            _panelHeight = panelHeight;

            Width = panelWidth;
            Height = panelHeight;

            Visibility = Visibility.Collapsed;
        }

        // ------------------------------------------------------------
        // Start / Stop
        // ------------------------------------------------------------

        public void Start()
        {
            if (_isRunning)
            {
                return;
            }

            _phase = 0;
            _frameQueued = false;
            _isRunning = true;

            Visibility = Visibility.Visible;
            Invalidate();

            _frameTimer = new Timer(
                OnFrameTimer,
                null,
                FrameIntervalMilliseconds,
                FrameIntervalMilliseconds);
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

        // ------------------------------------------------------------
        // Layout
        // ------------------------------------------------------------

        protected override void MeasureOverride(
            int availableWidth,
            int availableHeight,
            out int desiredWidth,
            out int desiredHeight)
        {
            desiredWidth = _panelWidth;
            desiredHeight = _panelHeight;
        }

        protected override void ArrangeOverride(
            int arrangeWidth,
            int arrangeHeight)
        {
        }

        // ------------------------------------------------------------
        // Rendering
        // ------------------------------------------------------------

        public override void OnRender(DrawingContext dc)
        {
            // Clear the panel.
            dc.DrawRectangle(
                _backgroundBrush,
                _backgroundPen,
                0,
                0,
                _panelWidth,
                _panelHeight);

            // Header.
            DiagnosticSample.DrawHeader(
                dc.Bitmap,
                _screenLeft,
                _panelWidth,
                "13 - OSCILLOSCOPE",
                "Simulated input signals",
                "Sine / square / mixed");

            dc.Bitmap.DrawText(
                "LIVE  |  10 samples/sec",
                Program.SmallFont,
                Color.Cyan,
                _screenLeft + 8,
                HeaderHeight + 4);

            int plotBottom =
                _panelHeight - PlotBottomMargin;

            int plotHeight =
                plotBottom - PlotTop;

            int plotWidth =
                _panelWidth - 24;

            int plotLeft = 12;

            if (plotHeight <= 0 || plotWidth <= 1)
            {
                return;
            }

            // Plot background.
            dc.DrawRectangle(
                _plotBrush,
                _axisPen,
                plotLeft,
                PlotTop,
                plotWidth,
                plotHeight);

            // Grid.
            DrawGrid(
                dc,
                plotLeft,
                PlotTop,
                plotWidth,
                plotHeight);

            // Signals.
            for (int signal = 0;
                 signal < SignalColors.Length;
                 signal++)
            {
                DrawSignal(
                    dc,
                    signal,
                    plotLeft,
                    PlotTop,
                    plotWidth,
                    plotHeight);
            }

            // Legend.
            dc.Bitmap.DrawText(
                "Sine",
                Program.SmallFont,
                SignalColors[0],
                _screenLeft + 14,
                HeaderHeight + 25);

            dc.Bitmap.DrawText(
                "Square",
                Program.SmallFont,
                SignalColors[1],
                _screenLeft + 62,
                HeaderHeight + 25);

            dc.Bitmap.DrawText(
                "Mixed",
                Program.SmallFont,
                SignalColors[2],
                _screenLeft + 120,
                HeaderHeight + 25);
        }

        // ------------------------------------------------------------
        // Timer
        // ------------------------------------------------------------

        private void OnFrameTimer(object state)
        {
            if (_isRunning && !_frameQueued)
            {
                _frameQueued = true;

                Dispatcher.BeginInvoke(
                    new DispatcherOperationCallback(RenderFrame),
                    null);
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

            if (_phase >= TwoPi)
            {
                _phase -= TwoPi;
            }

            Invalidate();

            return null;
        }

        // ------------------------------------------------------------
        // Grid
        // ------------------------------------------------------------

        private void DrawGrid(
            DrawingContext dc,
            int left,
            int top,
            int width,
            int height)
        {
            int right = left + width;
            int bottom = top + height;

            for (int row = 1; row < 8; row++)
            {
                int y = top + row * height / 8;

                dc.DrawLine(
                    row == 4 ? _axisPen : _gridPen,
                    left,
                    y,
                    right,
                    y);
            }

            for (int column = 1; column < 10; column++)
            {
                int x = left + column * width / 10;

                dc.DrawLine(
                    _gridPen,
                    x,
                    top,
                    x,
                    bottom);
            }
        }

        // ------------------------------------------------------------
        // Signal drawing
        // ------------------------------------------------------------

        private void DrawSignal(
            DrawingContext dc,
            int signal,
            int left,
            int top,
            int width,
            int height)
        {
            int centerY =
                top + height / 2;

            int amplitude =
                height * 42 / 100;

            // Calculate once per signal.
            double radiansPerPixel =
                FourPi / width;

            int previousX = left;

            int previousY =
                centerY -
                (int)(GetSignalValue(signal, 0) * amplitude);

            for (int pixel = SampleStep;
                 pixel <= width;
                 pixel += SampleStep)
            {
                double position =
                    pixel * radiansPerPixel;

                int x = left + pixel;

                int y =
                    centerY -
                    (int)(GetSignalValue(
                        signal,
                        position) * amplitude);

                dc.DrawLine(
                    _signalPens[signal],
                    previousX,
                    previousY,
                    x,
                    y);

                previousX = x;
                previousY = y;
            }

            // Complete the final segment if the width
            // is not divisible by SampleStep.
            if (previousX < left + width)
            {
                int finalY =
                    centerY -
                    (int)(GetSignalValue(
                        signal,
                        FourPi) * amplitude);

                dc.DrawLine(
                    _signalPens[signal],
                    previousX,
                    previousY,
                    left + width,
                    finalY);
            }
        }

        // ------------------------------------------------------------
        // Signal generation
        // ------------------------------------------------------------

        private double GetSignalValue(
            int signal,
            double position)
        {
            double angle =
                position + _phase;

            switch (signal)
            {
                case 0:
                    return Math.Sin(angle) * 0.85;

                case 1:
                    return Math.Sin(angle * 0.5) >= 0
                        ? 0.65
                        : -0.65;

                default:
                    return
                        Math.Sin(angle * 1.5) * 0.35 +
                        Math.Sin(angle * 4.0) * 0.2 +
                        Math.Sin(angle * 13.0) * 0.08;
            }
        }
    }
}