using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Input;
using nanoFramework.UI.Threading;
using System.Drawing;
using System.Threading;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Console", 10)]
    public sealed class ConsolePanel : Canvas, IDiagnosticTest
    {
        private const int HeaderHeight = 84;
        private const int QuickLineCount = 20;
        private const int SlowLineCount = 40;
        private const int LinesPerSecond = 6;
        private const int CyclePauseMilliseconds = 750;
        private const int StatusHeight = 24;
        private const int GradientHeight = 40;
        private const int GradientTop = HeaderHeight + StatusHeight;

        private readonly int _screenLeft;
        private readonly int _panelWidth;
        private readonly int _panelHeight;
        private readonly Font[] _cycleFonts = new Font[]
        {
            Resource1.GetFont(Resource1.FontResources.small),
            Resource1.GetFont(Resource1.FontResources.Verdana20),
            Resource1.GetFont(Resource1.FontResources.comicsansms16),
            Resource1.GetFont(Resource1.FontResources.DotMatrix24)
        };
        private readonly string[] _cycleFontNames = new string[] { "Small", "Verdana20", "ComicSansMS16", "DotMatrix24" };
        private static readonly Color[] GradientColors = new Color[]
        {
            Color.Red, Color.Yellow, Color.Lime, Color.Cyan, Color.Blue, Color.Magenta, Color.Red
        };
        private readonly ScrollViewer _scrollViewer;
        private TextFlow _log;
        private Font _currentFont;
        private int _fontIndex;
        private Timer _cycleTimer;
        private int _runId;
        private int _lineCount;
        private int _slowLineCount;
        private int _selectedColorX;
        private Color _selectedTextColor = Color.White;
        private bool _isSelectingColor;
        private bool _isActive;
        private bool _slowCallbackQueued;
        private bool _renderFull = true;

        private sealed class PendingLine
        {
            public int RunId;
            public string Text;
            public Font Font;

            public PendingLine(int runId, string text, Font font)
            {
                RunId = runId;
                Text = text;
                Font = font;
            }
        }

        public ConsolePanel(int screenLeft, int panelWidth, int panelHeight)
        {
            _screenLeft = screenLeft;
            _panelWidth = panelWidth;
            _panelHeight = panelHeight;
            Width = panelWidth;
            Height = panelHeight;

            _scrollViewer = new ScrollViewer
            {
                Width = panelWidth,
                Height = panelHeight - HeaderHeight - StatusHeight - GradientHeight,
                ScrollingStyle = ScrollingStyle.Last,
                LineHeight = _cycleFonts[0].Height
            };
            Canvas.SetLeft(_scrollViewer, 0);
            Canvas.SetTop(_scrollViewer, GradientTop + GradientHeight);
            _selectedColorX = panelWidth / 2;
            _selectedTextColor = GetGradientColor(_selectedColorX);
            Children.Add(_scrollViewer);
            CreateLog();
            Visibility = nanoFramework.Presentation.Visibility.Collapsed;
        }

        public void Start()
        {
            _runId++;
            if (_cycleTimer != null)
            {
                _cycleTimer.Dispose();
                _cycleTimer = null;
            }

            _slowCallbackQueued = false;
            _isSelectingColor = false;
            _selectedColorX = _panelWidth / 2;
            _selectedTextColor = GetGradientColor(_selectedColorX);
            _isActive = true;
            _fontIndex = 0;
            _currentFont = _cycleFonts[_fontIndex];
            _scrollViewer.LineHeight = _currentFont.Height;
            Visibility = nanoFramework.Presentation.Visibility.Visible;
            BeginCycle();
        }

        public void Stop()
        {
            _isActive = false;
            _runId++;
            _slowCallbackQueued = false;
            if (_cycleTimer != null)
            {
                _cycleTimer.Dispose();
                _cycleTimer = null;
            }

            _isSelectingColor = false;
            Visibility = nanoFramework.Presentation.Visibility.Collapsed;
        }

        protected override void OnTouchDown(TouchEventArgs e)
        {
            base.OnTouchDown(e);
            int x;
            int y;
            e.GetPosition((UIElement)this, 0, out x, out y);
            if (y >= GradientTop && y < GradientTop + GradientHeight)
            {
                _isSelectingColor = true;
                SelectTextColor(x);
                e.Handled = true;
            }
        }

        protected override void OnTouchMove(TouchEventArgs e)
        {
            base.OnTouchMove(e);
            if (!_isSelectingColor)
            {
                return;
            }

            int x;
            int y;
            e.GetPosition((UIElement)this, 0, out x, out y);
            SelectTextColor(x);
            e.Handled = true;
        }

        protected override void OnTouchUp(TouchEventArgs e)
        {
            base.OnTouchUp(e);
            if (_isSelectingColor)
            {
                _isSelectingColor = false;
                e.Handled = true;
            }
        }

        public void WriteLine(string s)
        {
            Dispatcher.BeginInvoke(new DispatcherOperationCallback(InvokedWriteLine), new PendingLine(_runId, s, _currentFont));
        }

        public override void OnRender(DrawingContext dc)
        {
            if (_renderFull)
            {
                _renderFull = false;
                dc.Bitmap.FillRectangle(_screenLeft, 0, _panelWidth,
                    GradientTop + GradientHeight, Color.Black);
                DiagnosticSample.DrawHeader(dc.Bitmap, _screenLeft, _panelWidth,
                    "12 - CONSOLE", "Queued text output", "Touch gradient to color text");
            }

            DrawStatus(dc.Bitmap);
            DrawColorGradient(dc.Bitmap);
        }

        private object InvokedWriteLine(object state)
        {
            PendingLine line = (PendingLine)state;
            if (_isActive && line.RunId == _runId)
            {
                AddLine(line.Text, line.Font);
            }

            return null;
        }

        private void BeginCycle()
        {
            _lineCount = 0;
            _slowLineCount = 0;
            _slowCallbackQueued = false;
            _log.TextRuns.Clear();
            _scrollViewer.VerticalOffset = 0;
            _renderFull = true;
            Invalidate();

            for (int line = 1; line <= QuickLineCount; line++)
            {
                WriteLine("Quick line " + line.ToString() + " - immediate batch");
            }

            _cycleTimer = new Timer(OnCycleTimer, null, 1000 / LinesPerSecond, 1000 / LinesPerSecond);
        }

        private void OnCycleTimer(object state)
        {
            if (_isActive && !_slowCallbackQueued)
            {
                _slowCallbackQueued = true;
                Dispatcher.BeginInvoke(new DispatcherOperationCallback(AddSlowLine), _runId);
            }
        }

        private object AddSlowLine(object state)
        {
            _slowCallbackQueued = false;
            int runId = (int)state;
            if (!_isActive || runId != _runId)
            {
                return null;
            }

            _slowLineCount++;
            AddLine("Slow line " + _slowLineCount.ToString() + " of " + SlowLineCount.ToString() + " - scrolling", _currentFont);
            if (_slowLineCount >= SlowLineCount)
            {
                _cycleTimer.Dispose();
                _cycleTimer = null;
                Dispatcher.BeginInvoke(new DispatcherOperationCallback(FinishCycle), runId);
            }

            return null;
        }

        private object FinishCycle(object state)
        {
            int runId = (int)state;
            if (!_isActive || runId != _runId)
            {
                return null;
            }

            _log.TextRuns.Clear();
            _lineCount = 0;
            _scrollViewer.VerticalOffset = 0;
            _fontIndex++;
            if (_fontIndex >= _cycleFonts.Length)
            {
                _fontIndex = 0;
            }

            _currentFont = _cycleFonts[_fontIndex];
            _scrollViewer.LineHeight = _currentFont.Height;
            _renderFull = true;
            Invalidate();

            _cycleTimer = new Timer(OnNextCycleTimer, runId, CyclePauseMilliseconds, Timeout.Infinite);
            return null;
        }

        private void OnNextCycleTimer(object state)
        {
            Dispatcher.BeginInvoke(new DispatcherOperationCallback(BeginNextCycle), state);
        }

        private object BeginNextCycle(object state)
        {
            int runId = (int)state;
            if (_isActive && runId == _runId)
            {
                _cycleTimer = null;
                BeginCycle();
            }

            return null;
        }

        private void AddLine(string text, Font font)
        {
            _log.TextRuns.Add(new TextRun(text, font, _selectedTextColor));
            _log.TextRuns.Add(TextRun.EndOfLine);
            _lineCount++;
            _scrollViewer.LineDown();
            InvalidateRect(0, HeaderHeight, _panelWidth, StatusHeight);
        }

        private void SelectTextColor(int x)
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
            _selectedTextColor = GetGradientColor(x);
            InvalidateRect(0, GradientTop, _panelWidth, GradientHeight);
        }

        private void DrawStatus(Bitmap bitmap)
        {
            bitmap.FillRectangle(_screenLeft, HeaderHeight, _panelWidth, StatusHeight, Color.Black);
            bitmap.DrawText("Lines: " + _lineCount.ToString() + "  Font: " + _cycleFontNames[_fontIndex],
                _cycleFonts[0], Color.Cyan, _screenLeft + 5, HeaderHeight + 4);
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

        private void CreateLog()
        {
            _log = new TextFlow();
            _log.HorizontalAlignment = nanoFramework.Presentation.HorizontalAlignment.Left;
            _log.VerticalAlignment = nanoFramework.Presentation.VerticalAlignment.Top;
            _scrollViewer.Child = _log;
        }
    }
}

