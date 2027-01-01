using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using System.Drawing;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Font Families", 25)]
    public sealed class FontFamilyPanel : Canvas, IDiagnosticTest
    {
        private const int HeaderHeight = 84;
        private const int StatusHeight = 28;
        private const int FontSize = 14;

        private readonly int _screenLeft;
        private readonly int _panelWidth;
        private readonly int _panelHeight;

        private readonly ScrollViewer _scrollViewer;
        private TextFlow _fontList;

        private bool _renderFull = true;
        private bool _isActive;

        // ----------------------------------------------------
        // Font catalogue
        //
        // All resources are size 14.
        // ----------------------------------------------------

        private readonly string[] _fontNames = new string[]
        {
    "Geostar Regular 40",
    "Courier Regular 10",
    "Courier Prime Regular 14",
    "Gentium Book Plus Bold Italic 32",
    "Aboreto Regular 24",
    "Dot Matrix 24",
    "Goblin One 24",
    "Hanken Grotesk Italic 24",
    "Gulim Regular 32",
    "Chango Regular 24",
    "Aguafina Script Regular 24",
    "Are You Serious Regular 24",
    "Cossette Titre Bold 24",
    "Henny Penny Regular 24",
    "Catamaran 24",
    "Cossette Titre Regular 24",
    "Small",
    "Chicle Regular 24",
    "Verdana Bold 48",
    "Verdana 20",
    "Comic Sans MS 16",
    "Nina 14",
    "Flavors Regular 24",
    "Matrix Font"
        };

        private readonly Font[] _fonts = new Font[]
        {
    Resource1.GetFont(Resource1.FontResources.Geostar_Regular_40),
    Resource1.GetFont(Resource1.FontResources.courierregular10),
    Resource1.GetFont(Resource1.FontResources.CourierPrime_Regular_14),
    Resource1.GetFont(Resource1.FontResources.GentiumBookPlus_BoldItalic_32),
    Resource1.GetFont(Resource1.FontResources.Aboreto_Regular_24),
    Resource1.GetFont(Resource1.FontResources.DotMatrix24),
    Resource1.GetFont(Resource1.FontResources.GoblinOne_24),
    Resource1.GetFont(Resource1.FontResources.HankenGrotesk_Italic_24),
    Resource1.GetFont(Resource1.FontResources.Gulim_Regular_32),
    Resource1.GetFont(Resource1.FontResources.Chango_Regular_24),
    Resource1.GetFont(Resource1.FontResources.AguafinaScript_Regular_24),
    Resource1.GetFont(Resource1.FontResources.AreYouSerious_Regular_24),
    Resource1.GetFont(Resource1.FontResources.CossetteTitre_Bold_24),
    Resource1.GetFont(Resource1.FontResources.HennyPenny_Regular_24),
    Resource1.GetFont(Resource1.FontResources.Catamaran_24),
    Resource1.GetFont(Resource1.FontResources.CossetteTitre_Regular_24),
    Resource1.GetFont(Resource1.FontResources.small),
    Resource1.GetFont(Resource1.FontResources.Chicle_Regular_24),
    Resource1.GetFont(Resource1.FontResources.Verdana48b),
    Resource1.GetFont(Resource1.FontResources.Verdana20),
    Resource1.GetFont(Resource1.FontResources.comicsansms16),
    Resource1.GetFont(Resource1.FontResources.nina14),
    Resource1.GetFont(Resource1.FontResources.Flavors_Regular_24),
    Resource1.GetFont(Resource1.FontResources.MatrixFont)
        };

        // ----------------------------------------------------
        // Constructor
        // ----------------------------------------------------

        public FontFamilyPanel(
            int screenLeft,
            int panelWidth,
            int panelHeight)
        {
            _screenLeft = screenLeft;
            _panelWidth = panelWidth;
            _panelHeight = panelHeight;

            Width = panelWidth;
            Height = panelHeight;

            int contentTop = HeaderHeight + StatusHeight;
            int contentHeight = panelHeight - contentTop;

            _scrollViewer = new ScrollViewer
            {
                Width = panelWidth,
                Height = contentHeight,
                ScrollingStyle = ScrollingStyle.Last,
                LineHeight = 24
            };

            Canvas.SetLeft(_scrollViewer, 0);
            Canvas.SetTop(_scrollViewer, contentTop);

            Children.Add(_scrollViewer);

            CreateFontList();

            Visibility =
                nanoFramework.Presentation.Visibility.Collapsed;
        }

        // ----------------------------------------------------
        // Start
        // ----------------------------------------------------

        public void Start()
        {
            _isActive = true;
            _renderFull = true;

            _scrollViewer.VerticalOffset = 0;

            Visibility =
                nanoFramework.Presentation.Visibility.Visible;

            PopulateFontList();

            Invalidate();
        }

        // ----------------------------------------------------
        // Stop
        // ----------------------------------------------------

        public void Stop()
        {
            _isActive = false;

            Visibility =
                nanoFramework.Presentation.Visibility.Collapsed;
        }

        // ----------------------------------------------------
        // Rendering
        // ----------------------------------------------------

        public override void OnRender(DrawingContext dc)
        {
            if (!_isActive)
            {
                return;
            }

            if (_renderFull)
            {
                _renderFull = false;

                dc.Bitmap.FillRectangle(
                    _screenLeft,
                    0,
                    _panelWidth,
                    HeaderHeight + StatusHeight,
                    Color.Black);

                DiagnosticSample.DrawHeader(
                    dc.Bitmap,
                    _screenLeft,
                    _panelWidth,
                    "FONT FAMILIES",
                    "14-point font comparison",
                    "Scroll to view additional fonts");
            }

            DrawStatus(dc.Bitmap);
        }

        // ----------------------------------------------------
        // Status
        // ----------------------------------------------------

        private void DrawStatus(Bitmap bitmap)
        {
            bitmap.FillRectangle(
                _screenLeft,
                HeaderHeight,
                _panelWidth,
                StatusHeight,
                Color.Black);

            string status =
                "Families: " +
                _fonts.Length.ToString() +
                "   Size: " +
                FontSize.ToString();

            bitmap.DrawText(
                status,
                _fonts[0],
                Color.Cyan,
                _screenLeft + 5,
                HeaderHeight + 4);
        }

        // ----------------------------------------------------
        // Create text list
        // ----------------------------------------------------

        private void CreateFontList()
        {
            _fontList = new TextFlow();

            _fontList.HorizontalAlignment =
                nanoFramework.Presentation.HorizontalAlignment.Left;

            _fontList.VerticalAlignment =
                nanoFramework.Presentation.VerticalAlignment.Top;

            _scrollViewer.Child = _fontList;
        }

        // ----------------------------------------------------
        // Populate font list
        // ----------------------------------------------------

        private void PopulateFontList()
        {
            _fontList.TextRuns.Clear();

            for (int i = 0; i < _fonts.Length; i++)
            {
                string sample =
                    _fontNames[i] +
                    "  ABC abc 0123456789";

                _fontList.TextRuns.Add(
                    new TextRun(
                        sample,
                        _fonts[i],
                        Color.White));

                _fontList.TextRuns.Add(
                    TextRun.EndOfLine);
            }
        }
    }
}