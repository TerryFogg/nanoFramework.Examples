using System;
using System.Drawing;

using nanoFramework.Presentation;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Input;

namespace nanoFramework.Visualisations
{
    public class UIButton : UIElement
    {

        public Color GradientTop { get; set; }
        public Color GradientBottom { get; set; }
        private const int DefaultPaddingX = 16;
        private const int DefaultPaddingY = 8;

        private string _caption;
        private Font _font;

        private UIButtonStyle _style = UIButtonStyle.Classic;

        private bool _pressed;
        private bool _touchStarted;

        private Bitmap _normalImage;
        private Bitmap _pressedImage;

        private Color _backgroundColor = Color.FromArgb(60, 100, 160);

        private Color _foregroundColor = Color.White;
        private Color _borderColor = Color.Gray;

        private Color _pressedBackgroundColor = Color.FromArgb(35, 65, 110);

        private Color _disabledBackgroundColor = Color.FromArgb(80, 80, 80);

        public event EventHandler Click;

        // ------------------------------------------------------------
        // Construction
        // ------------------------------------------------------------

        public UIButton(string caption, Font font)
        {
            _caption = caption;
            _font = font;

            int textWidth = 0;
            int textHeight = 0;

            if (_font != null && _caption != null)
            {
                _font.ComputeExtent(_caption, out textWidth, out textHeight);
            }

            Width = textWidth + DefaultPaddingX * 2;
            Height = textHeight + DefaultPaddingY * 2;
        }

        public UIButton(string caption, Font font, int width, int height) : this(caption, font)
        {
            Width = width;
            Height = height;
        }

        public UIButton(Bitmap normalImage, Bitmap pressedImage, int width, int height)
        {
            _normalImage = normalImage;
            _pressedImage = pressedImage;

            _caption = "";
            _style = UIButtonStyle.Image;

            Width = width;
            Height = height;
        }

        // ------------------------------------------------------------
        // Properties
        // ------------------------------------------------------------

        public string Caption
        {
            get { return _caption; }
            set
            {
                if (_caption == value)
                {
                    return;
                }

                _caption = value;
                Invalidate();
            }
        }

        public UIButtonStyle Style
        {
            get { return _style; }
            set
            {
                _style = value;
                Invalidate();
            }
        }

        public Color BackgroundColor
        {
            get { return _backgroundColor; }
            set
            {
                if (_backgroundColor == value)
                {
                    return;
                }

                _backgroundColor = value;
                Invalidate();
            }
        }

        public Color ForegroundColor
        {
            get { return _foregroundColor; }
            set
            {
                if (_foregroundColor == value)
                {
                    return;
                }

                _foregroundColor = value;
                Invalidate();
            }
        }

        public Color BorderColor
        {
            get { return _borderColor; }
            set
            {
                if (_borderColor == value)
                {
                    return;
                }

                _borderColor = value;
                Invalidate();
            }
        }

        public bool IsPressed
        {
            get { return _pressed; }
        }

        // ------------------------------------------------------------
        // Rendering
        // ------------------------------------------------------------

        public override void OnRender(DrawingContext dc)
        {
            int width = ActualWidth;
            int height = ActualHeight;

            if (width <= 0 || height <= 0)
            {
                return;
            }

            Color background = !IsEnabled ? _disabledBackgroundColor : _pressed ? _pressedBackgroundColor : _backgroundColor;

            switch (_style)
            {
                case UIButtonStyle.Classic:
                    DrawClassic(dc, width, height, background);
                    break;

                case UIButtonStyle.Flat:
                    DrawFlat(dc, width, height, background);
                    break;

                case UIButtonStyle.Rounded:
                    DrawRounded(dc, width, height, background);
                    break;

                case UIButtonStyle.Outline:
                    DrawOutline(dc, width, height, background);
                    break;

                case UIButtonStyle.Gradient:
                    DrawGradient(dc, width, height, background);
                    break;

                case UIButtonStyle.VistaGlass:
                    DrawVistaGlass(dc, width, height);
                    break;

                case UIButtonStyle.Image:
                    DrawImage(dc);
                    break;

                case UIButtonStyle.Metallic:
                    DrawMetallic(dc, width, height, background);
                    break;

                case UIButtonStyle.Round:
                    DrawRound(dc, width, height, background);
                    break;

            }

            if (_style != UIButtonStyle.Image)
            {
                DrawCaption(dc, width, height);
            }
        }

