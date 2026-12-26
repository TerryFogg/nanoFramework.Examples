using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using System.Drawing;

namespace GraphicsDiagnostics
{
    internal static class DrawRoundedSamples
    {
        public static void Render(DrawingContext dc, int contentLeft, int contentWidth)
        {
            DiagnosticSample.DrawHeader(dc, contentLeft, contentWidth, "6 - ROUNDED", "Round corners", "Smooth edges");
            int width = contentWidth - 28;
            int x = contentLeft + (contentWidth - width) / 2;
            dc.Bitmap.DrawRectangle(Color.White, 2, x, 121, width, 84, 16, 16, Color.LightBlue, x, 121, Color.DarkBlue, x, 205, Bitmap.OpacityOpaque);
        }
    }
}
