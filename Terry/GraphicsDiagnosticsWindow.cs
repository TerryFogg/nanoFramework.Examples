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
            "1 Opacity", "2 ARGB", "3 Lines", "4 Outline",
            "5 Gradient", "6 Rounded", "7 Aero", "8 Glass",
            "9 Random Lines", "10 Matrix Rain", "11 Polygons", "12 Shapes", "13 Fireworks", "14 Touch Drawing"
        };

        private readonly int _navigationWidth;
        private readonly GraphicsDiagnosticsView _diagnosticsView;
        private readonly RandomDrawLine _randomDrawLine;
        private readonly MatrixRainPanel _matrixRainPanel;
        private readonly PolygonPanel _polygonPanel;
        private readonly ShapesPanel _shapesPanel;
        private readonly FireworksPanel _fireworksPanel;
        private readonly TouchDisplayDrawingPanel _touchDisplayDrawingPanel;
        private readonly NavigationPanel _navigationPanel;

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

            _diagnosticsView = new GraphicsDiagnosticsView(_navigationWidth, Width);
            Canvas.SetLeft(_diagnosticsView, 0);
            Canvas.SetTop(_diagnosticsView, 0);
            _diagnosticsView.Width = Width;
            _diagnosticsView.Height = Height;
            root.Children.Add(_diagnosticsView);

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

            _navigationPanel = new NavigationPanel(_navigationWidth, Height);
            root.Children.Add(_navigationPanel);
            TouchGestureChanged += OnTouchGestureChanged;
        }

        private void OnTouchGestureChanged(object sender, TouchGestureEventArgs e)
        {
            if (_navigationPanel.SelectedTest == 14)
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
            _diagnosticsView.CurrentTest = testNumber;
            _navigationPanel.SelectedTest = testNumber;

            if (testNumber == 9)
            {
                _randomDrawLine.Start();
            }
            else
            {
                _randomDrawLine.Stop();
            }

            if (testNumber == 10)
            {
                _matrixRainPanel.Start();
            }
            else
            {
                _matrixRainPanel.Stop();
            }

            if (testNumber == 11)
            {
                _polygonPanel.Start();
            }
            else
            {
                _polygonPanel.Stop();
            }

            if (testNumber == 12)
            {
                _shapesPanel.Start();
            }
            else
            {
                _shapesPanel.Stop();
            }

            if (testNumber == 13)
            {
                _fireworksPanel.Start();
            }
            else
            {
                _fireworksPanel.Stop();
            }

            if (testNumber == 14)
            {
                _touchDisplayDrawingPanel.Start();
            }
            else
            {
                _touchDisplayDrawingPanel.Stop();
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
