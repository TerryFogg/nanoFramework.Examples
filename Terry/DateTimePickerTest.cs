using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.UI;
using nanoFramework.Visualisations;
using System;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Date Picker", 19)]
    public sealed class DateTimePickerTest : Canvas, IDiagnosticTest

    {
        private const int Margin = 4;
        private const int Spacing = 6;

        // Original preset dimensions.
        private const int SmallWidth = 240;
        private const int SmallHeight = 200;

        private const int MediumWidth = 300;
        private const int MediumHeight = 240;

        private const int LargeWidth = 360;
        private const int LargeHeight = 280;

        private readonly DateTimePicker _smallPicker;
        private readonly DateTimePicker _mediumPicker;
        private readonly DateTimePicker _largePicker;

        private bool _running;

        // --------------------------------------------------------
        // Construction
        // --------------------------------------------------------

        public DateTimePickerTest(int screenLeft,int width, int height)
        {
            Width = width;
            Height = height;

            Visibility = Visibility.Collapsed;

            // ----------------------------------------------------
            // Small: date only.
            // ----------------------------------------------------

            _smallPicker = new DateTimePicker
            {
                SizeStyle = DateTimePickerSize.Small,
                ShowTime = false
            };

            _smallPicker.DateTimeChanged +=
                OnDateTimeChanged;

            Children.Add(_smallPicker);

            // ----------------------------------------------------
            // Medium: date and time.
            // ----------------------------------------------------

            _mediumPicker = new DateTimePicker
            {
                SizeStyle = DateTimePickerSize.Medium,
                ShowTime = true,
                MinuteStep = 1
            };

            _mediumPicker.DateTimeChanged +=
                OnDateTimeChanged;

            Children.Add(_mediumPicker);

            // ----------------------------------------------------
            // Large: date only.
            // ----------------------------------------------------

            _largePicker = new DateTimePicker
            {
                SizeStyle = DateTimePickerSize.Large,
                ShowTime = false
            };

            _largePicker.DateTimeChanged +=
                OnDateTimeChanged;

            Children.Add(_largePicker);

            ArrangeControls(width, height);
        }

        // --------------------------------------------------------
        // Arrange the three pickers.
        // --------------------------------------------------------

        private void ArrangeControls(int width, int height)
        {
            int availableWidth = width - Margin * 2;
            int availableHeight = height - Margin * 2;

            if (availableWidth <= 0 || availableHeight <= 0)
            {
                return;
            }

            // Try three columns on a wide display.
            if (width >= 950)
            {
                ArrangeHorizontal(
                    availableWidth,
                    availableHeight);
            }
            else if (width >= 480)
            {
                // Two calendars above, one below.
                ArrangeTwoRows(
                    availableWidth,
                    availableHeight);
            }
            else
            {
                // Three vertically stacked calendars.
                ArrangeVertical(
                    availableWidth,
                    availableHeight);
            }
        }

        // --------------------------------------------------------
        // Three calendars in one row.
        // --------------------------------------------------------

        private void ArrangeHorizontal(
            int availableWidth,
            int availableHeight)
        {
            int totalWidth =
                SmallWidth + MediumWidth + LargeWidth +
                Spacing * 2;

            int scaleX = availableWidth * 100 / totalWidth;
            int scaleY = availableHeight * 100 / LargeHeight;

            int scale = Min(100, Min(scaleX, scaleY));

            int sw = SmallWidth * scale / 100;
            int sh = SmallHeight * scale / 100;

            int mw = MediumWidth * scale / 100;
            int mh = MediumHeight * scale / 100;

            int lw = LargeWidth * scale / 100;
            int lh = LargeHeight * scale / 100;

            _smallPicker.SetSize(sw, sh);
            _mediumPicker.SetSize(mw, mh);
            _largePicker.SetSize(lw, lh);

            int x = Margin;

            Canvas.SetLeft(_smallPicker, x);
            Canvas.SetTop(_smallPicker, Margin);

            x += sw + Spacing;

            Canvas.SetLeft(_mediumPicker, x);
            Canvas.SetTop(_mediumPicker, Margin);

            x += mw + Spacing;

            Canvas.SetLeft(_largePicker, x);
            Canvas.SetTop(_largePicker, Margin);
        }

        // --------------------------------------------------------
        // Two calendars above, one below.
        // --------------------------------------------------------

        private void ArrangeTwoRows(
            int availableWidth,
            int availableHeight)
        {
            int topWidth =
                SmallWidth + MediumWidth + Spacing;

            int totalHeight =
                MediumHeight + LargeHeight + Spacing;

            int scaleX =
                availableWidth * 100 /
                Max(topWidth, LargeWidth);

            int scaleY =
                availableHeight * 100 / totalHeight;

            int scale = Min(100, Min(scaleX, scaleY));

            int sw = SmallWidth * scale / 100;
            int sh = SmallHeight * scale / 100;

            int mw = MediumWidth * scale / 100;
            int mh = MediumHeight * scale / 100;

            int lw = LargeWidth * scale / 100;
            int lh = LargeHeight * scale / 100;

            _smallPicker.SetSize(sw, sh);
            _mediumPicker.SetSize(mw, mh);
            _largePicker.SetSize(lw, lh);

            // Top-left: Small.
            Canvas.SetLeft(_smallPicker, Margin);
            Canvas.SetTop(_smallPicker, Margin);

            // Top-right: Medium.
            Canvas.SetLeft(
                _mediumPicker,
                Margin + sw + Spacing);

            Canvas.SetTop(_mediumPicker, Margin);

            // Bottom: Large.
            Canvas.SetLeft(_largePicker, Margin);

            Canvas.SetTop(
                _largePicker,
                Margin + mh + Spacing);
        }

        // --------------------------------------------------------
        // Three vertically stacked calendars.
        // --------------------------------------------------------

        private void ArrangeVertical(
            int availableWidth,
            int availableHeight)
        {
            int totalHeight =
                SmallHeight +
                MediumHeight +
                LargeHeight +
                Spacing * 2;

            int scaleX =
                availableWidth * 100 / LargeWidth;

            int scaleY =
                availableHeight * 100 / totalHeight;

            int scale = Min(100, Min(scaleX, scaleY));

            int sw = SmallWidth * scale / 100;
            int sh = SmallHeight * scale / 100;

            int mw = MediumWidth * scale / 100;
            int mh = MediumHeight * scale / 100;

            int lw = LargeWidth * scale / 100;
            int lh = LargeHeight * scale / 100;

            _smallPicker.SetSize(sw, sh);
            _mediumPicker.SetSize(mw, mh);
            _largePicker.SetSize(lw, lh);

            int y = Margin;

            Canvas.SetLeft(_smallPicker, Margin);
            Canvas.SetTop(_smallPicker, y);

            y += sh + Spacing;

            Canvas.SetLeft(_mediumPicker, Margin);
            Canvas.SetTop(_mediumPicker, y);

            y += mh + Spacing;

            Canvas.SetLeft(_largePicker, Margin);
            Canvas.SetTop(_largePicker, y);
        }

        // --------------------------------------------------------
        // Helpers
        // --------------------------------------------------------

        private static int Min(int a, int b)
        {
            return a < b ? a : b;
        }

        private static int Max(int a, int b)
        {
            return a > b ? a : b;
        }

        // --------------------------------------------------------
        // Start test
        // --------------------------------------------------------

        public void Start()
        {
            _running = true;

            Visibility = Visibility.Visible;

            _smallPicker.Invalidate();
            _mediumPicker.Invalidate();
            _largePicker.Invalidate();
        }

        // --------------------------------------------------------
        // Stop test
        // --------------------------------------------------------

        public void Stop()
        {
            _running = false;

            Visibility = Visibility.Collapsed;
        }

        // --------------------------------------------------------
        // Date or time changed
        // --------------------------------------------------------

        private void OnDateTimeChanged(
            object sender,
            EventArgs e)
        {
            if (!_running)
            {
                return;
            }

            // Each picker maintains its own date/time.
            //
            // _smallPicker.SelectedDateTime
            // _mediumPicker.SelectedDateTime
            // _largePicker.SelectedDateTime
        }
    }
}