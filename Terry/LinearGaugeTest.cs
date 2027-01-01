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
    [Diagnostic("Linear Gauge", 16)]
    public sealed class LinearGaugeTest : Canvas, IDiagnosticTest
    {
        private const int GaugeCount = 4;
        private const int Columns = 2;
        private const int Rows = 2;

        private const int UpdateIntervalMs = 500;
        private const int Margin = 12;
        private const int Spacing = 12;

        private readonly LinearGauge[] _gauges =
            new LinearGauge[GaugeCount];

        private readonly double[] _values =
        {
            75, 22, 65, 40
        };

        private readonly double[] _steps =
        {
            3, 1, 2, 5
        };

        private readonly int[] _directions =
        {
            1, -1, 1, 1
        };

        private Timer _timer;
        private bool _running;
        private bool _queued;

        public LinearGaugeTest(int screenLeft,int width, int height)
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

                LinearGauge gauge = CreateGauge(i);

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

        private LinearGauge CreateGauge(int index)
        {
            LinearGauge gauge = new LinearGauge
            {
                BackgroundColor = Color.White,
                TrackColor = Color.LightGray,
                ProgressColor = Color.Green,

                ShowTitle = true,
                ShowValue = true,
                ShowTickLabels = true,

                ScaleColor = Color.DarkGray
            };

            switch (index)
            {
                // ----------------------------------------------------
                // 1. Standard vertical bar
                // ----------------------------------------------------

                case 0:
                    gauge.Style = LinearGaugeStyle.Bar;
                    gauge.Title = "Bar";

                    gauge.Minimum = 0;
                    gauge.Maximum = 150;
                    gauge.ProgressColor = Color.Green;
                    break;

                // ----------------------------------------------------
                // 2. Traditional thermometer
                // ----------------------------------------------------

                case 1:
                    gauge.Style = LinearGaugeStyle.Thermometer;
                    gauge.Title = "Temperature";

                    gauge.Minimum = -20;
                    gauge.Maximum = 50;
                    gauge.ProgressColor = Color.Red;
                    break;

                // ----------------------------------------------------
                // 3. Industrial vertical
                // ----------------------------------------------------

                case 2:
                    gauge.Style = LinearGaugeStyle.Industrial;

                    gauge.Orientation =
                        LinearGaugeOrientation.Vertical;

                    gauge.Title = "Pressure";

                    gauge.Minimum = 0;
                    gauge.Maximum = 100;
                    gauge.ProgressColor = Color.Blue;

                    gauge.Zones = new GaugeZone[]
                    {
                        new GaugeZone
                        {
                            Minimum = 0,
                            Maximum = 60,
                            Color = Color.Green,
                            Label = "Normal"
                        },
                        new GaugeZone
                        {
                            Minimum = 60,
                            Maximum = 80,
                            Color = Color.Yellow,
                            Label = "Warning"
                        },
                        new GaugeZone
                        {
                            Minimum = 80,
                            Maximum = 100,
                            Color = Color.Red,
                            Label = "Critical"
                        }
                    };
                    break;

                // ----------------------------------------------------
                // 4. Industrial horizontal
                // ----------------------------------------------------

                case 3:
                    gauge.Style = LinearGaugeStyle.Industrial;

                    gauge.Orientation =
                        LinearGaugeOrientation.Horizontal;

                    gauge.Title = "Temperature";

                    gauge.Minimum = -50;
                    gauge.Maximum = 150;
                    gauge.ProgressColor = Color.Green;

                    gauge.Zones = new GaugeZone[]
                    {
                        new GaugeZone
                        {
                            Minimum = -50,
                            Maximum = 0,
                            Color = Color.Blue,
                            Label = "Cold"
                        },
                        new GaugeZone
                        {
                            Minimum = 0,
                            Maximum = 100,
                            Color = Color.Green,
                            Label = "Normal"
                        },
                        new GaugeZone
                        {
                            Minimum = 100,
                            Maximum = 150,
                            Color = Color.Red,
                            Label = "Hot"
                        }
                    };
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
        // Animation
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
            if (!_running)
            {
                _queued = false;
                return null;
            }

            for (int i = 0; i < GaugeCount; i++)
            {
                LinearGauge gauge = _gauges[i];

                _values[i] +=
                    _steps[i] * _directions[i];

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
            double[] initial =
            {
                75, 22, 65, 40
            };

            int[] directions =
            {
                1, -1, 1, 1
            };

            for (int i = 0; i < GaugeCount; i++)
            {
                _values[i] = initial[i];
                _directions[i] = directions[i];

                _gauges[i].Value = _values[i];
            }
        }
    }
}