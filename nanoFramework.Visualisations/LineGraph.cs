using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Input;
using nanoFramework.UI.Threading;
using System;
using System.Drawing;
using System.Threading;
using nanoFramework.Presentation;

namespace nanoFramework.Visualisations
{
    public class LineGraph : Graph
    {

        private const int OverviewBarHeight = 10;
        private const int OverviewBarWidthPercent = 15;
        private const int OverviewBarRightMargin = 12;
        private const int OverviewBarVerticalGap = 6;
        private const int OverviewBarMargin = 12;

        private readonly Pen _overviewBorderPen =
            new Pen(Color.Orange, 1);

        private readonly Pen _overviewFillPen =
            new Pen(Color.Orange, 1);

        private readonly SolidColorBrush _overviewFillBrush =
            new SolidColorBrush(Color.Orange);
        private const int MarkerSize = 4;
        private const int ResumeSwipeDistance = 60;
        private const int DragRefreshIntervalMs = 33;
        private const int PausedBorderWidth = 3;

        private const string PausedMessage =
            "PAUSED - Swipe down to resume live view";

        private readonly Pen _pausedBorderPen =
            new Pen(Color.Orange, PausedBorderWidth);

        private bool _isPaused;
        private bool _isDragging;

        private int _touchStartX;
        private int _touchDownX;
        private int _touchDownY;

        private double _pausedLastX;

        private double _dragRemainder;
        private double _dragSensitivity = 2.0;

        private Timer _dragRefreshTimer;
        private  bool _dragRefreshQueued;
        private  bool _dragRefreshNeeded;

        // ------------------------------------------------------------
        // Properties
        // ------------------------------------------------------------

        public bool IsPaused
        {
            get
            {
                return _isPaused;
            }
        }

        public double DragSensitivity
        {
            get
            {
                return _dragSensitivity;
            }

            set
            {
                if (value <= 0 ||
                    double.IsNaN(value) ||
                    double.IsInfinity(value))
                {
                    throw new ArgumentOutOfRangeException(
                        "DragSensitivity");
                }

                _dragSensitivity = value;
            }
        }

        public LineGraph()
        {
        }

        // ------------------------------------------------------------
        // Rendering
        // ------------------------------------------------------------

        protected override void Render(DrawingContext dc)
        {
            base.Render(dc);

            if (!_isPaused)
            {
                return;
            }

            DrawOverviewBar(dc);
            DrawPausedIndicator(dc);
        }

        protected override void DrawSeries(DrawingContext dc)
        {
            for (int i = 0; i < SeriesCount; i++)
            {
                DataSeries series = GetSeries(i);

                if (series == null || !series.Visible ||
                    series.Count == 0)
                {
                    continue;
                }

                int firstIndex;
                int count;

                GetVisibleRange(
                    series,
                    out firstIndex,
                    out count);

                if (count == 0)
                {
                    continue;
                }

                if (count == 1)
                {
                    // Suppress cross for rolling buffers.
                    if (series.Buffer == null)
                    {
                        DrawSinglePoint(
                            dc,
                            series,
                            firstIndex);
                    }

                    continue;
                }

                DrawLineSeries(
                    dc,
                    series,
                    firstIndex,
                    count);
            }
        }

        private void DrawSinglePoint(
            DrawingContext dc,
            DataSeries series,
            int index)
        {
            DataPoint point = series.GetPoint(index);

            if (!IsValidPoint(point))
            {
                return;
            }

            double px = TransformXDouble(point.X);
            double py = TransformYDouble(point.Y);

            if (!IsFinite(px) || !IsFinite(py))
            {
                return;
            }

            int left = PlotArea.X;
            int top = PlotArea.Y;
            int right = left + PlotArea.Width - 1;
            int bottom = top + PlotArea.Height - 1;

            if (px < left || px > right ||
                py < top || py > bottom)
            {
                return;
            }

            int x = (int)px;
            int y = (int)py;

            int x1 = x - MarkerSize;
            int x2 = x + MarkerSize;
            int y1 = y - MarkerSize;
            int y2 = y + MarkerSize;

            if (x1 < left) { x1 = left; }
            if (x2 > right) { x2 = right; }
            if (y1 < top) { y1 = top; }
            if (y2 > bottom) { y2 = bottom; }

            Pen pen = series.LinePen;

            dc.DrawLine(pen, x1, y, x2, y);
            dc.DrawLine(pen, x, y1, x, y2);
        }

