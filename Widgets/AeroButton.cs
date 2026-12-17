using nanoFramework.Presentation;
using nanoFramework.Presentation.Media;
using nanoFramework.UI.Input;
using System;
using System.Drawing;

namespace nanoFramework.UI
{
    public class AeroButton : UIElement
    {
        private string _caption;
        private Font _font;

        private int _width;
        private int _height;

        private bool _pressed;

        private const ushort GlowOpacity = 48;
        private const ushort GlossOpacity = 96;

        public int CornerRadius = 6;

        public Color ForeColor = Color.White;
        public Color PressedForeColor = Color.White;

        private static readonly Color BorderColor =
            Color.FromArgb(15, 35, 90);

        private static readonly Color InnerBorderColor =
            Color.White;

        private static readonly Color GradientTop =
            Color.FromArgb(185, 220, 255);

        private static readonly Color GradientBottom =
            Color.FromArgb(45, 95, 190);

        private static readonly Color PressedGradientTop =
            Color.FromArgb(85, 140, 220);

        private static readonly Color PressedGradientBottom =
            Color.FromArgb(20, 60, 150);

        private static readonly Color GlowColor =
            Color.White;

        private static readonly Color GlossColor =
            Color.White;

        private static readonly Color SparkleColor =
            Color.White;

        public AeroButton(string caption, Font font)
        {
            _caption = caption;
            _font = font;

            int width;
            int height;

            font.ComputeExtent(caption, out width, out height);

            _width = width + 32;
            _height = height + 20;
        }

        public AeroButton(string caption, Font font, int width, int height)
        {
            _caption = caption;
            _font = font;
            _width = width;
            _height = height;
        }

        public event EventHandler Click;

        public override void OnRender(DrawingContext dc)
        {
            Color topColor;
            Color bottomColor;
            Color textColor;

            if (_pressed)
            {
                topColor = PressedGradientTop;
                bottomColor = PressedGradientBottom;
                textColor = PressedForeColor;
            }
            else
            {
                topColor = GradientTop;
                bottomColor = GradientBottom;
                textColor = ForeColor;
            }

            //
            // Main button body.
            //

            dc.Bitmap.DrawRectangle(
                BorderColor,
                1,
                0,
                0,
                _width,
                _height,
                CornerRadius,
                CornerRadius,
                topColor,
                0,
                0,
                bottomColor,
                0,
                _height,
                Bitmap.OpacityOpaque);

            //
            // Soft upper glow.
            //

            dc.Bitmap.DrawRectangle(
                Color.White,
                0,
                2,
                2,
                _width - 4,
                (_height * 55) / 100,
                CornerRadius - 2,
                CornerRadius - 2,
                GlowColor,
                0,
                0,
                GlowColor,
                0,
                0,
                GlowOpacity);

            //
            // Vista gloss strip.
            //

            dc.Bitmap.DrawRectangle(
                Color.White,
                0,
                3,
                3,
                _width - 6,
                (_height * 28) / 100,
                CornerRadius - 3,
                CornerRadius - 3,
                GlossColor,
                0,
                0,
                GlossColor,
                0,
                0,
                GlossOpacity);

            //
            // Inner highlight border.
            //

            dc.Bitmap.DrawRoundRectangle(
                1,
                1,
                _width - 2,
                _height - 2,
                1,
                CornerRadius - 1,
                CornerRadius - 1,
                InnerBorderColor);

            //
            // Top sparkle line.
            //

            dc.Bitmap.DrawLine(
                SparkleColor,
                1,
                CornerRadius,
                2,
                _width - CornerRadius,
                2);

            //
            // Caption.
            //

            int textWidth;
            int textHeight;

            _font.ComputeExtent(_caption, out textWidth, out textHeight);

            int textX = (_width - textWidth) / 2;
            int textY = (_height - textHeight) / 2;

            dc.Bitmap.DrawText(
                _caption,
                _font,
                textColor,
                textX,
                textY);
        }

        protected override void OnTouchDown(TouchEventArgs e)
        {
            _pressed = true;
            TouchCapture.Capture(this);
            Invalidate();
        }

        protected override void OnTouchUp(TouchEventArgs e)
        {
            bool wasPressed = _pressed;

            _pressed = false;

            TouchCapture.Capture(this, TouchCaptureMode.None);

            Invalidate();

            if (wasPressed)
            {
                OnClick(EventArgs.Empty);
            }
        }

        protected virtual void OnClick(EventArgs e)
        {
            if (Click != null) { Click(this, e); }
        }

        protected override void MeasureOverride(
            int availableWidth,
            int availableHeight,
            out int desiredWidth,
            out int desiredHeight)
        {
            desiredWidth = _width;
            desiredHeight = _height;
        }

        protected override void ArrangeOverride(
            int arrangeWidth,
            int arrangeHeight)
        {
        }
    }
}