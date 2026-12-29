using System;
using System.Drawing;

using nanoFramework.Presentation.Media;

namespace nanoFramework.Visualisations
{
    /// <summary>
    /// Semicircular gauge for displaying a value within
    /// a configurable numerical range.
    /// </summary>
    public class RadialGauge : Visualisation
    {
        public RadialGaugeStyle Style { get; set; }

        public double StartAngle { get; set; }
        public double SweepAngle { get; set; }

        public GaugeZone[] Zones { get; set; }

        public Color NeedleColor { get; set; }
        public int NeedleThickness { get; set; }

        private const int DefaultSegments = 64;
        private const int MinimumRadius = 20;

        private double _minimum = 0;
        private double _maximum = 30000;
        private double _value = 0;

        private int _arcThickness = 24;
        private int _tickCount = 6;

        private int[] _trackPoints;

        private int _cachedCenterX;
        private int _cachedCenterY;
        private int _cachedOuterRadius;
        private int _cachedInnerRadius;

        private readonly SolidColorBrush _trackBrush;
        private readonly SolidColorBrush _progressBrush;
        private readonly SolidColorBrush _backgroundBrush;

        private readonly Pen _outlinePen;
        private readonly Pen _tickPen;

        private Color _progressColor = Color.Green;
        private Color _trackColor = Color.LightGray;
        private Color _backgroundColor = Color.White;
        private Color _scaleColor = Color.DarkGray;
        private Color _valueColor = Color.DarkGray;
        private Color _titleColor = Color.DarkGray;

        public GraphFonts Fonts { get; set; }

        public string Title { get; set; }

        public bool ShowTitle { get; set; }
        public bool ShowValue { get; set; }
        public bool ShowTickLabels { get; set; }

        // ------------------------------------------------------------
        // Construction
        // ------------------------------------------------------------

        public RadialGauge()
        {
            Fonts = new GraphFonts();

            Title = "";
            ShowTitle = true;
            ShowValue = true;
            ShowTickLabels = true;

            _trackBrush = new SolidColorBrush(_trackColor);
            _progressBrush = new SolidColorBrush(_progressColor);
            _backgroundBrush = new SolidColorBrush(_backgroundColor);

            _outlinePen = new Pen(_scaleColor, 1);
            _tickPen = new Pen(_scaleColor, 1);

            Style = RadialGaugeStyle.ProgressArc;

            StartAngle = 180;
            SweepAngle = 180;

            Zones = null;

            NeedleColor = Color.DarkGray;
            NeedleThickness = 2;

        }

        // ------------------------------------------------------------
        // Value properties
        // ------------------------------------------------------------

        public double Minimum
        {
            get
            {
                return _minimum;
            }

            set
            {
                if (!IsFinite(value) || value >= _maximum)
                {
                    throw new ArgumentOutOfRangeException("Minimum");
                }

                _minimum = value;
                Refresh();
            }
        }

        public double Maximum
        {
            get
            {
                return _maximum;
            }

            set
            {
                if (!IsFinite(value) || value <= _minimum)
                {
                    throw new ArgumentOutOfRangeException("Maximum");
                }

                _maximum = value;
                Refresh();
            }
        }

        public double Value
        {
            get
            {
                return _value;
            }

            set
            {
                if (!IsFinite(value))
                {
                    throw new ArgumentOutOfRangeException("Value");
                }

                _value = value;
                Refresh();
            }
        }

        public int ArcThickness
        {
            get
            {
                return _arcThickness;
            }

            set
            {
                if (value < 2)
                {
                    throw new ArgumentOutOfRangeException(
                        "ArcThickness");
                }

                _arcThickness = value;
                _trackPoints = null;
                Refresh();
            }
        }

        public int TickCount
        {
            get
            {
                return _tickCount;
            }

            set
            {
                if (value < 1 || value > 20)
                {
                    throw new ArgumentOutOfRangeException(
                        "TickCount");
                }

                _tickCount = value;
                Refresh();
            }
        }

