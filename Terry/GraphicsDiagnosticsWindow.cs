using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Input;
using System.Drawing;
using Terry;

namespace GraphicsDiagnostics
{
    public sealed class GraphicsDiagnosticsWindow : Window
    {
        private const int HeaderHeight = 28;
        private const int ArrowHeight = 36;
        private static readonly string[] TestLabels = new string[]
        {
            "1 Opacity",  "2 Gradient", "3 Aero", "4 Glass",
            "5 Random Lines", "6 Matrix Rain", "7 Polygons", "8 Shapes", "9 Fireworks",
            "10 Touch Drawing", "11 Set Pixel", "12 Console", "13 Oscilloscope","14 Line Graph","15 Rolling Graph",
            "16 Radial Gauge"
        };

        private readonly int _navigationWidth;
        private readonly DiagnosticsPanel _diagnosticsPanel;
        private readonly RandomDrawLine _randomDrawLine;
        private readonly MatrixRainPanel _matrixRainPanel;
        private readonly PolygonPanel _polygonPanel;
        private readonly ShapesPanel _shapesPanel;
        private readonly FireworksPanel _fireworksPanel;
        private readonly TouchDisplayDrawingPanel _touchDisplayDrawingPanel;
        private readonly SetPixelPanel _setPixelPanel;
        private readonly ConsolePanel _consolePanel;
        private readonly OscilloscopeControl _oscilloscopeControl;
        private readonly NavigationPanel _navigationPanel;

        private readonly LineGraphTest _lineGraphTest;

        private readonly LineGraphRollingTest _lineGraphRollingTest;

        private readonly RadialGaugeTest _radialGaugeTest;

        public GraphicsDiagnosticsWindow()
        {
            Background = new SolidColorBrush(Color.Black);
            Visibility = Visibility.Visible;
            Width = DisplayControl.ScreenWidth;
            Height = DisplayControl.ScreenHeight;

            _navigationWidth = Width * 45 / 100;
            if (_navigationWidth < 120 && Width >= 240)
            {
                _navigationWidth = 120;
            }

            if (_navigationWidth > 180)
            {
                _navigationWidth = 180;
            }

            if (_navigationWidth > Width - 100)
            {
                _navigationWidth = Width - 100;
            }

            Canvas root = new Canvas();
            Child = root;

            _diagnosticsPanel = new DiagnosticsPanel(_navigationWidth, Width);
            Canvas.SetLeft(_diagnosticsPanel, 0);
            Canvas.SetTop(_diagnosticsPanel, 0);
            _diagnosticsPanel.Width = Width;
            _diagnosticsPanel.Height = Height;
            root.Children.Add(_diagnosticsPanel);

            _randomDrawLine = new RandomDrawLine(_navigationWidth, Width - _navigationWidth, Height);
            Canvas.SetLeft(_randomDrawLine, _navigationWidth);
            Canvas.SetTop(_randomDrawLine, 0);
            root.Children.Add(_randomDrawLine);

            _matrixRainPanel = new MatrixRainPanel(_navigationWidth, Width - _navigationWidth, Height);
            Canvas.SetLeft(_matrixRainPanel, _navigationWidth);
            Canvas.SetTop(_matrixRainPanel, 0);
            root.Children.Add(_matrixRainPanel);

            _polygonPanel = new PolygonPanel(_navigationWidth, Width - _navigationWidth, Height);
            Canvas.SetLeft(_polygonPanel, _navigationWidth);
            Canvas.SetTop(_polygonPanel, 0);
            root.Children.Add(_polygonPanel);

            _shapesPanel = new ShapesPanel(_navigationWidth, Width - _navigationWidth, Height);
            Canvas.SetLeft(_shapesPanel, _navigationWidth);
            Canvas.SetTop(_shapesPanel, 0);
            root.Children.Add(_shapesPanel);

            _fireworksPanel = new FireworksPanel(_navigationWidth, Width - _navigationWidth, Height);
            Canvas.SetLeft(_fireworksPanel, _navigationWidth);
            Canvas.SetTop(_fireworksPanel, 0);
            root.Children.Add(_fireworksPanel);

            _touchDisplayDrawingPanel = new TouchDisplayDrawingPanel(_navigationWidth, Width - _navigationWidth, Height);
            Canvas.SetLeft(_touchDisplayDrawingPanel, _navigationWidth);
            Canvas.SetTop(_touchDisplayDrawingPanel, 0);
            root.Children.Add(_touchDisplayDrawingPanel);

            _setPixelPanel = new SetPixelPanel(_navigationWidth, Width - _navigationWidth, Height);
            Canvas.SetLeft(_setPixelPanel, _navigationWidth);
            Canvas.SetTop(_setPixelPanel, 0);
            root.Children.Add(_setPixelPanel);

            _consolePanel = new ConsolePanel(_navigationWidth, Width - _navigationWidth, Height);
            Canvas.SetLeft(_consolePanel, _navigationWidth);
            Canvas.SetTop(_consolePanel, 0);
            root.Children.Add(_consolePanel);

            _oscilloscopeControl = new OscilloscopeControl(_navigationWidth, Width - _navigationWidth, Height);
            Canvas.SetLeft(_oscilloscopeControl, _navigationWidth);
            Canvas.SetTop(_oscilloscopeControl, 0);
            root.Children.Add(_oscilloscopeControl);

            _lineGraphTest = new LineGraphTest(Width - _navigationWidth, Height);

            Canvas.SetLeft(_lineGraphTest, _navigationWidth);
            Canvas.SetTop(_lineGraphTest, 0);

            root.Children.Add(_lineGraphTest);

            _lineGraphRollingTest = new LineGraphRollingTest(
                Width - _navigationWidth,
                Height);

            Canvas.SetLeft(_lineGraphRollingTest, _navigationWidth);
            Canvas.SetTop(_lineGraphRollingTest, 0);

            root.Children.Add(_lineGraphRollingTest);

            _radialGaugeTest = new RadialGaugeTest(
                Width - _navigationWidth,
                Height);

            Canvas.SetLeft(_radialGaugeTest, _navigationWidth);
            Canvas.SetTop(_radialGaugeTest, 0);

            root.Children.Add(_radialGaugeTest);

            _navigationPanel = new NavigationPanel(_navigationWidth, Height);
            root.Children.Add(_navigationPanel);
            TouchGestureChanged += OnTouchGestureChanged;
        }

