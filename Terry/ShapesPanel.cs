using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Threading;
using System;
using System.Drawing;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Shapes", 6)]
    public sealed class ShapesPanel : Canvas, IDiagnosticTest
    {
        private const int AccumulatedShapeCount = 100;
        private const int HeaderHeight = 84;

        private enum AnimationPhase
        {
            Accumulating,
            ClearAccumulation
        }

        private struct ShapeData
        {
            public int X;
            public int Y;
            public int Width;
            public int Height;
            public ushort OutlineThickness;
            public ushort Opacity;
            public Color OutlineColor;
            public Color FillColor;
            public bool IsEllipse;

            public ShapeData(int x, int y, int width, int height, ushort outlineThickness, ushort opacity, Color outlineColor, Color fillColor, bool isEllipse)
            {
                X = x;
                Y = y;
                Width = width;
                Height = height;
                OutlineThickness = outlineThickness;
                Opacity = opacity;
                OutlineColor = outlineColor;
                FillColor = fillColor;
                IsEllipse = isEllipse;
            }
        }

        private readonly int _screenLeft;
        private readonly int _panelWidth;
        private readonly int _panelHeight;
        private readonly Random _random = new Random();
        private readonly ShapeData[] _shapes = new ShapeData[AccumulatedShapeCount];
        private bool _isAnimating;
        private bool _nextShapeQueued;
        private AnimationPhase _phase;
        private int _shapeCount;

        public ShapesPanel(int screenLeft, int panelWidth, int panelHeight)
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
            if (_isAnimating)
            {
                return;
            }

            _isAnimating = true;
            _phase = AnimationPhase.ClearAccumulation;
            _shapeCount = 0;
            Visibility = Visibility.Visible;
            Invalidate();
        }

        public void Stop()
        {
            _isAnimating = false;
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

        public override void OnRender(DrawingContext dc)
        {
            if (_phase == AnimationPhase.ClearAccumulation)
            {
                dc.Bitmap.FillRectangle(_screenLeft, 0, _panelWidth, _panelHeight, Color.Black);
                DrawHeader(dc);
            }
            else
            {
                for (int index = 0; index < _shapeCount; index++)
                {
                    DrawShape(dc, _shapes[index]);
                }
            }

            if (_isAnimating && !_nextShapeQueued)
            {
                _nextShapeQueued = true;
                Dispatcher.BeginInvoke(new DispatcherOperationCallback(AdvanceAnimationAfterRender), null);
            }
        }

        private void DrawHeader(DrawingContext dc)
        {
            DiagnosticSample.DrawHeader(dc.Bitmap, _screenLeft, _panelWidth, "8 - SHAPES", "Filled shapes", "100 then clear");
        }

        private object AdvanceAnimationAfterRender(object state)
        {
            _nextShapeQueued = false;
            if (!_isAnimating)
            {
                return null;
            }

            switch (_phase)
            {
                case AnimationPhase.Accumulating:
                    if (_shapeCount < AccumulatedShapeCount)
                    {
                        AddRandomShape();
                    }
                    else
                    {
                        _phase = AnimationPhase.ClearAccumulation;
                        Invalidate();
                    }
                    break;

                case AnimationPhase.ClearAccumulation:
                    _phase = AnimationPhase.Accumulating;
                    _shapeCount = 0;
                    AddRandomShape();
                    break;
            }

            return null;
        }

        private void AddRandomShape()
        {
            int availableHeight = _panelHeight - HeaderHeight;
            if (_panelWidth <= 0 || availableHeight <= 0)
            {
                return;
            }

            int maximumDimension = Min(_panelWidth, availableHeight);
            int minimumDimension = maximumDimension < 12 ? 1 : 12;
            int width = RandomRange(minimumDimension, maximumDimension + 1);
            int height = RandomRange(minimumDimension, maximumDimension + 1);
            bool isEllipse = _random.Next(3) == 2;
            if (_random.Next(2) == 0)
            {
                height = width;
                isEllipse = false;
            }

            int x = _random.Next(_panelWidth - width + 1);
            int y = HeaderHeight + _random.Next(availableHeight - height + 1);
            Color fillColor = Color.FromArgb(_random.Next(256), _random.Next(256), _random.Next(256));
            Color outlineColor = Color.FromArgb(_random.Next(256), _random.Next(256), _random.Next(256));
            ushort opacity = (ushort)_random.Next(256);
            ushort outlineThickness = (ushort)(_random.Next(3) + 1);

            ShapeData shape = new ShapeData(x, y, width, height, outlineThickness, opacity, outlineColor, fillColor, isEllipse);
            _shapes[_shapeCount] = shape;
            _shapeCount++;

            int margin = outlineThickness + 1;
            InvalidateRect(x - margin, y - margin, width + margin * 2, height + margin * 2);
        }

        private void DrawShape(DrawingContext dc, ShapeData shape)
        {
            int x = _screenLeft + shape.X;
            if (shape.IsEllipse)
            {
                dc.Bitmap.DrawEllipse(shape.OutlineColor, shape.OutlineThickness,
                    x, shape.Y, shape.Width, shape.Height,
                    shape.FillColor, 0, 0, shape.FillColor, 0, 0, shape.Opacity);
            }
            else
            {
                dc.Bitmap.DrawRectangle(shape.OutlineColor, shape.OutlineThickness,
                    x, shape.Y, shape.Width, shape.Height, 0, 0,
                    shape.FillColor, 0, 0, shape.FillColor, 0, 0, shape.Opacity);
            }
        }

        private int RandomRange(int minimum, int maximum)
        {
            if (maximum <= minimum)
            {
                return minimum;
            }

            return minimum + _random.Next(maximum - minimum);
        }

        private static int Min(int first, int second)
        {
            return first < second ? first : second;
        }
    }
}
