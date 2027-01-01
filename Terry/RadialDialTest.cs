using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Visualisations;
using System;
using System.Drawing;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Radial Dials", 18)]
    public sealed class RadialDialTest : Canvas, IDiagnosticTest
    {
        private const int DialCount = 4;
        private const int Columns = 2;
        private const int Rows = 2;

        private const int Margin = 12;
        private const int Spacing = 12;

        private readonly RadialDial[] _dials;

        private bool _running;

        public RadialDialTest(int screenLeft,int width, int height)
        {
            Width = width;
            Height = height;

            Visibility = Visibility.Collapsed;

            _dials = new RadialDial[DialCount];

            int cellWidth =
                (width - Margin * 2 -
                 Spacing * (Columns - 1)) / Columns;

            int cellHeight =
                (height - Margin * 2 -
                 Spacing * (Rows - 1)) / Rows;

            for (int i = 0; i < DialCount; i++)
            {
                RadialDial dial = CreateDial(i);

                dial.Width = cellWidth;
                dial.Height = cellHeight;

                int column = i % Columns;
                int row = i / Columns;

                int left =
                    Margin + column * (cellWidth + Spacing);

                int top =
                    Margin + row * (cellHeight + Spacing);

                Canvas.SetLeft(dial, left);
                Canvas.SetTop(dial, top);

                dial.ValueChanged += OnValueChanged;

                Children.Add(dial);

                _dials[i] = dial;
            }
        }

        // --------------------------------------------------------
        // Create dial and configure its style.
        // --------------------------------------------------------

        private RadialDial CreateDial(int index)
        {
            RadialDial dial = new RadialDial
            {
                BackgroundColor = Color.White,
                ScaleColor = Color.Gray,
                TextColor = Color.Black,

                ShowTickLabels = true,
                ShowValue = true,
                ShowScale = true
            };

            switch (index)
            {
                case 0:
                    // Brushed aluminium.
                    dial.Style =
                        RadialDialStyle.BrushedAluminium;

                    dial.Minimum = 0;
                    dial.Maximum = 100;
                    dial.Value = 50;
                    dial.Step = 1;
                    break;

                case 1:
                    // Orange.
                    dial.Style = RadialDialStyle.Orange;

                    dial.Minimum = -20;
                    dial.Maximum = 80;
                    dial.Value = 25;
                    dial.Step = 0.5;
                    break;

                case 2:
                    // White.
                    dial.Style = RadialDialStyle.White;

                    dial.Minimum = 0;
                    dial.Maximum = 10;
                    dial.Value = 5;
                    dial.Step = 0.1;
                    break;

                case 3:
                    dial.Style = RadialDialStyle.Fluted;
                    dial.Minimum = 0;
                    dial.Maximum = 100;
                    dial.Value = 75;
                    dial.Step = 1;
                    break;
            }

            return dial;
        }

        // --------------------------------------------------------
        // Start test.
        // --------------------------------------------------------

        public void Start()
        {
            _running = true;

            Visibility = Visibility.Visible;

            for (int i = 0; i < DialCount; i++)
            {
                _dials[i].Refresh();
            }
        }

        // --------------------------------------------------------
        // Stop test.
        // --------------------------------------------------------

        public void Stop()
        {
            _running = false;

            Visibility = Visibility.Collapsed;
        }

        // --------------------------------------------------------
        // Dial value changed.
        // --------------------------------------------------------

        private void OnValueChanged(
            object sender,
            EventArgs e)
        {
            if (!_running)
            {
                return;
            }

            // The dial handles its own redraw.
            // Add diagnostics here if required.
        }
    }
}