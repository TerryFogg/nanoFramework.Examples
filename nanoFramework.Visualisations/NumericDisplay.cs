using System;
using System.Drawing;

using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;

namespace nanoFramework.Visualisations
{
    // --------------------------------------------------------
    // Display styles
    // --------------------------------------------------------

    public enum NumericDisplayStyle
    {
        Plain = 0,
        Instrument = 1,
        Digital = 2
    }

    // --------------------------------------------------------
    // Text alignment
    // --------------------------------------------------------

    public enum NumericTextAlignment
    {
        Left = 0,
        Center = 1,
        Right = 2
    }

    // --------------------------------------------------------
    // NumericDisplay
    // --------------------------------------------------------

    public sealed class NumericDisplay : Canvas
    {
        // ----------------------------------------------------
        // Numeric value
        // ----------------------------------------------------

        private float _value;
        private int _decimalPlaces = 1;

        private string _prefix = "";
        private string _suffix = "";
        private string _label = "";

        // ----------------------------------------------------
        // Appearance
        // ----------------------------------------------------

        private Font _font;

        private NumericDisplayStyle _style =
            NumericDisplayStyle.Plain;

        private NumericTextAlignment _alignment =
            NumericTextAlignment.Center;

        private Color _foregroundColor = Color.White;
        private Color _backgroundColor = Color.Black;
        private Color _borderColor = Color.Gray;

        private Color _warningColor = Color.Yellow;
        private Color _criticalColor = Color.Red;

        // ----------------------------------------------------
        // Thresholds
        // ----------------------------------------------------

        private bool _useThresholds;
        private float _warningThreshold = 70f;
        private float _criticalThreshold = 90f;

        // ----------------------------------------------------
        // Cached text controls
        // ----------------------------------------------------

        private readonly Text _valueText;
        private readonly Text _labelText;

        // ----------------------------------------------------
        // Cached drawing resources
        // ----------------------------------------------------

        private SolidColorBrush _backgroundBrush;
        private Pen _backgroundPen;
        private Pen _borderPen;

        // ----------------------------------------------------
        // Construction
        // ----------------------------------------------------

        public NumericDisplay(int width, int height)
        {
            Width = width;
            Height = height;

            _valueText = new Text();
            _labelText = new Text();

            _valueText.TextWrap = false;
            _labelText.TextWrap = false;

            _valueText.TextAlignment = TextAlignment.Center;
            _labelText.TextAlignment = TextAlignment.Center;

            Children.Add(_valueText);
            Children.Add(_labelText);

            UpdateDrawingResources();

            // Initialise text and colours before first render.
            UpdateValueText();
            _labelText.ForeColor = _foregroundColor;

            UpdateLayout();
        }

        // ----------------------------------------------------
        // Value
        // ----------------------------------------------------

        public float Value
        {
            get { return _value; }
            set
            {
                if (_value == value)
                    return;

                _value = value;
                UpdateValueText();
            }
        }

        // ----------------------------------------------------
        // Font
        // ----------------------------------------------------

        public Font Font
        {
            get { return _font; }
            set
            {
                if (_font == value)
                    return;

                _font = value;

                _valueText.Font = value;
                _labelText.Font = value;

                UpdateLayout();
            }
        }

        // ----------------------------------------------------
        // Decimal places
        // ----------------------------------------------------

        public int DecimalPlaces
        {
            get { return _decimalPlaces; }
            set
            {
                if (value < 0)
                    value = 0;

                if (value > 4)
                    value = 4;

                if (_decimalPlaces == value)
                    return;

                _decimalPlaces = value;
                UpdateValueText();
            }
        }

        // ----------------------------------------------------
        // Prefix / suffix / label
        // ----------------------------------------------------

        public string Prefix
        {
            get { return _prefix; }
            set
            {
                if (value == null)
                    value = "";

                if (_prefix == value)
                    return;

                _prefix = value;
                UpdateValueText();
            }
        }

        public string Suffix
        {
            get { return _suffix; }
            set
            {
                if (value == null)
                    value = "";

                if (_suffix == value)
                    return;

                _suffix = value;
                UpdateValueText();
            }
        }

        public string Label
        {
            get { return _label; }
            set
            {
                if (value == null)
                    value = "";

                if (_label == value)
                    return;

                _label = value;
                _labelText.TextContent = value;

                UpdateLayout();
            }
        }

        // ----------------------------------------------------
        // Style
        // ----------------------------------------------------

        public NumericDisplayStyle Style
        {
            get { return _style; }
            set
            {
                if (_style == value)
                    return;

                _style = value;

                UpdateDrawingResources();
                UpdateValueColor();

                Invalidate();
            }
        }

        // ----------------------------------------------------
        // Alignment
        // ----------------------------------------------------

        public NumericTextAlignment Alignment
        {
            get { return _alignment; }
            set
            {
                if (_alignment == value)
                    return;

                _alignment = value;

                TextAlignment textAlignment =
                    TextAlignment.Center;

                switch (value)
                {
                    case NumericTextAlignment.Left:
                        textAlignment = TextAlignment.Left;
                        break;

                    case NumericTextAlignment.Right:
                        textAlignment = TextAlignment.Right;
                        break;
                }

                _valueText.TextAlignment = textAlignment;
            }
        }

