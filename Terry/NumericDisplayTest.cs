using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Threading;
using nanoFramework.Visualisations;
using System;
using System.Drawing;
using System.Threading;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Numeric Display", 27)]
    public sealed class NumericDisplayTest : Canvas, IDiagnosticTest
    {
        // ----------------------------------------------------
        // Layout and timing
        // ----------------------------------------------------

        private const int HeaderHeight = 84;
        private const int UpdateInterval = 200;

        private readonly int _screenLeft;
        private readonly int _panelWidth;
        private readonly int _panelHeight;

        // ----------------------------------------------------
        // Numeric displays
        // ----------------------------------------------------

        private readonly NumericDisplay _plainDisplay;
        private readonly NumericDisplay _instrumentDisplay;
        private readonly NumericDisplay _digitalDisplay;

        // ----------------------------------------------------
        // Animation state
        // ----------------------------------------------------

        private Timer _timer;

        private bool _isActive;
        private bool _callbackQueued;

        private int _runId;
        private int _sampleNumber;

        // ----------------------------------------------------
        // Construction
        // ----------------------------------------------------

        public NumericDisplayTest(
            int screenLeft,
            int panelWidth,
            int panelHeight)
        {
            _screenLeft = screenLeft;
            _panelWidth = panelWidth;
            _panelHeight = panelHeight;

            Width = panelWidth;
            Height = panelHeight;

            // ------------------------------------------------
            // Application-supplied font
            // ------------------------------------------------

            Font font = Resource1.GetFont(
                Resource1.FontResources.Verdana20);

            // ------------------------------------------------
            // Layout
            // ------------------------------------------------

            int margin = 10;
            int spacing = 12;

            int displayWidth =
                panelWidth - margin * 2;

            int availableHeight =
                panelHeight - HeaderHeight - 20;

            int displayHeight =
                (availableHeight - spacing * 2) / 3;

            if (displayHeight < 50)
                displayHeight = 50;

            int y = HeaderHeight + 10;

            // ------------------------------------------------
            // Plain display
            // ------------------------------------------------

            _plainDisplay = new NumericDisplay(
                displayWidth,
                displayHeight);

            _plainDisplay.Font = font;
            _plainDisplay.Style =
                NumericDisplayStyle.Plain;

            _plainDisplay.Alignment =
                NumericTextAlignment.Center;

            _plainDisplay.DecimalPlaces = 1;
            _plainDisplay.Suffix = " C";
            _plainDisplay.Label = "Temperature";
            _plainDisplay.ForegroundColor = Color.White;

            Canvas.SetLeft(_plainDisplay, margin);
            Canvas.SetTop(_plainDisplay, y);

            Children.Add(_plainDisplay);

            y += displayHeight + spacing;

            // ------------------------------------------------
            // Instrument display
            // ------------------------------------------------

            _instrumentDisplay = new NumericDisplay(
                displayWidth,
                displayHeight);

            _instrumentDisplay.Font = font;
            _instrumentDisplay.Style =
                NumericDisplayStyle.Instrument;

            _instrumentDisplay.Alignment =
                NumericTextAlignment.Center;

            _instrumentDisplay.DecimalPlaces = 1;
            _instrumentDisplay.Suffix = " %";
            _instrumentDisplay.Label = "Humidity";

            _instrumentDisplay.ForegroundColor = Color.Cyan;
            _instrumentDisplay.BorderColor = Color.Gray;

            _instrumentDisplay.UseThresholds = true;
            _instrumentDisplay.WarningThreshold = 65f;
            _instrumentDisplay.CriticalThreshold = 85f;

            Canvas.SetLeft(_instrumentDisplay, margin);
            Canvas.SetTop(_instrumentDisplay, y);

            Children.Add(_instrumentDisplay);

            y += displayHeight + spacing;

            // ------------------------------------------------
            // Digital display
            // ------------------------------------------------

            _digitalDisplay = new NumericDisplay(
                displayWidth,
                displayHeight);

            _digitalDisplay.Font = font;
            _digitalDisplay.Style =
                NumericDisplayStyle.Digital;

            _digitalDisplay.Alignment =
                NumericTextAlignment.Center;

            _digitalDisplay.DecimalPlaces = 2;
            _digitalDisplay.Suffix = " V";
            _digitalDisplay.Label = "Voltage";

            _digitalDisplay.ForegroundColor = Color.Lime;
            _digitalDisplay.BorderColor = Color.Green;

            Canvas.SetLeft(_digitalDisplay, margin);
            Canvas.SetTop(_digitalDisplay, y);

            Children.Add(_digitalDisplay);

            Visibility = Visibility.Collapsed;
        }

        // ----------------------------------------------------
        // Start
        // ----------------------------------------------------

        public void Start()
        {
            StopTimer();

            _runId++;
            _isActive = true;
            _callbackQueued = false;
            _sampleNumber = 0;

            Visibility = Visibility.Visible;

            UpdateValues();

            _timer = new Timer(
                OnTimer,
                null,
                UpdateInterval,
                UpdateInterval);

            Invalidate();
        }

        // ----------------------------------------------------
        // Stop
        // ----------------------------------------------------

        public void Stop()
        {
            _isActive = false;
            _runId++;

            StopTimer();

            _callbackQueued = false;

            Visibility = Visibility.Collapsed;
        }

        // ----------------------------------------------------
        // Timer cleanup
        // ----------------------------------------------------

        private void StopTimer()
        {
            if (_timer != null)
            {
                _timer.Dispose();
                _timer = null;
            }
        }

        // ----------------------------------------------------
        // Timer callback
        // ----------------------------------------------------

        private void OnTimer(object state)
        {
            if (!_isActive || _callbackQueued)
                return;

            _callbackQueued = true;

            Dispatcher.BeginInvoke(
                new DispatcherOperationCallback(
                    OnUpdateValues),
                _runId);
        }

        // ----------------------------------------------------
        // Dispatcher callback
        // ----------------------------------------------------

        private object OnUpdateValues(object state)
        {
            _callbackQueued = false;

            if (!_isActive || (int)state != _runId)
                return null;

            UpdateValues();

            return null;
        }

        // ----------------------------------------------------
        // Generate simulated values
        // ----------------------------------------------------

        private void UpdateValues()
        {
            float t = _sampleNumber * 0.08f;

            // Temperature: 15 to 35 C
            float temperature =
                25f + 10f * (float)Math.Sin(t);

            // Humidity: 40 to 100%
            // Crosses warning and critical thresholds.
            float humidity =
                70f + 30f *
                (float)Math.Sin(t * 0.6f);

            // Voltage: approximately 11 to 14 V
            float voltage =
                12.5f + 1.5f *
                (float)Math.Sin(t * 1.3f);

            _plainDisplay.Value = temperature;
            _instrumentDisplay.Value = humidity;
            _digitalDisplay.Value = voltage;

            _sampleNumber++;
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
                "NUMERIC DISPLAY",
                "Plain / Instrument / Digital",
                "Live values and threshold colours");
        }
    }
}