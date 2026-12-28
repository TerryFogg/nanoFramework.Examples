using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using System.Drawing;
using Terry;

namespace GraphicsDiagnostics
{
    internal static class DiagnosticSample
    {
        public static Font NinaBFont;

        static DiagnosticSample()
        {
            Font testFont = Resource1.GetFont(Resource1.FontResources.nina14);

        }

        public static void DrawHeader(DrawingContext dc, int contentLeft, int contentWidth, string title, string purpose, string expected)
        {
            DrawHeader(dc.Bitmap, contentLeft, contentWidth, title, purpose, expected);
        }

        public static void DrawHeader(Bitmap bitmap, int contentLeft, int contentWidth, string title, string purpose, string expected)
        {
            int columnWidth = (contentWidth - 10) / 2;
            int purposeX = contentLeft + 5;
            int expectedX = contentLeft + columnWidth + 5;

            bitmap.DrawText(FitText(title, contentWidth - 10, Program.TitleFont), Program.TitleFont, Color.White, contentLeft + 5, 5);
            bitmap.DrawText(FitText("Purpose", columnWidth, Program.NinaBFont), Program.NinaBFont, Color.Yellow, purposeX, 32);
            bitmap.DrawText(FitText(purpose, columnWidth, Program.SmallFont), Program.SmallFont, Color.White, purposeX, 52);
            bitmap.DrawText(FitText("Look for", columnWidth, Program.NinaBFont), Program.NinaBFont, Color.Yellow, expectedX, 32);
            bitmap.DrawText(FitText(expected, columnWidth, Program.SmallFont), Program.SmallFont, Color.White, expectedX, 52);
        }

        private static string FitText(string text, int maximumWidth, Font font)
        {
            int measuredWidth = 0;
            int length = 0;
            while (length < text.Length)
            {
                int characterWidth = font.CharWidth(text[length]);
                if (measuredWidth + characterWidth > maximumWidth)
                {
                    break;
                }

                measuredWidth += characterWidth;
                length++;
            }

            if (length == text.Length)
            {
                return text;
            }

            while (length > 0 && measuredWidth + font.CharWidth('.') * 2 > maximumWidth)
            {
                length--;
                measuredWidth -= font.CharWidth(text[length]);
            }

            return text.Substring(0, length) + "..";
        }
    }
}
