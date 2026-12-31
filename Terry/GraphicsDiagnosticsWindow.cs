using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Input;
using System;
using System.Drawing;
using Terry;

namespace GraphicsDiagnostics
{
    public sealed class GraphicsDiagnosticsWindow : Window
    {
        // ------------------------------------------------------------
        // Test labels
        // ------------------------------------------------------------

        private static readonly string[] TestLabels = new string[]
        {
            "1 Opacity",
            "2 Gradient",
            "3 Random Lines",
            "4 Matrix Rain",
            "5 Polygons",
            "6 Shapes",
            "7 Fireworks",
            "8 Touch Drawing",
            "9 Set Pixel",
            "10 Console",
            "11 Oscilloscope",
            "12 Line Graph",
            "13 Rolling Graph",
            "14 Radial Gauge",
            "15 UI Buttons",
            "16 Linear Gauge",
            "17 Linear Dials",
            "18 Radial Dials",
            "19 Date Picker",
            "20 Radial Gradients",
            "21 XY Plots",
            "22 Bar Graphs"


   };

        // ------------------------------------------------------------
        // Fields
        // ------------------------------------------------------------
        private readonly BarGraphTest _barGraphTest;
        private readonly XYPlotTest _xyPlotTest;
        private readonly RadialGradientBloomPanel _radialGradientTest;
        private readonly RadialDialTest _radialDialTest;
        private readonly LinearDialTest _linearDialTest;
        private readonly DateTimePickerTest _dateTimePickerTest;
        private readonly int _navigationWidth;

        private readonly RadialGaugeTest _radialGaugeTest;

        private readonly DiagnosticsPanel _diagnosticsPanel;
        private readonly NavigationPanel _navigationPanel;

        private readonly RandomDrawLine _randomDrawLine;
        private readonly MatrixRainPanel _matrixRainPanel;
        private readonly PolygonPanel _polygonPanel;
        private readonly ShapesPanel _shapesPanel;
        private readonly FireworksPanel _fireworksPanel;
        private readonly TouchDisplayDrawingPanel _touchDisplayDrawingPanel;
        private readonly SetPixelPanel _setPixelPanel;
        private readonly ConsolePanel _consolePanel;
        private readonly OscilloscopeControl _oscilloscopeControl;
        private readonly LineGraphTest _lineGraphTest;
        private readonly LineGraphRollingTest _lineGraphRollingTest;
        private readonly LinearGaugeTest _linearGaugeTest;
        private readonly UIButtonTest _uiButtonTest;

        private const int BloomCount = 6;
        private const int FramePeriodMs = 50;
        private const int GrowthPerFrame = 5;
        private const int StartStagger = 6;


        // ------------------------------------------------------------
        // Construction
        // ------------------------------------------------------------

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

            // --------------------------------------------------------
            // Background diagnostics panel
            // --------------------------------------------------------

            _diagnosticsPanel =
                new DiagnosticsPanel(_navigationWidth, Width);

            Canvas.SetLeft(_diagnosticsPanel, 0);
            Canvas.SetTop(_diagnosticsPanel, 0);

            _diagnosticsPanel.Width = Width;
            _diagnosticsPanel.Height = Height;

            root.Children.Add(_diagnosticsPanel);

            // --------------------------------------------------------
            // Graphics diagnostics
            // --------------------------------------------------------

            _randomDrawLine = new RandomDrawLine(
                _navigationWidth,
                Width - _navigationWidth,
                Height);

            Canvas.SetLeft(_randomDrawLine, _navigationWidth);
            Canvas.SetTop(_randomDrawLine, 0);
            root.Children.Add(_randomDrawLine);

            _matrixRainPanel = new MatrixRainPanel(
                _navigationWidth,
                Width - _navigationWidth,
                Height);

            Canvas.SetLeft(_matrixRainPanel, _navigationWidth);
            Canvas.SetTop(_matrixRainPanel, 0);
            root.Children.Add(_matrixRainPanel);

            _polygonPanel = new PolygonPanel(
                _navigationWidth,
                Width - _navigationWidth,
                Height);

            Canvas.SetLeft(_polygonPanel, _navigationWidth);
            Canvas.SetTop(_polygonPanel, 0);
            root.Children.Add(_polygonPanel);

            _shapesPanel = new ShapesPanel(
                _navigationWidth,
                Width - _navigationWidth,
                Height);

            Canvas.SetLeft(_shapesPanel, _navigationWidth);
            Canvas.SetTop(_shapesPanel, 0);
            root.Children.Add(_shapesPanel);

            _fireworksPanel = new FireworksPanel(
                _navigationWidth,
                Width - _navigationWidth,
                Height);

            Canvas.SetLeft(_fireworksPanel, _navigationWidth);
            Canvas.SetTop(_fireworksPanel, 0);
            root.Children.Add(_fireworksPanel);

