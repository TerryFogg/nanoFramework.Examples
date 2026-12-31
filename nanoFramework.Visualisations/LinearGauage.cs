using System;
using System.Drawing;

using nanoFramework.Presentation.Media;
using nanoFramework.UI;

namespace nanoFramework.Visualisations
{
    public class LinearGauge : Visualisation
    {
        private LinearGaugeStyle _style = LinearGaugeStyle.Bar;

        private LinearGaugeOrientation _orientation =
            LinearGaugeOrientation.Vertical;

        private double _minimum = 0;
        private double _maximum = 100;
        private double _value = 0;

        private Color _progressColor = Color.Green;
        private Color _trackColor = Color.LightGray;
        private Color _backgroundColor = Color.White;
        private Color _valueColor = Color.DarkGray;
        private Color _titleColor = Color.DarkGray;
        private Color _scaleColor = Color.DarkGray;

        private GaugeZone[] _zones;

        public GraphFonts Fonts { get; set; }

        public string Title { get; set; }

        public bool ShowTitle { get; set; }
        public bool ShowValue { get; set; }
        public bool ShowTickLabels { get; set; }

        public LinearGauge()
        {
            Fonts = new GraphFonts();

            Title = "";
            ShowTitle = true;
            ShowValue = true;
            ShowTickLabels = true;
        }

        // ------------------------------------------------------------
        // Properties
        // ------------------------------------------------------------

        public LinearGaugeStyle Style
        {
            get { return _style; }
            set
            {
                _style = value;
                Refresh();
            }
        }

        public LinearGaugeOrientation Orientation
        {
            get { return _orientation; }
            set
            {
                _orientation = value;
                Refresh();
            }
        }

        public double Minimum
        {
            get { return _minimum; }
            set
            {
                if (double.IsNaN(value) ||
                    double.IsInfinity(value) ||
                    value >= _maximum)
                {
                    throw new ArgumentOutOfRangeException("Minimum");
                }

                _minimum = value;
                Refresh();
            }
        }

        public double Maximum
        {
            get { return _maximum; }
            set
            {
                if (double.IsNaN(value) ||
                    double.IsInfinity(value) ||
                    value <= _minimum)
                {
                    throw new ArgumentOutOfRangeException("Maximum");
                }

                _maximum = value;
                Refresh();
            }
        }

        public double Value
        {
            get { return _value; }
            set
            {
                if (double.IsNaN(value) ||
                    double.IsInfinity(value))
                {
                    throw new ArgumentOutOfRangeException("Value");
                }

                if (_value == value)
                {
                    return;
                }

                _value = value;
                Refresh();
            }
        }

        public Color ProgressColor
        {
            get { return _progressColor; }
            set { _progressColor = value; Refresh(); }
        }

        public Color TrackColor
        {
            get { return _trackColor; }
            set { _trackColor = value; Refresh(); }
        }

        public Color BackgroundColor
        {
            get { return _backgroundColor; }
            set { _backgroundColor = value; Refresh(); }
        }

        public Color ValueColor
        {
            get { return _valueColor; }
            set { _valueColor = value; Refresh(); }
        }

        public Color TitleColor
        {
            get { return _titleColor; }
            set { _titleColor = value; Refresh(); }
        }

        public Color ScaleColor
        {
            get { return _scaleColor; }
            set { _scaleColor = value; Refresh(); }
        }

        public GaugeZone[] Zones
        {
            get { return _zones; }
            set { _zones = value; Refresh(); }
        }

        // ------------------------------------------------------------
        // Rendering
        // ------------------------------------------------------------

        protected override void Render(DrawingContext dc)
        {
            int width = ActualWidth;
            int height = ActualHeight;

            if (width <= 0 || height <= 0)
            {
                return;
            }

            FillRect(
                dc, _backgroundColor,
                0, 0, width, height);

            switch (_style)
            {
                case LinearGaugeStyle.Bar:
                    DrawBar(dc, width, height);
                    break;

                case LinearGaugeStyle.Thermometer:
                    DrawThermometer(dc, width, height);
                    break;

                case LinearGaugeStyle.Industrial:
                    DrawIndustrial(dc, width, height);
                    break;
            }

            DrawTitle(dc, width);
            DrawValue(dc, width, height);
        }

        // ------------------------------------------------------------
        // Shared rectangle helper
        // ------------------------------------------------------------

        private void FillRect(
            DrawingContext dc,
            Color color,
            int x,
            int y,
            int width,
            int height)
        {
            if (width <= 0 || height <= 0)
            {
                return;
            }

            dc.DrawRectangle(
                new SolidColorBrush(color),
                null,
                x, y, width, height);
        }

        // ------------------------------------------------------------
        // Style 1: Bar
        // ------------------------------------------------------------

