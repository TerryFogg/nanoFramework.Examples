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
    [Diagnostic("Radial Gauge", 14)]
    public sealed class RadialGaugeTest : Canvas, IDiagnosticTest
    {
        private const int UpdateIntervalMs = 100;
        private const int Columns = 2;
        private const int Rows = 2;
        private const int GaugeCount = 4;
        private const int Margin = 10;
        private const int Spacing = 10;
        private readonly RadialGauge[] _gauges = new RadialGauge[GaugeCount];
        private readonly double[] _values = { 19960, 36500, 110, 50 };
        private readonly double[] _steps = { 1000, 1250, 5, 2 };
       private readonly int[] _directions = { 1, -1, 1, 1 };

        private Timer _timer;
        private bool _running;
        private bool _queued;

        public RadialGaugeTest(int screenLeft,int width, int height)
        {
            Width = width;
            Height = height;
            Visibility = Visibility.Collapsed;
            int cellWidth = (width - Margin * 2 - Spacing * (Columns - 1)) / Columns;
            int cellHeight = (height - Margin * 2 - Spacing * (Rows - 1)) / Rows;
            for (int i = 0; i < GaugeCount; i++)
            {
                int column = i % Columns;
                int row = i / Columns;
                int left = Margin + column * (cellWidth + Spacing);
                int top = Margin + row * (cellHeight + Spacing);

                RadialGauge gauge = CreateGauge(i);
                gauge.Width = cellWidth;
                gauge.Height = cellHeight;

                Canvas.SetLeft(gauge, left);
                Canvas.SetTop(gauge, top);
                Children.Add(gauge);
                _gauges[i] = gauge;
            }
        }

        // ------------------------------------------------------------
        // Gauge configurations
        // ------------------------------------------------------------

        private RadialGauge CreateGauge(int index)
        {
            RadialGauge gauge = new RadialGauge
            {
                BackgroundColor = Color.White,
                TrackColor = Color.LightGray,
                ProgressColor = Color.Green,

                Minimum = 0,
                Maximum = 30000,

                ShowTitle = true,
                ShowValue = true,
                ShowTickLabels = true
            };

            switch (index)
            {
                case 0:
                    gauge.Style = RadialGaugeStyle.Classic;
                    gauge.Title = "Classic";
                    gauge.Maximum = 30000;
                    break;

                case 1:
                    gauge.Style = RadialGaugeStyle.Segmented;
                    gauge.Title = "Segmented";
                    gauge.Maximum = 60000;

                    gauge.Zones = new GaugeZone[]
                    {
                        new GaugeZone
                        {
                            Minimum = 0,
                            Maximum = 20000,
                            Label = "Poor",
                            Color = Color.Orange
                        },
                        new GaugeZone
                        {
                            Minimum = 20000,
                            Maximum = 40000,
                            Label = "Fair",
                            Color = Color.Yellow
                        },
                        new GaugeZone
                        {
                            Minimum = 40000,
                            Maximum = 60000,
                            Label = "Good",
                            Color = Color.Green
                        }
                    };
                    break;

                case 2:
                    gauge.Style = RadialGaugeStyle.Speedometer;
                    gauge.Title = "SPEED";
                    gauge.Minimum = 0;
                    gauge.Maximum = 280;
                    gauge.Value = 110;
                    gauge.ProgressColor = Color.Red;
                    gauge.ShowValue = true;
                    gauge.ShowTickLabels = true;
                    break;

                case 3:
                    gauge.Style = RadialGaugeStyle.Instrument;
                    gauge.Title = "Instrument";

                    gauge.Minimum = 0;
                    gauge.Maximum = 100;
                    gauge.Value = 50;

                    gauge.ShowTickLabels = true;
                    gauge.ShowValue = false;
                    break;
            }

            gauge.Value = _values[index];
            return gauge;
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

            ResetValues();

            // Show the complete gauge display.
            Visibility = Visibility.Visible;

            for (int i = 0; i < GaugeCount; i++)
            {
                _gauges[i].Visibility = Visibility.Visible;
                _gauges[i].Refresh();
            }

            _timer = new Timer(
                OnTimer,
                null,
                UpdateIntervalMs,
                UpdateIntervalMs);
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
            Dispatcher.BeginInvoke(new DispatcherOperationCallback(UpdateOnDispatcher), null);
        }

        private object UpdateOnDispatcher(object state)
        {
            if (!_running)
            {
                _queued = false;
                return null;
            }

            for (int i = 0; i < GaugeCount; i++)
            {
                RadialGauge gauge = _gauges[i];

                _values[i] += _steps[i] * _directions[i];

                if (_values[i] >= gauge.Maximum)
                {
                    _values[i] = gauge.Maximum;
                    _directions[i] = -1;
                }
                else if (_values[i] <= gauge.Minimum)
                {
                    _values[i] = gauge.Minimum;
                    _directions[i] = 1;
                }

                gauge.Value = _values[i];
            }

            _queued = false;
            return null;
        }

        // ------------------------------------------------------------
        // Reset
        // ------------------------------------------------------------

        private void ResetValues()
        {
            double[] initial = { 19960, 36500, 110, 50 };
            int[] directions = { 1, -1, 1, 1 };

            for (int i = 0; i < GaugeCount; i++)
            {
                _values[i] = initial[i];
                _directions[i] = directions[i];
                _gauges[i].Value = _values[i];
            }
        }
    }
}