        // ----------------------------------------------------
        // Colours
        // ----------------------------------------------------

        public Color ForegroundColor
        {
            get { return _foregroundColor; }
            set
            {
                if (_foregroundColor == value)
                    return;

                _foregroundColor = value;

                UpdateValueColor();
                _labelText.ForeColor = value;
            }
        }

        public Color BackgroundColor
        {
            get { return _backgroundColor; }
            set
            {
                if (_backgroundColor == value)
                    return;

                _backgroundColor = value;

                UpdateDrawingResources();
                Invalidate();
            }
        }

        public Color BorderColor
        {
            get { return _borderColor; }
            set
            {
                if (_borderColor == value)
                    return;

                _borderColor = value;

                UpdateDrawingResources();
                Invalidate();
            }
        }

        // ----------------------------------------------------
        // Threshold configuration
        // ----------------------------------------------------

        public bool UseThresholds
        {
            get { return _useThresholds; }
            set
            {
                if (_useThresholds == value)
                    return;

                _useThresholds = value;
                UpdateValueColor();
            }
        }

        public float WarningThreshold
        {
            get { return _warningThreshold; }
            set
            {
                if (_warningThreshold == value)
                    return;

                _warningThreshold = value;
                UpdateValueColor();
            }
        }

        public float CriticalThreshold
        {
            get { return _criticalThreshold; }
            set
            {
                if (_criticalThreshold == value)
                    return;

                _criticalThreshold = value;
                UpdateValueColor();
            }
        }

        // ----------------------------------------------------
        // Update numeric text
        // ----------------------------------------------------

        private void UpdateValueText()
        {
            string format = "F" + _decimalPlaces.ToString();

            string text =
                _prefix +
                _value.ToString(format) +
                _suffix;

            _valueText.TextContent = text;

            UpdateValueColor();
        }

        // ----------------------------------------------------
        // Update threshold colour
        // ----------------------------------------------------

        private void UpdateValueColor()
        {
            Color color = _foregroundColor;

            if (_useThresholds)
            {
                if (_value >= _criticalThreshold)
                {
                    color = _criticalColor;
                }
                else if (_value >= _warningThreshold)
                {
                    color = _warningColor;
                }
            }
            else if (_style == NumericDisplayStyle.Digital)
            {
                color = Color.Lime;
            }

            if (_valueText.ForeColor != color)
            {
                _valueText.ForeColor = color;
            }
        }

        // ----------------------------------------------------
        // Update cached drawing resources
        // ----------------------------------------------------

        private void UpdateDrawingResources()
        {
            Color background = _backgroundColor;

            if (_style == NumericDisplayStyle.Digital)
            {
                background = Color.FromArgb(4, 18, 12);
            }

            _backgroundBrush = new SolidColorBrush(background);
            _backgroundPen = new Pen(background);
            _borderPen = new Pen(_borderColor);
        }

        // ----------------------------------------------------
        // Layout
        // ----------------------------------------------------

        private void UpdateLayout()
        {
            int width = Width;
            int height = Height;

            int margin = 6;

            int availableWidth = width - margin * 2;

            if (availableWidth < 1)
                availableWidth = 1;

            int fontHeight =
                _font != null ? _font.Height : 16;

            int valueHeight = fontHeight + 4;
            int labelHeight = fontHeight + 4;

            int valueTop;

            if (_label.Length > 0)
            {
                int totalHeight =
                    valueHeight + labelHeight;

                valueTop =
                    (height - totalHeight) / 2;
            }
            else
            {
                valueTop =
                    (height - valueHeight) / 2;
            }

            if (valueTop < 0)
                valueTop = 0;

            // Numeric value
            _valueText.Width = availableWidth;
            _valueText.Height = valueHeight;

            Canvas.SetLeft(_valueText, margin);
            Canvas.SetTop(_valueText, valueTop);

            // Optional label
            _labelText.Width = availableWidth;
            _labelText.Height = labelHeight;

            Canvas.SetLeft(_labelText, margin);
            Canvas.SetTop(
                _labelText,
                valueTop + valueHeight);

            _labelText.Visibility =
                _label.Length > 0
                    ? Visibility.Visible
                    : Visibility.Collapsed;
        }

        // ----------------------------------------------------
        // Rendering
        // ----------------------------------------------------

        public override void OnRender(DrawingContext dc)
        {
            int width = ActualWidth;
            int height = ActualHeight;

            if (width <= 0 || height <= 0)
                return;

            // Background
            dc.DrawRectangle(
                _backgroundBrush,
                _backgroundPen,
                0,
                0,
                width,
                height);

            // Border for instrument and digital styles
            if (_style != NumericDisplayStyle.Plain)
            {
                dc.DrawRectangle(
                    _backgroundBrush,
                    _borderPen,
                    0,
                    0,
                    width - 1,
                    height - 1);
            }
        }
    }
}