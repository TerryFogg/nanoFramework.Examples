using System;
using System.Drawing;

using nanoFramework.Presentation.Media;
using nanoFramework.UI;

namespace nanoFramework.Visualisations
{
    public class RadialGauge : Visualisation
    {
        private const int MinimumRadius = 18;
        private const int ArcStepDegrees = 4;

        private const double InstrumentStart = 225;
        private const double InstrumentSweep = 129;

        private double _minimum = 0;
        private double _maximum = 100;
        private double _value = 0;

        private RadialGaugeStyle _style =
            RadialGaugeStyle.Classic;

        private Color _progressColor = Color.Green;
        private Color _trackColor = Color.LightGray;
        private Color _backgroundColor = Color.White;
        private Color _scaleColor = Color.DarkGray;
        private Color _valueColor = Color.DarkGray;
        private Color _titleColor = Color.DarkGray;

        private GaugeZone[] _zones;

        public GraphFonts Fonts { get; set; }

        public string Title { get; set; }

        public bool ShowTitle { get; set; }
        public bool ShowValue { get; set; }
        public bool ShowTickLabels { get; set; }

        public RadialGauge()
        {
            Fonts = new GraphFonts();

            Title = "";
            ShowTitle = true;
            ShowValue = true;
            ShowTickLabels = true;
        }

        // ------------------------------------------------------------
        // Public properties
        // ------------------------------------------------------------