            _touchDisplayDrawingPanel =
                new TouchDisplayDrawingPanel(
                    _navigationWidth,
                    Width - _navigationWidth,
                    Height);

            Canvas.SetLeft(
                _touchDisplayDrawingPanel,
                _navigationWidth);

            Canvas.SetTop(_touchDisplayDrawingPanel, 0);
            root.Children.Add(_touchDisplayDrawingPanel);

            _setPixelPanel = new SetPixelPanel(
                _navigationWidth,
                Width - _navigationWidth,
                Height);

            Canvas.SetLeft(_setPixelPanel, _navigationWidth);
            Canvas.SetTop(_setPixelPanel, 0);
            root.Children.Add(_setPixelPanel);

            _consolePanel = new ConsolePanel(
                _navigationWidth,
                Width - _navigationWidth,
                Height);

            Canvas.SetLeft(_consolePanel, _navigationWidth);
            Canvas.SetTop(_consolePanel, 0);
            root.Children.Add(_consolePanel);

            _oscilloscopeControl = new OscilloscopeControl(
                _navigationWidth,
                Width - _navigationWidth,
                Height);

            Canvas.SetLeft(_oscilloscopeControl, _navigationWidth);
            Canvas.SetTop(_oscilloscopeControl, 0);
            root.Children.Add(_oscilloscopeControl);

            // --------------------------------------------------------
            // Visualisation diagnostics
            // --------------------------------------------------------

            _lineGraphTest = new LineGraphTest(
                Width - _navigationWidth,
                Height);

            Canvas.SetLeft(_lineGraphTest, _navigationWidth);
            Canvas.SetTop(_lineGraphTest, 0);
            root.Children.Add(_lineGraphTest);

            _lineGraphRollingTest = new LineGraphRollingTest(
                Width - _navigationWidth,
                Height);

            Canvas.SetLeft(
                _lineGraphRollingTest,
                _navigationWidth);

            Canvas.SetTop(_lineGraphRollingTest, 0);
            root.Children.Add(_lineGraphRollingTest);

            _radialGaugeTest = new RadialGaugeTest(
                Width - _navigationWidth,
                Height);

            Canvas.SetLeft(_radialGaugeTest, _navigationWidth);
            Canvas.SetTop(_radialGaugeTest, 0);
            root.Children.Add(_radialGaugeTest);

            _linearGaugeTest = new LinearGaugeTest(
                Width - _navigationWidth,
                Height);

            Canvas.SetLeft(_linearGaugeTest, _navigationWidth);
            Canvas.SetTop(_linearGaugeTest, 0);

            root.Children.Add(_linearGaugeTest);
            _uiButtonTest = new UIButtonTest(Width - _navigationWidth, Height);
            Canvas.SetLeft(_uiButtonTest, _navigationWidth);
            Canvas.SetTop(_uiButtonTest, 0);
            root.Children.Add(_uiButtonTest);

            _linearDialTest = new LinearDialTest(Width - _navigationWidth, Height);
            Canvas.SetLeft(_linearDialTest, _navigationWidth);
            Canvas.SetTop(_linearDialTest, 0);
            root.Children.Add(_linearDialTest);

            _radialDialTest = new RadialDialTest(
                Width - _navigationWidth,
                Height);

            _radialGradientTest = new RadialGradientBloomPanel(
    _navigationWidth,
    Width - _navigationWidth,
    Height);

            _barGraphTest = new BarGraphTest(
    Width - _navigationWidth,
    Height);

            Canvas.SetLeft(_barGraphTest, _navigationWidth);
            Canvas.SetTop(_barGraphTest, 0);

            root.Children.Add(_barGraphTest);

            Canvas.SetLeft(_radialGradientTest, _navigationWidth);
            Canvas.SetTop(_radialGradientTest, 0);

            root.Children.Add(_radialGradientTest);

            Canvas.SetLeft(_radialDialTest, _navigationWidth);
            Canvas.SetTop(_radialDialTest, 0);

            root.Children.Add(_radialDialTest);


            // --------------------------------------------------------
            // Date Picker diagnostics.
            // --------------------------------------------------------

            _dateTimePickerTest = new DateTimePickerTest(
                Width - _navigationWidth,
                Height);

            Canvas.SetLeft(_dateTimePickerTest, _navigationWidth);
            Canvas.SetTop(_dateTimePickerTest, 0);

            root.Children.Add(_dateTimePickerTest);

            // --------------------------------------------------------
            // XY Plot diagnostics
            // --------------------------------------------------------

            _xyPlotTest = new XYPlotTest(
                Width - _navigationWidth,
                Height);

            Canvas.SetLeft(_xyPlotTest, _navigationWidth);
            Canvas.SetTop(_xyPlotTest, 0);
            root.Children.Add(_xyPlotTest);

