using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using System;
using System.Drawing;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Polygons", 5)]
    public sealed class PolygonPanel : Canvas, IDiagnosticTest
    {
        private const int PolygonCount = 12;
        private const int FirstSideCount = 3;
        private const int ColumnCount = 3;
        private static readonly int[] TriangleVertices = new int[] { 0, -100, 87, 50, -87, 50 };
        private static readonly int[] SquareVertices = new int[] { 0, -100, 100, 0, 0, 100, -100, 0 };
        private static readonly int[] PentagonVertices = new int[] { 0, -100, 95, -31, 59, 81, -59, 81, -95, -31 };
        private static readonly int[] HexagonVertices = new int[] { 0, -100, 87, -50, 87, 50, 0, 100, -87, 50, -87, -50 };
        private static readonly int[] HeptagonVertices = new int[] { 0, -100, 78, -62, 97, 22, 43, 90, -43, 90, -97, 22, -78, -62 };
        private static readonly int[] OctagonVertices = new int[] { 38, -92, 92, -38, 92, 38, 38, 92, -38, 92, -92, 38, -92, -38, -38, -92 };
        private readonly int _screenLeft;
        private readonly int _panelWidth;
        private readonly int _panelHeight;

        public PolygonPanel(int screenLeft, int panelWidth, int panelHeight)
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
            Visibility = Visibility.Visible;
            Invalidate();
        }

        public void Stop()
        {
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
            dc.Bitmap.FillRectangle(_screenLeft, 0, _panelWidth, _panelHeight, Color.Black);
            DiagnosticSample.DrawHeader(dc.Bitmap, _screenLeft, _panelWidth, "7 - POLYGONS", "Polygon styles", "Line / fill + stroke");

            int sampleTop = 90;
            int sampleHeight = (_panelHeight - sampleTop) / 4;
            int cellWidth = _panelWidth / ColumnCount;

            for (int index = 0; index < PolygonCount; index++)
            {
                int style = index / 6;
                int sides = FirstSideCount + index % 6;
                int column = index % ColumnCount;
                int row = index / ColumnCount;
                int cellX = _screenLeft + column * cellWidth;
                int cellY = sampleTop + row * sampleHeight;
                int centerX = cellX + cellWidth / 2;
                int centerY = cellY + sampleHeight / 2 + 6;
                int radiusX = cellWidth / 2 - 8;
                int radiusY = sampleHeight / 2 - 9;
                int radius = radiusX < radiusY ? radiusX : radiusY;

                if (radius < 3)
                {
                    radius = 3;
                }

                string label = (style == 0 ? "Line " : "Fill ") + sides.ToString();
                dc.Bitmap.DrawText(label, Program.SmallFont, Color.White, cellX + 3, cellY + 1);
                DrawPolygon(dc, centerX, centerY, radius, sides, style != 0, index % 6);
            }
        }

        private void DrawPolygon(DrawingContext dc, int centerX, int centerY, int radius, int sides, bool filled, int colorIndex)
        {
            int[] vertices = GetVertices(sides);
            int[] points = new int[sides * 2];

            for (int vertex = 0; vertex < sides; vertex++)
            {
                points[vertex * 2] = centerX + vertices[vertex * 2] * radius / 100;
                points[vertex * 2 + 1] = centerY + vertices[vertex * 2 + 1] * radius / 100;
            }

            Color strokeColor = ColorForIndex(colorIndex);
            if (filled)
            {
                dc.DrawPolygon(new SolidColorBrush(FillColorForIndex(colorIndex)), new Pen(strokeColor, 2), points);
                return;
            }

            for (int vertex = 0; vertex < sides; vertex++)
            {
                int nextVertex = (vertex + 1) % sides;
                dc.Bitmap.DrawLine(strokeColor, 2,
                    points[vertex * 2], points[vertex * 2 + 1],
                    points[nextVertex * 2], points[nextVertex * 2 + 1]);
            }
        }

        private static int[] GetVertices(int sides)
        {
            switch (sides)
            {
                case 3:
                    return TriangleVertices;
                case 4:
                    return SquareVertices;
                case 5:
                    return PentagonVertices;
                case 6:
                    return HexagonVertices;
                case 7:
                    return HeptagonVertices;
                default:
                    return OctagonVertices;
            }
        }

        private static Color ColorForIndex(int index)
        {
            switch (index)
            {
                case 0:
                    return Color.Cyan;
                case 1:
                    return Color.Yellow;
                case 2:
                    return Color.Green;
                case 3:
                    return Color.Magenta;
                case 4:
                    return Color.Orange;
                default:
                    return Color.LightBlue;
            }
        }

        private static Color FillColorForIndex(int index)
        {
            switch (index)
            {
                case 0:
                    return Color.Red;
                case 1:
                    return Color.Blue;
                case 2:
                    return Color.Magenta;
                case 3:
                    return Color.Green;
                case 4:
                    return Color.Cyan;
                default:
                    return Color.Yellow;
            }
        }
    }
}
