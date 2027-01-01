using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using System.Drawing;

namespace nanoFramework.Diagnostics
{
    internal static class GradientPanel
    {
        private const int PaletteTop = 96;
        private const int PaletteBottomMargin = 18;
        private const int HueSegmentCount = 6;
        private const int ShadeRowCount = 12;
        private static readonly Color[] HueColors = new Color[]
        {
            Color.Red,
            Color.Yellow,
            Color.Green,
            Color.Cyan,
            Color.Blue,
            Color.Magenta,
            Color.Red
        };

        public static void Render(DrawingContext dc, int contentLeft, int contentWidth)
        {
            DiagnosticSample.DrawHeader(dc, contentLeft, contentWidth, "5 - GRADIENT", "Color picker palette", "Hue and shade range");

            int paletteWidth = contentWidth - 24;
            int paletteHeight = dc.Bitmap.Height - PaletteTop - PaletteBottomMargin;
            if (paletteWidth <= 0 || paletteHeight <= 0)
            {
                return;
            }

            int paletteX = contentLeft + (contentWidth - paletteWidth) / 2;
            int segmentWidth = paletteWidth / HueSegmentCount;
            int rowHeight = paletteHeight / ShadeRowCount;
            if (segmentWidth <= 0 || rowHeight <= 0)
            {
                return;
            }

            for (int row = 0; row < ShadeRowCount; row++)
            {
                int top = PaletteTop + row * rowHeight;
                int height = row == ShadeRowCount - 1 ? PaletteTop + paletteHeight - top : rowHeight;
                int brightness = 255 - row * 255 / (ShadeRowCount - 1);

                for (int segment = 0; segment < HueSegmentCount; segment++)
                {
                    int left = paletteX + segment * segmentWidth;
                    int width = segment == HueSegmentCount - 1 ? paletteX + paletteWidth - left : segmentWidth;
                    Color startColor = ScaleColor(HueColors[segment], brightness);
                    Color endColor = ScaleColor(HueColors[segment + 1], brightness);
                    dc.Bitmap.DrawRectangle(Color.Black, 0, left, top, width, height, 0, 0,
                        startColor, left, top, endColor, left + width, top, Bitmap.OpacityOpaque);
                }
            }

            dc.Bitmap.DrawRectangle(Color.White, 1, paletteX, PaletteTop, paletteWidth, paletteHeight,
                0, 0, Color.Black, 0, 0, Color.Black, 0, 0, Bitmap.OpacityTransparent);
        }

        private static Color ScaleColor(Color color, int brightness)
        {
            return Color.FromArgb(color.R * brightness / 255, color.G * brightness / 255, color.B * brightness / 255);
        }
    }
}
