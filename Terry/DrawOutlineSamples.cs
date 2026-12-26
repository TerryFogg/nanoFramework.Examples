using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using System.Drawing;

namespace GraphicsDiagnostics
{
    internal static class DrawOutlineSamples
    {
        public static void Render(DrawingContext dc, int contentLeft, int contentWidth)
        {
            DiagnosticSample.DrawHeader(dc, contentLeft, contentWidth, "4 - OUTLINES", "Border draw", "Closed edges");
            int width = contentWidth - 36;
            int x = contentLeft + (contentWidth - width) / 2;
            dc.Bitmap.DrawRectangle(Color.Yellow, 2, x, 124, width, 82, 0, 0, Color.Black, 0, 0, Color.Black, 0, 0, Bitmap.OpacityTransparent);
        }
    }
}
