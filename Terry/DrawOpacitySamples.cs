using nanoFramework.Presentation.Media;
using System.Drawing;
using Terry;

namespace GraphicsDiagnostics
{
    internal static class DrawOpacitySamples
    {
        public static void Render(DrawingContext dc, int contentLeft, int contentWidth)
        {
            DiagnosticSample.DrawHeader(dc, contentLeft, contentWidth, "1 - OPACITY", "Alpha blend", "Opacity steps");
            int width = (contentWidth - 48) / 5;
            int gap = 6;
            int x = contentLeft + (contentWidth - (width * 5 + gap * 4)) / 2;
            ushort[] opacity = new ushort[] { 0, 64, 128, 192, 256 };

            for (int i = 0; i < opacity.Length; i++)
            {
                int sampleX = x + i * (width + gap);
                dc.Bitmap.FillRectangle(sampleX, 126, width, 32, Color.Blue, opacity[i]);
                dc.Bitmap.DrawText(opacity[i].ToString(), Program.SmallFont, Color.White, sampleX, 165);
            }
        }
    }
}
