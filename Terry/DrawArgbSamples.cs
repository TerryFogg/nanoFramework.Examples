using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using System.Drawing;
using Terry;

namespace GraphicsDiagnostics
{
    internal static class DrawArgbSamples
    {
        public static void Render(DrawingContext dc, int contentLeft, int contentWidth)
        {
            DiagnosticSample.DrawHeader(dc, contentLeft, contentWidth, "2 - ARGB ALPHA", "ARGB alpha", "A255 to A1");
            int width = (contentWidth - 52) / 3;
            int gap = 10;
            int x = contentLeft + (contentWidth - (width * 3 + gap * 2)) / 2;
            int[] alpha = new int[] { 255, 128, 1 };

            for (int i = 0; i < alpha.Length; i++)
            {
                int sampleX = x + i * (width + gap);
                dc.Bitmap.FillRectangle(sampleX, 128, width, 42, Color.FromArgb(alpha[i], 255, 0, 0), Bitmap.OpacityOpaque);
                dc.Bitmap.DrawText("A" + alpha[i].ToString(), Program.SmallFont, Color.White, sampleX, 177);
            }
        }
    }
}
