using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using System.Drawing;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Opacity", 1)]
    public sealed class OpacityTest : Canvas, IDiagnosticTest
    {
        private readonly int _screenLeft;
        private readonly int _panelWidth;
        private readonly int _panelHeight;

        private bool _isActive;

        public OpacityTest(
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

        public void Start()
        {
            _isActive = true;
            Visibility = Visibility.Visible;
            Invalidate();
        }

        public void Stop()
        {
            _isActive = false;
            Visibility = Visibility.Collapsed;
        }

        public override void OnRender(DrawingContext dc)
        {
            if (!_isActive)
                return;

            dc.DrawRectangle(
                new SolidColorBrush(Color.Black),
                new Pen(Color.Black),
                0,
                0,
                _panelWidth,
                _panelHeight);

            DrawOpacitySamples.Render(
                dc,
                _screenLeft,
                _panelWidth);
        }
    }
}
