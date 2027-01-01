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
    [Diagnostic("Rolling Graph", 13)]
    public sealed class LineGraphRollingTest : Canvas, IDiagnosticTest
    {
        private const int SampleIntervalMs = 100;
        private const int RefreshIntervalMs = 200;

        private const int BufferCapacity = 600;
        private const int VisiblePointCount = 100;

        private readonly int _panelWidth;
        private readonly int _panelHeight;

        private readonly LineGraph _graph;
        private RollingDataBuffer _buffer;

        private Timer _timer;

        private bool _running;
        private bool _queued;

        private int _elapsedMs;
        private int _refreshElapsedMs;

        private readonly Random _random = new Random();

        // ------------------------------------------------------------
        // Construction
        // ------------------------------------------------------------

        public LineGraphRollingTest(int screenLeft,int width, int height)
        {
            _panelWidth = width;
            _panelHeight = height;

            Width = width;
            Height = height;

            Visibility = Visibility.Collapsed;

            _graph = new LineGraph
            {
                Width = width - 20,
                Height = height - 40,

                Title = "LineGraph - Rolling Buffer",
                ShowTitle = true,
                ShowLegend = true,

                BackgroundColor = Color.Black,
                GridColor = Color.DarkGray,
                AxisColor = Color.White,
                TitleColor = Color.White,
                LegendTextColor = Color.White
            };

            _graph.DragSensitivity = 3.0f;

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

            _graph.ViewMode = GraphViewMode.Windowed;
            _graph.WindowFillMode = WindowFillMode.Progressive;

            _graph.VisiblePointCount = VisiblePointCount;
            _graph.ExpectedSampleInterval =
                SampleIntervalMs / 1000.0;

            _graph.ShowBufferNavigator = true;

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
            _queued = false;

            _elapsedMs = 0;
            _refreshElapsedMs = 0;

            _buffer = new RollingDataBuffer(BufferCapacity);

            _graph.Resume();
            _graph.ClearSeries();

            _graph.AddSeries(
                new DataSeries("Live Sensor", _buffer)
                {
                    Color = Color.Lime,
                    LineWidth = 2,
                    Visible = true
                });

            Visibility = Visibility.Visible;

            AddReading();
            _graph.Refresh();

            _timer = new Timer(
                OnTimer,
                null,
                SampleIntervalMs,
                SampleIntervalMs);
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

            _graph.Resume();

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
                    UpdateOnDispatcher),
                null);
        }

        private object UpdateOnDispatcher(object state)
        {
            _queued = false;

            if (!_running)
            {
                return null;
            }

            _elapsedMs += SampleIntervalMs;
            _refreshElapsedMs += SampleIntervalMs;

            AddReading();

            if (_refreshElapsedMs >= RefreshIntervalMs)
            {
                _refreshElapsedMs = 0;

                // Live: refresh.
                // Paused: maintain historical position.
                _graph.NotifyDataChanged();
            }

            return null;
        }

        // ------------------------------------------------------------
        // Data generation
        // ------------------------------------------------------------

        private void AddReading()
        {
            double time = _elapsedMs / 1000.0;

            double temperature =
                20.0 + _random.Next(101) / 10.0;

            _buffer.Add(time, temperature);
        }
    }
}