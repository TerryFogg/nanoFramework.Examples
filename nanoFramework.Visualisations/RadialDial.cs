using System;
using System.Drawing;

using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Input;

namespace nanoFramework.Visualisations
{
    public class RadialDial : Visualisation
    {

        private RadialDialStyle _style =
            RadialDialStyle.BrushedAluminium;
        public bool ShowTickLabels { get; set; }
        private const double StartAngle = 225;
        private const double SweepAngle = 270;

        private double _minimum = 0;
        private double _maximum = 100;
        private double _value = 50;
        private double _step = 1;

        private Color _backgroundColor = Color.White;
        private Color _knobColor = Color.DarkGray;
        private Color _indicatorColor = Color.White;
        private Color _scaleColor = Color.Gray;
        private Color _textColor = Color.Black;

        private bool _dragging;

        public event EventHandler ValueChanged;

        public GraphFonts Fonts { get; set; }

        public bool ShowValue { get; set; }
        public bool ShowScale { get; set; }

        public RadialDial()
        {
            Fonts = new GraphFonts();
            ShowValue = true;
            ShowScale = true;
            ShowTickLabels = false;
        }

        public RadialDialStyle Style
        {
            get { return _style; }
            set
            {
                if (_style == value)
                {
                    return;
                }

                _style = value;
                Refresh();
            }
        }

