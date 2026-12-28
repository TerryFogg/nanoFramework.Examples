using nanoFramework.Presentation.Media;
using System.Drawing;
using Terry;

namespace GraphicsDiagnostics
{
    internal static class DrawOpacitySamples
    {
        public static void Render(DrawingContext dc, int contentLeft, int contentWidth)
        {
            DiagnosticSample.DrawHeader(dc, contentLeft, contentWidth,
                "1 - OPACITY", "Alpha blend", "X and Y opacity: 0 to 256");

            int plotLeft = contentLeft + 42;
            int plotTop = 102;
            int availableWidth = contentWidth - 58;
            int availableHeight = dc.Bitmap.Height - plotTop - 34;
            int side = availableWidth < availableHeight ? availableWidth : availableHeight;
            if (side <= 0)
            {
                return;
            }

            plotLeft += (availableWidth - side) / 2;
            int backgroundCellCount = 8;
            for (int row = 0; row < backgroundCellCount; row++)
            {
                int y = plotTop + row * side / backgroundCellCount;
                int cellHeight = (row + 1) * side / backgroundCellCount - row * side / backgroundCellCount;
                for (int column = 0; column < backgroundCellCount; column++)
                {
                    int x = plotLeft + column * side / backgroundCellCount;
                    int cellWidth = (column + 1) * side / backgroundCellCount - column * side / backgroundCellCount;
                    Color background = (row + column) % 2 == 0 ? Color.FromArgb(80, 80, 80) : Color.FromArgb(28, 28, 28);
                    dc.Bitmap.FillRectangle(x, y, cellWidth, cellHeight, background);
                }
            }

            int cellCount = 17;
            for (int row = 0; row < cellCount; row++)
            {
                int y = plotTop + side - ((row + 1) * side / cellCount);
                int cellHeight = (row + 1) * side / cellCount - row * side / cellCount;
                int yValue = row * 16;
                for (int column = 0; column < cellCount; column++)
                {
                    int x = plotLeft + column * side / cellCount;
                    int cellWidth = (column + 1) * side / cellCount - column * side / cellCount;
                    int xValue = column * 16;
                    int opacity = (xValue + yValue) / 2;
                    dc.Bitmap.FillRectangle(x, y, cellWidth, cellHeight, Color.Blue, (ushort)opacity);
                }
            }

            dc.Bitmap.DrawRectangle(plotLeft, plotTop, side, side, 1, Color.White);
            for (int tick = 0; tick <= 4; tick++)
            {
                int value = tick * 64;
                int x = plotLeft + tick * side / 4;
                int y = plotTop + side - tick * side / 4;
                dc.Bitmap.DrawLine(Color.Gray, 1, x, plotTop + side, x, plotTop + side + 3);
                dc.Bitmap.DrawLine(Color.Gray, 1, plotLeft - 3, y, plotLeft, y);
                dc.Bitmap.DrawText(value.ToString(), Program.SmallFont, Color.White,
                    x - Program.SmallFont.CharWidth('0') * value.ToString().Length / 2, plotTop + side + 5);
                dc.Bitmap.DrawText(value.ToString(), Program.SmallFont, Color.White,
                    contentLeft + 4, y - Program.SmallFont.Height / 2);
            }
        }
    }
}
