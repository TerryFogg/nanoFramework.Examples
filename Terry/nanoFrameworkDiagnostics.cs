using GraphicsDiagnostics;
using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Input;
using System;
using System.Drawing;
using Terry;

namespace nanoFramework.Diagnostics
{
    public sealed class nanoFrameworkDiagnostics : Window
    {

        private enum DiagnosticTest
        {
            None = 0,
            Opacity = 1,
            Gradient = 2,
            RandomLines = 3,
            MatrixRain = 4,
            Polygons = 5,
            Shapes = 6,
            Fireworks = 7,
            TouchDrawing = 8,
            SetPixel = 9,
            Console = 10,
            Oscilloscope = 11,
            LineGraph = 12,
            RollingGraph = 13,
            RadialGauge = 14,
            UIButtons = 15,
            LinearGauge = 16,
            LinearDials = 17,
            RadialDials = 18,
            DatePicker = 19,
            RadialGradients = 20,
            XYPlots = 21,
            BarGraphs = 22,
            HeatMaps = 23,
            StatusIndicators = 24,
            FontFamilies = 25,
            StripChart = 26,
            NumericDisplay = 27
        }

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
            "22 Bar Graphs",
            "23 Heat Maps",
            "24 Status Indicators",
            "25 Font Families",
            "26 Strip Chart",
            "27 Numeric Display"
        };

        // ------------------------------------------------------------
        // Fields
        // ------------------------------------------------------------
        private IDiagnosticTest _runningTest;
        private readonly NumericDisplayTest _numericDisplayTest;
        private readonly StripChartTest _stripChartTest;
        private readonly FontFamilyPanel _fontFamilyPanel;

        private readonly StatusIndicatorsTest _statusIndicatorsTest;
        private readonly int _navigationWidth;

        private readonly HeatMapTest _heatMapTest;

        private readonly DiagnosticsPanel _diagnosticsPanel;
        private readonly NavigationPanel _navigationPanel;

        // Graphics diagnostics
        private readonly RandomDrawLine _randomDrawLine;
        private readonly MatrixRainPanel _matrixRainPanel;
        private readonly PolygonPanel _polygonPanel;
        private readonly ShapesPanel _shapesPanel;
        private readonly FireworksPanel _fireworksPanel;
        private readonly TouchDisplayDrawingPanel _touchDisplayDrawingPanel;
        private readonly SetPixelPanel _setPixelPanel;
        private readonly ConsolePanel _consolePanel;
        private readonly OscilloscopeControl _oscilloscopeControl;

        // Visualisation diagnostics
        private readonly LineGraphTest _lineGraphTest;
        private readonly LineGraphRollingTest _lineGraphRollingTest;
        private readonly RadialGaugeTest _radialGaugeTest;
        private readonly LinearGaugeTest _linearGaugeTest;
        private readonly UIButtonTest _uiButtonTest;
        private readonly LinearDialTest _linearDialTest;
        private readonly RadialDialTest _radialDialTest;
        private readonly DateTimePickerTest _dateTimePickerTest;
        private readonly RadialGradientBloomPanel _radialGradientTest;
        private readonly XYPlotTest _xyPlotTest;
        private readonly BarGraphTest _barGraphTest;

        private DiagnosticTest _activeTest;

        // ------------------------------------------------------------
        // Construction
        // ------------------------------------------------------------

        public nanoFrameworkDiagnostics()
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

            int contentWidth = Width - _navigationWidth;

            Canvas root = new Canvas();
            Child = root;

            // --------------------------------------------------------
            // Background diagnostics panel
            // --------------------------------------------------------

            _diagnosticsPanel = new DiagnosticsPanel(_navigationWidth, Width);
            _diagnosticsPanel.Width = Width;
            _diagnosticsPanel.Height = Height;

            Canvas.SetLeft(_diagnosticsPanel, 0);
            Canvas.SetTop(_diagnosticsPanel, 0);

            root.Children.Add(_diagnosticsPanel);

            // --------------------------------------------------------
            // Graphics diagnostics
            // --------------------------------------------------------