        private void DrawLineSeries(
            DrawingContext dc,
            DataSeries series,
            int firstIndex,
            int count)
        {
            Pen linePen = series.LinePen;

            int endIndex = firstIndex + count;

            DataPoint previous = series.GetPoint(firstIndex);

            for (int i = firstIndex + 1; i < endIndex; i++)
            {
                DataPoint current = series.GetPoint(i);

                if (IsValidPoint(previous) &&
                    IsValidPoint(current))
                {
                    double x1 = TransformXDouble(previous.X);
                    double y1 = TransformYDouble(previous.Y);

                    double x2 = TransformXDouble(current.X);
                    double y2 = TransformYDouble(current.Y);

                    if (IsFinite(x1) && IsFinite(y1) &&
                        IsFinite(x2) && IsFinite(y2))
                    {
                        if (ClipLine(
                            ref x1,
                            ref y1,
                            ref x2,
                            ref y2))
                        {
                            dc.DrawLine(
                                linePen,
                                (int)x1,
                                (int)y1,
                                (int)x2,
                                (int)y2);
                        }
                    }
                }

                previous = current;
            }
        }

        // ------------------------------------------------------------
        // Coordinate transformations
        // ------------------------------------------------------------

        private double TransformXDouble(double x)
        {
            double range = XAxis.Maximum - XAxis.Minimum;

            if (!IsFinite(range) || range <= 0 ||
                PlotArea.Width <= 1)
            {
                return PlotArea.X;
            }

            return PlotArea.X +
                ((x - XAxis.Minimum) / range) *
                (PlotArea.Width - 1);
        }

        private double TransformYDouble(double y)
        {
            double range = YAxis.Maximum - YAxis.Minimum;

            if (!IsFinite(range) || range <= 0 ||
                PlotArea.Height <= 1)
            {
                return PlotArea.Y;
            }

            return PlotArea.Y + PlotArea.Height - 1 -
                ((y - YAxis.Minimum) / range) *
                (PlotArea.Height - 1);
        }

