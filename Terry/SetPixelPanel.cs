using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Threading;
using System;
using System.Drawing;
using System.Threading;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Set Pixel", 9)]
    public sealed class SetPixelPanel : Canvas, IDiagnosticTest
    {
        private const int HeaderHeight = 84;
        private const int GroupCount = 80;
        private const int PixelsPerGroup = 125;
        private const int ClusterRadius = 12;
        private const int WaitBeforeDrawingMilliseconds = 500;

        private struct PixelGroup
        {
            public int CenterX;
            public int CenterY;
            public Color Color;
        }

        private readonly int _screenLeft;
        private readonly int _panelWidth;
        private readonly int _panelHeight;
        private readonly PixelGroup[] _groups = new PixelGroup[GroupCount];
        private readonly Random _random = new Random();
        private readonly Font _waitingFont = Resource1.GetFont(Resource1.FontResources.Verdana48b);
        private Timer _startTimer;
        private int _generation;
        private bool _isActive;
        private bool _isWaiting;

        public SetPixelPanel(int screenLeft, int panelWidth, int panelHeight)
        {
            _screenLeft = screenLeft;
            _panelWidth = panelWidth;
            _panelHeight = panelHeight;
            Width = panelWidth;
            Height = panelHeight;
            CreateGroups();
            Visibility = Visibility.Collapsed;
        }

        public void Start()
        {
            _generation++;
            _isActive = true;
            _isWaiting = true;
            if (_startTimer != null)
            {
                _startTimer.Dispose();
            }

            Visibility = Visibility.Visible;
            Invalidate();
            _startTimer = new Timer(OnStartTimer, _generation, WaitBeforeDrawingMilliseconds, Timeout.Infinite);
        }

        public void Stop()
        {
            _isActive = false;
            _isWaiting = false;
            _generation++;
            if (_startTimer != null)
            {
                _startTimer.Dispose();
                _startTimer = null;
            }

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
            dc.Bitmap.FillRectangle(_screenLeft, 0, _panelWidth, _panelHeight, Color.Black);
            DiagnosticSample.DrawHeader(dc.Bitmap, _screenLeft, _panelWidth,
                "11 - SET PIXEL", "Bitmap.SetPixel", "10,000 pixels / 80 colors");

            if (_isWaiting)
            {
                const string message = "Setting 10,000 pixels";
                int textWidth;
                int textHeight;
                _waitingFont.ComputeExtent(message, out textWidth, out textHeight);
                int textX = _screenLeft + (_panelWidth - textWidth) / 2;
                int textY = (_panelHeight - textHeight) / 2;
                dc.Bitmap.DrawText(message, _waitingFont, Color.Red, textX, textY);
                return;
            }

            int drawingHeight = _panelHeight - HeaderHeight;
            if (_panelWidth <= 0 || drawingHeight <= 0)
            {
                return;
            }

            for (int groupIndex = 0; groupIndex < _groups.Length; groupIndex++)
            {
                PixelGroup group = _groups[groupIndex];
                for (int pixelIndex = 0; pixelIndex < PixelsPerGroup; pixelIndex++)
                {
                    int x = group.CenterX + _random.Next(ClusterRadius * 2 + 1) - ClusterRadius;
                    int y = group.CenterY + _random.Next(ClusterRadius * 2 + 1) - ClusterRadius;
                    if (x < 0)
                    {
                        x = 0;
                    }
                    else if (x >= _panelWidth)
                    {
                        x = _panelWidth - 1;
                    }

                    if (y < HeaderHeight)
                    {
                        y = HeaderHeight;
                    }
                    else if (y >= _panelHeight)
                    {
                        y = _panelHeight - 1;
                    }

                    dc.Bitmap.SetPixel(_screenLeft + x, y, group.Color);
                }
            }
        }

        private void OnStartTimer(object state)
        {
            int generation = (int)state;
            Dispatcher.BeginInvoke(new DispatcherOperationCallback(BeginPixelRendering), generation);
        }

        private object BeginPixelRendering(object state)
        {
            int generation = (int)state;
            if (_isActive && generation == _generation)
            {
                _isWaiting = false;
                _startTimer = null;
                Invalidate();
            }

            return null;
        }

        private void CreateGroups()
        {
            int drawingHeight = _panelHeight - HeaderHeight;
            if (_panelWidth <= 0 || drawingHeight <= 0)
            {
                return;
            }

            for (int index = 0; index < _groups.Length; index++)
            {
                _groups[index].CenterX = _random.Next(_panelWidth);
                _groups[index].CenterY = HeaderHeight + _random.Next(drawingHeight);
                _groups[index].Color = Color.FromArgb(
                    _random.Next(256), _random.Next(256), _random.Next(256));
            }
        }
    }
}
