using System;
using System.Drawing;
using System.Threading;
using nanoFramework.UI;

namespace AllFonts
{
    public class Program
    {
        private const int PageDelay = 1000;
        private const int Margin = 8;
        private const int LineSpacing = 6;

        private static Bitmap _bitmap;
        private static int _screenWidth;
        private static int _screenHeight;

        // ------------------------------------------------------------
        // Font entry
        // ------------------------------------------------------------

        private sealed class FontEntry
        {
            public string Size;
            public short ResourceId;

            public FontEntry(string size, short resourceId)
            {
                Size = size;
                ResourceId = resourceId;
            }
        }

        // ------------------------------------------------------------
        // Font family
        // ------------------------------------------------------------

        private sealed class FontFamily
        {
            public string Name;
            public FontEntry[] Fonts;

            public FontFamily(
                string name,
                FontEntry[] fonts)
            {
                Name = name;
                Fonts = fonts;
            }
        }

        // ------------------------------------------------------------
        // Font catalogue
        //
        // Numeric IDs taken from Resource1.Designer.cs.
        // ------------------------------------------------------------
        private static readonly FontFamily[] Families =
        {
    // --------------------------------------------------------
    // Aboreto Regular
    // --------------------------------------------------------

    new FontFamily(
        "Aboreto Regular",
        new FontEntry[]
        {
            new FontEntry("10", 23369),
            new FontEntry("12", 3558),
            new FontEntry("14", -16613),
            new FontEntry("18", 6485),
            new FontEntry("24", -16616),
            new FontEntry("32", 3552),
            new FontEntry("40", 23372),
            new FontEntry("48", 6480),
            new FontEntry("64", -16636)
        }),

    // --------------------------------------------------------
    // AguafinaScript Regular
    // --------------------------------------------------------

    new FontFamily(
        "AguafinaScript Regular",
        new FontEntry[]
        {
            new FontEntry("10", -32157),
            new FontEntry("12", -32159),
            new FontEntry("14", -32145),
            new FontEntry("18", -32133),
            new FontEntry("24", 2055),
            new FontEntry("32", 23050),
            new FontEntry("40", -25562),
            new FontEntry("48", -25554),
            new FontEntry("64", -16295)
        }),

    // --------------------------------------------------------
    // AreYouSerious Regular
    // --------------------------------------------------------

    new FontFamily(
        "AreYouSerious Regular",
        new FontEntry[]
        {
            new FontEntry("10", 31124),
            new FontEntry("12", 3989),
            new FontEntry("14", 4162),
            new FontEntry("18", 14352),
            new FontEntry("24", 4163),
            new FontEntry("32", 3979),
            new FontEntry("40", 31127),
            new FontEntry("48", 14355),
            new FontEntry("64", 4191)
        }),

    // --------------------------------------------------------
    // Catamaran
    // --------------------------------------------------------

    new FontFamily(
        "Catamaran",
        new FontEntry[]
        {
            new FontEntry("10", -7373),
            new FontEntry("12", 2876),
            new FontEntry("14", 10049),
            new FontEntry("18", 12463),
            new FontEntry("24", 10062),
            new FontEntry("32", 2878),
            new FontEntry("40", -7362),
            new FontEntry("48", 12498),
            new FontEntry("64", 10050)
        }),

    // --------------------------------------------------------
    // Chango Regular
    // --------------------------------------------------------

    new FontFamily(
        "Chango Regular",
        new FontEntry[]
        {
            new FontEntry("10", -7905),
            new FontEntry("12", -7935),
            new FontEntry("14", -7933),
            new FontEntry("18", -7929),
            new FontEntry("24", -231),
            new FontEntry("32", -14568),
            new FontEntry("40", -20698),
            new FontEntry("48", -20690),
            new FontEntry("64", 23887)
        }),

    // --------------------------------------------------------
    // CossetteTitre Regular
    // --------------------------------------------------------

    new FontFamily(
        "CossetteTitre Regular",
        new FontEntry[]
        {
            new FontEntry("10", 19972),
            new FontEntry("12", -8597),
            new FontEntry("14", 11226),
            new FontEntry("18", -6488),
            new FontEntry("24", 11221),
            new FontEntry("32", -8599),
            new FontEntry("40", 19977),
            new FontEntry("48", -6507),
            new FontEntry("64", 11225)
        }),

    // --------------------------------------------------------
    // CossetteTitre Bold
    // --------------------------------------------------------

    new FontFamily(
        "CossetteTitre Bold",
        new FontEntry[]
        {
            new FontEntry("10", 24986),
            new FontEntry("12", 24964),
            new FontEntry("14", 24966),
            new FontEntry("18", 24962),
            new FontEntry("24", 7574),
            new FontEntry("32", 17637),
            new FontEntry("40", -21547),
            new FontEntry("48", -21587),
            new FontEntry("64", -1472)
        })
};

