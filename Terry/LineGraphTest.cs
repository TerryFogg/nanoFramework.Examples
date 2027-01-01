using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.UI;
using nanoFramework.UI.Threading;
using nanoFramework.Visualisations;
using System;
using System.Drawing;
using System.Threading;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;


namespace nanoFramework.Diagnostics
{
    [Diagnostic("Line Graph", 12)]
    public sealed class LineGraphTest : Canvas, IDiagnosticTest
    {
        private const int TestIntervalMs = 1500;

        private readonly int _panelWidth;
        private readonly int _panelHeight;

        private readonly LineGraph _graph;

        private Timer _timer;
        private bool _running;
        private bool _queued;
        private int _testIndex;

        private readonly DataPoint[][] _testData;

        public LineGraphTest(int screenLeft, int panelWidth, int panelHeight)
        {
            _panelWidth = panelWidth;
            _panelHeight = panelHeight;

            Width = panelWidth;
            Height = panelHeight;

            Visibility = Visibility.Collapsed;

            _testData = CreateTestData();

            _graph = new LineGraph
            {
                Width = panelWidth - 20,
                Height = panelHeight - 40,

                Title = "LineGraph - Static Test",
                ShowTitle = true,
                ShowLegend = true,

                BackgroundColor = Color.Black,
                GridColor = Color.DarkGray,
                AxisColor = Color.White,
                TitleColor = Color.White,
                LegendTextColor = Color.White
            };

            _graph.XAxis.Title = "Time (seconds)";
            _graph.YAxis.Title = "Temperature (C)";

            _graph.XAxis.AutoScale = true;
            _graph.YAxis.AutoScale = true;

            _graph.XAxis.AutoTickInterval = true;
            _graph.YAxis.AutoTickInterval = true;

            _graph.XAxis.TickCount = 5;
            _graph.YAxis.TickCount = 5;

            _graph.XAxis.ShowGrid = true;
            _graph.YAxis.ShowGrid = true;

            _graph.XAxis.ShowLabels = true;
            _graph.YAxis.ShowLabels = true;

            Canvas.SetLeft(_graph, 10);
            Canvas.SetTop(_graph, 20);

            Children.Add(_graph);
        }

        // ------------------------------------------------------------
        // Start / Stop
        // ------------------------------------------------------------

        public void Start()
        {
            if (_running)
            {
                return;
            }

            _running = true;
            _testIndex = 0;

            Visibility = Visibility.Visible;

            ShowTest(_testIndex);

            _timer = new Timer(
                OnTimer,
                null,
                TestIntervalMs,
                TestIntervalMs);
        }

        public void Stop()
        {
            _running = false;
            _queued = false;

            if (_timer != null)
            {
                _timer.Dispose();
                _timer = null;
            }

            Visibility = Visibility.Collapsed;
        }

        // ------------------------------------------------------------
        // Timer
        // ------------------------------------------------------------

        private void OnTimer(object state)
        {
            if (!_running || _queued)
            {
                return;
            }

            _queued = true;

            Dispatcher.BeginInvoke(
                new DispatcherOperationCallback(
                    AdvanceOnDispatcher),
                null);
        }

        private object AdvanceOnDispatcher(object state)
        {
            _queued = false;

            if (!_running)
            {
                return null;
            }

            _testIndex++;

            if (_testIndex >= _testData.Length)
            {
                _testIndex = 0;
            }

            ShowTest(_testIndex);

            return null;
        }

        // ------------------------------------------------------------
        // Display selected dataset
        // ------------------------------------------------------------

        private void ShowTest(int index)
        {
            if (index < 0 || index >= _testData.Length)
            {
                return;
            }

            _graph.Resume();

            _graph.ViewMode = GraphViewMode.FullScale;
            _graph.ClearSeries();

            _graph.Title =
                "LineGraph - Test " + (index + 1);

            _graph.AddSeries(
                new DataSeries("Test Data", _testData[index])
                {
                    Color = Color.Lime,
                    LineWidth = 2,
                    Visible = true
                });

            _graph.Refresh();
        }

        // ------------------------------------------------------------
        // Layout
        // ------------------------------------------------------------

        // ------------------------------------------------------------
        // Static datasets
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
