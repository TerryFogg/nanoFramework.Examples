using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Input;
using System.Drawing;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Touch Drawing", 8)]
    public sealed class TouchDisplayDrawingPanel : Canvas, IDiagnosticTest
    {
        private const int HeaderHeight = 84;
        private const int StatusHeight = 24;
        private const int GradientHeight = 40;
        private const int GradientTop = HeaderHeight + StatusHeight;
        private const int DrawingTop = GradientTop + GradientHeight;
        private const int PointCapacity = 250;

        private static readonly Color[] GradientColors = new Color[]
        {
            Color.Red, Color.Yellow, Color.Lime, Color.Cyan, Color.Blue, Color.Magenta, Color.Red
        };

        private struct TouchPoint
        {
            public int X;
            public int Y;
        }

        private readonly int _screenLeft;
        private readonly int _panelWidth;
        private readonly int _panelHeight;
        private readonly TouchPoint[] _points = new TouchPoint[PointCapacity];
        private int _pointCount;
        private int _nextPoint;
        private int _touchX;
        private int _touchY;
        private int _selectedColorX;
        private Color _selectedDrawingColor = Color.Blue;
        private bool _isTouching;
        private bool _isSelectingColor;
        private string _gestureDirection;
        private string _touchStatus = "Touch and drag to draw";

        public TouchDisplayDrawingPanel(int screenLeft, int panelWidth, int panelHeight)
        {
            _screenLeft = screenLeft;
            _panelWidth = panelWidth;
            _panelHeight = panelHeight;
            Width = panelWidth;
            Height = panelHeight;
            Visibility = Visibility.Collapsed;
        }

        public void Start()
        {
            _pointCount = 0;
            _nextPoint = 0;
            _isTouching = false;
            _isSelectingColor = false;
            _selectedColorX = _panelWidth / 2;
            _selectedDrawingColor = GetGradientColor(_selectedColorX);
            _gestureDirection = null;
            _touchStatus = "Touch and drag to draw";
            Visibility = Visibility.Visible;
            Invalidate();
        }

        public void Stop()
        {
            _isTouching = false;
            Visibility = Visibility.Collapsed;
        }

        protected override void MeasureOverride(int availableWidth, int availableHeight, out int desiredWidth, out int desiredHeight)
        {
            desiredWidth = _panelWidth;
            desiredHeight = _panelHeight;
        }

        protected override void ArrangeOverride(int arrangeWidth, int arrangeHeight)
        {
        }

        protected override void OnTouchDown(TouchEventArgs e)
        {
            base.OnTouchDown(e);
            int x;
            int y;
            e.GetPosition((UIElement)this, 0, out x, out y);
            if (y >= GradientTop && y < DrawingTop)
            {
                _isSelectingColor = true;
                SelectDrawingColor(x);
                e.Handled = true;
                return;
            }

            if (y < DrawingTop)
            {
                return;
            }

            _pointCount = 0;
            _nextPoint = 0;
            _gestureDirection = null;
            _isTouching = true;
            _touchX = x;
            _touchY = y;
            _touchStatus = "Drawing";
            AddPoint(x, y);
            Invalidate();
            e.Handled = true;
        }

        protected override void OnTouchMove(TouchEventArgs e)
        {
            base.OnTouchMove(e);
            int x;
            int y;
            e.GetPosition((UIElement)this, 0, out x, out y);
            if (_isSelectingColor)
            {
                SelectDrawingColor(x);
                e.Handled = true;
                return;
            }

            if (!_isTouching)
            {
                return;
            }

            if (y < DrawingTop)
            {
                y = DrawingTop;
            }
            else if (y >= _panelHeight)
            {
                y = _panelHeight - 1;
            }

            int previousX = _touchX;
            int previousY = _touchY;
            _touchX = x;
            _touchY = y;
            AddPoint(x, y);
            InvalidateRect(Min(previousX, x) - 2, Min(previousY, y) - 2,
                Abs(previousX - x) + 5, Abs(previousY - y) + 5);
            e.Handled = true;
        }

        protected override void OnTouchUp(TouchEventArgs e)
        {
            base.OnTouchUp(e);
            if (_isSelectingColor)
            {
                _isSelectingColor = false;
                e.Handled = true;
                return;
            }

            if (!_isTouching)
            {
                return;
            }

            int x;
            int y;
            e.GetPosition((UIElement)this, 0, out x, out y);
            if (y < DrawingTop)
            {
                y = DrawingTop;
            }
            else if (y >= _panelHeight)
            {
                y = _panelHeight - 1;
            }

            _touchX = x;
            _touchY = y;
            AddPoint(x, y);
            _isTouching = false;
            _touchStatus = _gestureDirection == null ? "Touch released" : "Gesture: " + _gestureDirection;

            Invalidate();
            e.Handled = true;
        }

        public void ShowGesture(TouchGesture gesture)
        {
            switch (gesture)
            {
                case TouchGesture.Right:
                    _gestureDirection = "Right";
                    break;
                case TouchGesture.UpRight:
                    _gestureDirection = "Up-right";
                    break;
                case TouchGesture.Up:
                    _gestureDirection = "Up";
                    break;
                case TouchGesture.UpLeft:
                    _gestureDirection = "Up-left";
                    break;
                case TouchGesture.Left:
                    _gestureDirection = "Left";
                    break;
                case TouchGesture.DownLeft:
                    _gestureDirection = "Down-left";
                    break;
                case TouchGesture.Down:
                    _gestureDirection = "Down";
                    break;
                case TouchGesture.DownRight:
                    _gestureDirection = "Down-right";
                    break;
                default:
                    return;
            }

            _touchStatus = "Gesture: " + _gestureDirection;
            InvalidateRect(0, HeaderHeight, _panelWidth, 22);
        }

        public override void OnRender(DrawingContext dc)
        {
            dc.DrawRectangle(new SolidColorBrush(Color.Black), new Pen(Color.Black), 0, 0, _panelWidth, _panelHeight);
            DiagnosticSample.DrawHeader(dc.Bitmap, _screenLeft, _panelWidth,
                "10 - TOUCH DRAWING", "Touch input", "Drag to draw a path");
            string status = _isTouching
                ? "Drawing (" + _touchX.ToString() + "," + _touchY.ToString() + ")"
                : _touchStatus;
            dc.Bitmap.DrawText(status, Program.SmallFont, Color.Cyan, _screenLeft + 8, HeaderHeight + 4);
            DrawColorGradient(dc.Bitmap);

            int firstPoint = _pointCount == PointCapacity ? _nextPoint : 0;
            for (int index = 1; index < _pointCount; index++)
            {
                TouchPoint start = _points[(firstPoint + index - 1) % PointCapacity];
                TouchPoint end = _points[(firstPoint + index) % PointCapacity];
                dc.DrawLine(new Pen(_selectedDrawingColor, 3), start.X, start.Y, end.X, end.Y);
            }

            if (_pointCount > 0)
            {
                TouchPoint first = _points[firstPoint];
                TouchPoint last = _points[(firstPoint + _pointCount - 1) % PointCapacity];
                dc.DrawEllipse(new SolidColorBrush(Color.Lime), new Pen(Color.White, 1), first.X - 4, first.Y - 4, 4, 4);
                dc.DrawEllipse(new SolidColorBrush(Color.Red), new Pen(Color.White, 1), last.X - 4, last.Y - 4, 4, 4);
            }
        }

        private void SelectDrawingColor(int x)
        {
            if (_panelWidth <= 0)
            {
                return;
            }

            if (x < 0)
            {
                x = 0;
            }
            else if (x >= _panelWidth)
            {
                x = _panelWidth - 1;
            }

            _selectedColorX = x;
            _selectedDrawingColor = GetGradientColor(x);
            _touchStatus = "Drawing color selected";
            InvalidateRect(0, HeaderHeight, _panelWidth, StatusHeight + GradientHeight);
        }

        private void DrawColorGradient(Bitmap bitmap)
        {
            int segmentWidth = _panelWidth / (GradientColors.Length - 1);
            if (segmentWidth <= 0)
            {
                return;
            }

            for (int segment = 0; segment < GradientColors.Length - 1; segment++)
            {
                int x = segment * segmentWidth;
                int width = segment == GradientColors.Length - 2 ? _panelWidth - x : segmentWidth;
                bitmap.DrawRectangle(Color.Black, 0, _screenLeft + x, GradientTop, width, GradientHeight,
                    0, 0, GradientColors[segment], _screenLeft + x, GradientTop,
                    GradientColors[segment + 1], _screenLeft + x + width, GradientTop, Bitmap.OpacityOpaque);
            }

            bitmap.DrawRectangle(_screenLeft, GradientTop, _panelWidth, GradientHeight, 1, Color.White);
            int markerX = _screenLeft + _selectedColorX;
            bitmap.DrawLine(Color.White, 2, markerX, GradientTop, markerX, GradientTop + GradientHeight - 1);
        }

        private Color GetGradientColor(int x)
        {
            if (_panelWidth <= 1)
            {
                return GradientColors[0];
            }

            int scaledPosition = x * (GradientColors.Length - 1) * 255 / (_panelWidth - 1);
            int segment = scaledPosition / 255;
            if (segment >= GradientColors.Length - 1)
            {
                return GradientColors[GradientColors.Length - 1];
            }

            int fraction = scaledPosition - segment * 255;
            Color start = GradientColors[segment];
            Color end = GradientColors[segment + 1];
            return Color.FromArgb(
                start.R + (end.R - start.R) * fraction / 255,
                start.G + (end.G - start.G) * fraction / 255,
                start.B + (end.B - start.B) * fraction / 255);
        }

        private void AddPoint(int x, int y)
        {
            _points[_nextPoint].X = x;
            _points[_nextPoint].Y = y;
            _nextPoint = (_nextPoint + 1) % PointCapacity;
            if (_pointCount < PointCapacity)
            {
                _pointCount++;
            }
        }

        private static int Min(int first, int second)
        {
            return first < second ? first : second;
        }

        private static int Abs(int value)
        {
            return value < 0 ? -value : value;
        }
    }
}
