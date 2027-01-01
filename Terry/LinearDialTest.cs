using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.UI;
using nanoFramework.Visualisations;
using System;
using System.Drawing;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Linear Dials", 17)]
    public sealed class LinearDialTest : Canvas, IDiagnosticTest
    {
        private readonly LinearDial _horizontalDial;
        private readonly LinearDial _verticalDial;

        private bool _running;

        public LinearDialTest(int screenLeft,int width, int height)
        {
            Width = width;
            Height = height;

            Visibility = Visibility.Collapsed;

            // --------------------------------------------------------
            // Horizontal dial
            // --------------------------------------------------------

            _horizontalDial = new LinearDial
            {
                Width = width - 40,
                Height = 100,

                Style = LinearDialStyle.Instrument,
                ShowScale = true,
                Orientation = LinearDialOrientation.Horizontal,

                Minimum = 0,
                Maximum = 100,
                Value = 50,
                Step = 1,

                ShowValue = true
            };

            Canvas.SetLeft(_horizontalDial, 20);
            Canvas.SetTop(_horizontalDial, 30);

            Children.Add(_horizontalDial);

            // --------------------------------------------------------
            // Vertical dial
            // --------------------------------------------------------

            _verticalDial = new LinearDial
            {
                Width = 120,
                Height = height - 180,

                Style = LinearDialStyle.Instrument,

                Orientation = LinearDialOrientation.Vertical,

                Minimum = -20,
                Maximum = 80,
                Value = 30,
                Step = 0.5,

                ShowScale = true,
                ShowValue = true
            };

            Canvas.SetLeft(
                _verticalDial,
                (width - _verticalDial.Width) / 2);

            Canvas.SetTop(_verticalDial, 150);

            Children.Add(_verticalDial);

            // --------------------------------------------------------
            // Value changed events
            // --------------------------------------------------------

            _horizontalDial.ValueChanged += OnValueChanged;
            _verticalDial.ValueChanged += OnValueChanged;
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

            Visibility = Visibility.Visible;

            _horizontalDial.Refresh();
            _verticalDial.Refresh();
        }

        public void Stop()
        {
            _running = false;

            Visibility = Visibility.Collapsed;
        }

        // ------------------------------------------------------------
        // Value changed
        // ------------------------------------------------------------

        private void OnValueChanged(object sender, EventArgs e)
        {
            if (!_running)
            {
                return;
            }

            LinearDial dial = (LinearDial)sender;

            // The dial has already updated its own display.
            // This handler is where an application would
            // use dial.Value.
        }
    }
}