        // ------------------------------------------------------------
        // Properties
        // ------------------------------------------------------------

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
                SetValue(_value);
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
                SetValue(_value);
                Refresh();
            }
        }

        public double Value
        {
            get { return _value; }
            set { SetValue(value); }
        }

        public double Step
        {
            get { return _step; }
            set
            {
                if (value < 0 ||
                    double.IsNaN(value) ||
                    double.IsInfinity(value))
                {
                    throw new ArgumentOutOfRangeException("Step");
                }

                _step = value;
                SetValue(_value);
            }
        }

        public Color BackgroundColor
        {
            get { return _backgroundColor; }
            set { _backgroundColor = value; Refresh(); }
        }

        public Color KnobColor
        {
            get { return _knobColor; }
            set { _knobColor = value; Refresh(); }
        }

        public Color IndicatorColor
        {
            get { return _indicatorColor; }
            set { _indicatorColor = value; Refresh(); }
        }

        public Color ScaleColor
        {
            get { return _scaleColor; }
            set { _scaleColor = value; Refresh(); }
        }

        public Color TextColor
        {
            get { return _textColor; }
            set { _textColor = value; Refresh(); }
        }

        // ------------------------------------------------------------
        // Value handling
        // ------------------------------------------------------------

        private void SetValue(double value)
        {
            if (double.IsNaN(value) ||
                double.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException("Value");
            }

            if (value < _minimum)
            {
                value = _minimum;
            }

            if (value > _maximum)
            {
                value = _maximum;
            }

            if (_step > 0)
            {
                double steps =
                    (value - _minimum) / _step;

                value = _minimum +
                    (int)(steps + 0.5) * _step;

                if (value > _maximum)
                {
                    value = _maximum;
                }
            }

            if (_value == value)
            {
                return;
            }

            _value = value;
            Refresh();

            if (ValueChanged != null)
            {
                ValueChanged(this, EventArgs.Empty);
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

            dc.DrawRectangle(
                new SolidColorBrush(_backgroundColor),
                null, 0, 0, width, height);

            int cx = width / 2;
            int cy = height / 2;

            if (ShowValue)
            {
                cy -= 12;
            }

            int radius = width / 2;

            if (radius > height / 2 - 20)
            {
                radius = height / 2 - 20;
            }

            if (radius < 20)
            {
                return;
            }

            int knobRadius = radius - 16;

            // Knob body.
            if (_style == RadialDialStyle.Fluted)
            {
                DrawFlutedKnob(dc, cx, cy, knobRadius);
            }
            else
            {
                DrawBrushedKnob(dc, cx, cy, knobRadius);
            }

            // Position indicator.
            double fraction = ScaleHelper.Fraction(
                _value, _minimum, _maximum);

            double degrees =
                StartAngle - SweepAngle * fraction;

            double angle = degrees * Math.PI / 180.0;

            if (_style != RadialDialStyle.Fluted)
            {
                // ------------------------------------------------------------
                // Short engraved index mark near the knob's outer edge.
                // ------------------------------------------------------------

                int innerRadius = knobRadius - 15;
                int outerRadius = knobRadius - 4;

                int x1 = cx +
                    (int)(Math.Cos(angle) * innerRadius);

                int y1 = cy -
                    (int)(Math.Sin(angle) * innerRadius);

                int x2 = cx +
                    (int)(Math.Cos(angle) * outerRadius);

                int y2 = cy -
                    (int)(Math.Sin(angle) * outerRadius);

                // Dark engraved mark.
                dc.DrawLine(
                    new Pen(Color.FromArgb(55, 60, 65), 3),
                    x1, y1, x2, y2);

            }

            if (ShowScale)
            {
                DrawScale(dc, cx, cy, radius);
            }

            if (ShowValue)
            {
                DrawValue(dc, width, height);
            }
        }


        private void DrawBrushedKnob(
            DrawingContext dc,
            int cx,
            int cy,
            int radius)
        {
            if (radius < 12)
            {
                return;
            }

            Color faceColor;
            Color rimColor;
            Color centerColor;

            Color shade1;
            Color shade2;
            Color shade3;
            Color shade4;

            // ------------------------------------------------------------
            // Select colour palette.
            // ------------------------------------------------------------

            switch (_style)
            {
                case RadialDialStyle.Orange:
                    faceColor = Color.FromArgb(225, 135, 55);
                    rimColor = Color.FromArgb(125, 65, 25);
                    centerColor = Color.FromArgb(245, 175, 95);

                    shade1 = Color.FromArgb(235, 150, 70);
                    shade2 = Color.FromArgb(205, 115, 40);
                    shade3 = Color.FromArgb(245, 170, 90);
                    shade4 = Color.FromArgb(190, 100, 35);
                    break;

                case RadialDialStyle.White:
                    faceColor = Color.FromArgb(225, 227, 230);
                    rimColor = Color.FromArgb(135, 140, 145);
                    centerColor = Color.FromArgb(245, 245, 245);

                    shade1 = Color.FromArgb(235, 237, 240);
                    shade2 = Color.FromArgb(205, 208, 212);
                    shade3 = Color.FromArgb(245, 245, 245);
                    shade4 = Color.FromArgb(195, 200, 205);
                    break;

                case RadialDialStyle.Blue:
                    faceColor = Color.FromArgb(75, 135, 195);
                    rimColor = Color.FromArgb(35, 65, 105);
                    centerColor = Color.FromArgb(125, 175, 220);

                    shade1 = Color.FromArgb(95, 150, 205);
                    shade2 = Color.FromArgb(60, 115, 175);
                    shade3 = Color.FromArgb(115, 170, 220);
                    shade4 = Color.FromArgb(50, 100, 160);
                    break;

                default:
                    faceColor = Color.FromArgb(195, 198, 202);
                    rimColor = Color.FromArgb(100, 105, 110);
                    centerColor = Color.FromArgb(220, 222, 225);

                    shade1 = Color.FromArgb(202, 205, 208);
                    shade2 = Color.FromArgb(187, 190, 194);
                    shade3 = Color.FromArgb(212, 215, 218);
                    shade4 = Color.FromArgb(180, 184, 188);
                    break;
            }

            // ------------------------------------------------------------
            // Calculate rotation from current value.
            // ------------------------------------------------------------

            double fraction = ScaleHelper.Fraction(
                _value, _minimum, _maximum);

            double rotation =
                -SweepAngle * fraction * Math.PI / 180.0;

            // ------------------------------------------------------------
            // Stationary shadow.
            // ------------------------------------------------------------

            dc.DrawEllipse(
                new SolidColorBrush(
                    Color.FromArgb(185, 185, 185)),
                null,
                cx + 2,
                cy + 3,
                radius,
                radius);

            // ------------------------------------------------------------
            // Main knob face.
            // ------------------------------------------------------------

            dc.DrawEllipse(
                new SolidColorBrush(faceColor),
                null,
                cx,
                cy,
                radius - 1,
                radius - 1);

            // ------------------------------------------------------------
            // Rotating irregular brushed pattern.
            // ------------------------------------------------------------

            const int sectors = 24;

            int[] offsets =
            {
        -3,  2, -1,  4, -2,  1,
         3, -4,  2, -1,  4, -3,
         1, -2,  3, -1,  2, -4,
         4, -2,  1, -3,  2, -1
    };

            Pen[] pens =
            {
        new Pen(shade1, 1),
        new Pen(shade2, 1),
        new Pen(shade3, 1),
        new Pen(shade4, 1)
    };

            for (int i = 0; i < sectors; i++)
            {
                double degrees =
                    i * 15.0 + offsets[i];

                double angle =
                    degrees * Math.PI / 180.0 + rotation;

                double cos = Math.Cos(angle);
                double sin = Math.Sin(angle);

                int x1 = cx + (int)(cos * 4);
                int y1 = cy + (int)(sin * 4);

                int x2 = cx +
                    (int)(cos * (radius - 3));

                int y2 = cy +
                    (int)(sin * (radius - 3));

                dc.DrawLine(
                    pens[i % pens.Length],
                    x1, y1, x2, y2);
            }

            // ------------------------------------------------------------
            // Thin outer rim.
            // ------------------------------------------------------------

            dc.DrawEllipse(
                null,
                new Pen(rimColor, 1),
                cx,
                cy,
                radius - 1,
                radius - 1);

            // ------------------------------------------------------------
            // Small centre highlight.
            // ------------------------------------------------------------

            dc.DrawEllipse(
                new SolidColorBrush(centerColor),
                null,
                cx,
                cy,
                3,
                3);
        }

        private void DrawFlutedKnob(
            DrawingContext dc,
            int cx,
            int cy,
            int radius)
        {
            if (radius < 20)
            {
                return;
            }

            // Calculate rotation.
            double fraction = ScaleHelper.Fraction(
                _value, _minimum, _maximum);

            double rotation =
                -SweepAngle * fraction * Math.PI / 180.0;

            // Dimensions.
            int bodyRadius = radius * 90 / 100;
            int insertRadius = radius * 65 / 100;
            int fluteRadius = radius * 10 / 100;

            if (fluteRadius < 3)
            {
                fluteRadius = 3;
            }

            // --------------------------------------------------------
            // Stationary mounting flange.
            // --------------------------------------------------------

            dc.DrawEllipse(
                new SolidColorBrush(
                    Color.FromArgb(45, 45, 48)),
                null,
                cx + 2,
                cy + 3,
                radius,
                radius);

            dc.DrawEllipse(
                new SolidColorBrush(
                    Color.FromArgb(65, 65, 68)),
                null,
                cx,
                cy,
                radius - 2,
                radius - 2);

            // --------------------------------------------------------
            // Rotating knob body.
            // --------------------------------------------------------

            dc.DrawEllipse(
                new SolidColorBrush(
                    Color.FromArgb(38, 38, 40)),
                null,
                cx,
                cy,
                bodyRadius,
                bodyRadius);

            // --------------------------------------------------------
            // Eight rotating finger grips.
            // One grip contains the position indicator.
            // --------------------------------------------------------

            const int fluteCount = 8;

            // Align the indicator flute with the dial scale.
            double indicatorAngle =
                (StartAngle - SweepAngle * fraction) *
                Math.PI / 180.0;

            for (int i = 0; i < fluteCount; i++)
            {
                double angle =
                    indicatorAngle +
                    i * 2.0 * Math.PI / fluteCount;

                double cos = Math.Cos(angle);
                double sin = -Math.Sin(angle);

                int fx = cx +
                    (int)(cos * bodyRadius);

                int fy = cy +
                    (int)(sin * bodyRadius);

                // Dark circular flute.
                dc.DrawEllipse(
                    new SolidColorBrush(
                        Color.FromArgb(18, 18, 20)),
                    null,
                    fx,
                    fy,
                    fluteRadius,
                    fluteRadius);

                // Subtle inner edge.
                int hx = fx - (int)(cos * 2);
                int hy = fy - (int)(sin * 2);

                dc.DrawEllipse(
                    null,
                    new Pen(Color.FromArgb(75, 75, 78), 1),
                    hx,
                    hy,
                    fluteRadius - 1,
                    fluteRadius - 1);

                // ----------------------------------------------------
                // Indicator flute.
                // ----------------------------------------------------

                if (i == 0)
                {
                    // White outer ring.
                    int whiteRadius = fluteRadius - 1;

                    dc.DrawEllipse(
                        new SolidColorBrush(Color.White),
                        null,
                        fx,
                        fy,
                        whiteRadius,
                        whiteRadius);

                    // Black centre creates a thick white ring.
                    int blackRadius = whiteRadius / 2;

                    if (blackRadius < 2)
                    {
                        blackRadius = 2;
                    }

                    dc.DrawEllipse(
                        new SolidColorBrush(Color.Black),
                        null,
                        fx,
                        fy,
                        blackRadius,
                        blackRadius);
                }
            }

            // --------------------------------------------------------
            // Metallic insert.
            // --------------------------------------------------------

            dc.DrawEllipse(
                new SolidColorBrush(
                    Color.FromArgb(195, 198, 202)),
                new Pen(
                    Color.FromArgb(100, 105, 110), 2),
                cx,
                cy,
                insertRadius,
                insertRadius);

            // --------------------------------------------------------
            // Rotating brushed-aluminium pattern.
            // --------------------------------------------------------

            const int sectors = 24;

            int[] offsets =
            {
        -3,  2, -1,  4, -2,  1,
         3, -4,  2, -1,  4, -3,
         1, -2,  3, -1,  2, -4,
         4, -2,  1, -3,  2, -1
    };

            Pen[] pens =
            {
        new Pen(Color.FromArgb(202, 205, 208), 1),
        new Pen(Color.FromArgb(187, 190, 194), 1),
        new Pen(Color.FromArgb(212, 215, 218), 1),
        new Pen(Color.FromArgb(180, 184, 188), 1)
    };

            for (int i = 0; i < sectors; i++)
            {
                double degrees =
                    i * 15.0 + offsets[i];

                double angle =
                    degrees * Math.PI / 180.0 + rotation;

                double cos = Math.Cos(angle);
                double sin = Math.Sin(angle);

                int x1 = cx + (int)(cos * 4);
                int y1 = cy + (int)(sin * 4);

                int x2 = cx +
                    (int)(cos * (insertRadius - 3));

                int y2 = cy +
                    (int)(sin * (insertRadius - 3));

                dc.DrawLine(
                    pens[i % pens.Length],
                    x1, y1, x2, y2);
            }

            // --------------------------------------------------------
            // Metallic insert rim.
            // --------------------------------------------------------

            dc.DrawEllipse(
                null,
                new Pen(
                    Color.FromArgb(90, 95, 100), 2),
                cx,
                cy,
                insertRadius,
                insertRadius);


            
        }

        // ------------------------------------------------------------
        // Scale
        // ------------------------------------------------------------

        private void DrawScale(
            DrawingContext dc,
            int cx,
            int cy,
            int radius)
        {
            const int minorPerMajor = 5;

            double scaleMin;
            double scaleMax;
            double majorInterval;

            ScaleHelper.NiceRange(
                _minimum,
                _maximum,
                5,
                out scaleMin,
                out scaleMax,
                out majorInterval);

            if (majorInterval <= 0)
            {
                return;
            }

            double minorInterval =
                majorInterval / minorPerMajor;

            Pen majorPen = new Pen(_scaleColor, 2);
            Pen minorPen = new Pen(_scaleColor, 1);

            // ------------------------------------------------------------
            // Minor tick marks
            // ------------------------------------------------------------

            int minorCount = (int)(
                (scaleMax - scaleMin) / minorInterval + 0.5);

            for (int i = 0; i <= minorCount; i++)
            {
                double value =
                    scaleMin + i * minorInterval;

                if (value < _minimum || value > _maximum)
                {
                    continue;
                }

                double fraction = ScaleHelper.Fraction(
                    value, _minimum, _maximum);

                double degrees =
                    StartAngle - SweepAngle * fraction;

                double angle =
                    degrees * Math.PI / 180.0;

                int inner = radius - 7;
                int outer = radius;

                int x1 = cx +
                    (int)(Math.Cos(angle) * inner);

                int y1 = cy -
                    (int)(Math.Sin(angle) * inner);

                int x2 = cx +
                    (int)(Math.Cos(angle) * outer);

                int y2 = cy -
                    (int)(Math.Sin(angle) * outer);

                dc.DrawLine(
                    minorPen,
                    x1, y1, x2, y2);
            }

            // ------------------------------------------------------------
            // Major tick marks and labels
            // ------------------------------------------------------------

            int majorCount = (int)(
                (scaleMax - scaleMin) / majorInterval + 0.5);

            for (int i = 0; i <= majorCount; i++)
            {
                double value =
                    scaleMin + i * majorInterval;

                if (value < _minimum || value > _maximum)
                {
                    continue;
                }

                double fraction = ScaleHelper.Fraction(
                    value, _minimum, _maximum);

                double degrees =
                    StartAngle - SweepAngle * fraction;

                double angle =
                    degrees * Math.PI / 180.0;

                int inner = radius - 12;
                int outer = radius;

                int x1 = cx +
                    (int)(Math.Cos(angle) * inner);

                int y1 = cy -
                    (int)(Math.Sin(angle) * inner);

                int x2 = cx +
                    (int)(Math.Cos(angle) * outer);

                int y2 = cy -
                    (int)(Math.Sin(angle) * outer);

                dc.DrawLine(
                    majorPen,
                    x1, y1, x2, y2);

                // --------------------------------------------------------
                // Optional major tick label
                // --------------------------------------------------------

                if (ShowTickLabels &&
                    Fonts != null &&
                    Fonts.AxisValues != null)
                {
                    string text = value.ToString("F0");

                    int textWidth =
                        TextHelper.GetTextWidth(
                            Fonts.AxisValues, text);

                    int textHeight =
                        TextHelper.GetTextHeight(
                            Fonts.AxisValues);

                    int labelRadius = radius + 18;

                    int lx = cx +
                        (int)(Math.Cos(angle) * labelRadius);

                    int ly = cy -
                        (int)(Math.Sin(angle) * labelRadius);

                    dc.DrawText(
                        text,
                        Fonts.AxisValues,
                        _scaleColor,
                        lx - textWidth / 2,
                        ly - textHeight / 2);
                }
            }
        }

        // ------------------------------------------------------------
        // Value display
        // ------------------------------------------------------------

        private void DrawValue(
            DrawingContext dc,
            int width,
            int height)
        {
            if (Fonts == null ||
                Fonts.AxisValues == null)
            {
                return;
            }

            string text = _value.ToString("F1");

            int textWidth =
                TextHelper.GetTextWidth(
                    Fonts.AxisValues, text);

            int textHeight =
                TextHelper.GetTextHeight(
                    Fonts.AxisValues);

            dc.DrawText(
                text,
                Fonts.AxisValues,
                _textColor,
                (width - textWidth) / 2,
                height - textHeight - 4);
        }

        // ------------------------------------------------------------
        // Touch handling
        // ------------------------------------------------------------

        protected override void OnTouchDown(TouchEventArgs e)
        {
            base.OnTouchDown(e);

            _dragging = true;
            UpdateFromTouch(e);
        }

        protected override void OnTouchMove(TouchEventArgs e)
        {
            base.OnTouchMove(e);

            if (!_dragging)
            {
                return;
            }

            UpdateFromTouch(e);
        }

        protected override void OnTouchUp(TouchEventArgs e)
        {
            base.OnTouchUp(e);
            _dragging = false;
        }

        private void UpdateFromTouch(TouchEventArgs e)
        {
            TouchInput[] touches = e.Touches;

            if (touches == null || touches.Length == 0)
            {
                return;
            }

            int x = touches[0].X;
            int y = touches[0].Y;

            PointToClient(ref x, ref y);

            int cx = ActualWidth / 2;
            int cy = ActualHeight / 2;

            if (ShowValue)
            {
                cy -= 12;
            }

            double dx = x - cx;
            double dy = cy - y;

            // Ignore touches near the centre.
            if (dx * dx + dy * dy < 100)
            {
                return;
            }

            double degrees =
                Math.Atan2(dy, dx) * 180.0 / Math.PI;

            // Convert to the 225 to -45 degree sweep.
            if (degrees < -45)
            {
                degrees += 360;
            }

            // Ignore the unused 90-degree sector.
            if (degrees > StartAngle)
            {
                return;
            }

            double fraction =
                (StartAngle - degrees) / SweepAngle;

            SetValue(
                _minimum +
                fraction * (_maximum - _minimum));
        }
    }
}