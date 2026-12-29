using System;
using System.Drawing;
using System.Threading;

using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Threading;
using nanoFramework.Visualisations;

namespace nanoFramework.Libraries.Test
{
    internal static class GraphTests
    {
        // ------------------------------------------------------------
        // Configuration
        // ------------------------------------------------------------

        private static GraphDiagnosticBar _diagnosticBar;
        private const int TestIntervalMs = 100;
        private const int GraphRefreshIntervalMs = 200;
        private const int StaticTestDurationMs = 300;

        private const int RollingBufferCapacity = 3000;
        private const int VisiblePointCount = 200;

        private const int StaticMode = 0;
        private const int MultipleMode = 1;
        private const int RollingMode = 2;
        private const int DragMode = 3;

        // ------------------------------------------------------------
        // Fields
        // ------------------------------------------------------------

        private static int _mode;
        private static int _testIndex;
        private static int _elapsedMs;
        private static int _refreshElapsedMs;

        private static LineGraph _largeGraph;
        private static LineGraph _smallGraph;

        private static RollingDataBuffer _rollingBuffer;

        private static Timer _timer;
        private static bool _queued;

        private static readonly Random _random = new Random();

        // ------------------------------------------------------------
        // Public test entry points
        // ------------------------------------------------------------

        public static void RunStaticGraphTests()
        {
            Run(StaticMode);
        }

        public static void RunMultipleSeriesTest()
        {
            Run(MultipleMode);
        }

        public static void RunRollingGraphTest()
        {
            Run(RollingMode);
        }

        public static void RunDragTest()
        {
            Run(DragMode);
        }

        // ------------------------------------------------------------
        // Common application setup
        // ------------------------------------------------------------

        private static void Run(int mode)
        {
            _mode = mode;
            _testIndex = 0;
            _elapsedMs = 0;
            _refreshElapsedMs = 0;
            _queued = false;

            int screenWidth = DisplayControl.ScreenWidth;
            int screenHeight = DisplayControl.ScreenHeight;

            Window window = new Window
            {
                Width = screenWidth,
                Height = screenHeight,
                Background = new SolidColorBrush(Color.Black),
                Visibility = Visibility.Visible
            };

            Canvas root = new Canvas
            {
                Width = screenWidth,
                Height = screenHeight
            };

            window.Child = root;

            const int margin = 10;
            const int gap = 10;

            int graphWidth = screenWidth - margin * 2;

            if (_mode == DragMode)
            {
                const int diagnosticHeight = 36;

                int graphHeight =
                    screenHeight - margin * 2 - diagnosticHeight;

                _largeGraph = CreateGraph(
                    graphWidth,
                    graphHeight,
                    "LineGraph - Drag Test");

                _largeGraph.DragSensitivity = 1.0;

                Canvas.SetLeft(_largeGraph, margin);
                Canvas.SetTop(_largeGraph, margin);

                root.Children.Add(_largeGraph);

                GraphFonts fonts = new GraphFonts();

                _diagnosticBar = new GraphDiagnosticBar(
                    _largeGraph,
                    screenWidth,
                    diagnosticHeight,
                    fonts.AxisValues);

                Canvas.SetLeft(_diagnosticBar, 0);

                Canvas.SetTop(
                    _diagnosticBar,
                    screenHeight - diagnosticHeight);

                root.Children.Add(_diagnosticBar);


                _smallGraph = null;
            }
            else
            {
                // Two graphs for static, multiple and rolling tests.
                int availableHeight =
                    screenHeight - margin * 2 - gap;

                int smallHeight =
                    availableHeight * 38 / 100;

                int largeHeight =
                    availableHeight - smallHeight;

                _largeGraph = CreateGraph(
                    graphWidth,
                    largeHeight,
                    "Large Graph");

                _smallGraph = CreateGraph(
                    graphWidth,
                    smallHeight,
                    "Small Graph");

                _largeGraph.DragSensitivity = 3.0;

                Canvas.SetLeft(_largeGraph, margin);
                Canvas.SetTop(_largeGraph, margin);

                root.Children.Add(_largeGraph);

                Canvas.SetLeft(_smallGraph, margin);

                Canvas.SetTop(
                    _smallGraph,
                    margin + largeHeight + gap);

                root.Children.Add(_smallGraph);

                _smallGraph.XAxis.LabelFormat =
                    AxisLabelFormat.Decimal;

                _smallGraph.XAxis.DecimalPlaces = 1;

                _smallGraph.YAxis.LabelFormat =
                    AxisLabelFormat.Decimal;

                _smallGraph.YAxis.DecimalPlaces = 2;
            }

            Application app = new Application();

            Touch.Initialize(app);

            _largeGraph.Dispatcher.BeginInvoke(
                new DispatcherOperationCallback(
                    StartSelectedTest),
                null);

            app.Run(window);
        }

