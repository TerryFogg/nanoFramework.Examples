using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Threading;
using System;
using System.Drawing;
using System.Threading;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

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

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Matrix Rain", 4)]
    public sealed class MatrixRainPanel : Canvas, IDiagnosticTest
    {
        private const string AvailableLetterChars = "abcdefghijklmnopqrstuvwxyz1234567890";
        private const ushort FadeOpacity = 1;
        private const int HeaderHeight = 84;

        private readonly int _screenLeft;
        private readonly int _rowCount;
        private readonly int _rainHeight;
        private readonly Bitmap _frameBitmap;
        private Timer _frameTimer;
        private bool _frameQueued;
        private int[] Drops;

        //single letter height calculate from glyph typeface
        private int LetterAdvanceWidth;
        // single letter height calculate from glyph typeface
        private int LetterAdvanceHeight;

        private int xOffset;
        private int yOffset;

        private readonly Random random = new Random();
        private readonly Color TextColour = Color.FromArgb(0x66, 0xff, 00);
        private Font MatrixFont { get; set; }

        private bool _isAnimating;
        private int _panelWidth;
        private int _panelHeight;

        public MatrixRainPanel(int screenLeft, int panelWidth, int panelHeight)
        {
            _screenLeft = screenLeft;
            _panelWidth = panelWidth;
            _panelHeight = panelHeight;
            Width = panelWidth;
            Height = panelHeight;

            xOffset = 1;
            yOffset = 1;
            MatrixFont = Resource1.GetFont(Resource1.FontResources.MatrixFont);
            LetterAdvanceWidth = MatrixFont.CharWidth('c');
            LetterAdvanceHeight = MatrixFont.Height;
            _rainHeight = panelHeight - HeaderHeight;
            _rowCount = (_rainHeight + LetterAdvanceHeight - 1) / LetterAdvanceHeight;
            Drops = new int[panelWidth / LetterAdvanceWidth];
            _frameBitmap = new Bitmap(panelWidth, panelHeight);
            _frameBitmap.FillRectangle(0, 0, panelWidth, panelHeight, Color.Black, Bitmap.OpacityOpaque);

            for (var x = 0; x < Drops.Length; x++)
            {
                Drops[x] = 1;
            }
        }

        public void Start()
        {
            if (_isAnimating) return;

            for (int column = 0; column < Drops.Length; column++)
            {
                Drops[column] = random.Next(_rowCount);
            }

            _frameBitmap.FillRectangle(0, 0, _panelWidth, _panelHeight, Color.Black, Bitmap.OpacityOpaque);
            DrawHeader();
            _isAnimating = true;
            Visibility = Visibility.Visible;
            _frameTimer = new Timer(OnFrameTimer, null, 0, 50);
        }

        public void Stop()
        {
            _isAnimating = false;
            if (_frameTimer != null)
            {
                _frameTimer.Dispose();
                _frameTimer = null;
            }

            _frameQueued = false;
            Visibility = Visibility.Collapsed;
        }

        protected override void MeasureOverride(int availableWidth, int availableHeight, out int desiredWidth, out int desiredHeight)
        {
            desiredWidth = _panelWidth;
            desiredHeight = _panelHeight;
        }

        protected override void ArrangeOverride(int arrangeWidth, int arrangeHeight)
        {
        }

        private void OnFrameTimer(object state)
        {
            if (_isAnimating && !_frameQueued)
            {
                _frameQueued = true;
                Dispatcher.BeginInvoke(new DispatcherOperationCallback(RenderFrameOnDispatcher), null);
            }
        }

        private void DrawHeader()
        {
            DiagnosticSample.DrawHeader(_frameBitmap, 0, _panelWidth, "6 - MATRIX RAIN", "Falling glyphs", "Green fade trail");
        }

        private object RenderFrameOnDispatcher(object state)
        {
            _frameQueued = false;
            if (!_isAnimating)
            {
                return null;
            }

            _frameBitmap.DrawRectangle(Color.Black, thicknessOutline: 0,
                                       x: 0, y: HeaderHeight,
                                       width: _panelWidth, height: _rainHeight,
                                       xCornerRadius: 0, yCornerRadius: 0,
                                       colorGradientStart: Color.Black,
                                       xGradientStart: 0, yGradientStart: HeaderHeight,
                                       colorGradientEnd: Color.Black,
                                       xGradientEnd: _panelWidth, yGradientEnd: _panelHeight,
                                       opacity: FadeOpacity);

            for (int column = 0; column < Drops.Length; column++)
            {
                int drop = Drops[column];
                int y = HeaderHeight + yOffset + LetterAdvanceHeight * drop;
                if (y + LetterAdvanceHeight < _panelHeight)
                {
                    char glyph = AvailableLetterChars[random.Next(AvailableLetterChars.Length - 1)];
                    _frameBitmap.DrawChar(glyph, xOffset + LetterAdvanceWidth * column, y, TextColour, MatrixFont);
                }

                if (drop * LetterAdvanceHeight > _rainHeight && random.Next(1000) > 940)
                {
                    drop = 0;
                }

                Drops[column] = drop + 1;
            }

            _frameBitmap.Flush(0, 0, _panelWidth, _panelHeight, _screenLeft, 0);
            return null;
        }
    }
}