        private void DrawRound(DrawingContext dc, int width, int height, Color background)
        {
            int offsetX;
            int offsetY;

            if (width < 8 || height < 8)
            {
                return;
            }

            dc.GetTranslation(out offsetX, out offsetY);

            int diameter = width < height ? width : height;
            int radius = diameter / 2;

            int x = offsetX + (width - diameter) / 2;
            int y = offsetY + (height - diameter) / 2;

            // Filled circular surface.
            dc.Bitmap.DrawEllipse(_borderColor, 1, x + radius, y + radius, radius - 1, radius - 1, background, 0, 0, background, 0, 0, Bitmap.OpacityOpaque);
        }


        private void DrawMetallic(DrawingContext dc, int width, int height, Color background)
        {
            int halfHeight = height / 2;

            if (width < 12 || height < 12)
            {
                return;
            }

            Color top = _pressed ? Color.FromArgb(100, 105, 110) : Color.FromArgb(225, 230, 235);
            Color middle = _pressed ? Color.FromArgb(140, 145, 150) : Color.FromArgb(165, 175, 185);
            Color bottom = _pressed ? Color.FromArgb(65, 70, 75) : Color.FromArgb(95, 105, 115);

            DrawVerticalGradient(dc, 2, 2, width - 4, halfHeight - 2, top, middle);
            DrawVerticalGradient(dc, 2, halfHeight, width - 4, height - halfHeight - 2, middle, bottom);

            // Outer border.
            dc.DrawRectangle(null, new Pen(Color.FromArgb(55, 60, 65)), 1, 1, width - 2, height - 2);
            // Top metallic highlight.
            dc.DrawLine(new Pen(Color.FromArgb(245, 248, 250)), 3, 3, width - 4, 3);

            // Bottom shadow.
            dc.DrawLine(new Pen(Color.FromArgb(55, 60, 65)), 3, height - 4, width - 4, height - 4);
        }

        // ------------------------------------------------------------
        // Classic
        // ------------------------------------------------------------

        private void DrawClassic(DrawingContext dc, int width, int height, Color background)
        {
            dc.DrawRectangle(new SolidColorBrush(background), new Pen(_borderColor), 0, 0, width, height);
            Pen light = new Pen(Color.LightGray);
            Pen dark = new Pen(Color.DarkGray);
            Pen topLeft = _pressed ? dark : light;
            Pen bottomRight = _pressed ? light : dark;
            dc.DrawLine(topLeft, 1, 1, width - 2, 1);
            dc.DrawLine(topLeft, 1, 1, 1, height - 2);
            dc.DrawLine(bottomRight, width - 2, 1, width - 2, height - 2);
            dc.DrawLine(bottomRight, 1, height - 2, width - 2, height - 2);
        }

        // ------------------------------------------------------------
        // Flat
        // ------------------------------------------------------------

        private void DrawFlat(DrawingContext dc, int width, int height, Color background)
        {
            dc.DrawRectangle(new SolidColorBrush(background), null, 0, 0, width, height);
        }

        // ------------------------------------------------------------
        // Rounded
        // ------------------------------------------------------------

        private void DrawRounded(DrawingContext dc, int width, int height, Color background)
        {
            if (width < 4 || height < 4)
            {
                return;
            }

            int offsetX;
            int offsetY;

            dc.GetTranslation(out offsetX, out offsetY);

            int cornerRadius = 8;
            if (cornerRadius > height / 2)
            {
                cornerRadius = height / 2;
            }
            if (cornerRadius > width / 2)
            {
                cornerRadius = width / 2;
            }
            // Fill the rounded shape.
            dc.Bitmap.FillRoundRectangle(offsetX, offsetY, width, height, cornerRadius, cornerRadius, background, Bitmap.OpacityOpaque);
            // Draw the rounded border.
            dc.Bitmap.DrawRoundRectangle(offsetX, offsetY, width, height, 1, cornerRadius, cornerRadius, _borderColor);
        }

        // ------------------------------------------------------------
        // Outline
        // ------------------------------------------------------------

        private void DrawOutline(DrawingContext dc, int width, int height, Color background)
        {
            dc.DrawRectangle(new SolidColorBrush(Color.Black), new Pen(_borderColor, 2), 0, 0, width, height);
        }