        // ------------------------------------------------------------
        // Graph creation
        // ------------------------------------------------------------

        private static LineGraph CreateGraph(
            int width,
            int height,
            string title)
        {
            LineGraph graph = new LineGraph
            {
                Width = width,
                Height = height,

                Title = title,
                ShowTitle = true,
                ShowLegend = true,

                BackgroundColor = Color.Black,
                GridColor = Color.DarkGray,
                AxisColor = Color.White,
                TitleColor = Color.White,
                LegendTextColor = Color.White
            };

            graph.XAxis.Title = "Time (seconds)";
            graph.YAxis.Title = "Temperature (C)";

            graph.XAxis.AutoScale = true;
            graph.YAxis.AutoScale = true;

            graph.XAxis.AutoTickInterval = true;
            graph.YAxis.AutoTickInterval = true;

            graph.XAxis.TickCount = 5;
            graph.YAxis.TickCount = 5;

            graph.XAxis.ShowGrid = true;
            graph.YAxis.ShowGrid = true;

            graph.XAxis.ShowLabels = true;
            graph.YAxis.ShowLabels = true;

            return graph;
        }

        // ------------------------------------------------------------
        // Test startup
        // ------------------------------------------------------------

        private static object StartSelectedTest(object state)
        {
            switch (_mode)
            {
                case StaticMode:
                    _testIndex = 0;
                    ShowStaticTest(_testIndex);
                    StartTimer();
                    break;

                case MultipleMode:
                    ShowMultipleSeries();
                    break;

                case RollingMode:
                case DragMode:
                    StartRolling();
                    StartTimer();
                    break;
            }

            return null;
        }

        private static void StartTimer()
        {
            if (_timer != null)
            {
                return;
            }

            _timer = new Timer(
                OnTimer,
                null,
                TestIntervalMs,
                TestIntervalMs);
        }

        // ------------------------------------------------------------
        // Timer
        // ------------------------------------------------------------

        private static void OnTimer(object state)
        {
            if (_queued)
            {
                return;
            }

            _queued = true;

            _largeGraph.Dispatcher.BeginInvoke(
                new DispatcherOperationCallback(
                    UpdateOnDispatcher),
                null);
        }

        private static object UpdateOnDispatcher(object state)
        {
            _queued = false;

            _elapsedMs += TestIntervalMs;

            if (_mode == StaticMode)
            {
                if (_elapsedMs >= StaticTestDurationMs)
                {
                    _elapsedMs = 0;
                    _testIndex++;

                    if (_testIndex >= 10)
                    {
                        _testIndex = 0;
                    }

                    ShowStaticTest(_testIndex);
                }
            }
            else if (_mode == RollingMode ||
                _mode == DragMode)
            {
                UpdateRolling();
            }

            return null;
        }

        // ------------------------------------------------------------
        // Static graph tests
        // ------------------------------------------------------------