        public RadialGaugeStyle Style
        {
            get { return _style; }
            set
            {
                _style = value;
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

        public Color ScaleColor
        {
            get { return _scaleColor; }
            set { _scaleColor = value; Refresh(); }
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

            dc.DrawRectangle(
                new SolidColorBrush(_backgroundColor),
                null, 0, 0, width, height);

            int top = ShowTitle ? 24 : 8;
            int bottom = 12;

            int availableWidth = width - 24;
            int availableHeight = height - top - bottom;

            if (availableWidth <= 0 || availableHeight <= 0)
            {
                return;
            }

            int centerX = width / 2;
            int centerY;
            int radius;

            bool circular =
                _style == RadialGaugeStyle.Speedometer ||
                _style == RadialGaugeStyle.Segmented ||
                _style == RadialGaugeStyle.Instrument;

            if (circular)
            {
                radius = availableWidth / 2;

                if (radius > availableHeight / 2)
                {
                    radius = availableHeight / 2;
                }

                centerY = top + availableHeight / 2;
            }
            else
            {
                radius = availableWidth / 2;

                if (radius > availableHeight)
                {
                    radius = availableHeight;
                }

                centerY = height - bottom;
            }

            if (radius < MinimumRadius)
            {
                return;
            }

            switch (_style)
            {
                case RadialGaugeStyle.Classic:
                    DrawClassic(dc, centerX, centerY, radius);
                    break;

                case RadialGaugeStyle.Segmented:
                    DrawSegmented(dc, centerX, centerY, radius);
                    break;

                case RadialGaugeStyle.Speedometer:
                    DrawSpeedometer(dc, centerX, centerY, radius);
                    break;

                case RadialGaugeStyle.Instrument:
                    DrawInstrument(
                        dc, centerX, centerY,
                        radius * 90 / 100);
                    break;
            }

            DrawTitle(dc, width);
        }

        // ------------------------------------------------------------
        // Classic
        // ------------------------------------------------------------

        private void DrawClassic(
            DrawingContext dc,
            int cx,
            int cy,
            int radius)
        {
            int inner = radius - 14;

            DrawArc(
                dc, cx, cy, radius, inner,
                180, 0, _trackColor);

            double fraction = Fraction();

            if (fraction > 0)
            {
                DrawArc(
                    dc, cx, cy, radius, inner,
                    180, 180 - 180 * fraction,
                    _progressColor);
            }

            DrawTicks(
                dc, cx, cy, radius,
                180, 180, 5, 0, true);

            DrawValue(dc, cx, cy - radius / 3);
        }

        // ------------------------------------------------------------
        // Segmented
        // ------------------------------------------------------------

        private void DrawSegmented(
            DrawingContext dc,
            int cx,
            int cy,
            int radius)
        {
            int inner = radius - 24;

            DrawZones(
                dc, cx, cy, radius, inner,
                225, 270);

            DrawNeedle(
                dc, cx, cy, radius - 8,
                225 - 270 * Fraction());

            DrawValue(dc, cx, cy + radius / 2);
        }

        // ------------------------------------------------------------
        // Speedometer
        // ------------------------------------------------------------

        private void DrawSpeedometer(
    DrawingContext dc,
    int cx,
    int cy,
    int radius)
        {
            int arcRadius = radius - 22;

            if (arcRadius < 20)
            {
                return;
            }

            // Thick outer speedometer arc.
            DrawArc(
                dc, cx, cy,
                arcRadius,
                arcRadius - 10,
                225, -45,
                _trackColor);

            // Red warning section: 240-280 km/h.
            double redStart = 225 - 270 * (240.0 / 280.0);

            DrawArc(
                dc, cx, cy,
                arcRadius,
                arcRadius - 10,
                redStart, -45,
                Color.Red);

            // Tick marks extend across the arc.
            DrawSpeedometerTicks(
                dc, cx, cy,
                arcRadius,
                225, 270);

            // Needle.
            DrawNeedle(
                dc, cx, cy,
                arcRadius - 24,
                225 - 270 * Fraction());

            // Digital speed readout.
            DrawCenteredText(
                dc,
                ((int)_value).ToString(),
                cx,
                cy + radius / 3,
                true);

            DrawCenteredText(
                dc,
                "km/h",
                cx,
                cy + radius / 3 + 22,
                false);
        }

        private void DrawSpeedometerTicks(
    DrawingContext dc,
    int cx,
    int cy,
    int arcRadius,
    double start,
    double sweep)
        {
            const int majorCount = 7;
            const int minorCount = 4;

            int divisions = majorCount * (minorCount + 1);

            Pen majorPen = new Pen(_scaleColor, 2);
            Pen minorPen = new Pen(_scaleColor, 1);

            for (int i = 0; i <= divisions; i++)
            {
                bool major = i % (minorCount + 1) == 0;

                double fraction = (double)i / divisions;

                double angle =
                    (start - sweep * fraction) *
                    Math.PI / 180.0;

                // Major ticks cross the full 10-pixel arc.
                // Minor ticks cross part of it.
                int outer = arcRadius + 3;
                int inner = major
                    ? arcRadius - 13
                    : arcRadius - 8;

                int x1 = cx +
                    Round(Math.Cos(angle) * inner);

                int y1 = cy -
                    Round(Math.Sin(angle) * inner);

                int x2 = cx +
                    Round(Math.Cos(angle) * outer);

                int y2 = cy -
                    Round(Math.Sin(angle) * outer);

                dc.DrawLine(
                    major ? majorPen : minorPen,
                    x1, y1, x2, y2);

                if (major && ShowTickLabels)
                {
                    int speed = i / (minorCount + 1) * 40;

                    int labelRadius = arcRadius + 16;

                    int lx = cx +
                        Round(Math.Cos(angle) * labelRadius);

                    int ly = cy -
                        Round(Math.Sin(angle) * labelRadius);

                    DrawCenteredText(
                        dc,
                        speed.ToString(),
                        lx,
                        ly,
                        false);
                }
            }
        }


        // ------------------------------------------------------------
        // Instrument
        // ------------------------------------------------------------

        private void DrawInstrument(
            DrawingContext dc,
            int cx,
            int cy,
            int radius)
        {
            dc.DrawEllipse(
                new SolidColorBrush(
                    Color.FromArgb(145, 164, 178)),
                null, cx, cy, radius, radius);

            dc.DrawEllipse(
                new SolidColorBrush(
                    Color.FromArgb(214, 226, 235)),
                null, cx, cy, radius - 5, radius - 5);

            int outer = radius - 24;
            int inner = outer - 10;

            DrawArc(
                dc, cx, cy, outer, inner,
                InstrumentStart,
                InstrumentStart - InstrumentSweep * 0.60,
                Color.Green);

            DrawArc(
                dc, cx, cy, outer, inner,
                InstrumentStart - InstrumentSweep * 0.60,
                InstrumentStart - InstrumentSweep * 0.80,
                Color.Yellow);

            DrawArc(
                dc, cx, cy, outer, inner,
                InstrumentStart - InstrumentSweep * 0.80,
                InstrumentStart - InstrumentSweep,
                Color.Red);

            DrawTicks(
                dc, cx, cy, radius - 14,
                InstrumentStart, InstrumentSweep,
                5, 4, true);

            DrawNeedle(
                dc, cx, cy, radius - 28,
                InstrumentStart -
                InstrumentSweep * Fraction());

            dc.DrawEllipse(
                new SolidColorBrush(
                    Color.FromArgb(110, 140, 155)),
                null, cx, cy, 12, 12);

            dc.DrawEllipse(
                new SolidColorBrush(
                    Color.FromArgb(180, 200, 210)),
                null, cx, cy, 8, 8);
        }

        // ------------------------------------------------------------
        // Shared thick-line arc renderer
        // ------------------------------------------------------------

        private void DrawArc(
            DrawingContext dc,
            int cx,
            int cy,
            int outer,
            int inner,
            double startDegrees,
            double endDegrees,
            Color color)
        {
            if (outer <= inner ||
                startDegrees <= endDegrees)
            {
                return;
            }

            int thickness = outer - inner;
            int middleRadius = (outer + inner) / 2;

            if (middleRadius < 1)
            {
                middleRadius = 1;
            }

            double sweep = startDegrees - endDegrees;

            int segments = (int)(sweep / ArcStepDegrees);

            if (segments < 2)
            {
                segments = 2;
            }

            if (segments > 90)
            {
                segments = 90;
            }

            Pen pen = new Pen(color, (ushort)thickness);

            double startAngle =
                startDegrees * Math.PI / 180.0;

            int previousX = cx +
                Round(Math.Cos(startAngle) * middleRadius);

            int previousY = cy -
                Round(Math.Sin(startAngle) * middleRadius);

            for (int i = 1; i <= segments; i++)
            {
                double degrees =
                    startDegrees - sweep * i / segments;

                double angle =
                    degrees * Math.PI / 180.0;

                int x = cx +
                    Round(Math.Cos(angle) * middleRadius);

                int y = cy -
                    Round(Math.Sin(angle) * middleRadius);

                int dx = x - previousX;
                int dy = y - previousY;

                if (dx != 0 || dy != 0)
                {
                    double length =
                        Math.Sqrt((double)dx * dx + (double)dy * dy);

                    // Extend each segment by 2 pixels.
                    const double overlap = 2.0;

                    int x0 = Round(
                        previousX - dx * overlap / length);

                    int y0 = Round(
                        previousY - dy * overlap / length);

                    int x1 = Round(
                        x + dx * overlap / length);

                    int y1 = Round(
                        y + dy * overlap / length);

                    dc.DrawLine(pen, x0, y0, x1, y1);
                }

                previousX = x;
                previousY = y;
            }
        }

        // ------------------------------------------------------------
        // Coloured zones
        // ------------------------------------------------------------

        private void DrawZones(
            DrawingContext dc,
            int cx,
            int cy,
            int outer,
            int inner,
            double start,
            double sweep)
        {
            if (_zones == null || _zones.Length == 0)
            {
                DrawArc(
                    dc, cx, cy, outer, inner,
                    start, start - sweep, _trackColor);

                return;
            }

            double range = _maximum - _minimum;

            for (int i = 0; i < _zones.Length; i++)
            {
                GaugeZone zone = _zones[i];

                double from =
                    (zone.Minimum - _minimum) / range;

                double to =
                    (zone.Maximum - _minimum) / range;

                if (from < 0) { from = 0; }
                if (from > 1) { from = 1; }
                if (to < 0) { to = 0; }
                if (to > 1) { to = 1; }

                if (to <= from)
                {
                    continue;
                }

                DrawArc(
                    dc, cx, cy, outer, inner,
                    start - sweep * from,
                    start - sweep * to,
                    zone.Color);

                double angle =
                    start - sweep * (from + to) / 2;

                DrawZoneLabel(
                    dc, zone.Label, cx, cy,
                    (outer + inner) / 2, angle);
            }
        }

        // ------------------------------------------------------------
        // Needle using thick lines
        // ------------------------------------------------------------

        private void DrawNeedle(
            DrawingContext dc,
            int cx,
            int cy,
            int length,
            double degrees)
        {
            double angle = degrees * Math.PI / 180.0;

            int tipX = cx +
                Round(Math.Cos(angle) * length);

            int tipY = cy -
                Round(Math.Sin(angle) * length);

            dc.DrawLine(
                new Pen(Color.DarkGray, 4),
                cx, cy, tipX, tipY);

            dc.DrawEllipse(
                new SolidColorBrush(Color.DarkGray),
                null, cx, cy, 4, 4);
        }

        // ------------------------------------------------------------
        // Scale ticks
        // ------------------------------------------------------------

        private void DrawTicks(
            DrawingContext dc,
            int cx,
            int cy,
            int radius,
            double start,
            double sweep,
            int majorCount,
            int minorCount,
            bool labels)
        {
            int divisions =
                majorCount * (minorCount + 1);

            Pen majorPen = new Pen(_scaleColor, 2);
            Pen minorPen = new Pen(_scaleColor, 1);

            for (int i = 0; i <= divisions; i++)
            {
                bool major =
                    i % (minorCount + 1) == 0;

                double fraction =
                    (double)i / divisions;

                double angle =
                    (start - sweep * fraction) *
                    Math.PI / 180.0;

                int outer = radius + 8;
                int inner =
                    major ? radius - 4 : radius + 2;

                int x1 = cx +
                    Round(Math.Cos(angle) * inner);

                int y1 = cy -
                    Round(Math.Sin(angle) * inner);

                int x2 = cx +
                    Round(Math.Cos(angle) * outer);

                int y2 = cy -
                    Round(Math.Sin(angle) * outer);

                dc.DrawLine(
                    major ? majorPen : minorPen,
                    x1, y1, x2, y2);

                if (major && labels && ShowTickLabels)
                {
                    double value =
                        _minimum +
                        (_maximum - _minimum) * fraction;

                    int labelRadius = radius + 24;

                    int lx = cx +
                        Round(Math.Cos(angle) * labelRadius);

                    int ly = cy -
                        Round(Math.Sin(angle) * labelRadius);

                    DrawCenteredText(
                        dc, FormatValue(value),
                        lx, ly, false);
                }
            }
        }

        // ------------------------------------------------------------
        // Text
        // ------------------------------------------------------------

        private void DrawTitle(DrawingContext dc, int width)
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
                TextHelper.GetTextWidth(Fonts.Title, Title);

            dc.DrawText(
                Title,
                Fonts.Title,
                _titleColor,
                (width - textWidth) / 2,
                4);
        }

        private void DrawValue(
            DrawingContext dc,
            int cx,
            int cy)
        {
            if (!ShowValue)
            {
                return;
            }

            DrawCenteredText(
                dc, FormatValue(_value),
                cx, cy, true);
        }

        private void DrawZoneLabel(
            DrawingContext dc,
            string text,
            int cx,
            int cy,
            int radius,
            double degrees)
        {
            if (text == null || text.Length == 0)
            {
                return;
            }

            double angle = degrees * Math.PI / 180.0;

            int x = cx +
                Round(Math.Cos(angle) * radius);

            int y = cy -
                Round(Math.Sin(angle) * radius);

            DrawCenteredText(
                dc, text, x, y, false);
        }

        private void DrawCenteredText(
            DrawingContext dc,
            string text,
            int cx,
            int cy,
            bool large)
        {
            if (Fonts == null)
            {
                return;
            }

            Font font =
                large ? Fonts.Title : Fonts.AxisValues;

            if (font == null)
            {
                return;
            }

            int textWidth =
                TextHelper.GetTextWidth(font, text);

            int textHeight =
                TextHelper.GetTextHeight(font);

            dc.DrawText(
                text,
                font,
                large ? _valueColor : _scaleColor,
                cx - textWidth / 2,
                cy - textHeight / 2);
        }

        // ------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------

        private static int Round(double value)
        {
            if (value >= 0)
            {
                return (int)(value + 0.5);
            }

            return (int)(value - 0.5);
        }

        private double Fraction()
        {
            double fraction =
                (_value - _minimum) /
                (_maximum - _minimum);

            if (fraction < 0) { return 0; }
            if (fraction > 1) { return 1; }

            return fraction;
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