        // ------------------------------------------------------------
        // Native vertical gradient
        // ------------------------------------------------------------

        private void DrawVerticalGradient(DrawingContext dc, int x, int y, int width, int height, Color top, Color bottom)
        {
            int offsetX;
            int offsetY;

            if (width <= 0 || height <= 0)
            {
                return;
            }

            dc.GetTranslation(out offsetX, out offsetY);

            int screenX = offsetX + x;
            int screenY = offsetY + y;

            dc.Bitmap.DrawRectangle(Color.Black, 0, screenX, screenY, width, height, 0, 0, top, screenX, screenY, bottom, screenX, screenY + height, Bitmap.OpacityOpaque);
        }

        // ------------------------------------------------------------
        // Gradient
        // ------------------------------------------------------------

        private void DrawGradient(DrawingContext dc, int width, int height, Color background)
        {
            Color top = _pressed ? Color.FromArgb(45, 75, 115) : Color.FromArgb(125, 170, 220);
            Color bottom = _pressed ? Color.FromArgb(20, 45, 85) : Color.FromArgb(35, 85, 155);
            DrawVerticalGradient(dc, 0, 0, width, height, top, bottom);
            dc.DrawRectangle(null, new Pen(_borderColor), 0, 0, width, height);
        }

        // ------------------------------------------------------------
        // Vista Glass
        // ------------------------------------------------------------

        private void DrawVistaGlass(DrawingContext dc, int width, int height)
        {
            if (width < 24 || height < 24)
            {
                return;
            }

            // ------------------------------------------------------------
            // 1. Outer shadow and frame
            // ------------------------------------------------------------

            Color outerFrame = _pressed ? Color.FromArgb(5, 18, 32) : Color.FromArgb(12, 30, 48);
            Color outerHighlight = _pressed ? Color.FromArgb(45, 95, 125) : Color.FromArgb(90, 145, 175);
            dc.DrawRectangle(new SolidColorBrush(outerFrame), null, 0, 0, width, height);
            dc.DrawRectangle(null, new Pen(outerHighlight), 1, 1, width - 2, height - 2);

            // ------------------------------------------------------------
            // 2. Dark blue-grey glass body
            // ------------------------------------------------------------
            Color glassTop = _pressed ? Color.FromArgb(20, 55, 85) : Color.FromArgb(65, 105, 135);
            Color glassBottom = _pressed ? Color.FromArgb(8, 28, 52) : Color.FromArgb(22, 55, 85);
            DrawVerticalGradient(dc, 3, 3, width - 6, height - 6, glassTop, glassBottom);

            // ------------------------------------------------------------
            // 3. Inner luminous edge
            // ------------------------------------------------------------
            Color innerGlow = _pressed ? Color.FromArgb(100, 225, 255) : Color.FromArgb(65, 155, 195);
            dc.DrawRectangle(null, new Pen(innerGlow), 4, 4, width - 8, height - 8);

            // ------------------------------------------------------------
            // 4. Soft upper reflection
            // ------------------------------------------------------------

            int reflectionHeight = height / 3;
            Color reflectionTop = _pressed ? Color.FromArgb(95, 150, 175) : Color.FromArgb(150, 190, 210);
            Color reflectionBottom = _pressed ? Color.FromArgb(35, 75, 105) : Color.FromArgb(75, 115, 145);
            DrawVerticalGradient(dc, 6, 6, width - 12, reflectionHeight, reflectionTop, reflectionBottom);

            // ------------------------------------------------------------
            // 5. Lower reflected light
            // ------------------------------------------------------------

            int lowerReflectionY = height - 12;
            Color lowerTop = _pressed ? Color.FromArgb(18, 65, 95) : Color.FromArgb(25, 75, 105);
            Color lowerBottom = _pressed ? Color.FromArgb(65, 145, 180) : Color.FromArgb(45, 115, 150);
            DrawVerticalGradient(dc, 8, lowerReflectionY, width - 16, 6, lowerTop, lowerBottom);

            // ------------------------------------------------------------
            // 6. Edge lighting and pressed-state glow
            // ------------------------------------------------------------

            Color topEdge = _pressed ? Color.FromArgb(45, 100, 130) : Color.FromArgb(180, 220, 235);
            Color bottomEdge = _pressed ? Color.FromArgb(115, 220, 250) : Color.FromArgb(35, 85, 115);
            dc.DrawLine(new Pen(topEdge), 6, 5, width - 7, 5);
            dc.DrawLine(new Pen(bottomEdge), 6, height - 6, width - 7, height - 6);

            // Additional cyan glow when pressed.
            if (_pressed)
            {
                dc.DrawRectangle(null, new Pen(Color.FromArgb(85, 205, 240)), 2, 2, width - 4, height - 4);
            }
        }

