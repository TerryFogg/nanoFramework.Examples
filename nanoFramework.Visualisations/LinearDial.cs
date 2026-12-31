using System;
using System.Drawing;

using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Input;

namespace nanoFramework.Visualisations
{
    public class LinearDial : Visualisation
    {
        private double _minimum = 0;
        private double _maximum = 100;
        private double _value = 50;
        private double _step = 1;

        private LinearDialStyle _style = LinearDialStyle.Classic;
        private LinearDialOrientation _orientation =
            LinearDialOrientation.Horizontal;

        private Color _backgroundColor = Color.White;
        private Color _trackColor = Color.LightGray;
        private Color _progressColor = Color.DodgerBlue;
        private Color _thumbColor = Color.DarkGray;
        private Color _textColor = Color.Black;

        private bool _dragging;

        private const int ThumbSize = 24;
        private const int TrackThickness = 8;
        private const int Margin = 20;

        public event EventHandler ValueChanged;

        public GraphFonts Fonts { get; set; }

        public bool ShowValue { get; set; }

        public LinearDialStyle Style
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

        public bool ShowScale { get; set; } = true;

        private Color _scaleColor = Color.DarkGray;

        public Color ScaleColor
        {
            get { return _scaleColor; }
            set
            {
                _scaleColor = value;
                Refresh();
            }
        }


        public LinearDial()
        {
            Fonts = new GraphFonts();
            ShowValue = true;
        }

        // ------------------------------------------------------------
        // Properties
        // ------------------------------------------------------------

        public LinearDialOrientation Orientation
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
                SetValue(_value);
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

        public Color TrackColor
        {
            get { return _trackColor; }
            set { _trackColor = value; Refresh(); }
        }

        public Color ProgressColor
        {
            get { return _progressColor; }
            set { _progressColor = value; Refresh(); }
        }

        public Color ThumbColor
        {
            get { return _thumbColor; }
            set { _thumbColor = value; Refresh(); }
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

                int roundedSteps =
                    (int)(steps + 0.5);

                value = _minimum + roundedSteps * _step;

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
                null,
                0, 0, width, height);

            switch (_style)
            {
                case LinearDialStyle.Classic:
                    DrawClassic(dc, width, height);
                    break;

                case LinearDialStyle.Instrument:
                    DrawInstrument(dc, width, height);
                    break;

                default:
                    DrawClassic(dc, width, height);
                    break;
            }

            // Draw the current value after the slider.
            if (ShowValue)
            {
                DrawValue(dc, width, height);
            }
        }


        private void DrawClassic(
    DrawingContext dc,
    int width,
    int height)
        {
            if (_orientation == LinearDialOrientation.Horizontal)
            {
                DrawHorizontal(dc, width, height);
            }
            else
            {
                DrawVertical(dc, width, height);
            }
        }

        private void DrawInstrument(
    DrawingContext dc,
    int width,
    int height)
        {
            DrawClassic(dc, width, height);

            if (!ShowScale)
            {
                return;
            }

            if (_orientation == LinearDialOrientation.Horizontal)
            {
                DrawHorizontalScale(dc, width, height);
            }
            else
            {
                DrawVerticalScale(dc, width, height);
            }
        }

        private void DrawHorizontalScale(
            DrawingContext dc,
            int width,
            int height)
        {
            if (!ShowScale)
            {
                return;
            }

            int left = Margin;
            int right = width - Margin;

            int cy = height / 2;

            if (ShowValue)
            {
                cy -= 12;
            }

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

            double minorInterval = majorInterval / 5.0;

            Pen majorPen = new Pen(_scaleColor, 2);
            Pen minorPen = new Pen(_scaleColor, 1);

            int tickY = cy + ThumbSize / 2 + 4;

            int minorCount = (int)(
                (scaleMax - scaleMin) / minorInterval + 0.5);

            for (int i = 0; i <= minorCount; i++)
            {
                double value = scaleMin + i * minorInterval;

                if (value < _minimum || value > _maximum)
                {
                    continue;
                }

                int x = ScaleHelper.HorizontalPosition(
                    value,
                    _minimum,
                    _maximum,
                    left,
                    right - left);

                dc.DrawLine(
                    minorPen,
                    x, tickY,
                    x, tickY + 6);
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

                int x = ScaleHelper.HorizontalPosition(
                    value,
                    _minimum,
                    _maximum,
                    left,
                    right - left);

                dc.DrawLine(
                    majorPen,
                    x, tickY,
                    x, tickY + 12);
            }
        }