        private void DrawBar(
            DrawingContext dc,
            int width,
            int height)
        {
            int top = ShowTitle ? 28 : 10;
            int bottom = ShowValue ? 32 : 10;

            int barHeight = height - top - bottom;

            if (barHeight <= 0)
            {
                return;
            }

            int barWidth = width / 3;

            if (barWidth < 12)
            {
                barWidth = 12;
            }

            if (barWidth > 50)
            {
                barWidth = 50;
            }

            int scaleWidth = ShowTickLabels ? 65 : 0;

            int barX = (width - barWidth - scaleWidth) / 2;
            int barY = top;

            FillRect(
                dc, _trackColor,
                barX, barY, barWidth, barHeight);

            double fraction = Fraction();

            int fillHeight = (int)(barHeight * fraction);

            if (fillHeight > 0)
            {
                FillRect(
                    dc, _progressColor,
                    barX,
                    barY + barHeight - fillHeight,
                    barWidth,
                    fillHeight);
            }

            DrawVerticalScale(
                dc, barX + barWidth,
                barY, barHeight);
        }

        // ------------------------------------------------------------
        // Style 2: Thermometer
        // ------------------------------------------------------------

        private void DrawThermometer(
            DrawingContext dc,
            int width,
            int height)
        {
            int top = ShowTitle ? 34 : 14;
            int bottom = ShowValue ? 48 : 24;

            const int tubeWidth = 16;
            const int bulbRadius = 18;

            int scaleWidth = ShowTickLabels ? 65 : 0;

            int cx = (width - scaleWidth) / 2;
            int tubeX = cx - tubeWidth / 2;
            int tubeTop = top + 8;

            int bulbY = height - bottom - bulbRadius;
            int tubeHeight = bulbY - tubeTop;

            if (tubeHeight <= 0)
            {
                return;
            }

            FillRect(
                dc,
                Color.FromArgb(235, 240, 245),
                tubeX, tubeTop,
                tubeWidth, tubeHeight);

            int fillHeight = (int)(tubeHeight * Fraction());

            if (fillHeight > 0)
            {
                FillRect(
                    dc, _progressColor,
                    tubeX + 4,
                    tubeTop + tubeHeight - fillHeight,
                    tubeWidth - 8,
                    fillHeight);
            }

            dc.DrawRectangle(
                null,
                new Pen(Color.DarkGray, 2),
                tubeX, tubeTop,
                tubeWidth, tubeHeight);

            dc.DrawEllipse(
                new SolidColorBrush(
                    Color.FromArgb(225, 230, 235)),
                new Pen(Color.DarkGray, 2),
                cx, bulbY,
                bulbRadius, bulbRadius);

            dc.DrawEllipse(
                new SolidColorBrush(_progressColor),
                null,
                cx, bulbY,
                bulbRadius - 4,
                bulbRadius - 4);

            DrawVerticalScale(
                dc, tubeX + tubeWidth,
                tubeTop, tubeHeight);
        }

        // ------------------------------------------------------------
        // Style 3: Industrial
        // ------------------------------------------------------------

        private void DrawIndustrial(
            DrawingContext dc,
            int width,
            int height)
        {
            if (_orientation == LinearGaugeOrientation.Vertical)
            {
                DrawIndustrialVertical(dc, width, height);
            }
            else
            {
                DrawIndustrialHorizontal(dc, width, height);
            }
        }

        private void DrawIndustrialVertical(
            DrawingContext dc,
            int width,
            int height)
        {
            int top = ShowTitle ? 32 : 12;
            int bottom = ShowValue ? 36 : 12;

            int trackHeight = height - top - bottom;

            if (trackHeight <= 0)
            {
                return;
            }

            const int trackWidth = 24;

            int scaleWidth = ShowTickLabels ? 70 : 0;
            int trackX = (width - trackWidth - scaleWidth) / 2;
            int trackY = top;

            if (trackX < 4)
            {
                trackX = 4;
            }

            // Track background.
            FillRect(
                dc, _trackColor,
                trackX, trackY,
                trackWidth, trackHeight);

            // Warning zones behind the fill.
            DrawVerticalZones(
                dc, trackX, trackY,
                trackWidth, trackHeight);

            // Filled value.
            int fillHeight =
                (int)(trackHeight * Fraction());

            if (fillHeight > 0)
            {
                FillRect(
                    dc, _progressColor,
                    trackX + 3,
                    trackY + trackHeight - fillHeight,
                    trackWidth - 6,
                    fillHeight);
            }

            // Track border.
            dc.DrawRectangle(
                null,
                new Pen(_scaleColor, 1),
                trackX, trackY,
                trackWidth, trackHeight);

            // Moving position marker.
            int markerY =
                trackY + trackHeight - fillHeight;

            dc.DrawLine(
                new Pen(Color.Black, 3),
                trackX - 5,
                markerY,
                trackX + trackWidth + 5,
                markerY);

            DrawVerticalScale(
                dc,
                trackX + trackWidth,
                trackY,
                trackHeight);
        }

