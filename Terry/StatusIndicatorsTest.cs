using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.UI;
using nanoFramework.Visualisations;
using System;
using System.Drawing;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Status Indicators", 24)]
    public sealed class StatusIndicatorsTest : Canvas, IDiagnosticTest
    {
        private const int Columns = 6;
        private const int Rows = 3;

        private const int Margin = 10;
        private const int Spacing = 8;

        private const int WarningFlashInterval = 1000;
        private const int AlarmFlashInterval = 500;

        private readonly StatusIndicator[] _indicators =
            new StatusIndicator[Columns * Rows];

        private bool _running;

        // ------------------------------------------------------------
        // Constructor
        // ------------------------------------------------------------

        public StatusIndicatorsTest(int screenLeft,int width, int height)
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

            for (int row = 0; row < Rows; row++)
            {
                for (int column = 0; column < Columns; column++)
                {
                    int index = row * Columns + column;

                    StatusIndicator indicator =
                        new StatusIndicator();

                    indicator.Width = cellWidth;
                    indicator.Height = cellHeight;

                    // Select indicator appearance.
                    indicator.Style =
                        row == 0
                            ? StatusIndicatorStyle.LED
                            : row == 1
                                ? StatusIndicatorStyle.PanelLight
                                : StatusIndicatorStyle.Badge;

                    // Six states across each row.
                    indicator.State =
                        (StatusIndicatorState)column;

                    indicator.Label = StateName(column);

                    indicator.ShowLabel = row != 2;
                    indicator.ShowStateText = true;

                    indicator.LabelPosition =
                        StatusLabelPosition.Bottom;

                    // Configure flashing interval.
                    // Do not enable flashing in the constructor.
                    if (column == 2)
                    {
                        indicator.FlashInterval =
                            WarningFlashInterval;
                    }
                    else if (column == 3)
                    {
                        indicator.FlashInterval =
                            AlarmFlashInterval;
                    }

                    indicator.FlashEnabled = false;

                    // Position indicator.
                    Canvas.SetLeft(
                        indicator,
                        Margin +
                        column * (cellWidth + Spacing));

                    Canvas.SetTop(
                        indicator,
                        Margin +
                        row * (cellHeight + Spacing));

                    Children.Add(indicator);

                    _indicators[index] = indicator;
                }
            }
        }

        // ------------------------------------------------------------
        // State names
        // ------------------------------------------------------------

        private static string StateName(int index)
        {
            switch (index)
            {
                case 0:
                    return "Off";

                case 1:
                    return "On";

                case 2:
                    return "Warning";

                case 3:
                    return "Alarm";

                case 4:
                    return "Unknown";

                default:
                    return "Disabled";
            }
        }

        // ------------------------------------------------------------
        // Start test
        // ------------------------------------------------------------

        public void Start()
        {
            if (_running)
            {
                return;
            }

            _running = true;

            Visibility = Visibility.Visible;

            for (int row = 0; row < Rows; row++)
            {
                // Warning column.
                StatusIndicator warning =
                    _indicators[row * Columns + 2];

                warning.FlashEnabled = true;

                // Alarm column.
                StatusIndicator alarm =
                    _indicators[row * Columns + 3];

                alarm.FlashEnabled = true;
            }

            // Initial redraw.
            for (int i = 0; i < _indicators.Length; i++)
            {
                _indicators[i].Refresh();
            }
        }

        // ------------------------------------------------------------
        // Stop test
        // ------------------------------------------------------------

        public void Stop()
        {
            if (!_running)
            {
                return;
            }

            _running = false;

            // Unregister all flashing indicators.
            for (int i = 0; i < _indicators.Length; i++)
            {
                _indicators[i].StopFlashing();
            }

            Visibility = Visibility.Collapsed;
        }
    }
}