        private void OnTouchGestureChanged(object sender, TouchGestureEventArgs e)
        {
            if (_navigationPanel.SelectedTest == 10)
            {
                _touchDisplayDrawingPanel.ShowGesture(e.Gesture);
            }
        }

        protected override void OnTouchDown(TouchEventArgs e)
        {
            base.OnTouchDown(e);

            int x;
            int y;
            e.GetPosition((UIElement)this, 0, out x, out y);

            if (x >= _navigationWidth)
            {
                return;
            }

            if (y >= HeaderHeight && y < HeaderHeight + ArrowHeight)
            {
                _navigationPanel.Scroll(-1);
                e.Handled = true;
                return;
            }

            if (y >= Height - ArrowHeight)
            {
                _navigationPanel.Scroll(1);
                e.Handled = true;
                return;
            }

            int testRow = _navigationPanel.GetTestRow(y);
            if (testRow >= 0)
            {
                int testIndex = _navigationPanel.FirstVisibleTest + testRow;
                if (testIndex < TestLabels.Length)
                {
                    SelectTest(testIndex + 1);
                    e.Handled = true;
                }
            }
        }

        private void SelectTest(int testNumber)
        {
            _diagnosticsPanel.CurrentTest = testNumber;
            _navigationPanel.SelectedTest = testNumber;

            if (testNumber == 5)
            {
                _randomDrawLine.Start();
            }
            else
            {
                _randomDrawLine.Stop();
            }

            if (testNumber == 6)
            {
                _matrixRainPanel.Start();
            }
            else
            {
                _matrixRainPanel.Stop();
            }

            if (testNumber == 7)
            {
                _polygonPanel.Start();
            }
            else
            {
                _polygonPanel.Stop();
            }

            if (testNumber == 8)
            {
                _shapesPanel.Start();
            }
            else
            {
                _shapesPanel.Stop();
            }

            if (testNumber == 9)
            {
                _fireworksPanel.Start();
            }
            else
            {
                _fireworksPanel.Stop();
            }

            if (testNumber == 10)
            {
                _touchDisplayDrawingPanel.Start();
            }
            else
            {
                _touchDisplayDrawingPanel.Stop();
            }

            if (testNumber == 11)
            {
                _setPixelPanel.Start();
            }
            else
            {
                _setPixelPanel.Stop();
            }

            if (testNumber == 12)
            {
                _consolePanel.Start();
            }
            else
            {
                _consolePanel.Stop();
            }

            if (testNumber == 13)
            {
                _oscilloscopeControl.Start();
            }
            else
            {
                _oscilloscopeControl.Stop();
            }
            if (testNumber == 14)
            {
                _lineGraphTest.Start();
            }
            else
            {
                _lineGraphTest.Stop();
            }

            if (testNumber == 15)
            {
                _lineGraphRollingTest.Start();
            }
            else
            {
                _lineGraphRollingTest.Stop();
            }
            if (testNumber == 16)
            {
                _radialGaugeTest.Start();
            }
            else
            {
                _radialGaugeTest.Stop();
            }
        }