            // --------------------------------------------------------
            // Navigation
            // --------------------------------------------------------

            _navigationPanel = new NavigationPanel(_navigationWidth, Height, TestLabels);

            _navigationPanel.SelectedTestChanged += OnSelectedTestChanged;


            Canvas.SetLeft(_navigationPanel, 0);
            Canvas.SetTop(_navigationPanel, 0);

            root.Children.Add(_navigationPanel);

            TouchGestureChanged += OnTouchGestureChanged;
        }

        private void OnSelectedTestChanged(object sender, EventArgs e)
        {
            SelectTest(_navigationPanel.SelectedTest);
        }

        // ------------------------------------------------------------
        // Gesture handling
        // ------------------------------------------------------------

        private void OnTouchGestureChanged(object sender, TouchGestureEventArgs e)
        {
            if (_navigationPanel.SelectedTest == 10)
            {
                _touchDisplayDrawingPanel.ShowGesture(e.Gesture);
            }
        }

        // ------------------------------------------------------------
        // Select diagnostics test
        // ------------------------------------------------------------

        private void SelectTest(int testNumber)
        {
            _diagnosticsPanel.CurrentTest = testNumber;
            _navigationPanel.SelectedTest = testNumber;

            if (testNumber == 3)
            {
                _randomDrawLine.Start();
            }
            else
            {
                _randomDrawLine.Stop();
            }

            if (testNumber == 4)
            {
                _matrixRainPanel.Start();
            }
            else
            {
                _matrixRainPanel.Stop();
            }

            if (testNumber == 5)
            {
                _polygonPanel.Start();
            }
            else
            {
                _polygonPanel.Stop();
            }

            if (testNumber == 6)
            {
                _shapesPanel.Start();
            }
            else
            {
                _shapesPanel.Stop();
            }

            if (testNumber == 7)
            {
                _fireworksPanel.Start();
            }
            else
            {
                _fireworksPanel.Stop();
            }

            if (testNumber == 8)
            {
                _touchDisplayDrawingPanel.Start();
            }
            else
            {
                _touchDisplayDrawingPanel.Stop();
            }

            if (testNumber == 9)
            {
                _setPixelPanel.Start();
            }
            else
            {
                _setPixelPanel.Stop();
            }

            if (testNumber == 10)
            {
                _consolePanel.Start();
            }
            else
            {
                _consolePanel.Stop();
            }

            if (testNumber == 11)
            {
                _oscilloscopeControl.Start();
            }
            else
            {
                _oscilloscopeControl.Stop();
            }

            if (testNumber == 12)
            {
                _lineGraphTest.Start();
            }
            else
            {
                _lineGraphTest.Stop();
            }

            if (testNumber == 13)
            {
                _lineGraphRollingTest.Start();
            }
            else
            {
                _lineGraphRollingTest.Stop();
            }

            if (testNumber == 14)
            {
                _radialGaugeTest.Start();
            }
            else
            {
                _radialGaugeTest.Stop();
            }

            if (testNumber == 15)
            {
                _uiButtonTest.Start();
            }
            else
            {
                _uiButtonTest.Stop();
            }
            if (testNumber == 16)
            {
                _linearGaugeTest.Start();
            }
            else
            {
                _linearGaugeTest.Stop();
            }
            if (testNumber == 17)
            {
                _linearDialTest.Start();
            }
            else
            {
                _linearDialTest.Stop();
            }
            if (testNumber == 18)
            {
                _radialDialTest.Start();
            }
            else
            {
                _radialDialTest.Stop();
            }
            if (testNumber == 19)
            {
                _dateTimePickerTest.Start();
            }
            else
            {
                _dateTimePickerTest.Stop();
            }
            if (testNumber == 20)
            {
                _radialGradientTest.Start();
            }
            else
            {
                _radialGradientTest.Stop();
            }
            if (testNumber == 21)
            {
                _xyPlotTest.Start();
            }
            else
            {
                _xyPlotTest.Stop();
            }
            if (testNumber == 22)
            {
                _barGraphTest.Start();
            }
            else
            {
                _barGraphTest.Stop();
            }
        }

        // ------------------------------------------------------------
        // Diagnostics background panel
        // ------------------------------------------------------------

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
                if (_currentTest != 10 &&
                    _currentTest != 13 &&
                    _currentTest != 14 &&
                    _currentTest != 15 &&
                    _currentTest != 16 &&
                    _currentTest != 17 &&
                    _currentTest != 18 &&
                    _currentTest != 19 &&
                    _currentTest != 20 &&
                    _currentTest != 21 &&
                     _currentTest != 22)
                {
                    dc.Bitmap.FillRectangle(
                        _contentLeft,
                        0,
                        _contentWidth,
                        ActualHeight,
                        Color.Black);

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
                }
            }
        }
    }
}