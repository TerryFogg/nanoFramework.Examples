using nanoFramework.Presentation.Media;
using System.Drawing;

namespace GraphicsDiagnostics
{
    internal static class DrawLineSamples
    {
        public static void Render(DrawingContext dc, int contentLeft, int contentWidth)
        {
            DiagnosticSample.DrawHeader(dc, contentLeft, contentWidth, "3 - LINES", "Line drawing", "3 colored lines");
            int left = contentLeft + 12;
            int right = contentLeft + contentWidth - 12;
            dc.Bitmap.DrawLine(Color.Red, 2, left, 126, right, 126);
            dc.Bitmap.DrawLine(Color.Green, 2, left, 151, right, 183);
            dc.Bitmap.DrawLine(Color.Blue, 2, left, 183, right, 151);
        }
    }
}