        private void DrawVerticalScale(
            DrawingContext dc,
            int width,
            int height)
        {
            if (!ShowScale)
            {
                return;
            }

            int top = Margin;
            int bottom = height - Margin;

            if (ShowValue)
            {
                bottom -= 24;
            }

            int cx = width / 2;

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

            double minorInterval = majorInterval / 5.0;

            Pen majorPen = new Pen(_scaleColor, 2);
            Pen minorPen = new Pen(_scaleColor, 1);

            int tickX = cx + ThumbSize / 2 + 4;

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
                    value,
                    _minimum,
                    _maximum,
                    top,
                    bottom - top);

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
                    value,
                    _minimum,
                    _maximum,
                    top,
                    bottom - top);

                dc.DrawLine(
                    majorPen,
                    tickX, y,
                    tickX + 12, y);
            }
        }


        private void DrawHorizontal(
            DrawingContext dc,
            int width,
            int height)
        {
            int left = Margin;
            int right = width - Margin;
            int cy = height / 2;

            if (ShowValue)
            {
                cy -= 12;
            }

            if (right <= left)
            {
                return;
            }

            int length = right - left;

            double fraction = Fraction();

            int thumbX = left +
                (int)(length * fraction + 0.5);

            // Track.
            dc.DrawRectangle(
                new SolidColorBrush(_trackColor),
                null,
                left,
                cy - TrackThickness / 2,
                length,
                TrackThickness);

            // Filled portion.
            if (thumbX > left)
            {
                dc.DrawRectangle(
                    new SolidColorBrush(_progressColor),
                    null,
                    left,
                    cy - TrackThickness / 2,
                    thumbX - left,
                    TrackThickness);
            }

            // Thumb.
            dc.DrawRectangle(
                new SolidColorBrush(_thumbColor),
                new Pen(Color.Black, 1),
                thumbX - ThumbSize / 2,
                cy - ThumbSize / 2,
                ThumbSize,
                ThumbSize);
        }

        private void DrawVertical(
            DrawingContext dc,
            int width,
            int height)
        {
            int top = Margin;
            int bottom = height - Margin;
            int cx = width / 2;

            if (ShowValue)
            {
                bottom -= 24;
            }

            if (bottom <= top)
            {
                return;
            }

            int length = bottom - top;

            double fraction = Fraction();

            int thumbY = bottom -
                (int)(length * fraction + 0.5);

            // Track.
            dc.DrawRectangle(
                new SolidColorBrush(_trackColor),
                null,
                cx - TrackThickness / 2,
                top,
                TrackThickness,
                length);

            // Filled portion.
            if (thumbY < bottom)
            {
                dc.DrawRectangle(
                    new SolidColorBrush(_progressColor),
                    null,
                    cx - TrackThickness / 2,
                    thumbY,
                    TrackThickness,
                    bottom - thumbY);
            }

            // Thumb.
            dc.DrawRectangle(
                new SolidColorBrush(_thumbColor),
                new Pen(Color.Black, 1),
                cx - ThumbSize / 2,
                thumbY - ThumbSize / 2,
                ThumbSize,
                ThumbSize);
        }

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

            // Convert screen coordinates to control coordinates.
            PointToClient(ref x, ref y);

            double fraction;

            if (_orientation == LinearDialOrientation.Horizontal)
            {
                int left = Margin;
                int right = ActualWidth - Margin;

                if (right <= left)
                {
                    return;
                }

                fraction =
                    (double)(x - left) / (right - left);
            }
            else
            {
                int top = Margin;
                int bottom = ActualHeight - Margin;

                if (ShowValue)
                {
                    bottom -= 24;
                }

                if (bottom <= top)
                {
                    return;
                }

                fraction =
                    (double)(bottom - y) / (bottom - top);
            }

            if (fraction < 0)
            {
                fraction = 0;
            }

            if (fraction > 1)
            {
                fraction = 1;
            }

            SetValue(
                _minimum +
                fraction * (_maximum - _minimum));
        }

        // ------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------

        private double Fraction()
        {
            return ScaleHelper.Fraction(
                _value, _minimum, _maximum);
        }
    }
}