            _randomDrawLine = new RandomDrawLine(_navigationWidth, contentWidth, Height);
            AddTestPanel(root, _randomDrawLine);

            _matrixRainPanel = new MatrixRainPanel(_navigationWidth, contentWidth, Height);
            AddTestPanel(root, _matrixRainPanel);

            _polygonPanel = new PolygonPanel(_navigationWidth, contentWidth, Height);
            AddTestPanel(root, _polygonPanel);

            _shapesPanel = new ShapesPanel(_navigationWidth, contentWidth, Height);
            AddTestPanel(root, _shapesPanel);

            _fireworksPanel = new FireworksPanel(_navigationWidth, contentWidth, Height);
            AddTestPanel(root, _fireworksPanel);

            _touchDisplayDrawingPanel = new TouchDisplayDrawingPanel(_navigationWidth, contentWidth, Height);
            AddTestPanel(root, _touchDisplayDrawingPanel);

            _setPixelPanel = new SetPixelPanel(_navigationWidth, contentWidth, Height);
            AddTestPanel(root, _setPixelPanel);

            _consolePanel = new ConsolePanel(_navigationWidth, contentWidth, Height);
            AddTestPanel(root, _consolePanel);

            _oscilloscopeControl = new OscilloscopeControl(_navigationWidth, contentWidth, Height);
            AddTestPanel(root, _oscilloscopeControl);

            // --------------------------------------------------------
            // Visualisation diagnostics
            // --------------------------------------------------------

            _lineGraphTest = new LineGraphTest(contentWidth, Height);
            AddTestPanel(root, _lineGraphTest);

            _lineGraphRollingTest = new LineGraphRollingTest(contentWidth, Height);
            AddTestPanel(root, _lineGraphRollingTest);

            _radialGaugeTest = new RadialGaugeTest(contentWidth, Height);
            AddTestPanel(root, _radialGaugeTest);

            _uiButtonTest = new UIButtonTest(contentWidth, Height);
            AddTestPanel(root, _uiButtonTest);

            _linearGaugeTest = new LinearGaugeTest(contentWidth, Height);
            AddTestPanel(root, _linearGaugeTest);

            _linearDialTest = new LinearDialTest(contentWidth, Height);
            AddTestPanel(root, _linearDialTest);

            _radialDialTest = new RadialDialTest(contentWidth, Height);
            AddTestPanel(root, _radialDialTest);

            _dateTimePickerTest = new DateTimePickerTest(contentWidth, Height);
            AddTestPanel(root, _dateTimePickerTest);

            _radialGradientTest = new RadialGradientBloomPanel(_navigationWidth, contentWidth, Height);
            AddTestPanel(root, _radialGradientTest);

            _xyPlotTest = new XYPlotTest(contentWidth, Height);
            AddTestPanel(root, _xyPlotTest);

            _barGraphTest = new BarGraphTest(contentWidth, Height);
            AddTestPanel(root, _barGraphTest);

            _heatMapTest = new HeatMapTest(contentWidth, Height);
            AddTestPanel(root, _heatMapTest);

            _statusIndicatorsTest = new StatusIndicatorsTest(contentWidth, Height);
            AddTestPanel(root, _statusIndicatorsTest);

            // --------------------------------------------------------
            // Font and numeric diagnostics
            // --------------------------------------------------------

            _fontFamilyPanel = new FontFamilyPanel(_navigationWidth, contentWidth, Height);
            AddTestPanel(root, _fontFamilyPanel);

            _stripChartTest = new StripChartTest(_navigationWidth, contentWidth, Height);
            AddTestPanel(root, _stripChartTest);

            _numericDisplayTest = new NumericDisplayTest(_navigationWidth, contentWidth, Height);
            AddTestPanel(root, _numericDisplayTest);

            // --------------------------------------------------------
            // Navigation
            // --------------------------------------------------------

            _navigationPanel = new NavigationPanel(_navigationWidth, Height, TestLabels);
            _navigationPanel.SelectedTestChanged += OnSelectedTestChanged;

            Canvas.SetLeft(_navigationPanel, 0);
            Canvas.SetTop(_navigationPanel, 0);