        // ------------------------------------------------------------
        // Colour properties
        // ------------------------------------------------------------

        public Color ProgressColor
        {
            get
            {
                return _progressColor;
            }

            set
            {
                _progressColor = value;
                Refresh();
            }
        }

        public Color TrackColor
        {
            get
            {
                return _trackColor;
            }

            set
            {
                _trackColor = value;
                Refresh();
            }
        }

        public Color BackgroundColor
        {
            get
            {
                return _backgroundColor;
            }

            set
            {
                _backgroundColor = value;
                Refresh();
            }
        }

        public Color ScaleColor
        {
            get
            {
                return _scaleColor;
            }

            set
            {
                _scaleColor = value;
                Refresh();
            }
        }

        public Color ValueColor
        {
            get
            {
                return _valueColor;
            }

            set
            {
                _valueColor = value;
                Refresh();
            }
        }

        public Color TitleColor
        {
            get
            {
                return _titleColor;
            }

            set
            {
                _titleColor = value;
                Refresh();
            }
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

            // ------------------------------------------------------------
            // Background
            // ------------------------------------------------------------

            dc.DrawRectangle(
                new SolidColorBrush(_backgroundColor),
                null,
                0,
                0,
                width,
                height);

            // ------------------------------------------------------------
            // Available drawing area
            // ------------------------------------------------------------

            int topMargin = 8;

            if (ShowTitle && Title != null && Title.Length > 0)
            {
                topMargin += 18;
            }

            int bottomMargin = 12;
            int sideMargin = 24;

            int availableWidth = width - sideMargin * 2;
            int availableHeight = height - topMargin - bottomMargin;

            if (availableWidth <= 0 || availableHeight <= 0)
            {
                return;
            }

            // ------------------------------------------------------------
            // Calculate gauge geometry
            // ------------------------------------------------------------

            int centerX = width / 2;
            int centerY;
            int outerRadius;

            if (Style == RadialGaugeStyle.SegmentedNeedle)
            {
                // 270-degree gauge.
                // Centre within the space below the title.

                int radiusFromWidth = availableWidth / 2;
                int radiusFromHeight = availableHeight / 2;

                outerRadius = radiusFromWidth;

                if (outerRadius > radiusFromHeight)
                {
                    outerRadius = radiusFromHeight;
                }

                centerY = topMargin + availableHeight / 2;
            }
            else
            {
                // Original 180-degree semicircular gauge.

                int radiusFromWidth = availableWidth / 2;
                int radiusFromHeight = availableHeight;

                outerRadius = radiusFromWidth;

                if (outerRadius > radiusFromHeight)
                {
                    outerRadius = radiusFromHeight;
                }

                centerY = height - bottomMargin;
            }

            if (outerRadius < MinimumRadius)
            {
                return;
            }

            int innerRadius = outerRadius - _arcThickness;

            if (innerRadius < 1)
            {
                innerRadius = 1;
            }

            // ------------------------------------------------------------
            // Segmented needle gauge
            // ------------------------------------------------------------

            if (Style == RadialGaugeStyle.SegmentedNeedle)
            {
                DrawSegmentedNeedle(
                    dc,
                    centerX,
                    centerY,
                    outerRadius,
                    innerRadius);

                DrawTitle(dc, width);
                DrawValue(dc, centerX, centerY, innerRadius);

                return;
            }

            // ------------------------------------------------------------
            // Standard progress gauge
            // ------------------------------------------------------------

            DrawArcSegment(
                dc,
                centerX,
                centerY,
                outerRadius,
                innerRadius,
                Math.PI,
                0,
                _trackColor);

            double fraction =
                (_value - _minimum) /
                (_maximum - _minimum);

            if (fraction < 0)
            {
                fraction = 0;
            }

            if (fraction > 1)
            {
                fraction = 1;
            }

            if (fraction > 0)
            {
                DrawArcSegment(
                    dc,
                    centerX,
                    centerY,
                    outerRadius,
                    innerRadius,
                    Math.PI,
                    Math.PI * (1.0 - fraction),
                    _progressColor);
            }

            // ------------------------------------------------------------
            // Outlines and ticks
            // ------------------------------------------------------------

            DrawArcOutline(
                dc,
                centerX,
                centerY,
                outerRadius);

            DrawArcOutline(
                dc,
                centerX,
                centerY,
                innerRadius);

            DrawTicks(
                dc,
                centerX,
                centerY,
                outerRadius);

            // ------------------------------------------------------------
            // Text
            // ------------------------------------------------------------

            DrawTitle(dc, width);
            DrawValue(dc, centerX, centerY, innerRadius);
        }


