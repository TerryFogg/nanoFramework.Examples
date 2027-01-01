using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Threading;
using System;
using System.Diagnostics;
using System.Drawing;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Radial Gradients", 20)]
    public sealed class RadialGradientBloomPanel : Canvas, IDiagnosticTest
    {
        private const int MaximumRadius = 400;
        private const int GrowthPerFrame = 5;
        private const int SampleInterval = 50;
        private const int SampleCount = 8;

        private readonly int _screenLeft;
        private readonly int _panelWidth;
        private readonly int _panelHeight;
        private readonly int[] _fpsTenths = new int[SampleCount];
        private readonly nanoFramework.Visualisations.GraphFonts _fonts =
            new nanoFramework.Visualisations.GraphFonts();

        private bool _isAnimating;
        private bool _frameQueued;
        private bool _completed;
        private int _radius;
        private string _csv = "";


        private const int DemoGradientCount = 4;
        private const int DemoMaximumRadius = 120;

        private int _colorFrame;

        private static readonly Color[] GradientColors =
        {
    Color.Red,
    Color.Orange,
    Color.Yellow,
    Color.Lime,
    Color.Cyan,
    Color.Blue,
    Color.Magenta,
    Color.White
};


        public RadialGradientBloomPanel(
            int screenLeft, int panelWidth, int panelHeight)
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
            if (_isAnimating)
            {
                return;
            }

            _radius = 0;
            _colorFrame = 0;

            _completed = false;
            _isAnimating = true;

            Visibility = Visibility.Visible;

            Invalidate();
        }

        public void Stop()
        {
            _isAnimating = false;
            _completed = false;
            Visibility = Visibility.Collapsed;
        }

        protected override void MeasureOverride(
            int availableWidth, int availableHeight,
            out int desiredWidth, out int desiredHeight)
        {
            desiredWidth = _panelWidth;
            desiredHeight = _panelHeight;
        }

        protected override void ArrangeOverride(
            int arrangeWidth, int arrangeHeight)
        {
        }

        public override void OnRender(DrawingContext dc)
        {
            if (!_isAnimating)
            {
                return;
            }

            // --------------------------------------------------------
            // Clear the drawing area.
            // --------------------------------------------------------

            dc.DrawRectangle(
                new SolidColorBrush(Color.Black),
                null,
                0,
                0,
                _panelWidth,
                _panelHeight);

            // --------------------------------------------------------
            // Draw four expanding radial gradients.
            // --------------------------------------------------------

            for (int i = 0; i < DemoGradientCount; i++)
            {
                // Position gradients in a 2 x 2 arrangement.
                int column = i % 2;
                int row = i / 2;

                int cx =
                    (column * 2 + 1) * _panelWidth / 4;

                int cy =
                    (row * 2 + 1) * _panelHeight / 4;

                // Stagger the expansion of each gradient.
                int phaseOffset = i * 25;

                int radius =
                    (_radius + phaseOffset) %
                    DemoMaximumRadius;

                if (radius < 5)
                {
                    radius = 5;
                }

                // ----------------------------------------------------
                // Select changing colours.
                // ----------------------------------------------------

                int centerIndex =
                    (_colorFrame / 4 + i) %
                    GradientColors.Length;

                int edgeIndex =
                    (centerIndex + 3) %
                    GradientColors.Length;

                Color centerColor =
                    GradientColors[centerIndex];

                Color edgeColor =
                    GradientColors[edgeIndex];

                // ----------------------------------------------------
                // Draw the radial gradient.
                // ----------------------------------------------------

                dc.Bitmap.DrawRadialGradientEllipse(
                    Color.Black,
                    0,
                    _screenLeft + cx,
                    cy,
                    radius,
                    radius,
                    centerColor,
                    edgeColor,
                    0,
                    0,
                    Bitmap.OpacityOpaque);
            }

            // --------------------------------------------------------
            // Queue the next animation update.
            // --------------------------------------------------------

            if (!_frameQueued && _isAnimating)
            {
                _frameQueued = true;

                Dispatcher.BeginInvoke(
                    new DispatcherOperationCallback(
                        AdvanceFrame),
                    null);
            }
        }

        private object AdvanceFrame(object state)
        {
            _frameQueued = false;

            if (!_isAnimating)
            {
                return null;
            }

            // Expand the gradients.
            _radius += GrowthPerFrame;

            if (_radius >= DemoMaximumRadius)
            {
                _radius = 0;
            }

            // Advance the colour sequence.
            _colorFrame++;

            if (_colorFrame >=
                GradientColors.Length * 4)
            {
                _colorFrame = 0;
            }

            // Request the next frame.
            Invalidate();

            return null;
        }


        private void CompleteBenchmark()
        {
            if (_completed)
            {
                return;
            }

            // Stop animation before doing anything else.
            _isAnimating = false;
            _completed = true;
            _frameQueued = false;

            _csv = "";

            for (int i = 0; i < SampleCount; i++)
            {
                if (i > 0)
                {
                    _csv += ",";
                }

                int whole = _fpsTenths[i] / 10;
                int decimalPart = _fpsTenths[i] % 10;

                _csv += whole.ToString() +
                    "." + decimalPart.ToString();
            }

            Debug.WriteLine("Radius: 100,200,300,400,500,600,700,800");
            Debug.WriteLine("FPS: " + _csv);

            // Redraw once to show the completed results.
            Invalidate();
        }
        private void DrawResults(DrawingContext dc)
        {
            if (_fonts.AxisValues == null)
            {
                return;
            }
            dc.DrawText("Radial gradient benchmark complete",
                _fonts.AxisValues, Color.White, 8, 10);
            dc.DrawText("Radius: 100 to 800, step 100",
                _fonts.AxisValues, Color.White, 8, 30);
            dc.DrawText("FPS (CSV):", _fonts.AxisValues,
                Color.Yellow, 8, 50);
            // Wrap into two rows to fit smaller screens.
            string first = "";
            string second = "";
            for (int i = 0; i < SampleCount; i++)
            {
                string value = (_fpsTenths[i] / 10).ToString() +
                    "." + (_fpsTenths[i] % 10).ToString();
                if (i < 4)
                {
                    if (i > 0) { first += ","; }
                    first += value;
                }
                else
                {
                    if (i > 4) { second += ","; }
                    second += value;
                }
            }
            dc.DrawText(first, _fonts.AxisValues,
                Color.Yellow, 8, 70);
            dc.DrawText(second, _fonts.AxisValues,
                Color.Yellow, 8, 90);
        }
    }
}