        private sealed class DiagnosticsPanel : Panel
        {
            private int _currentTest = 1;
            private readonly int _contentLeft;
            private readonly int _contentWidth;

            public int CurrentTest
            {
                get { return _currentTest; }
                set
                {
                    _currentTest = value;
                    Invalidate();
                }
            }

            public DiagnosticsPanel(int contentLeft, int screenWidth)
            {
                _contentLeft = contentLeft;
                _contentWidth = screenWidth - contentLeft;
            }

            protected override void MeasureOverride(int availableWidth, int availableHeight, out int desiredWidth, out int desiredHeight)
            {
                desiredWidth = availableWidth;
                desiredHeight = availableHeight;
            }

            protected override void ArrangeOverride(int arrangeWidth, int arrangeHeight)
            {
            }

            public override void OnRender(DrawingContext dc)
            {
                if (_currentTest != 10 && _currentTest != 13 &&
                    _currentTest != 14 && _currentTest != 15 &&
                    _currentTest != 16 && _currentTest != 17)
                {
                    dc.Bitmap.FillRectangle(_contentLeft, 0, _contentWidth, ActualHeight, Color.Black);
                    DrawCompactTest(dc);
                }
            }

            private void DrawCompactTest(DrawingContext dc)
            {
                switch (_currentTest)
                {
                    case 1:
                        DrawOpacitySamples.Render(dc, _contentLeft, _contentWidth);
                        break;
                    case 2:
                        GradientPanel.Render(dc, _contentLeft, _contentWidth);
                        break;
                    case 3:
                        DrawAeroSamples.Render(dc, _contentLeft, _contentWidth);
                        break;
                    case 4:
                        DrawGlassSamples.Render(dc, _contentLeft, _contentWidth);
                        break;
                }
            }
        }

        private sealed class NavigationPanel : Panel
        {
            private const int ButtonHeight = 64;
            private readonly int _panelWidth;
            private readonly int _panelHeight;
            private int _selectedTest = 1;
            private int _firstVisibleTest;

            public int SelectedTest
            {
                get { return _selectedTest; }
                set
                {
                    _selectedTest = value;
                    EnsureSelectedTestVisible();
                    Invalidate();
                }
            }

            public int FirstVisibleTest
            {
                get { return _firstVisibleTest; }
            }

            public NavigationPanel(int panelWidth, int panelHeight)
            {
                _panelWidth = panelWidth;
                _panelHeight = panelHeight;
                Width = panelWidth;
                Height = panelHeight;
            }

            public int GetTestRow(int y)
            {
                int listTop = HeaderHeight + ArrowHeight + 4;
                int listBottom = _panelHeight - ArrowHeight - 4;
                if (y < listTop || y >= listBottom)
                {
                    return -1;
                }

                int rowOffset = y - listTop;
                int row = rowOffset / ButtonHeight;
                int positionInRow = rowOffset % ButtonHeight;
                if (row >= GetVisibleTestCount() || positionInRow < 2 || positionInRow >= ButtonHeight - 2)
                {
                    return -1;
                }

                return row;
            }

            public void Scroll(int direction)
            {
                int maximumFirstTest = TestLabels.Length - GetVisibleTestCount();
                _firstVisibleTest += direction;

                if (_firstVisibleTest < 0)
                {
                    _firstVisibleTest = 0;
                }
                else if (_firstVisibleTest > maximumFirstTest)
                {
                    _firstVisibleTest = maximumFirstTest;
                }

                Invalidate();
            }