        private static void ShowStaticTest(int index)
        {
            DataPoint[][] datasets = CreateTestData();

            if (index < 0 || index >= datasets.Length)
            {
                return;
            }

            _largeGraph.Resume();

            if (_smallGraph != null)
            {
                _smallGraph.Resume();
            }

            _largeGraph.ViewMode = GraphViewMode.FullScale;
            _largeGraph.ClearSeries();

            _largeGraph.Title =
                "Large Graph - Test " + (index + 1);

            AddSeries(
                _largeGraph,
                "Test Data",
                datasets[index],
                Color.Lime);

            _largeGraph.Refresh();

            if (_smallGraph != null)
            {
                _smallGraph.ViewMode = GraphViewMode.FullScale;
                _smallGraph.ClearSeries();

                _smallGraph.Title =
                    "Small Graph - Test " + (index + 1);

                AddSeries(
                    _smallGraph,
                    "Test Data",
                    datasets[index],
                    Color.Cyan);

                _smallGraph.Refresh();
            }
        }

        // ------------------------------------------------------------
        // Multiple-series test
        // ------------------------------------------------------------

        private static void ShowMultipleSeries()
        {
            DataPoint[] series1 =
            {
                new DataPoint(0, 20),
                new DataPoint(1, 35),
                new DataPoint(2, 30),
                new DataPoint(3, 50),
                new DataPoint(4, 45),
                new DataPoint(5, 65),
                new DataPoint(6, 60),
                new DataPoint(7, 80)
            };

            DataPoint[] series2 =
            {
                new DataPoint(0, 75),
                new DataPoint(1, 65),
                new DataPoint(2, 70),
                new DataPoint(3, 55),
                new DataPoint(4, 60),
                new DataPoint(5, 40),
                new DataPoint(6, 45),
                new DataPoint(7, 25)
            };

            DataPoint[] series3 =
            {
                new DataPoint(0, 40),
                new DataPoint(1, 45),
                new DataPoint(2, 35),
                new DataPoint(3, 55),
                new DataPoint(4, 50),
                new DataPoint(5, 60),
                new DataPoint(6, 55),
                new DataPoint(7, 65)
            };

            DataPoint[] series4 =
            {
                new DataPoint(0, 10),
                new DataPoint(1, 15),
                new DataPoint(2, 25),
                new DataPoint(3, 20),
                new DataPoint(4, 35),
                new DataPoint(5, 30),
                new DataPoint(6, 45),
                new DataPoint(7, 40)
            };

            _largeGraph.ClearSeries();
            _largeGraph.ViewMode = GraphViewMode.FullScale;
            _largeGraph.Title = "Large Graph - Multiple Series";

            AddSeries(_largeGraph, "Series A", series1, Color.Lime);
            AddSeries(_largeGraph, "Series B", series2, Color.Cyan);
            AddSeries(_largeGraph, "Series C", series3, Color.Yellow);
            AddSeries(_largeGraph, "Series D", series4, Color.Magenta);

            _largeGraph.Refresh();

            if (_smallGraph != null)
            {
                _smallGraph.ClearSeries();
                _smallGraph.ViewMode = GraphViewMode.FullScale;
                _smallGraph.Title = "Small Graph - Multiple Series";

                AddSeries(_smallGraph, "Series A", series1, Color.Lime);
                AddSeries(_smallGraph, "Series B", series2, Color.Cyan);
                AddSeries(_smallGraph, "Series C", series3, Color.Yellow);
                AddSeries(_smallGraph, "Series D", series4, Color.Magenta);

                _smallGraph.Refresh();
            }
        }

        // ------------------------------------------------------------
        // Rolling-buffer tests
        // ------------------------------------------------------------

        private static void StartRolling()
        {
            _elapsedMs = 0;
            _refreshElapsedMs = 0;

            _rollingBuffer =
                new RollingDataBuffer(RollingBufferCapacity);

            _largeGraph.ClearSeries();

            _largeGraph.Title =
                _mode == DragMode
                    ? "LineGraph - Drag Test"
                    : "Large Graph - Windowed (100)";

            _largeGraph.ViewMode = GraphViewMode.Windowed;
            _largeGraph.ShowBufferNavigator = true;

            _largeGraph.WindowFillMode =
                WindowFillMode.Progressive;

            _largeGraph.VisiblePointCount =
                VisiblePointCount;

            _largeGraph.ExpectedSampleInterval =
                TestIntervalMs / 1000.0;

            _largeGraph.AddSeries(
                new DataSeries("Live Sensor", _rollingBuffer)
                {
                    Color = Color.Lime,
                    LineWidth = 2,
                    Visible = true
                });

            if (_smallGraph != null)
            {
                _smallGraph.ClearSeries();

                _smallGraph.Title =
                    "Small Graph - FullScale";

                _smallGraph.ViewMode =
                    GraphViewMode.FullScale;

                _smallGraph.AddSeries(
                    new DataSeries("Live Sensor", _rollingBuffer)
                    {
                        Color = Color.Cyan,
                        LineWidth = 2,
                        Visible = true
                    });
            }

            AddRollingReading();

            _largeGraph.Refresh();

            if (_smallGraph != null)
            {
                _smallGraph.Refresh();
            }
        }