        private static bool IsValidPoint(DataPoint point)
        {
            return IsFinite(point.X) && IsFinite(point.Y);
        }

        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) &&
                   !double.IsInfinity(value);
        }

        // ------------------------------------------------------------
        // Line clipping
        // ------------------------------------------------------------

        private bool ClipLine(
            ref double x1,
            ref double y1,
            ref double x2,
            ref double y2)
        {
            double left = PlotArea.X;
            double top = PlotArea.Y;
            double right = PlotArea.X + PlotArea.Width - 1;
            double bottom = PlotArea.Y + PlotArea.Height - 1;

            double dx = x2 - x1;
            double dy = y2 - y1;

            if (!IsFinite(dx) || !IsFinite(dy))
            {
                return false;
            }

            double t0 = 0;
            double t1 = 1;

            if (!ClipTest(-dx, x1 - left, ref t0, ref t1) ||
                !ClipTest(dx, right - x1, ref t0, ref t1) ||
                !ClipTest(-dy, y1 - top, ref t0, ref t1) ||
                !ClipTest(dy, bottom - y1, ref t0, ref t1))
            {
                return false;
            }

            double startX = x1;
            double startY = y1;

            x1 = startX + t0 * dx;
            y1 = startY + t0 * dy;

            x2 = startX + t1 * dx;
            y2 = startY + t1 * dy;

            return IsFinite(x1) && IsFinite(y1) &&
                   IsFinite(x2) && IsFinite(y2);
        }

        private static bool ClipTest(
            double p,
            double q,
            ref double t0,
            ref double t1)
        {
            if (p == 0)
            {
                return q >= 0;
            }

            double r = q / p;

            if (!IsFinite(r))
            {
                return false;
            }

            if (p < 0)
            {
                if (r > t1)
                {
                    return false;
                }

                if (r > t0)
                {
                    t0 = r;
                }
            }
            else
            {
                if (r < t0)
                {
                    return false;
                }

                if (r < t1)
                {
                    t1 = r;
                }
            }

            return true;
        }

        // ------------------------------------------------------------
        // Pause and resume
        // ------------------------------------------------------------

        public void Pause()
        {
            if (_isPaused)
            {
                return;
            }

            if (ViewMode != GraphViewMode.Windowed)
            {
                return;
            }

            DataSeries series = GetNavigationSeries();

            if (series == null || series.Count == 0)
            {
                return;
            }

            _pausedLastX =
                series.GetPoint(series.Count - 1).X;

            _isPaused = true;

            Refresh();
        }

        public void Resume()
        {
            bool wasPaused = _isPaused;

            _isPaused = false;
            _isDragging = false;

            StopDragRefreshTimer();

            _dragRemainder = 0;

            // Restore automatic Y-axis scaling.
            YAxis.AutoScale = true;

            if (wasPaused)
            {
                Refresh();
            }
        }

        private DataSeries GetNavigationSeries()
        {
            for (int i = 0; i < SeriesCount; i++)
            {
                DataSeries series = GetSeries(i);

                if (series != null && series.Visible &&
                    series.Count > 0)
                {
                    return series;
                }
            }

            return null;
        }

        // ------------------------------------------------------------
        // Historical data lookup
        // ------------------------------------------------------------

        private int FindPointAtOrBefore(
            DataSeries series,
            double x)
        {
            int left = 0;
            int right = series.Count - 1;
            int result = -1;

            while (left <= right)
            {
                int middle =
                    left + (right - left) / 2;

                DataPoint point =
                    series.GetPoint(middle);

                if (point.X <= x)
                {
                    result = middle;
                    left = middle + 1;
                }
                else
                {
                    right = middle - 1;
                }
            }

            return result;
        }

        // ------------------------------------------------------------
        // Visible range
        // ------------------------------------------------------------

        protected override void GetVisibleRange(
            DataSeries series,
            out int firstIndex,
            out int count)
        {
            base.GetVisibleRange(
                series,
                out firstIndex,
                out count);

            if (!_isPaused ||
                ViewMode != GraphViewMode.Windowed ||
                series == null ||
                series.Count == 0)
            {
                return;
            }

            int lastIndex = FindPointAtOrBefore(
                series,
                _pausedLastX);

            // Selected data may have been overwritten.
            if (lastIndex < 0)
            {
                lastIndex = 0;
            }

            count = VisiblePointCount;

            if (count > lastIndex + 1)
            {
                count = lastIndex + 1;
            }

            firstIndex = lastIndex - count + 1;
        }

        // ------------------------------------------------------------
        // Historical navigation
        // ------------------------------------------------------------

        private void ScrollBy(int pointOffset)
        {
            if (!_isPaused || pointOffset == 0)
            {
                return;
            }

            DataSeries series = GetNavigationSeries();

            if (series == null || series.Count == 0)
            {
                return;
            }

            int lastIndex = FindPointAtOrBefore(
                series,
                _pausedLastX);

            if (lastIndex < 0)
            {
                lastIndex = 0;
            }

            int newIndex = lastIndex + pointOffset;

            int minimumIndex = VisiblePointCount - 1;

            if (minimumIndex >= series.Count)
            {
                minimumIndex = series.Count - 1;
            }

            if (newIndex < minimumIndex)
            {
                newIndex = minimumIndex;
            }

            if (newIndex >= series.Count)
            {
                newIndex = series.Count - 1;
            }

            double newX = series.GetPoint(newIndex).X;

            if (newX == _pausedLastX)
            {
                return;
            }

            _pausedLastX = newX;

            Refresh();
        }

        // ------------------------------------------------------------
        // Touch handling
        // ------------------------------------------------------------

        protected override void OnTouchDown(TouchEventArgs e)
        {
            base.OnTouchDown(e);

            if (ViewMode != GraphViewMode.Windowed)
            {
                return;
            }

            int x;
            int y;

            e.GetPosition((UIElement)this, 0, out x, out y);

            if (x < PlotArea.X ||
                x >= PlotArea.X + PlotArea.Width ||
                y < PlotArea.Y ||
                y >= PlotArea.Y + PlotArea.Height)
            {
                return;
            }

            if (!_isPaused)
            {
                Pause();
            }

            if (!_isPaused)
            {
                return;
            }

            _isDragging = true;

            _touchStartX = x;
            _touchDownX = x;
            _touchDownY = y;

            _dragRemainder = 0;
            _dragRefreshNeeded = false;

            if (_dragRefreshTimer == null)
            {
                _dragRefreshTimer = new Timer(
                    OnDragRefreshTimer,
                    null,
                    0,
                    DragRefreshIntervalMs);
            }

            e.Handled = true;
        }

        protected override void OnTouchMove(TouchEventArgs e)
        {
            base.OnTouchMove(e);

            if (!_isPaused || !_isDragging)
            {
                return;
            }

            int x;
            int y;

            e.GetPosition((UIElement)this, 0, out x, out y);

            int totalX = x - _touchDownX;
            int totalY = y - _touchDownY;

            // Swipe down to resume live display.
            if (totalY >= ResumeSwipeDistance &&
                totalY > Math.Abs(totalX))
            {
                Resume();

                e.Handled = true;
                return;
            }

            int deltaX = x - _touchStartX;
            _touchStartX = x;

            int plotWidth = PlotArea.Width;

            if (plotWidth <= 0)
            {
                e.Handled = true;
                return;
            }

            // Convert pixels to fractional point movement.
            double movement =
                deltaX * VisiblePointCount *
                _dragSensitivity / plotWidth;

            _dragRemainder += movement;

            int pointOffset = (int)_dragRemainder;

            if (pointOffset != 0)
            {
                // Drag right to show older readings.
                ScrollBy(-pointOffset);

                _dragRemainder -= pointOffset;
            }

            e.Handled = true;
        }

        protected override void OnTouchUp(TouchEventArgs e)
        {
            base.OnTouchUp(e);

            if (!_isDragging)
            {
                return;
            }

            _isDragging = false;

            StopDragRefreshTimer();

            // Remain paused for additional swipes.
            Refresh();

            e.Handled = true;
        }

        // ------------------------------------------------------------
        // Drag refresh scheduling
        // ------------------------------------------------------------

        private void RequestDragRefresh()
        {
            _dragRefreshNeeded = true;
        }

        private void OnDragRefreshTimer(object state)
        {
            if (!_isDragging || _dragRefreshQueued)
            {
                return;
            }

            if (!_dragRefreshNeeded)
            {
                return;
            }

            _dragRefreshQueued = true;

            Dispatcher.BeginInvoke(
                new DispatcherOperationCallback(
                    RefreshDragOnDispatcher),
                null);
        }

        private object RefreshDragOnDispatcher(object state)
        {
            _dragRefreshQueued = false;

            if (!_isDragging || !_isPaused)
            {
                return null;
            }

            if (!_dragRefreshNeeded)
            {
                return null;
            }

            _dragRefreshNeeded = false;

            Refresh();

            return null;
        }

        private void StopDragRefreshTimer()
        {
            if (_dragRefreshTimer != null)
            {
                _dragRefreshTimer.Dispose();
                _dragRefreshTimer = null;
            }

            _dragRefreshNeeded = false;
        }

        // ------------------------------------------------------------
        // Paused indicator
        // ------------------------------------------------------------

        private void DrawPausedIndicator(DrawingContext dc)
        {
            int width = ActualWidth;
            int height = ActualHeight;

            if (width <= 0 || height <= 0)
            {
                return;
            }

            dc.DrawRectangle(
                null,
                _pausedBorderPen,
                1,
                1,
                width - 2,
                height - 2);

            Font font =
                Fonts == null ? null : Fonts.AxisValues;

            if (font == null)
            {
                return;
            }

            int textWidth =
                TextHelper.GetTextWidth(font, PausedMessage);

            int x = width - textWidth - 12;
            int y = 8;

            if (x < 8)
            {
                x = 8;
            }

            dc.DrawText(
                PausedMessage,
                font,
                Color.Orange,
                x,
                y);
        }

        private void DrawOverviewBar(DrawingContext dc)
        {
            if (!_isPaused ||
                ViewMode != GraphViewMode.Windowed)
            {
                return;
            }

            DataSeries series = GetNavigationSeries();

            if (series == null || series.Count == 0)
            {
                return;
            }

            int firstIndex;
            int visibleCount;

            GetVisibleRange(
                series,
                out firstIndex,
                out visibleCount);

            int totalCount = series.Count;

            if (visibleCount <= 0 || totalCount <= 0)
            {
                return;
            }

            // Bar occupies 15% of the graph width.
            int barWidth =
                ActualWidth * OverviewBarWidthPercent / 100;

            int barHeight = OverviewBarHeight;

            if (barWidth < 20)
            {
                barWidth = 20;
            }

            // Align to the right edge of the graph.
            int barX =
                ActualWidth - barWidth - OverviewBarRightMargin;

            // Position below the paused message.
            Font font = Fonts == null ? null : Fonts.AxisValues;

            int textHeight = font == null
                ? 12
                : TextHelper.GetTextHeight(font);

            int barY =
                8 + textHeight + OverviewBarVerticalGap;

            if (barX < 2 || barY + barHeight >= ActualHeight)
            {
                return;
            }

            // Outline represents all retained readings.
            dc.DrawRectangle(
                null,
                _overviewBorderPen,
                barX,
                barY,
                barWidth,
                barHeight);

            int innerWidth = barWidth - 2;

            if (innerWidth <= 0)
            {
                return;
            }

            // Width represents the visible proportion.
            int fillWidth =
                (int)((long)visibleCount * innerWidth /
                totalCount);

            if (fillWidth < 2)
            {
                fillWidth = 2;
            }

            if (fillWidth > innerWidth)
            {
                fillWidth = innerWidth;
            }

            // Position represents the selected history.
            int fillX = barX + 1 +
                (int)((long)firstIndex * innerWidth /
                totalCount);

            int maximumX =
                barX + 1 + innerWidth - fillWidth;

            if (fillX > maximumX)
            {
                fillX = maximumX;
            }

            // Draw filled window indicator.
            dc.DrawRectangle(
                _overviewFillBrush,
                _overviewFillPen,
                fillX,
                barY + 1,
                fillWidth,
                barHeight - 2);
        }
    }
}