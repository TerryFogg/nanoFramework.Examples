using System;
using System.Drawing;
using System.Threading;

using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.UI;
using nanoFramework.UI.Threading;
using nanoFramework.Visualisations;

namespace Terry
{
    internal sealed class RadialGaugeTest : Canvas
    {
        private const int UpdateIntervalMs = 500;

        private const int Columns = 3;
        private const int Rows = 2;
        private const int GaugeCount = Columns * Rows;

        private const int Margin = 10;
        private const int Spacing = 10;

        private const double MinimumValue = 0;
        private const double MaximumValue = 30000;

        private readonly RadialGauge[] _gauges =
            new RadialGauge[GaugeCount];

        private readonly double[] _values =
        {
            19960, 5000, 12000,
            36500, 8000, 16000
        };

        private readonly double[] _steps =
        {
            1000, 500, 750,
            1250, 400, 900
        };

        private readonly int[] _directions =
        {
            1, 1, -1,
            -1, 1, 1
        };

        private readonly string[] _titles =
        {
            "Count (bytes)",
            "Sensor A",
            "Sensor B",
            "Pressure",
            "Flow",
            "Output"
        };

        private readonly Color[] _colors =
        {
            Color.Green,
            Color.Blue,
            Color.Red,
            Color.Orange,
            Color.Cyan,
            Color.Yellow
        };

        private Timer _timer;
        private bool _running;
        private bool _queued;

        // ------------------------------------------------------------
        // Construction
        // ------------------------------------------------------------

        public RadialGaugeTest(int width, int height)
        {
            Width = width;
            Height = height;

            Visibility = Visibility.Collapsed;

            int cellWidth =
                (width - Margin * 2 -
                 Spacing * (Columns - 1)) / Columns;

            int cellHeight =
                (height - Margin * 2 -
                 Spacing * (Rows - 1)) / Rows;

            for (int i = 0; i < GaugeCount; i++)
            {
                int column = i % Columns;
                int row = i / Columns;

                int left =
                    Margin + column * (cellWidth + Spacing);

                int top =
                    Margin + row * (cellHeight + Spacing);

                RadialGauge gauge = new RadialGauge
                {
                    Width = cellWidth,
                    Height = cellHeight,

                    Title = _titles[i],

                    Minimum = MinimumValue,
                    Maximum = MaximumValue,
                    Value = _values[i],

                    ArcThickness = 12,
                    TickCount = 4,

                    ProgressColor = _colors[i],
                    TrackColor = Color.LightGray,
                    BackgroundColor = Color.White,

                    ShowTitle = true,
                    ShowValue = true,
                    ShowTickLabels = true
                };

                // ----------------------------------------------------
                // Gauge 4: Segmented needle
                // ----------------------------------------------------

                if (i == 3)
                {
                    ConfigureSegmentedNeedle(gauge);
                }

                Canvas.SetLeft(gauge, left);
                Canvas.SetTop(gauge, top);

                Children.Add(gauge);

                _gauges[i] = gauge;
            }
        }

        // ------------------------------------------------------------
        // Segmented needle configuration
        // ------------------------------------------------------------

        private void ConfigureSegmentedNeedle(
            RadialGauge gauge)
        {
            gauge.Style = RadialGaugeStyle.SegmentedNeedle;

            gauge.Title = "Performance";

            gauge.Minimum = 0;
            gauge.Maximum = 60000;

            gauge.StartAngle = 225;
            gauge.SweepAngle = 270;

            gauge.ArcThickness = 35;

            gauge.NeedleColor = Color.DarkGray;
            gauge.NeedleThickness = 2;

            gauge.ShowTitle = true;
            gauge.ShowValue = true;
            gauge.ShowTickLabels = false;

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
                    Label = "Satisfactory",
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

            gauge.Value = _values[3];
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

            Visibility = Visibility.Visible;

            for (int i = 0; i < GaugeCount; i++)
            {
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

            for (int i = 0; i < GaugeCount; i++)
            {
                RadialGauge gauge = _gauges[i];

                double minimum = gauge.Minimum;
                double maximum = gauge.Maximum;

                _values[i] += _steps[i] * _directions[i];

                if (_values[i] >= maximum)
                {
                    _values[i] = maximum;
                    _directions[i] = -1;
                }
                else if (_values[i] <= minimum)
                {
                    _values[i] = minimum;
                    _directions[i] = 1;
                }

                gauge.Value = _values[i];
            }

            return null;
        }

        // ------------------------------------------------------------
        // Reset
        // ------------------------------------------------------------

        private void ResetValues()
        {
            double[] startingValues =
            {
                19960, 5000, 12000,
                36500, 8000, 16000
            };

            int[] startingDirections =
            {
                1, 1, -1,
                -1, 1, 1
            };

            for (int i = 0; i < GaugeCount; i++)
            {
                _values[i] = startingValues[i];
                _directions[i] = startingDirections[i];

                _gauges[i].Value = _values[i];
            }
        }
    }
}