        private static void UpdateRolling()
        {
            // Continue collecting data while paused.
            AddRollingReading();

            _refreshElapsedMs += TestIntervalMs;

            if (_refreshElapsedMs < GraphRefreshIntervalMs)
            {
                return;
            }

            _refreshElapsedMs = 0;

            // Live: redraw.
            // Paused: maintain the historical position.
            _largeGraph.NotifyDataChanged();

            if (_diagnosticBar != null)
{
    _diagnosticBar.Update();
}
        }

        private static void AddRollingReading()
        {
            double time = _elapsedMs / 1000.0;

            double temperature =
                20.0 + _random.Next(101) / 10.0;

            _rollingBuffer.Add(time, temperature);
        }

        // ------------------------------------------------------------
        // Series helper
        // ------------------------------------------------------------

        private static void AddSeries(
            LineGraph graph,
            string name,
            DataPoint[] points,
            Color color)
        {
            graph.AddSeries(
                new DataSeries(name, points)
                {
                    Color = color,
                    LineWidth = 2,
                    Visible = true
                });
        }

        // ------------------------------------------------------------
        // Original static datasets
        // ------------------------------------------------------------

        private static DataPoint[][] CreateTestData()
        {
            return new DataPoint[][]
            {
                // Test 1: Normal positive values.
                new DataPoint[]
                {
                    new DataPoint(0, 10),
                    new DataPoint(1, 25),
                    new DataPoint(2, 18),
                    new DataPoint(3, 40),
                    new DataPoint(4, 32),
                    new DataPoint(5, 65),
                    new DataPoint(6, 50),
                    new DataPoint(7, 80),
                    new DataPoint(8, 70),
                    new DataPoint(9, 55),
                    new DataPoint(10, 75),
                    new DataPoint(11, 60),
                    new DataPoint(12, 85),
                    new DataPoint(13, 72),
                    new DataPoint(14, 95),
                    new DataPoint(15, 78)
                },

                // Test 2: Negative and positive values.
                new DataPoint[]
                {
                    new DataPoint(0, -40),
                    new DataPoint(1, -20),
                    new DataPoint(2, 10),
                    new DataPoint(3, -5),
                    new DataPoint(4, 30),
                    new DataPoint(5, 50),
                    new DataPoint(6, -15),
                    new DataPoint(7, 20),
                    new DataPoint(8, -30),
                    new DataPoint(9, 40),
                    new DataPoint(10, -10),
                    new DataPoint(11, 60),
                    new DataPoint(12, -25),
                    new DataPoint(13, 15),
                    new DataPoint(14, 95),
                    new DataPoint(15, 78)
                },

                // Test 3: Small decimal values.
                new DataPoint[]
                {
                    new DataPoint(0, 0.010),
                    new DataPoint(1, 0.025),
                    new DataPoint(2, 0.018),
                    new DataPoint(3, 0.045),
                    new DataPoint(4, 0.032),
                    new DataPoint(5, 0.075),
                    new DataPoint(6, 0.060),
                    new DataPoint(7, 0.095),
                    new DataPoint(8, 0.082),
                    new DataPoint(9, 0.055),
                    new DataPoint(10, 0.110),
                    new DataPoint(11, 0.090),
                    new DataPoint(12, 0.125),
                    new DataPoint(13, 0.105),
                    new DataPoint(14, 0.140),
                    new DataPoint(15, 0.115)
                },

                // Test 4: Constant values.
                new DataPoint[]
                {
                    new DataPoint(0, 50),
                    new DataPoint(1, 50),
                    new DataPoint(2, 50),
                    new DataPoint(3, 50),
                    new DataPoint(4, 50),
                    new DataPoint(5, 50),
                    new DataPoint(6, 50),
                    new DataPoint(7, 50),
                    new DataPoint(8, 50),
                    new DataPoint(9, 50),
                    new DataPoint(10, 50),
                    new DataPoint(11, 50)
                },

                // Test 5: Large values.
                new DataPoint[]
                {
                    new DataPoint(0, 100000),
                    new DataPoint(1, 250000),
                    new DataPoint(2, 175000),
                    new DataPoint(3, 450000),
                    new DataPoint(4, 320000),
                    new DataPoint(5, 750000),
                    new DataPoint(6, 620000),
                    new DataPoint(7, 900000),
                    new DataPoint(8, 780000),
                    new DataPoint(9, 1100000),
                    new DataPoint(10, 950000),
                    new DataPoint(11, 1250000)
                },

                // Test 6: Negative X coordinates.
                new DataPoint[]
                {
                    new DataPoint(-5, 10),
                    new DataPoint(-4, 20),
                    new DataPoint(-3, 15),
                    new DataPoint(-2, 35),
                    new DataPoint(-1, 25),
                    new DataPoint(0, 45),
                    new DataPoint(1, 30),
                    new DataPoint(2, 50),
                    new DataPoint(3, 40),
                    new DataPoint(4, 60),
                    new DataPoint(5, 45),
                    new DataPoint(6, 70),
                    new DataPoint(7, 55),
                    new DataPoint(8, 75),
                    new DataPoint(9, 65),
                    new DataPoint(10, 85)
                },

                // Test 7: Irregular X spacing.
                new DataPoint[]
                {
                    new DataPoint(0, 10),
                    new DataPoint(0.1, 20),
                    new DataPoint(0.5, 15),
                    new DataPoint(2, 35),
                    new DataPoint(5, 25),
                    new DataPoint(10, 50),
                    new DataPoint(25, 30),
                    new DataPoint(50, 60),
                    new DataPoint(55, 45),
                    new DataPoint(60, 70),
                    new DataPoint(75, 55),
                    new DataPoint(100, 80),
                    new DataPoint(125, 65),
                    new DataPoint(150, 90),
                    new DataPoint(200, 75),
                    new DataPoint(250, 100)
                },

                // Test 8: Very small ranges.
                new DataPoint[]
                {
                    new DataPoint(0, 0.0010),
                    new DataPoint(1, 0.0012),
                    new DataPoint(2, 0.0015),
                    new DataPoint(3, 0.0011),
                    new DataPoint(4, 0.0018),
                    new DataPoint(5, 0.0020),
                    new DataPoint(6, 0.0017),
                    new DataPoint(7, 0.0022),
                    new DataPoint(8, 0.0019),
                    new DataPoint(9, 0.0025),
                    new DataPoint(10, 0.0021),
                    new DataPoint(11, 60),
                    new DataPoint(12, 85),
                    new DataPoint(13, 72),
                    new DataPoint(14, 95),
                    new DataPoint(15, 78)
                },

                // Test 9: Single data point.
                new DataPoint[]
                {
                    new DataPoint(5, 25)
                },

                // Test 10: Negative-only values.
                new DataPoint[]
                {
                    new DataPoint(0, -80),
                    new DataPoint(1, -65),
                    new DataPoint(2, -50),
                    new DataPoint(3, -35),
                    new DataPoint(4, -20),
                    new DataPoint(5, -10),
                    new DataPoint(6, 0),
                    new DataPoint(7, -15),
                    new DataPoint(8, -30),
                    new DataPoint(9, -45),
                    new DataPoint(10, -25),
                    new DataPoint(11, -60),
                    new DataPoint(12, -40),
                    new DataPoint(13, -75)
                }
            };
        }
    }
}