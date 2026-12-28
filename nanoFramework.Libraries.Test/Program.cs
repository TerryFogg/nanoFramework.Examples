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
    public class Program
    {
        // ------------------------------------------------------------
        // RawPanel test fields
        // ------------------------------------------------------------

        private static TestBar _statusBar;
        private static int _statusUpdateCount;
        private static RawFrameScheduler _frameScheduler;

        // ------------------------------------------------------------
        // Original graph test fields
        // ------------------------------------------------------------

        private const int TestIntervalMs = 3;
        private const int GraphRefreshIntervalMs = 200;
        private const int StaticTestDurationMs = 1500;
        private const int RollingTestDurationMs = 30000;
        private const int InitialRollingBufferCapacity = 600;
        private const int RollingVisiblePointCount = 100;

        private static LineGraph _largeGraph;
        private static LineGraph _smallGraph;

        private static DataPoint[][] _testData;

        private static int _testIndex;
        private static int _testElapsedMs;
        private static int _graphRefreshElapsedMs;

        private static Timer _testTimer;
        private static bool _testQueued;

        private static RollingDataBuffer _rollingBuffer;

        private static readonly Random _random = new Random();

        // ------------------------------------------------------------
        // Main: RawPanel shared scheduler test
        // ------------------------------------------------------------

        public static void Main()
        {
            // Display must already be initialised here.

            int screenWidth = DisplayControl.ScreenWidth;
            int screenHeight = DisplayControl.ScreenHeight;

            const int menuHeight = 45;
            const int statusHeight = 30;
            const int panelGap = 4;

            int availableHeight =
                screenHeight - menuHeight - statusHeight - panelGap;

            int panel1Height = availableHeight / 2;
            int panel2Height = availableHeight - panel1Height;

            int panel1Top = menuHeight;
            int panel2Top = panel1Top + panel1Height + panelGap;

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

            GraphFonts fonts = new GraphFonts();

            // --------------------------------------------------------
            // Presentation menu bar
            // --------------------------------------------------------

            TestBar menuBar = new TestBar(
                screenWidth,
                menuHeight,
                "File     View     Tools     Help",
                fonts.AxisValues,
                Color.FromArgb(35, 35, 45));

            Canvas.SetLeft(menuBar, 0);
            Canvas.SetTop(menuBar, 0);

            root.Children.Add(menuBar);

            // --------------------------------------------------------
            // RawPanel 1
            // --------------------------------------------------------

            RawPanelTest rawPanel1 = new RawPanelTest(
                0,
                panel1Top,
                screenWidth,
                panel1Height);

            Canvas.SetLeft(rawPanel1, 0);
            Canvas.SetTop(rawPanel1, panel1Top);

            root.Children.Add(rawPanel1);

            // --------------------------------------------------------
            // RawPanel 2
            // --------------------------------------------------------

            RawPanelTest rawPanel2 = new RawPanelTest(
                0,
                panel2Top,
                screenWidth,
                panel2Height);

            Canvas.SetLeft(rawPanel2, 0);
            Canvas.SetTop(rawPanel2, panel2Top);

            root.Children.Add(rawPanel2);

            // --------------------------------------------------------
            // Presentation status bar
            // --------------------------------------------------------

            _statusBar = new TestBar(
                screenWidth,
                statusHeight,
                "Ready     Two RawPanels - Shared Scheduler",
                fonts.AxisValues,
                Color.FromArgb(30, 30, 35));

            Canvas.SetLeft(_statusBar, 0);

            Canvas.SetTop(
                _statusBar,
                screenHeight - statusHeight);

            root.Children.Add(_statusBar);

            // --------------------------------------------------------
            // Application
            // --------------------------------------------------------

            Application app = new Application();

            Touch.Initialize(app);

            // One scheduler shared by both RawPanels.
            _frameScheduler = new RawFrameScheduler(
                rawPanel1.Dispatcher,
                3);

            // Both panels run at the scheduler's maximum
            // available update frequency.
            _frameScheduler.Register(rawPanel1, 1);
            _frameScheduler.Register(rawPanel2, 3);

            // Update Presentation text every 500 ms.
            _frameScheduler.Register(
                new RawFrameScheduler.RawFrameCallback(
                    UpdateStatusText),
                50);

            // Initialise both raw panels after Presentation starts.
            rawPanel1.Dispatcher.BeginInvoke(
                new DispatcherOperationCallback(
                    StartRawRendering),
                new RawPanelTest[]
                {
                    rawPanel1,
                    rawPanel2
                });

            app.Run(window);
        }

        // ------------------------------------------------------------
        // Presentation status update
        // ------------------------------------------------------------

        private static void UpdateStatusText()
        {
            _statusUpdateCount++;

            _statusBar.SetRedrawCount(_statusUpdateCount);
        }

        // ------------------------------------------------------------
        // Start raw rendering
        // ------------------------------------------------------------

        private static object StartRawRendering(object state)
        {
            RawPanelTest[] panels = (RawPanelTest[])state;

            // Draw both complete panels.
            for (int i = 0; i < panels.Length; i++)
            {
                panels[i].Refresh();
            }

            // Start the shared scheduler.
            _frameScheduler.Start();

            return null;
        }

        // ------------------------------------------------------------
        // MainOther: Original LineGraph tests
        // ------------------------------------------------------------

        public static void MainOther()
        {
            // Display must already be initialised here.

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
            int availableHeight =
                screenHeight - margin * 2 - gap;

            int graph2Height = availableHeight * 38 / 100;
            int graph1Height = availableHeight - graph2Height;

            // Create large graph.
            _largeGraph = CreateTestGraph(
                graphWidth,
                graph1Height,
                "Large Graph");

            _largeGraph.DragSensitivity = 3.0;

            Canvas.SetLeft(_largeGraph, margin);
            Canvas.SetTop(_largeGraph, margin);

            root.Children.Add(_largeGraph);

            // Create small graph.
            _smallGraph = CreateTestGraph(
                graphWidth,
                graph2Height,
                "Small Graph");

            Canvas.SetLeft(_smallGraph, margin);
            Canvas.SetTop(
                _smallGraph,
                margin + graph1Height + gap);

            root.Children.Add(_smallGraph);

            // Large graph: automatic formatting.
            _largeGraph.XAxis.LabelFormat =
                AxisLabelFormat.Automatic;

            _largeGraph.YAxis.LabelFormat =
                AxisLabelFormat.Automatic;

            _largeGraph.XAxis.AutoTickInterval = true;
            _largeGraph.YAxis.AutoTickInterval = true;

            // Small graph: fixed decimal formatting.
            _smallGraph.XAxis.LabelFormat =
                AxisLabelFormat.Decimal;

            _smallGraph.XAxis.DecimalPlaces = 1;

            _smallGraph.YAxis.LabelFormat =
                AxisLabelFormat.Decimal;

            _smallGraph.YAxis.DecimalPlaces = 2;

            _smallGraph.XAxis.AutoTickInterval = true;
            _smallGraph.YAxis.AutoTickInterval = true;

            // Initialise test datasets.
            _testData = CreateTestData();

            _testIndex = 0;
            _testElapsedMs = 0;
            _graphRefreshElapsedMs = 0;

            RunTest(_testIndex);

            // Timer runs every TestIntervalMs.
            _testTimer = new Timer(
                OnTestTimer,
                null,
                TestIntervalMs,
                TestIntervalMs);

            Application app = new Application();

            // Initialise touch input.
            Touch.Initialize(app);

            app.Run(window);
        }

        // ------------------------------------------------------------
        // Graph creation
        // ------------------------------------------------------------

        private static LineGraph CreateTestGraph(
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
        // Static test execution
        // ------------------------------------------------------------

        private static void RunTest(int index)
        {
            if (_testData == null ||
                index < 0 ||
                index >= _testData.Length)
            {
                return;
            }

            _largeGraph.ViewMode = GraphViewMode.FullScale;
            _smallGraph.ViewMode = GraphViewMode.FullScale;

            DataPoint[] points = _testData[index];

            _largeGraph.ClearSeries();
            _smallGraph.ClearSeries();

            string testName = "Test " + (index + 1);

            _largeGraph.Title = "Large Graph - " + testName;
            _smallGraph.Title = "Small Graph - " + testName;

            AddTestSeries(
                _largeGraph,
                "Test Data",
                points,
                Color.Lime);

            AddTestSeries(
                _smallGraph,
                "Test Data",
                points,
                Color.Cyan);

            _largeGraph.Refresh();
            _smallGraph.Refresh();
        }

        private static void NextTest()
        {
            _largeGraph.Resume();
            _smallGraph.Resume();

            _testIndex++;
            _testElapsedMs = 0;
            _graphRefreshElapsedMs = 0;

            if (_testIndex < _testData.Length)
            {
                RunTest(_testIndex);
                return;
            }

            if (_testIndex == _testData.Length)
            {
                RunMultipleSeriesTest();
                return;
            }

            if (_testIndex == _testData.Length + 1)
            {
                StartRollingTest();
                return;
            }

            _testIndex = 0;
            RunTest(_testIndex);
        }

        // ------------------------------------------------------------
        // Graph test timer
        // ------------------------------------------------------------

        private static void OnTestTimer(object state)
        {
            if (_testQueued || _largeGraph == null)
            {
                return;
            }

            _testQueued = true;

            _largeGraph.Dispatcher.BeginInvoke(
                new DispatcherOperationCallback(
                    AdvanceTestOnDispatcher),
                null);
        }

        private static object AdvanceTestOnDispatcher(object state)
        {
            _testQueued = false;

            _testElapsedMs += TestIntervalMs;

            if (_testIndex == _testData.Length + 1)
            {
                if (_testElapsedMs >= RollingTestDurationMs)
                {
                    NextTest();
                }
                else
                {
                    UpdateRollingTest();
                }

                return null;
            }

            if (_testElapsedMs >= StaticTestDurationMs)
            {
                NextTest();
            }

            return null;
        }

        // ------------------------------------------------------------
        // Rolling buffer test
        // ------------------------------------------------------------

        private static void StartRollingTest()
        {
            _largeGraph.ClearSeries();
            _smallGraph.ClearSeries();

            _graphRefreshElapsedMs = 0;
            _testElapsedMs = 0;

            _largeGraph.Title =
                "Large Graph - Windowed (100)";

            _smallGraph.Title =
                "Small Graph - FullScale";

            _largeGraph.ViewMode =
                GraphViewMode.Windowed;

            _largeGraph.WindowFillMode =
                WindowFillMode.Progressive;

            _largeGraph.VisiblePointCount =
                RollingVisiblePointCount;

            _largeGraph.ExpectedSampleInterval =
                TestIntervalMs / 1000.0;

            _smallGraph.ViewMode =
                GraphViewMode.FullScale;

            _rollingBuffer =
                new RollingDataBuffer(
                    InitialRollingBufferCapacity);

            _largeGraph.AddSeries(
                new DataSeries("Live Sensor", _rollingBuffer)
                {
                    Color = Color.Lime,
                    LineWidth = 2,
                    Visible = true
                });

            _smallGraph.AddSeries(
                new DataSeries("Live Sensor", _rollingBuffer)
                {
                    Color = Color.Cyan,
                    LineWidth = 2,
                    Visible = true
                });

            AddRollingReading();

            _largeGraph.Refresh();
            _smallGraph.Refresh();
        }

        private static void UpdateRollingTest()
        {
            AddRollingReading();

            _graphRefreshElapsedMs += TestIntervalMs;

            if (_graphRefreshElapsedMs >=
                GraphRefreshIntervalMs)
            {
                _graphRefreshElapsedMs = 0;

                if (!_largeGraph.IsPaused)
                {
                    _largeGraph.Refresh();
                }

                _smallGraph.Refresh();
            }
        }

        private static void AddRollingReading()
        {
            double time = _testElapsedMs / 1000.0;

            double temperature =
                20.0 + _random.Next(101) / 10.0;

            _rollingBuffer.Add(time, temperature);
        }

        // ------------------------------------------------------------
        // Multiple series test
        // ------------------------------------------------------------

        private static void RunMultipleSeriesTest()
        {
            _largeGraph.ViewMode = GraphViewMode.FullScale;
            _smallGraph.ViewMode = GraphViewMode.FullScale;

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
            _smallGraph.ClearSeries();

            _largeGraph.Title =
                "Large Graph - Multiple Series";

            _smallGraph.Title =
                "Small Graph - Multiple Series";

            AddTestSeries(
                _largeGraph,
                "Series A",
                series1,
                Color.Lime);

            AddTestSeries(
                _largeGraph,
                "Series B",
                series2,
                Color.Cyan);

            AddTestSeries(
                _largeGraph,
                "Series C",
                series3,
                Color.Yellow);

            AddTestSeries(
                _largeGraph,
                "Series D",
                series4,
                Color.Magenta);

            AddTestSeries(
                _smallGraph,
                "Series A",
                series1,
                Color.Lime);

            AddTestSeries(
                _smallGraph,
                "Series B",
                series2,
                Color.Cyan);

            AddTestSeries(
                _smallGraph,
                "Series C",
                series3,
                Color.Yellow);

            AddTestSeries(
                _smallGraph,
                "Series D",
                series4,
                Color.Magenta);

            _largeGraph.Refresh();
            _smallGraph.Refresh();
        }

        // ------------------------------------------------------------
        // Series helper
        // ------------------------------------------------------------

        private static void AddTestSeries(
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
        // Test datasets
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
                    new DataPoint(14, -45),
                    new DataPoint(15, 35)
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
                    new DataPoint(11, 0.0028)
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