            protected override void MeasureOverride(int availableWidth, int availableHeight, out int desiredWidth, out int desiredHeight)
            {
                desiredWidth = _panelWidth;
                desiredHeight = _panelHeight;
            }

            protected override void ArrangeOverride(int arrangeWidth, int arrangeHeight)
            {
            }

            public override void OnRender(DrawingContext dc)
            {
                dc.Bitmap.FillRectangle(0, 0, _panelWidth, _panelHeight, Color.FromArgb(18, 24, 34));
                dc.Bitmap.DrawText("TESTS", Program.TitleFont, Color.White, (_panelWidth - 40) / 2, 5);

                int arrowWidth = _panelWidth - 8;
                DrawArrowButton(dc, 4, HeaderHeight, arrowWidth, ArrowHeight, _firstVisibleTest > 0, false);
                DrawArrowButton(dc, 4, _panelHeight - ArrowHeight, arrowWidth, ArrowHeight, _firstVisibleTest + GetVisibleTestCount() < TestLabels.Length, true);

                int listTop = HeaderHeight + ArrowHeight + 4;

                for (int row = 0; row < GetVisibleTestCount(); row++)
                {
                    int testIndex = _firstVisibleTest + row;
                    if (testIndex >= TestLabels.Length)
                    {
                        break;
                    }

                    int x = 4;
                    int y = listTop + row * ButtonHeight + 2;
                    int buttonWidth = _panelWidth - 8;
                    int buttonHeight = ButtonHeight - 4;
                    Color fill = testIndex + 1 == _selectedTest ? Color.DarkBlue : Color.FromArgb(38, 48, 62);
                    Color border = testIndex + 1 == _selectedTest ? Color.Cyan : Color.Gray;

                    dc.Bitmap.FillRectangle(x, y, buttonWidth, buttonHeight, fill);
                    dc.Bitmap.DrawRoundRectangle(x, y, buttonWidth, buttonHeight, 1, 6, 6, border);
                    dc.Bitmap.DrawText(TestLabels[testIndex], Program.SmallFont, Color.White, x + 8, y + (buttonHeight - 16) / 2);
                }
            }

            private int GetVisibleTestCount()
            {
                int listHeight = _panelHeight - HeaderHeight - 2 * ArrowHeight - 8;
                int visibleCount = listHeight / ButtonHeight;
                if (visibleCount < 1)
                {
                    visibleCount = 1;
                }

                if (visibleCount > TestLabels.Length)
                {
                    visibleCount = TestLabels.Length;
                }

                return visibleCount;
            }

            private void EnsureSelectedTestVisible()
            {
                int selectedIndex = _selectedTest - 1;
                int visibleCount = GetVisibleTestCount();

                if (selectedIndex < _firstVisibleTest)
                {
                    _firstVisibleTest = selectedIndex;
                }
                else if (selectedIndex >= _firstVisibleTest + visibleCount)
                {
                    _firstVisibleTest = selectedIndex - visibleCount + 1;
                }

                int maximumFirstTest = TestLabels.Length - visibleCount;
                if (_firstVisibleTest > maximumFirstTest)
                {
                    _firstVisibleTest = maximumFirstTest;
                }
            }

            private static void DrawArrowButton(DrawingContext dc, int x, int y, int width, int height, bool enabled, bool down)
            {
                Color fill = enabled ? Color.FromArgb(38, 48, 62) : Color.FromArgb(24, 30, 40);
                Color arrow = enabled ? Color.White : Color.Gray;
                dc.Bitmap.FillRectangle(x, y, width, height, fill);
                dc.Bitmap.DrawRoundRectangle(x, y, width, height, 1, 6, 6, Color.Gray);

                int centerX = x + width / 2;
                int centerY = y + height / 2;
                int halfHeight = 6;
                for (int row = 0; row <= halfHeight; row++)
                {
                    int verticalOffset = -halfHeight + row * 2;
                    int halfWidth = down ? halfHeight - row : row;
                    halfWidth *= 2;
                    dc.Bitmap.DrawLine(arrow, 2, centerX - halfWidth, centerY + verticalOffset, centerX + halfWidth, centerY + verticalOffset);
                }
            }
        }
    }
}
