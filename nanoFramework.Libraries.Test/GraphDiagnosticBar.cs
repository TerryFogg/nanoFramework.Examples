using System.Drawing;

using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.Visualisations;

namespace nanoFramework.Libraries.Test
{
    internal sealed class GraphDiagnosticBar : Panel
    {
        private readonly LineGraph _graph;
        private readonly Font _font;

        private readonly SolidColorBrush _background =
            new SolidColorBrush(Color.FromArgb(25, 25, 30));

        private readonly Pen _border =
            new Pen(Color.DarkGray, 1);

        public GraphDiagnosticBar(
            LineGraph graph,
            int width,
            int height,
            Font font)
        {
            _graph = graph;
            _font = font;

            Width = width;
            Height = height;
        }

        public override void OnRender(DrawingContext dc)
        {
            dc.DrawRectangle(
                _background,
                _border,
                0,
                0,
                Width,
                Height);

            if (_font == null)
            {
                return;
            }

            string mode = _graph.IsPaused
                ? "PAUSED"
                : "LIVE";

            string text =
                mode +
                "  Count:" + _graph.DiagnosticBufferCount +
                "  Start:" + _graph.DiagnosticFirstIndex +
                "  End:" + _graph.DiagnosticLastIndex;

            dc.DrawText(
                text,
                _font,
                _graph.IsPaused ? Color.Orange : Color.Lime,
                10,
                (Height - _font.Height) / 2);
        }

        public void Update()
        {
            Invalidate();
        }
    }
}