            root.Children.Add(_navigationPanel);

            TouchGestureChanged += OnTouchGestureChanged;

            // --------------------------------------------------------
            // Initialise first diagnostic
            // --------------------------------------------------------

            _activeTest = DiagnosticTest.None;
            SelectTest((int)DiagnosticTest.Opacity);
        }
        // ------------------------------------------------------------
        // Common panel positioning
        // ------------------------------------------------------------

        private void AddTestPanel(Canvas root, UIElement panel)
        {
            Canvas.SetLeft(panel, _navigationWidth);
            Canvas.SetTop(panel, 0);

            root.Children.Add(panel);
        }

        // ------------------------------------------------------------
        // Navigation events
        // ------------------------------------------------------------

        private void OnSelectedTestChanged(
            object sender,
            EventArgs e)
        {
            SelectTest(_navigationPanel.SelectedTest);
        }

        // ------------------------------------------------------------
        // Gesture handling
        // ------------------------------------------------------------

        private void OnTouchGestureChanged(
            object sender,
            TouchGestureEventArgs e)
        {
            if (_activeTest == DiagnosticTest.TouchDrawing)
            {
                _touchDisplayDrawingPanel.ShowGesture(e.Gesture);
            }
        }

        // ------------------------------------------------------------
        // Test selection
        // ------------------------------------------------------------

        private void SelectTest(int testNumber)
        {
            if (testNumber < (int)DiagnosticTest.Opacity ||
                testNumber > TestLabels.Length)
            {
                return;
            }

            DiagnosticTest selectedTest =
                (DiagnosticTest)testNumber;

            if (_activeTest == selectedTest)
            {
                return;
            }

            StopCurrentTest();
            _activeTest = selectedTest;

            _diagnosticsPanel.Clear();

            if (_navigationPanel.SelectedTest != testNumber)
            {
                _navigationPanel.SelectedTest = testNumber;
            }

            StartTest(selectedTest);
        }

        // ------------------------------------------------------------
        // Start selected test
        // ------------------------------------------------------------

        // ------------------------------------------------------------
        // Start selected diagnostic
        //
        // All standard diagnostics implement IDiagnosticTest.
        // The active instance is retained for automatic Stop().
        //
        // Opacity and Gradient are handled separately.
        // ------------------------------------------------------------

        private void StartTest(DiagnosticTest test)
        {
            _runningTest = null;

            switch (test)
            {
                // ----------------------------------------------------
                // Built-in diagnostics
                // ----------------------------------------------------

                case DiagnosticTest.Opacity:
                    _diagnosticsPanel.ShowOpacity();
                    return;

                case DiagnosticTest.Gradient:
                    _diagnosticsPanel.ShowGradient();
                    return;

                // ----------------------------------------------------
                // Graphics diagnostics
                // ----------------------------------------------------

                case DiagnosticTest.RandomLines:
                    _runningTest = _randomDrawLine;
                    break;

                case DiagnosticTest.MatrixRain:
                    _runningTest = _matrixRainPanel;
                    break;

                case DiagnosticTest.Polygons:
                    _runningTest = _polygonPanel;
                    break;

                case DiagnosticTest.Shapes:
                    _runningTest = _shapesPanel;
                    break;

                case DiagnosticTest.Fireworks:
                    _runningTest = _fireworksPanel;
                    break;

                case DiagnosticTest.TouchDrawing:
                    _runningTest = _touchDisplayDrawingPanel;
                    break;

                case DiagnosticTest.SetPixel:
                    _runningTest = _setPixelPanel;
                    break;

                case DiagnosticTest.Console:
                    _runningTest = _consolePanel;
                    break;

                case DiagnosticTest.Oscilloscope:
                    _runningTest = _oscilloscopeControl;
                    break;

                // ----------------------------------------------------
                // Visualisation diagnostics
                // ----------------------------------------------------

                case DiagnosticTest.LineGraph:
                    _runningTest = _lineGraphTest;
                    break;

                case DiagnosticTest.RollingGraph:
                    _runningTest = _lineGraphRollingTest;
                    break;

                case DiagnosticTest.RadialGauge:
                    _runningTest = _radialGaugeTest;
                    break;

                case DiagnosticTest.UIButtons:
                    _runningTest = _uiButtonTest;
                    break;

                case DiagnosticTest.LinearGauge:
                    _runningTest = _linearGaugeTest;
                    break;

                case DiagnosticTest.LinearDials:
                    _runningTest = _linearDialTest;
                    break;

                case DiagnosticTest.RadialDials:
                    _runningTest = _radialDialTest;
                    break;

                case DiagnosticTest.DatePicker:
                    _runningTest = _dateTimePickerTest;
                    break;

                case DiagnosticTest.RadialGradients:
                    _runningTest = _radialGradientTest;
                    break;

                case DiagnosticTest.XYPlots:
                    _runningTest = _xyPlotTest;
                    break;

                case DiagnosticTest.BarGraphs:
                    _runningTest = _barGraphTest;
                    break;

                case DiagnosticTest.HeatMaps:
                    _runningTest = _heatMapTest;
                    break;

                case DiagnosticTest.StatusIndicators:
                    _runningTest = _statusIndicatorsTest;
                    break;

                // ----------------------------------------------------
                // Additional diagnostics
                // ----------------------------------------------------

                case DiagnosticTest.FontFamilies:
                    _runningTest = _fontFamilyPanel;
                    break;

                case DiagnosticTest.StripChart:
                    _runningTest = _stripChartTest;
                    break;

                case DiagnosticTest.NumericDisplay:
                    _runningTest = _numericDisplayTest;
                    break;
            }

            // --------------------------------------------------------
            // Start the selected diagnostic
            // --------------------------------------------------------

            if (_runningTest != null)
            {
                _runningTest.Start();
            }
        }
        // ------------------------------------------------------------
        // Stop previous test
        // ------------------------------------------------------------

        private void StopCurrentTest()
        {
            if (_runningTest != null)
            {
                _runningTest.Stop();
                _runningTest = null;
            }
        }

        // ------------------------------------------------------------
        // Compact diagnostic type
        // ------------------------------------------------------------

        private enum CompactDiagnostic
        {
            None,
            Opacity,
            Gradient
        }

        // ------------------------------------------------------------
        // Diagnostics background panel
        // ------------------------------------------------------------

        private sealed class DiagnosticsPanel : Panel
        {
            private readonly int _contentLeft;
            private readonly int _contentWidth;

            private CompactDiagnostic _diagnostic =
                CompactDiagnostic.None;

            public DiagnosticsPanel(
                int contentLeft,
                int screenWidth)
            {
                _contentLeft = contentLeft;
                _contentWidth = screenWidth - contentLeft;
            }

            public void ShowOpacity()
            {
                _diagnostic = CompactDiagnostic.Opacity;
                Invalidate();
            }

            public void ShowGradient()
            {
                _diagnostic = CompactDiagnostic.Gradient;
                Invalidate();
            }

            public void Clear()
            {
                _diagnostic = CompactDiagnostic.None;
                Invalidate();
            }

            protected override void MeasureOverride(
                int availableWidth,
                int availableHeight,
                out int desiredWidth,
                out int desiredHeight)
            {
                desiredWidth = availableWidth;
                desiredHeight = availableHeight;
            }

            protected override void ArrangeOverride(
                int arrangeWidth,
                int arrangeHeight)
            {
            }

            public override void OnRender(DrawingContext dc)
            {
                // Clear the diagnostics content area.
                dc.Bitmap.FillRectangle(
                    _contentLeft,
                    0,
                    _contentWidth,
                    ActualHeight,
                    Color.Black);

                // Render compact diagnostics only.
                switch (_diagnostic)
                {
                    case CompactDiagnostic.Opacity:
                        DrawOpacitySamples.Render(
                            dc,
                            _contentLeft,
                            _contentWidth);
                        break;

                    case CompactDiagnostic.Gradient:
                        GradientPanel.Render(
                            dc,
                            _contentLeft,
                            _contentWidth);
                        break;
                }
            }
        }
    }
}