        // ------------------------------------------------------------
        // Main
        // ------------------------------------------------------------

        public static void Main()
        {
            // Assumes display driver is already initialized.

            _screenWidth = Bitmap.MaxWidth;
            _screenHeight = Bitmap.MaxHeight;

            _bitmap = new Bitmap(
                _screenWidth,
                _screenHeight);

            while (true)
            {
                for (int i = 0; i < Families.Length; i++)
                {
                    ShowFamily(Families[i]);
                }
            }
        }
        // ------------------------------------------------------------
        // Display all fonts in a family
        //
        // Automatically creates additional pages when needed.
        // ------------------------------------------------------------

        private static void ShowFamily(FontFamily family)
        {
            int fontIndex = 0;
            int pageNumber = 1;

            while (fontIndex < family.Fonts.Length)
            {
                _bitmap.Clear();

                int y = Margin;

                // Use the smallest font for the heading.
                Font headingFont =
                    LoadFont(family.Fonts[0].ResourceId);

                string heading =
                    family.Name + "  Page " +
                    pageNumber.ToString();

                _bitmap.DrawText(
                    heading,
                    headingFont,
                    Color.Yellow,
                    Margin,
                    y);

                y += headingFont.Height + 12;

                int fontsDrawn = 0;

                // ----------------------------------------------------
                // Draw as many font sizes as fit on this page.
                // ----------------------------------------------------

                while (fontIndex < family.Fonts.Length)
                {
                    FontEntry entry =
                        family.Fonts[fontIndex];

                    Font font =
                        LoadFont(entry.ResourceId);

                    int fontHeight = font.Height;

                    // Check whether this font fits.
                    if (y + fontHeight >
                        _screenHeight - Margin)
                    {
                        break;
                    }

                    string sample =
                        entry.Size +
                        ": 0123456789 ABC abc";

                    _bitmap.DrawText(
                        sample,
                        font,
                        Color.White,
                        Margin,
                        y);

                    y += fontHeight + LineSpacing;

                    fontIndex++;
                    fontsDrawn++;
                }

                // ----------------------------------------------------
                // Handle an oversized font.
                //
                // Prevent an endless loop if a font cannot fit.
                // ----------------------------------------------------

                if (fontsDrawn == 0)
                {
                    FontEntry entry =
                        family.Fonts[fontIndex];

                    Font font =
                        LoadFont(entry.ResourceId);

                    _bitmap.DrawText(
                        entry.Size + ": 0123456789",
                        font,
                        Color.White,
                        Margin,
                        y);

                    fontIndex++;
                }

                // ----------------------------------------------------
                // Display completed page.
                // ----------------------------------------------------

                _bitmap.Flush();

                Thread.Sleep(PageDelay);

                pageNumber++;
            }
        }

        // ------------------------------------------------------------
        // Load font using numeric resource ID
        // ------------------------------------------------------------

        private static Font LoadFont(short resourceId)
        {
            System.Diagnostics.Debug.WriteLine(
                "Loading font resource ID: " +
                resourceId.ToString());

            try
            {
                Font font = Resource1.GetFont(
                    (Resource1.FontResources)resourceId);

                System.Diagnostics.Debug.WriteLine(
                    "Font loaded successfully. Height: " +
                    font.Height.ToString());

                return font;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "FAILED loading font resource ID: " +
                    resourceId.ToString());

                System.Diagnostics.Debug.WriteLine(
                    ex.ToString());

                throw;
            }
        }
    }
}