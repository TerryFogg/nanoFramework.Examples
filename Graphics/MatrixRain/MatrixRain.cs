using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using System;
using System.Drawing;
using System.Threading;

//
// This sample was adapted from work by Andreoli Carlo who published his original work on CodeProject at this URL
// https://www.codeproject.com/Articles/5164199/Matrix-style-Rain-in-Csharp-with-WPF
//

//
// The Matrix font was downloaded from www.norfok.com.
// The font came with a license.txt file with the following contents
//-----------------------------------------------------------
// License Agreement
// =
// 
// This font is freeware
// You can use this font for all your private purposes.
// 
// If you want to use this font for commercial use,
// you may purchase the font for U$ 25
// 
// Thank You.
// 
// =
// website:
// http://www.norfok.com
//-----------------------------------------------------------

namespace nf_MatrixRain
{
    public class MatrixRain
    {
        // The character used for the rain will be randomly choose from this string
        const String AvailableLetterChars = "abcdefghijklmnopqrstuvwxyz1234567890";

        internal class PointAndChar
        {
            public int x { get; set; }
            public int y { get; set; }
            public char Character { get; set; }
            public PointAndChar() { }
            public PointAndChar(int x, int y, char Character)
            {
                this.x = x;
                this.y = y;
                this.Character = Character;
            }
        }
        private int[] Drops;
        private System.Drawing.Color BackgroundColour;
        private Color TextColour;
        private int everysecondone = 0;

        //single letter height calculate from glyph typeface
        private int LetterAdvanceWidth;
        // single letter height calculate from glyph typeface
        private int LetterAdvanceHeight;         

        private int xOffset;
        private int yOffset;

        private Random random = new Random();
        private Bitmap FullScreenBitmap;
        private Color MatrixTextColour { get; set; }
        System.Threading.Timer timer;

        private Font MatrixFont { get; set; }
        private int BoundaryCheck { get; set; }
        public MatrixRain(Bitmap fullScreenBitmap)
        {
            BoundaryCheck = fullScreenBitmap.Height > fullScreenBitmap.Width ? fullScreenBitmap.Height : fullScreenBitmap.Width;

            // The number of mSec between each frame.
            int timerInterval = 1;                     

            FullScreenBitmap = fullScreenBitmap;
            FullScreenBitmap.Clear();
            Initialize();

            timer = new Timer(new TimerCallback(_animationTimer_Tick), null, 0, timerInterval);
        }
        private void Initialize()
        {
            MatrixFont = Resources.GetFont(Resources.FontResources.MatrixFont);
            BackgroundColour = Color.Black;
            TextColour = Color.FromArgb(0x66, 0xff, 00);
            LetterAdvanceWidth = MatrixFont.CharWidth('c');
            LetterAdvanceHeight = MatrixFont.Height;
            xOffset = 1;
            yOffset = 1;

            Drops = new int[(int)(BoundaryCheck / LetterAdvanceWidth)];
            for (var x = 0; x < Drops.Length; x++)
            {
                Drops[x] = 1;
            }
        }
        private void _animationTimer_Tick(object state)
        {
            everysecondone++;
            if (everysecondone > 1)
            {
                everysecondone = 0;
            }

            if (Drops != null & Drops.Length > 0  && everysecondone == 1)
            {
                // Black background with opacity to fade characters
                FullScreenBitmap.DrawRectangle(colorOutline: BackgroundColour, thicknessOutline: 0,
                                                x: 0, y: 0,
                                                width: FullScreenBitmap.Width, height: FullScreenBitmap.Height,
                                                xCornerRadius: 0, yCornerRadius: 0,
                                                colorGradientStart: Color.Black,
                                                xGradientStart: 0, yGradientStart: 0,
                                                colorGradientEnd: Color.Black,
                                                xGradientEnd: FullScreenBitmap.Width, yGradientEnd: FullScreenBitmap.Height,
                                                opacity: 1);

                PointAndChar pac = new PointAndChar();
                for (var i = 0; i < Drops.Length; i++)
                {
                    // new drop position
                    double x = xOffset + LetterAdvanceWidth * i;
                    double y = yOffset + LetterAdvanceHeight * Drops[i];

                    // check if new letter does not go outside the image
                    if (y + LetterAdvanceHeight < BoundaryCheck)
                    {
                        char randomLetter = AvailableLetterChars[random.Next(AvailableLetterChars.Length - 1)];
                        pac.x = (int)x;
                        pac.y = (int)y;
                        pac.Character = randomLetter;
                    }
                    else
                    {
                        pac.Character = ' ';
                    }
                    //sending the drop back to the top randomly after it has crossed the image
                    //adding a randomness to the reset to make the drops scattered on the Y axis
                    if (Drops[i] * LetterAdvanceHeight > BoundaryCheck && random.Next(1000) > 940)
                    {
                        Drops[i] = 0;
                    }
                    FullScreenBitmap.DrawChar(pac.Character, pac.x,pac.y,TextColour, MatrixFont);
                    //incrementing Y coordinate
                    Drops[i]++;
                }
                FullScreenBitmap.Flush();
            }
        }
    }
}