        private void DrawIndustrialHorizontal(
            DrawingContext dc,
            int width,
            int height)
        {
            int left = 20;
            int right = 20;

            int trackWidth = width - left - right;

            if (trackWidth <= 0)
            {
                return;
            }

            const int trackHeight = 24;

            int top = ShowTitle ? 32 : 12;
            int bottom = ShowValue ? 36 : 12;

            int availableHeight = height - top - bottom;

            if (availableHeight < 40)
            {
                return;
            }

            int trackX = left;
            int trackY = top + availableHeight / 3;

            // Track background.
            FillRect(
                dc, _trackColor,
                trackX, trackY,
                trackWidth, trackHeight);

            // Warning zones.
            DrawHorizontalZones(
                dc, trackX, trackY,
                trackWidth, trackHeight);

            // Filled value.
            int fillWidth =
                (int)(trackWidth * Fraction());

            if (fillWidth > 0)
            {
                FillRect(
                    dc, _progressColor,
                    trackX,
                    trackY + 3,
                    fillWidth,
                    trackHeight - 6);
            }

            // Track border.
            dc.DrawRectangle(
                null,
                new Pen(_scaleColor, 1),
                trackX, trackY,
                trackWidth, trackHeight);

            // Moving position marker.
            int markerX = trackX + fillWidth;

            dc.DrawLine(
                new Pen(Color.Black, 3),
                markerX,
                trackY - 5,
                markerX,
                trackY + trackHeight + 5);

            DrawHorizontalScale(
                dc,
                trackX,
                trackY + trackHeight,
                trackWidth);
        }

        // ------------------------------------------------------------
        // Warning zones
        // ------------------------------------------------------------

        private void DrawVerticalZones(
            DrawingContext dc,
            int x,
            int y,
            int width,
            int height)
        {
            if (_zones == null)
            {
                return;
            }

            for (int i = 0; i < _zones.Length; i++)
            {
                GaugeZone zone = _zones[i];

                double from = ScaleHelper.Fraction(
                    zone.Minimum, _minimum, _maximum);

                double to = ScaleHelper.Fraction(
                    zone.Maximum, _minimum, _maximum);

                if (to <= from)
                {
                    continue;
                }

                int bottom = y + height -
                    (int)(height * from);

                int top = y + height -
                    (int)(height * to);

                FillRect(
                    dc, zone.Color,
                    x, top,
                    width, bottom - top);
            }
        }

        private void DrawHorizontalZones(
            DrawingContext dc,
            int x,
            int y,
            int width,
            int height)
        {
            if (_zones == null)
            {
                return;
            }

            for (int i = 0; i < _zones.Length; i++)
            {
                GaugeZone zone = _zones[i];

                double from = ScaleHelper.Fraction(
                    zone.Minimum, _minimum, _maximum);

                double to = ScaleHelper.Fraction(
                    zone.Maximum, _minimum, _maximum);

                if (to <= from)
                {
                    continue;
                }

                int left = x + (int)(width * from);
                int right = x + (int)(width * to);

                FillRect(
                    dc, zone.Color,
                    left, y,
                    right - left, height);
            }
        }

        // ------------------------------------------------------------
        // Vertical scale
        // ------------------------------------------------------------

        private void DrawVerticalScale(
            DrawingContext dc,
            int rightX,
            int top,
            int height)
        {
            if (!ShowTickLabels)
            {
                return;
            }

            double scaleMin;
            double scaleMax;
            double majorInterval;

            ScaleHelper.NiceRange(
                _minimum, _maximum, 5,
                out scaleMin,
                out scaleMax,
                out majorInterval);

            if (majorInterval <= 0)
            {
                return;
            }

            double minorInterval = majorInterval / 5.0;

            Pen majorPen = new Pen(_scaleColor, 2);
            Pen minorPen = new Pen(_scaleColor, 1);

            int tickX = rightX + 2;

            int minorCount = (int)(
                (scaleMax - scaleMin) / minorInterval + 0.5);

            for (int i = 0; i <= minorCount; i++)
            {
                double value = scaleMin + i * minorInterval;

                if (value < _minimum || value > _maximum)
                {
                    continue;
                }

                int y = ScaleHelper.VerticalPosition(
                    value, _minimum, _maximum,
                    top, height);

                dc.DrawLine(
                    minorPen,
                    tickX, y,
                    tickX + 6, y);
            }

            int majorCount = (int)(
                (scaleMax - scaleMin) / majorInterval + 0.5);

            for (int i = 0; i <= majorCount; i++)
            {
                double value = scaleMin + i * majorInterval;

                if (value < _minimum || value > _maximum)
                {
                    continue;
                }

                int y = ScaleHelper.VerticalPosition(
                    value, _minimum, _maximum,
                    top, height);

                dc.DrawLine(
                    majorPen,
                    tickX, y,
                    tickX + 12, y);

                if (Fonts != null &&
                    Fonts.AxisValues != null)
                {
                    string text = FormatValue(value);

                    int textHeight =
                        TextHelper.GetTextHeight(
                            Fonts.AxisValues);

                    dc.DrawText(
                        text,
                        Fonts.AxisValues,
                        _scaleColor,
                        tickX + 16,
                        y - textHeight / 2);
                }
            }
        }