        // ------------------------------------------------------------
        // Track polygon caching
        // ------------------------------------------------------------

        private int[] GetTrackPolygon(
            int centerX,
            int centerY,
            int outerRadius,
            int innerRadius)
        {
            if (_trackPoints == null ||
                _cachedCenterX != centerX ||
                _cachedCenterY != centerY ||
                _cachedOuterRadius != outerRadius ||
                _cachedInnerRadius != innerRadius)
            {
                _trackPoints = CreateArcPolygon(
                    centerX,
                    centerY,
                    outerRadius,
                    innerRadius,
                    Math.PI,
                    0,
                    DefaultSegments);

                _cachedCenterX = centerX;
                _cachedCenterY = centerY;
                _cachedOuterRadius = outerRadius;
                _cachedInnerRadius = innerRadius;
            }

            return _trackPoints;
        }

        // ------------------------------------------------------------
        // Arc polygon generation
        // ------------------------------------------------------------

        private static int[] CreateArcPolygon(
            int centerX,
            int centerY,
            int outerRadius,
            int innerRadius,
            double startAngle,
            double endAngle,
            int segments)
        {
            int pointCount = (segments + 1) * 2;

            int[] points = new int[pointCount * 2];

            int index = 0;

            for (int i = 0; i <= segments; i++)
            {
                double angle =
                    startAngle +
                    (endAngle - startAngle) *
                    i / segments;

                points[index++] =
                    centerX +
                    (int)(Math.Cos(angle) * outerRadius);

                points[index++] =
                    centerY -
                    (int)(Math.Sin(angle) * outerRadius);
            }

            for (int i = segments; i >= 0; i--)
            {
                double angle =
                    startAngle +
                    (endAngle - startAngle) *
                    i / segments;

                points[index++] =
                    centerX +
                    (int)(Math.Cos(angle) * innerRadius);

                points[index++] =
                    centerY -
                    (int)(Math.Sin(angle) * innerRadius);
            }

            return points;
        }

        // ------------------------------------------------------------
        // Arc outlines
        // ------------------------------------------------------------

        private void DrawArcOutline(
            DrawingContext dc,
            int centerX,
            int centerY,
            int radius)
        {
            double previousX = centerX - radius;
            double previousY = centerY;

            for (int i = 1; i <= DefaultSegments; i++)
            {
                double angle =
                    Math.PI -
                    Math.PI * i / DefaultSegments;

                double x =
                    centerX + Math.Cos(angle) * radius;

                double y =
                    centerY - Math.Sin(angle) * radius;

                dc.DrawLine(
                    new Pen(_scaleColor, 1),
                    (int)previousX,
                    (int)previousY,
                    (int)x,
                    (int)y);

                previousX = x;
                previousY = y;
            }
        }

        // ------------------------------------------------------------
        // Tick marks and labels
        // ------------------------------------------------------------