        // ------------------------------------------------------------
        // Image
        // ------------------------------------------------------------

        private void DrawImage(DrawingContext dc)
        {
            Bitmap image = _pressed && _pressedImage != null ? _pressedImage : _normalImage;
            if (image != null)
            {
                dc.DrawImage(image, 0, 0);
            }
        }

        // ------------------------------------------------------------
        // Caption
        // ------------------------------------------------------------

        private void DrawCaption(DrawingContext dc, int width, int height)
        {
            int textWidth;
            int textHeight;
            if (_font == null || _caption == null || _caption.Length == 0)
            {
                return;
            }

            _font.ComputeExtent(_caption, out textWidth, out textHeight);
            int x = (width - textWidth) / 2;
            int y = (height - textHeight) / 2;

            if (_pressed)
            {
                x++;
                y++;
            }
            Color color = IsEnabled ? _foregroundColor : Color.Gray;
            dc.DrawText(_caption, _font, color, x, y);
        }

        // ------------------------------------------------------------
        // Touch handling
        // ------------------------------------------------------------

        protected override void OnTouchDown(TouchEventArgs e)
        {
            int x;
            int y;
            base.OnTouchDown(e);

            if (!IsEnabled)
            {
                return;
            }
            e.GetPosition(this, 0, out x, out y);

            if (!IsPointInside(x, y))
            {
                return;
            }

            // Capture subsequent move and release events.
            TouchCapture.Capture(this);

            _touchStarted = true;
            _pressed = true;

            Invalidate();

            e.Handled = true;
        }

        protected override void OnTouchMove(TouchEventArgs e)
        {
            int x;
            int y;
            base.OnTouchMove(e);

            if (!_touchStarted)
            {
                return;
            }

            e.GetPosition(this, 0, out x, out y);

            bool inside = IsPointInside(x, y);

            if (_pressed != inside)
            {
                _pressed = inside;
                Invalidate();
            }

            e.Handled = true;
        }

        protected override void OnTouchUp(TouchEventArgs e)
        {
            int x;
            int y;

            base.OnTouchUp(e);

            if (!_touchStarted)
            {
                return;
            }

            e.GetPosition(this, 0, out x, out y);

            bool click = _pressed && IsPointInside(x, y);

            _touchStarted = false;
            _pressed = false;

            // Release touch capture.
            if (TouchCapture.Captured == this)
            {
                TouchCapture.Capture(null, TouchCaptureMode.None);
            }

            Invalidate();

            if (click)
            {
                OnClick(EventArgs.Empty);
            }

            e.Handled = true;
        }

        protected virtual void OnClick(EventArgs e)
        {
            if (Click != null)
            {
                Click(this, e);
            }
        }

        // ------------------------------------------------------------
        // Layout
        // ------------------------------------------------------------

        protected override void MeasureOverride(int availableWidth, int availableHeight, out int desiredWidth, out int desiredHeight)
        {
            desiredWidth = Width;
            desiredHeight = Height;

            if (desiredWidth > availableWidth)
            {
                desiredWidth = availableWidth;
            }

            if (desiredHeight > availableHeight)
            {
                desiredHeight = availableHeight;
            }
        }

        private bool IsPointInside(int x, int y)
        {
            int width = ActualWidth;
            int height = ActualHeight;

            if (x < 0 || y < 0 || x >= width || y >= height)
            {
                return false;
            }

            if (_style != UIButtonStyle.Round)
            {
                return true;
            }

            // Circle is centred within the control.
            int diameter = width < height ? width : height;
            int radius = diameter / 2 - 1;

            int centerX = width / 2;
            int centerY = height / 2;

            int dx = x - centerX;
            int dy = y - centerY;

            return dx * dx + dy * dy <= radius * radius;
        }

    }
}