        // ------------------------------------------------------------
        // Horizontal scale
        // ------------------------------------------------------------

        private void DrawHorizontalScale(
            DrawingContext dc,
            int left,
            int top,
            int width)
        {
            if (!ShowTickLabels)
            {
                return;
            }

            double scaleMin;
            double scaleMax;
            double majorInterval;

            ScaleHelper.NiceRange(
                _minimum, _maximum, 5,
                out scaleMin,
                out scaleMax,
                out majorInterval);

            if (majorInterval <= 0)
            {
                return;
            }

            double minorInterval = majorInterval / 5.0;

            Pen majorPen = new Pen(_scaleColor, 2);
            Pen minorPen = new Pen(_scaleColor, 1);

            int minorCount = (int)(
                (scaleMax - scaleMin) / minorInterval + 0.5);

            for (int i = 0; i <= minorCount; i++)
            {
                double value = scaleMin + i * minorInterval;

                if (value < _minimum || value > _maximum)
                {
                    continue;
                }

                double fraction =
                    (value - _minimum) /
                    (_maximum - _minimum);

                int x = left + (int)(width * fraction);

                dc.DrawLine(
                    minorPen,
                    x, top + 2,
                    x, top + 8);
            }

            int majorCount = (int)(
                (scaleMax - scaleMin) / majorInterval + 0.5);

            for (int i = 0; i <= majorCount; i++)
            {
                double value = scaleMin + i * majorInterval;

                if (value < _minimum || value > _maximum)
                {
                    continue;
                }

                double fraction =
                    (value - _minimum) /
                    (_maximum - _minimum);

                int x = left + (int)(width * fraction);

                dc.DrawLine(
                    majorPen,
                    x, top + 2,
                    x, top + 14);

                if (Fonts != null &&
                    Fonts.AxisValues != null)
                {
                    string text = FormatValue(value);

                    int textWidth =
                        TextHelper.GetTextWidth(
                            Fonts.AxisValues, text);

                    dc.DrawText(
                        text,
                        Fonts.AxisValues,
                        _scaleColor,
                        x - textWidth / 2,
                        top + 18);
                }
            }
        }

        // ------------------------------------------------------------
        // Title and value
        // ------------------------------------------------------------

        private void DrawTitle(
            DrawingContext dc,
            int width)
        {
            if (!ShowTitle ||
                Title == null ||
                Title.Length == 0)
            {
                return;
            }

            if (Fonts == null || Fonts.Title == null)
            {
                return;
            }

            int textWidth =
                TextHelper.GetTextWidth(
                    Fonts.Title, Title);

            dc.DrawText(
                Title,
                Fonts.Title,
                _titleColor,
                (width - textWidth) / 2,
                4);
        }

        private void DrawValue(
            DrawingContext dc,
            int width,
            int height)
        {
            if (!ShowValue ||
                Fonts == null ||
                Fonts.AxisValues == null)
            {
                return;
            }

            string text = FormatValue(_value);

            int textWidth =
                TextHelper.GetTextWidth(
                    Fonts.AxisValues, text);

            int textHeight =
                TextHelper.GetTextHeight(
                    Fonts.AxisValues);

            dc.DrawText(
                text,
                Fonts.AxisValues,
                _valueColor,
                (width - textWidth) / 2,
                height - textHeight - 6);
        }

        // ------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------

        private double Fraction()
        {
            return ScaleHelper.Fraction(
                _value, _minimum, _maximum);
        }

        private static string FormatValue(double value)
        {
            double absolute = Math.Abs(value);

            if (absolute >= 1000000)
            {
                return (value / 1000000).ToString("F2") + "M";
            }

            if (absolute >= 1000)
            {
                return (value / 1000).ToString("F2") + "k";
            }

            return value.ToString("F2");
        }
    }
}