        private void DrawTicks(
            DrawingContext dc,
            int centerX,
            int centerY,
            int radius)
        {
            for (int i = 0; i <= _tickCount; i++)
            {
                double fraction =
                    (double)i / _tickCount;

                double angle =
                    Math.PI * (1.0 - fraction);

                int x1 =
                    centerX +
                    (int)(Math.Cos(angle) * (radius + 2));

                int y1 =
                    centerY -
                    (int)(Math.Sin(angle) * (radius + 2));

                int x2 =
                    centerX +
                    (int)(Math.Cos(angle) * (radius + 10));

                int y2 =
                    centerY -
                    (int)(Math.Sin(angle) * (radius + 10));

                dc.DrawLine(
                    new Pen(_scaleColor, 1),
                    x1,
                    y1,
                    x2,
                    y2);

                if (ShowTickLabels &&
                    Fonts != null &&
                    Fonts.AxisValues != null)
                {
                    double value =
                        _minimum +
                        (_maximum - _minimum) * fraction;

                    string label = FormatValue(value);

                    int labelWidth =
                        TextHelper.GetTextWidth(
                            Fonts.AxisValues,
                            label);

                    int labelHeight =
                        TextHelper.GetTextHeight(
                            Fonts.AxisValues);

                    int labelRadius = radius + 25;

                    int textX =
                        centerX +
                        (int)(Math.Cos(angle) * labelRadius) -
                        labelWidth / 2;

                    int textY =
                        centerY -
                        (int)(Math.Sin(angle) * labelRadius) -
                        labelHeight / 2;

                    dc.DrawText(
                        label,
                        Fonts.AxisValues,
                        _scaleColor,
                        textX,
                        textY);
                }
            }
        }

        // ------------------------------------------------------------
        // Title
        // ------------------------------------------------------------

        private void DrawTitle(
            DrawingContext dc,
            int width)
        {
            if (!ShowTitle ||
                Title == null ||
                Title.Length == 0 ||
                Fonts == null ||
                Fonts.Title == null)
            {
                return;
            }

            int textWidth =
                TextHelper.GetTextWidth(Fonts.Title, Title);

            int x = (width - textWidth) / 2;

            dc.DrawText(
                Title,
                Fonts.Title,
                _titleColor,
                x,
                4);
        }

        // ------------------------------------------------------------
        // Centre value
        // ------------------------------------------------------------

        private void DrawValue(
            DrawingContext dc,
            int centerX,
            int centerY,
            int innerRadius)
        {
            if (!ShowValue ||
                Fonts == null ||
                Fonts.Title == null)
            {
                return;
            }

            string text = FormatValue(_value);

            int textWidth =
                TextHelper.GetTextWidth(Fonts.Title, text);

            int textHeight =
                TextHelper.GetTextHeight(Fonts.Title);

            int textX = centerX - textWidth / 2;

            int textY =
                centerY -
                innerRadius / 2 -
                textHeight / 2;

            dc.DrawText(
                text,
                Fonts.Title,
                _valueColor,
                textX,
                textY);
        }

