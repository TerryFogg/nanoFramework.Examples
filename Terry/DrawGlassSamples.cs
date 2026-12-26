using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using System.Drawing;
using Terry;

namespace GraphicsDiagnostics
{
    internal static class DrawGlassSamples
    {
        public static void Render(DrawingContext dc, int contentLeft, int contentWidth)
        {
            DiagnosticSample.DrawHeader(dc, contentLeft, contentWidth, "8 - GLASS", "Glass effect", "Glow + gloss");
            DrawGlassButton(dc, contentLeft + 12, 118, contentWidth - 24, 44, Color.Cyan, "Glass");
            DrawGlassButtonPressed(dc, contentLeft + 12, 174, contentWidth - 24, 44, Color.Cyan, "Pressed");
        }

        private static void DrawGlassButton(DrawingContext dc, int x, int y, int width, int height, Color glowColor, string caption)
        {
            dc.Bitmap.DrawRectangle(glowColor, 1, x, y, width, height, 12, 12, glowColor, x, y, glowColor, x, y + height, 192);
            dc.Bitmap.DrawRectangle(Color.Black, 1, x + 2, y + 2, width - 4, height - 4, 10, 10, glowColor, x + 2, y + 2, Color.Black, x + 2, y + height - 2, Bitmap.OpacityOpaque);
            dc.Bitmap.DrawRectangle(Color.White, 0, x + 4, y + 3, width - 8, 10, 8, 8, Color.White, 0, 0, Color.White, 0, 0, 160);
            dc.Bitmap.DrawRectangle(Color.White, 0, x + 4, y + 13, width - 8, 6, 4, 4, Color.White, 0, 0, Color.White, 0, 0, 80);
            dc.Bitmap.DrawRoundRectangle(x + 1, y + 1, width - 2, height - 2, 1, 11, 11, Color.White);
            dc.Bitmap.DrawText(caption, Program.NinaBFont, Color.White, x + 55, y + 15);
        }

        private static void DrawGlassButtonPressed(DrawingContext dc, int x, int y, int width, int height, Color glowColor, string caption)
        {
            y += 2;
            dc.Bitmap.DrawRectangle(glowColor, 1, x, y, width, height, 12, 12, glowColor, x, y, glowColor, x, y + height, 128);
            dc.Bitmap.DrawRectangle(Color.Black, 1, x + 2, y + 2, width - 4, height - 4, 10, 10, Color.DarkBlue, x + 2, y + 2, Color.Navy, x + 2, y + height - 2, Bitmap.OpacityOpaque);
            dc.Bitmap.DrawRectangle(Color.White, 0, x + 6, y + 4, width - 12, 4, 6, 6, Color.White, 0, 0, Color.White, 0, 0, 96);
            dc.Bitmap.DrawRectangle(Color.White, 0, x + 6, y + 8, width - 12, 3, 4, 4, Color.White, 0, 0, Color.White, 0, 0, 48);
            dc.Bitmap.DrawRoundRectangle(x + 1, y + 1, width - 2, height - 2, 1, 11, 11, Color.LightGray);
            dc.Bitmap.DrawText(caption, Program.NinaBFont, Color.White, x + width / 2 - 24, y + 17);
        }
    }
}
