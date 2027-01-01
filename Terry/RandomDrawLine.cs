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
    [Diagnostic("Random Lines", 3)]
    public sealed class RandomDrawLine : Canvas, IDiagnosticTest
    {
        private const int AccumulatedLineCount = 100;
        private const int MaximumLineThickness = 25;
        private const int HeaderHeight = 84;

        private enum AnimationPhase
        {
            Accumulating,
            ClearAccumulation
        }

        private struct LineData
        {
            public int StartX;
            public int StartY;
            public int EndX;
            public int EndY;
            public ushort Thickness;
            public Color Color;

            public LineData(int startX, int startY, int endX, int endY, ushort thickness, Color color)
            {
                StartX = startX;
                StartY = startY;
                EndX = endX;
                EndY = endY;
                Thickness = thickness;
                Color = color;
            }
        }

        private readonly int _screenLeft;
        private readonly int _panelWidth;
        private readonly int _panelHeight;
        private readonly Random _random = new Random();
        private readonly LineData[] _lines = new LineData[AccumulatedLineCount];
        private bool _isAnimating;
        private bool _nextLineQueued;
        private AnimationPhase _phase;
        private int _lineCount;

        public RandomDrawLine(int screenLeft, int panelWidth, int panelHeight)
        {
            _screenLeft = screenLeft;
            _panelWidth = panelWidth;
            _panelHeight = panelHeight;
            Width = panelWidth;
            Height = panelHeight;

            this.Visibility = nanoFramework.Presentation.Visibility.Collapsed;
        }

        public void Start()
        {
            if (_isAnimating)
            {
                return;
            }

            _isAnimating = true;
            _phase = AnimationPhase.ClearAccumulation;
            _lineCount = 0;
            this.Visibility = nanoFramework.Presentation.Visibility.Visible;
            Invalidate();
        }

        public void Stop()
        {
            _isAnimating = false;
            this.Visibility = nanoFramework.Presentation.Visibility.Collapsed;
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
                DrawBackground(dc);
            }
            else
            {
                for (int i = 0; i < _lineCount; i++)
                {
                    DrawLine(dc, _lines[i]);
                }
            }

            if (_isAnimating && !_nextLineQueued)
            {
                _nextLineQueued = true;
                Dispatcher.BeginInvoke(new DispatcherOperationCallback(AdvanceAnimationAfterRender), null);
            }
        }

        private object AdvanceAnimationAfterRender(object state)
        {
            _nextLineQueued = false;
            if (!_isAnimating)
            {
                return null;
            }

            switch (_phase)
            {
                case AnimationPhase.Accumulating:
                    if (_lineCount < AccumulatedLineCount)
                    {
                        AddAccumulatedLine();
                    }
                    else
                    {
                        _phase = AnimationPhase.ClearAccumulation;
                        Invalidate();
                    }
                    break;

                case AnimationPhase.ClearAccumulation:
                    _phase = AnimationPhase.Accumulating;
                    _lineCount = 0;
                    AddAccumulatedLine();
                    break;
            }

            return null;
        }

        private void AddAccumulatedLine()
        {
            LineData line = CreateRandomLine(MaximumLineThickness);
            _lines[_lineCount] = line;
            _lineCount++;

            int margin = line.Thickness + 2;
            int left = Min(line.StartX, line.EndX) - margin;
            int top = Min(line.StartY, line.EndY) - margin;
            int right = Max(line.StartX, line.EndX) + margin;
            int bottom = Max(line.StartY, line.EndY) + margin;
            InvalidateRect(left, top, right - left + 1, bottom - top + 1);
        }

        private LineData CreateRandomLine(int maximumThickness)
        {
            int drawingHeight = _panelHeight - HeaderHeight;
            return new LineData(
                _random.Next(_panelWidth),
                HeaderHeight + _random.Next(drawingHeight),
                _random.Next(_panelWidth),
                HeaderHeight + _random.Next(drawingHeight),
                (ushort)(_random.Next(maximumThickness) + 1),
                Color.FromArgb(_random.Next(256), _random.Next(256), _random.Next(256)));
        }

        private void DrawBackground(DrawingContext dc)
        {
            dc.DrawRectangle(new SolidColorBrush(Color.Black), new Pen(Color.Black), 0, 0, _panelWidth, _panelHeight);
            DiagnosticSample.DrawHeader(dc.Bitmap, _screenLeft, _panelWidth, "5 - RANDOM LINES", "Random lines", "Color + width");
        }

        private static void DrawLine(DrawingContext dc, LineData line)
        {
            dc.DrawLine(new Pen(line.Color, line.Thickness), line.StartX, line.StartY, line.EndX, line.EndY);
        }

        private static int Min(int first, int second)
        {
            return first < second ? first : second;
        }

        private static int Max(int first, int second)
        {
            return first > second ? first : second;
        }
    }
}
