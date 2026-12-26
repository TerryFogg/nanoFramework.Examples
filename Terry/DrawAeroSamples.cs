using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using System.Drawing;
using Terry;

namespace GraphicsDiagnostics
{
    internal static class DrawAeroSamples
    {
        public static void Render(DrawingContext dc, int contentLeft, int contentWidth)
        {
            DiagnosticSample.DrawHeader(dc, contentLeft, contentWidth, "7 - AERO", "Button style", "Gloss + text");
            int x = contentLeft + 12;
            int y = 131;
            int width = contentWidth - 24;
            int height = 60;
            dc.Bitmap.DrawRectangle(Color.Cyan, 1, x, y, width, height, 10, 10, Color.DeepSkyBlue, x, y, Color.DarkBlue, x, y + height, Bitmap.OpacityOpaque);
            dc.Bitmap.DrawRectangle(Color.White, 0, x + 5, y + 4, width - 10, 8, 6, 6, Color.White, 0, 0, Color.White, 0, 0, 128);
            dc.Bitmap.DrawRoundRectangle(x + 1, y + 1, width - 2, height - 2, 1, 9, 9, Color.White);
            dc.Bitmap.DrawText("Aero", Program.NinaBFont, Color.White, x + width / 2 - 18, y + 32);
        }
    }
}