        // ------------------------------------------------------------
        // Value formatting
        // ------------------------------------------------------------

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
        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) &&
                   !double.IsInfinity(value);
        }

        private void DrawArcFill(
    DrawingContext dc,
    int centerX,
    int centerY,
    int outerRadius,
    int innerRadius,
    double startAngle,
    double endAngle,
    Color color)
        {
            int middleRadius = (outerRadius + innerRadius) / 2;
            int thickness = outerRadius - innerRadius;

            Pen pen = new Pen(color, (ushort)thickness);

            double previousX = centerX +
                Math.Cos(startAngle) * middleRadius;

            double previousY = centerY -
                Math.Sin(startAngle) * middleRadius;

            for (int i = 1; i <= DefaultSegments; i++)
            {
                double angle = startAngle +
                    (endAngle - startAngle) * i / DefaultSegments;

                double x = centerX + Math.Cos(angle) * middleRadius;
                double y = centerY - Math.Sin(angle) * middleRadius;

                dc.DrawLine(
                    pen,
                    (int)previousX,
                    (int)previousY,
                    (int)x,
                    (int)y);

                previousX = x;
                previousY = y;
            }
        }

        private void DrawSegmentedNeedle(
    DrawingContext dc,
    int centerX,
    int centerY,
    int outerRadius,
    int innerRadius)
        {
            if (Zones == null || Zones.Length == 0)
            {
                return;
            }

            double range = Maximum - Minimum;

            for (int i = 0; i < Zones.Length; i++)
            {
                GaugeZone zone = Zones[i];

                double startFraction =
                    (zone.Minimum - Minimum) / range;

                double endFraction =
                    (zone.Maximum - Minimum) / range;

                double start =
                    StartAngle - SweepAngle * startFraction;

                double end =
                    StartAngle - SweepAngle * endFraction;

                DrawArcFillDegrees(
                    dc,
                    centerX,
                    centerY,
                    outerRadius,
                    innerRadius,
                    start,
                    end,
                    zone.Color);

                DrawZoneLabel(
                    dc,
                    zone,
                    centerX,
                    centerY,
                    innerRadius,
                    (start + end) / 2);
            }

            double valueFraction =
                (_value - Minimum) / range;

            if (valueFraction < 0)
            {
                valueFraction = 0;
            }

            if (valueFraction > 1)
            {
                valueFraction = 1;
            }

            double needleAngle =
                StartAngle - SweepAngle * valueFraction;

            double radians =
                needleAngle * Math.PI / 180.0;

            int needleRadius =
                (outerRadius + innerRadius) / 2;

            int needleX =
                centerX +
                (int)(Math.Cos(radians) * needleRadius);

            int needleY =
                centerY -
                (int)(Math.Sin(radians) * needleRadius);

            dc.DrawLine(
                new Pen(NeedleColor, (ushort)NeedleThickness),
                centerX,
                centerY,
                needleX,
                needleY);
        }

        private void DrawArcFillDegrees(
            DrawingContext dc,
            int centerX,
            int centerY,
            int outerRadius,
            int innerRadius,
            double startDegrees,
            double endDegrees,
            Color color)
        {
            DrawArcSegment(
                dc,
                centerX,
                centerY,
                outerRadius,
                innerRadius,
                startDegrees * Math.PI / 180.0,
                endDegrees * Math.PI / 180.0,
                color);
        }

        private void DrawZoneLabel(
    DrawingContext dc,
    GaugeZone zone,
    int centerX,
    int centerY,
    int innerRadius,
    double angleDegrees)
        {
            if (zone.Label == null ||
                zone.Label.Length == 0 ||
                Fonts == null ||
                Fonts.AxisValues == null)
            {
                return;
            }

            double radians =
                angleDegrees * Math.PI / 180.0;

            int labelRadius = innerRadius + _arcThickness / 2;

            int x =
                centerX +
                (int)(Math.Cos(radians) * labelRadius);

            int y =
                centerY -
                (int)(Math.Sin(radians) * labelRadius);

            int textWidth =
                TextHelper.GetTextWidth(
                    Fonts.AxisValues,
                    zone.Label);

            int textHeight =
                TextHelper.GetTextHeight(Fonts.AxisValues);

            dc.DrawText(
                zone.Label,
                Fonts.AxisValues,
                Color.DarkGray,
                x - textWidth / 2,
                y - textHeight / 2);
        }

        private void DrawArcSegment(
            DrawingContext dc,
            int centerX,
            int centerY,
            int outerRadius,
            int innerRadius,
            double startAngle,
            double endAngle,
            Color color)
        {

            double sweep = Math.Abs(startAngle - endAngle);

            if (sweep <= 0)
            {
                return;
            }

            // Approximately one vertex per 3 degrees.
            int segments = (int)(sweep * 180.0 / Math.PI / 3.0);

            if (segments < 2)
            {
                segments = 2;
            }

            int[] points = CreateArcPolygon(
                centerX,
                centerY,
                outerRadius,
                innerRadius,
                startAngle,
                endAngle,
                segments);
            
            dc.DrawPolygon(
                new SolidColorBrush(color),
                null,
                points);
        }

    }
}