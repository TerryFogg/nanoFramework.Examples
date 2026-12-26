using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using System;
using System.Drawing;
using Terry;

namespace GraphicsDiagnostics
{
    public sealed class PolygonPanel : Panel
    {
        private const int PolygonCount = 6;
        private const int FirstSideCount = 3;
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
            dc.Bitmap.DrawText("11 - POLYGONS", Program.TitleFont, Color.White, _screenLeft + 5, 5);
            dc.Bitmap.DrawText("Outline test: 3 to 8 sides", Program.SmallFont, Color.Yellow, _screenLeft + 5, 27);

            int sampleTop = 48;
            int sampleHeight = (_panelHeight - sampleTop) / 3;
            int cellWidth = _panelWidth / 2;

            for (int index = 0; index < PolygonCount; index++)
            {
                int sides = FirstSideCount + index;
                int column = index % 2;
                int row = index / 2;
                int cellX = _screenLeft + column * cellWidth;
                int cellY = sampleTop + row * sampleHeight;
                int centerX = cellX + cellWidth / 2;
                int centerY = cellY + sampleHeight / 2 + 10;
                int radiusX = cellWidth / 2 - 8;
                int radiusY = sampleHeight / 2 - 12;
                int radius = radiusX < radiusY ? radiusX : radiusY;

                if (radius < 4)
                {
                    radius = 4;
                }

                dc.Bitmap.DrawText(sides.ToString() + " sides", Program.SmallFont, Color.White, cellX + 4, cellY + 1);
                DrawPolygon(dc, centerX, centerY, radius, sides, ColorForIndex(index));
            }
        }

        private void DrawPolygon(DrawingContext dc, int centerX, int centerY, int radius, int sides, Color color)
        {
            int[] vertices = GetVertices(sides);

            for (int vertex = 0; vertex < sides; vertex++)
            {
                int nextVertex = (vertex + 1) % sides;
                int startX = centerX + vertices[vertex * 2] * radius / 100;
                int startY = centerY + vertices[vertex * 2 + 1] * radius / 100;
                int endX = centerX + vertices[nextVertex * 2] * radius / 100;
                int endY = centerY + vertices[nextVertex * 2 + 1] * radius / 100;
                dc.Bitmap.DrawLine(color, 2, startX, startY, endX, endY);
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
    }
}
