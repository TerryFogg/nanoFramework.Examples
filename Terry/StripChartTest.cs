using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI.Threading;
using nanoFramework.Visualisations;
using System;
using System.Drawing;
using System.Threading;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{

    [Diagnostic("Strip Chart", 26)]
    public sealed class StripChartTest : Canvas, IDiagnosticTest
    {
        // ----------------------------------------------------
        // Timing
        // ----------------------------------------------------

        private const int HeaderHeight = 84;

        private const int SampleInterval = 50;
        private const int RenderInterval = 100;

        private const int HistorySamples = 240;

        // ----------------------------------------------------
        // Dimensions
        // ----------------------------------------------------

        private readonly int _screenLeft;
        private readonly int _panelWidth;
        private readonly int _panelHeight;

        // ----------------------------------------------------
        // Chart
        // ----------------------------------------------------

        private readonly StripChart _chart;

        // ----------------------------------------------------
        // Timers
        // ----------------------------------------------------

        private Timer _sampleTimer;
        private Timer _renderTimer;

        // ----------------------------------------------------
        // State
        // ----------------------------------------------------

        private bool _isActive;
        private bool _renderQueued;

        private int _pendingSamples;
        private int _sampleNumber;
        private int _runId;

        private readonly object _sampleLock = new object();

        // ----------------------------------------------------
        // Constructor
        // ----------------------------------------------------

        public StripChartTest(
            int screenLeft,
            int panelWidth,
            int panelHeight)
        {
            _screenLeft = screenLeft;
            _panelWidth = panelWidth;
            _panelHeight = panelHeight;

            Width = panelWidth;
            Height = panelHeight;

            int chartTop = HeaderHeight + 10;
            int chartHeight =
                panelHeight - chartTop - 10;

            _chart = new StripChart(
                screenLeft + 10,
                chartTop,
                panelWidth - 20,
                chartHeight,
                HistorySamples);

            _chart.Minimum = 0f;
            _chart.Maximum = 100f;

            _chart.ShowGrid = true;
            _chart.ShowTimeAxis = true;

            _chart.SampleIntervalMilliseconds =
                SampleInterval;

            _chart.TimeLabelIntervalSeconds = 2;

            _chart.LabelFont =
                Resource1.GetFont(
                    Resource1.FontResources.small);

            _chart.SetChannelName(0, "Sine");
            _chart.SetChannelName(1, "Cosine");
            _chart.SetChannelName(2, "Triangle");
            _chart.SetChannelName(3, "Ramp");

            _chart.SetChannelColor(0, Color.Lime);
            _chart.SetChannelColor(1, Color.Cyan);
            _chart.SetChannelColor(2, Color.Yellow);
            _chart.SetChannelColor(3, Color.Magenta);

            Canvas.SetLeft(_chart, 10);
            Canvas.SetTop(_chart, chartTop);

            Children.Add(_chart);

            Visibility = Visibility.Collapsed;
        }

        // ----------------------------------------------------
        // Start
        // ----------------------------------------------------

        public void Start()
        {
            StopTimers();

            _runId++;
            _isActive = true;
            _renderQueued = false;

            lock (_sampleLock)
            {
                _pendingSamples = 0;
            }

            _sampleNumber = 0;

            _chart.Clear();

            Visibility = Visibility.Visible;

            _sampleTimer = new Timer(
                OnSampleTimer,
                null,
                SampleInterval,
                SampleInterval);

            _renderTimer = new Timer(
                OnRenderTimer,
                null,
                RenderInterval,
                RenderInterval);

            Invalidate();
        }

        // ----------------------------------------------------
        // Stop
        // ----------------------------------------------------

        public void Stop()
        {
            _isActive = false;
            _runId++;

            StopTimers();

            lock (_sampleLock)
            {
                _pendingSamples = 0;
            }

            _renderQueued = false;

            Visibility = Visibility.Collapsed;
        }

        // ----------------------------------------------------
        // Timer cleanup
        // ----------------------------------------------------

        private void StopTimers()
        {
            if (_sampleTimer != null)
            {
                _sampleTimer.Dispose();
                _sampleTimer = null;
            }

            if (_renderTimer != null)
            {
                _renderTimer.Dispose();
                _renderTimer = null;
            }
        }

        // ----------------------------------------------------
        // Sample timer
        //
        // Records how many samples are due.
        // Does not touch the UI.
        // ----------------------------------------------------

        private void OnSampleTimer(object state)
        {
            if (!_isActive)
                return;

            lock (_sampleLock)
            {
                _pendingSamples++;
            }
        }

        // ----------------------------------------------------
        // Render timer
        //
        // Queues one dispatcher update.
        // ----------------------------------------------------

        private void OnRenderTimer(object state)
        {
            if (!_isActive || _renderQueued)
                return;

            _renderQueued = true;

            Dispatcher.BeginInvoke(
                new DispatcherOperationCallback(
                    ProcessSamples),
                _runId);
        }

        // ----------------------------------------------------
        // Process pending samples
        //
        // Runs on UI dispatcher thread.
        // ----------------------------------------------------

        private object ProcessSamples(object state)
        {
            _renderQueued = false;

            if (!_isActive || (int)state != _runId)
                return null;

            int samplesToProcess;

            lock (_sampleLock)
            {
                samplesToProcess = _pendingSamples;
                _pendingSamples = 0;
            }

            // ------------------------------------------------
            // Generate all pending samples
            // ------------------------------------------------

            for (int i = 0; i < samplesToProcess; i++)
            {
                float t = _sampleNumber * 0.08f;

                float sine =
                    50f + 35f * (float)Math.Sin(t);

                float cosine =
                    50f + 25f *
                    (float)Math.Cos(t * 0.7f);

                float phase =
                    (_sampleNumber % 100) / 100f;

                float triangle =
                    phase < 0.5f
                        ? phase * 200f
                        : (1f - phase) * 200f;

                float ramp =
                    (_sampleNumber % 200) * 0.5f;

                _chart.AddSample(
                    sine,
                    cosine,
                    triangle,
                    ramp);

                _sampleNumber++;
            }

            // ------------------------------------------------
            // One redraw for the entire batch
            // ------------------------------------------------

            if (samplesToProcess > 0)
            {
                _chart.Refresh();
            }

            return null;
        }

        // ----------------------------------------------------
        // Header rendering
        // ----------------------------------------------------

        public override void OnRender(DrawingContext dc)
        {
            if (!_isActive)
                return;

            dc.DrawRectangle(
                new SolidColorBrush(Color.Black),
                new Pen(Color.Black),
                0,
                0,
                _panelWidth,
                HeaderHeight);

            DiagnosticSample.DrawHeader(
                dc.Bitmap,
                _screenLeft,
                _panelWidth,
                "STRIP CHART",
                "Four independent channels",
                "20 Hz sampling / 5 Hz display");
        }
    }
}