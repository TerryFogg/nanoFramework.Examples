using nanoFramework.UI;

namespace nanoFramework.Visualisations
{
    public static class TextHelper
    {
        public static int GetTextWidth(Font font, string text)
        {
            if (font == null || string.IsNullOrEmpty(text))
            {
                return 0;
            }

            int width;
            int height;

            font.ComputeExtent(text, out width, out height);

            return width;
        }

        public static int GetTextHeight(Font font)
        {
            if (font == null)
            {
                return 0;
            }

            return font.Height;
        }
    }
}