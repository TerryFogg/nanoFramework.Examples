using System;
using System.Drawing;
using System.Threading;

using nanoFramework.Presentation;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Input;
using nanoFramework.UI.Threading;

namespace nanoFramework.Visualisations
{
    public class LineGraph : Graph
    {
        private const int MarkerSize = 4;

        private const int ResumeButtonWidth = 90;
        private const int ResumeButtonHeight = 44;
        private const int ResumeButtonBottomMargin = 10;

        private const int ResumeSwipeDistance = 60;
        private const int DragRefreshIntervalMs = 33;

        private bool _isPaused;
        private bool _isDragging;

        private int _touchStartX;
        private int _touchDownX;
        private int _touchDownY;

        // Retain double for historical data positions.
        private double _pausedLastX;

        // Float is sufficient for screen movement.
        private float _dragRemainder;
        private float _dragSensitivity = 2.0f;

        private Timer _dragRefreshTimer;
        private bool _dragRefreshQueued;
        private bool _dragRefreshNeeded;

        private readonly SolidColorBrush _resumeBrush =
            new SolidColorBrush(Color.DarkGreen);

        private readonly Pen _resumeBorderPen =
            new Pen(Color.White, 1);

        // --------------------------------------------------------
        // Properties
        // --------------------------------------------------------

        protected override bool NavigatorIsPaused
        {
            get { return _isPaused; }
        }

        public bool IsPaused
        {
            get { return _isPaused; }
        }

        public float DragSensitivity
        {
            get { return _dragSensitivity; }

            set
            {
                if (value <= 0 ||
                    float.IsNaN(value) ||
                    float.IsInfinity(value))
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

        // --------------------------------------------------------
        // Data updates
        // --------------------------------------------------------

        public void NotifyDataChanged()
        {
            VerifyAccess();

            if (_isPaused)
            {
                ClampPausedPosition();
            }
            else
            {
                Refresh();
            }
        }

        private void ClampPausedPosition()
        {
            if (!_isPaused)
            {
                return;
            }

            DataSeries series = GetNavigationSeries();

            if (series == null || series.Count == 0)
            {
                return;
            }

            int minimumIndex = VisiblePointCount - 1;

            if (minimumIndex >= series.Count)
            {
                minimumIndex = series.Count - 1;
            }

            double minimumX =
                series.GetPoint(minimumIndex).X;

            if (_pausedLastX < minimumX)
            {
                _pausedLastX = minimumX;
            }
        }

        // --------------------------------------------------------
        // Rendering
        // --------------------------------------------------------

        protected override void DrawSeries(DrawingContext dc)
        {
            for (int i = 0; i < SeriesCount; i++)
            {
                DataSeries series = GetSeries(i);

                if (series == null ||
                    !series.Visible ||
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

        // --------------------------------------------------------
        // Single point
        // --------------------------------------------------------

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

            float xScale;
            float yScale;

            if (!GetScaleFactors(out xScale, out yScale))
            {
                return;
            }

            float px = TransformX(point.X, xScale);
            float py = TransformY(point.Y, yScale);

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

            if (x1 < left)
            {
                x1 = left;
            }

            if (x2 > right)
            {
                x2 = right;
            }

            if (y1 < top)
            {
                y1 = top;
            }

            if (y2 > bottom)
            {
                y2 = bottom;
            }

            Pen pen = series.LinePen;

            dc.DrawLine(pen, x1, y, x2, y);
            dc.DrawLine(pen, x, y1, x, y2);
        }

        // --------------------------------------------------------
        // Optimised line-series rendering
        // --------------------------------------------------------

        private void DrawLineSeries(
            DrawingContext dc,
            DataSeries series,
            int firstIndex,
            int count)
        {
            Pen linePen = series.LinePen;

            int endIndex = firstIndex + count;

            // Calculate scaling once per series.
            float xScale;
            float yScale;

            if (!GetScaleFactors(out xScale, out yScale))
            {
                return;
            }

            // Transform the first point.
            DataPoint previous =
                series.GetPoint(firstIndex);

            bool previousValid =
                IsValidPoint(previous);

            float previousX = 0;
            float previousY = 0;

            if (previousValid)
            {
                previousX =
                    TransformX(previous.X, xScale);

                previousY =
                    TransformY(previous.Y, yScale);

                previousValid =
                    IsFinite(previousX) &&
                    IsFinite(previousY);
            }

            // ----------------------------------------------------
            // Transform each subsequent point only once.
            // ----------------------------------------------------

            for (int i = firstIndex + 1;
                 i < endIndex;
                 i++)
            {
                DataPoint current =
                    series.GetPoint(i);

                bool currentValid =
                    IsValidPoint(current);

                float currentX = 0;
                float currentY = 0;

                if (currentValid)
                {
                    currentX =
                        TransformX(current.X, xScale);

                    currentY =
                        TransformY(current.Y, yScale);

                    currentValid =
                        IsFinite(currentX) &&
                        IsFinite(currentY);
                }

                if (previousValid && currentValid)
                {
                    // Local copies because clipping
                    // modifies the endpoints.
                    float x1 = previousX;
                    float y1 = previousY;

                    float x2 = currentX;
                    float y2 = currentY;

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

                // Reuse this point as the next
                // segment's starting point.
                previousX = currentX;
                previousY = currentY;
                previousValid = currentValid;
            }
        }

        // --------------------------------------------------------
        // Precomputed coordinate scaling
        // --------------------------------------------------------

        private bool GetScaleFactors(
            out float xScale,
            out float yScale)
        {
            xScale = 0;
            yScale = 0;

            if (PlotArea.Width <= 1 ||
                PlotArea.Height <= 1)
            {
                return false;
            }

            double xRange =
                XAxis.Maximum - XAxis.Minimum;

            double yRange =
                YAxis.Maximum - YAxis.Minimum;

            if (!IsFinite(xRange) ||
                !IsFinite(yRange) ||
                xRange <= 0 ||
                yRange <= 0)
            {
                return false;
            }

            xScale =
                (float)((PlotArea.Width - 1) / xRange);

            yScale =
                (float)((PlotArea.Height - 1) / yRange);

            return IsFinite(xScale) &&
                   IsFinite(yScale) &&
                   xScale > 0 &&
                   yScale > 0;
        }

        // --------------------------------------------------------
        // Coordinate transformations
        //
        // Subtract the double-precision axis origin
        // before converting to float.
        //
        // This preserves accuracy when X values are
        // large timestamps or sample positions.
        // --------------------------------------------------------

        private float TransformX(
            double x,
            float scale)
        {
            double relativeX = x - XAxis.Minimum;

            return PlotArea.X +
                (float)relativeX * scale;
        }

        private float TransformY(
            double y,
            float scale)
        {
            double relativeY = y - YAxis.Minimum;

            return PlotArea.Y +
                PlotArea.Height - 1 -
                (float)relativeY * scale;
        }

        // --------------------------------------------------------
        // Validation
        // --------------------------------------------------------

        private static bool IsValidPoint(DataPoint point)
        {
            return IsFinite(point.X) &&
                   IsFinite(point.Y);
        }

        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) &&
                   !double.IsInfinity(value);
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) &&
                   !float.IsInfinity(value);
        }

        // --------------------------------------------------------
        // Float-based line clipping
        // --------------------------------------------------------

        private bool ClipLine(
            ref float x1,
            ref float y1,
            ref float x2,
            ref float y2)
        {
            float left = PlotArea.X;
            float top = PlotArea.Y;

            float right =
                PlotArea.X + PlotArea.Width - 1;

            float bottom =
                PlotArea.Y + PlotArea.Height - 1;

            float dx = x2 - x1;
            float dy = y2 - y1;

            if (!IsFinite(dx) || !IsFinite(dy))
            {
                return false;
            }

            float t0 = 0.0f;
            float t1 = 1.0f;

            if (!ClipTest(
                    -dx, x1 - left, ref t0, ref t1) ||
                !ClipTest(
                    dx, right - x1, ref t0, ref t1) ||
                !ClipTest(
                    -dy, y1 - top, ref t0, ref t1) ||
                !ClipTest(
                    dy, bottom - y1, ref t0, ref t1))
            {
                return false;
            }

            float startX = x1;
            float startY = y1;

            x1 = startX + t0 * dx;
            y1 = startY + t0 * dy;

            x2 = startX + t1 * dx;
            y2 = startY + t1 * dy;

            return IsFinite(x1) &&
                   IsFinite(y1) &&
                   IsFinite(x2) &&
                   IsFinite(y2);
        }

        private static bool ClipTest(
            float p,
            float q,
            ref float t0,
            ref float t1)
        {
            if (p == 0.0f)
            {
                return q >= 0.0f;
            }

            float r = q / p;

            if (!IsFinite(r))
            {
                return false;
            }

            if (p < 0.0f)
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

        // --------------------------------------------------------
        // Pause / Resume
        // --------------------------------------------------------

        public void Pause()
        {
            if (_isPaused ||
                ViewMode != GraphViewMode.Windowed)
            {
                return;
            }

            DataSeries series =
                GetNavigationSeries();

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

                if (series != null &&
                    series.Visible &&
                    series.Count > 0)
                {
                    return series;
                }
            }

            return null;
        }

        // --------------------------------------------------------
        // Historical lookup
        // --------------------------------------------------------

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

        // --------------------------------------------------------
        // Visible range
        // --------------------------------------------------------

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

            int totalCount = series.Count;

            count = VisiblePointCount;

            if (count > totalCount)
            {
                count = totalCount;
            }

            int lastIndex =
                FindPointAtOrBefore(
                    series,
                    _pausedLastX);

            if (lastIndex < 0)
            {
                lastIndex = 0;
            }

            firstIndex = lastIndex - count + 1;

            if (firstIndex < 0)
            {
                firstIndex = 0;
            }

            int maximumStart = totalCount - count;

            if (firstIndex > maximumStart)
            {
                firstIndex = maximumStart;
            }
        }

        // --------------------------------------------------------
        // Historical navigation
        // --------------------------------------------------------

        private void ScrollBy(int pointOffset)
        {
            if (!_isPaused || pointOffset == 0)
            {
                return;
            }

            DataSeries series =
                GetNavigationSeries();

            if (series == null || series.Count == 0)
            {
                return;
            }

            int totalCount = series.Count;

            int visibleCount = VisiblePointCount;

            if (visibleCount > totalCount)
            {
                visibleCount = totalCount;
            }

            int maximumStart =
                totalCount - visibleCount;

            int lastIndex =
                FindPointAtOrBefore(
                    series,
                    _pausedLastX);

            if (lastIndex < 0)
            {
                lastIndex = 0;
            }

            int firstIndex =
                lastIndex - visibleCount + 1;

            if (firstIndex < 0)
            {
                firstIndex = 0;
            }

            if (firstIndex > maximumStart)
            {
                firstIndex = maximumStart;
            }

            int newFirstIndex =
                firstIndex + pointOffset;

            if (newFirstIndex < 0)
            {
                newFirstIndex = 0;
            }

            if (newFirstIndex > maximumStart)
            {
                newFirstIndex = maximumStart;
            }

            if (newFirstIndex == firstIndex)
            {
                return;
            }

            int newLastIndex =
                newFirstIndex + visibleCount - 1;

            _pausedLastX =
                series.GetPoint(newLastIndex).X;

            RequestDragRefresh();
        }

        // --------------------------------------------------------
        // Touch handling
        // --------------------------------------------------------

        protected override void OnTouchDown(TouchEventArgs e)
        {
            if (ViewMode != GraphViewMode.Windowed)
            {
                base.OnTouchDown(e);
                return;
            }

            int x;
            int y;

            e.GetPosition(
                (UIElement)this,
                0,
                out x,
                out y);

            if (IsResumeButtonTouch(x, y))
            {
                Resume();
                e.Handled = true;
                return;
            }

            if (x < PlotArea.X ||
                x >= PlotArea.X + PlotArea.Width ||
                y < PlotArea.Y ||
                y >= PlotArea.Y + PlotArea.Height)
            {
                base.OnTouchDown(e);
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

            e.GetPosition(
                (UIElement)this,
                0,
                out x,
                out y);

            int totalX = x - _touchDownX;
            int totalY = y - _touchDownY;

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

            float movement =
                (float)deltaX *
                VisiblePointCount *
                _dragSensitivity /
                plotWidth;

            _dragRemainder += movement;

            int pointOffset =
                (int)_dragRemainder;

            if (pointOffset != 0)
            {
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

            Refresh();

            e.Handled = true;
        }

        // --------------------------------------------------------
        // Drag refresh scheduling
        // --------------------------------------------------------

        private void RequestDragRefresh()
        {
            _dragRefreshNeeded = true;
        }

        private void OnDragRefreshTimer(object state)
        {
            if (!_isDragging ||
                _dragRefreshQueued ||
                !_dragRefreshNeeded)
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

            if (!_isDragging ||
                !_isPaused ||
                !_dragRefreshNeeded)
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

        // --------------------------------------------------------
        // Resume button
        // --------------------------------------------------------

        private void DrawResumeButton(DrawingContext dc)
        {
            if (!_isPaused ||
                Fonts == null ||
                Fonts.AxisValues == null)
            {
                return;
            }

            int buttonX =
                PlotArea.X + PlotArea.Width -
                ResumeButtonWidth;

            int buttonY =
                ActualHeight -
                ResumeButtonBottomMargin -
                ResumeButtonHeight;

            dc.DrawRectangle(
                _resumeBrush,
                _resumeBorderPen,
                buttonX,
                buttonY,
                ResumeButtonWidth,
                ResumeButtonHeight);

            int textY =
                buttonY +
                (ResumeButtonHeight -
                Fonts.AxisValues.Height) / 2;

            dc.DrawText(
                "RESUME",
                Fonts.AxisValues,
                Color.White,
                buttonX + 12,
                textY);
        }

        protected override void DrawOverlay(DrawingContext dc)
        {
            DrawResumeButton(dc);
        }

        private bool IsResumeButtonTouch(int x, int y)
        {
            if (!_isPaused)
            {
                return false;
            }

            int buttonX =
                PlotArea.X + PlotArea.Width -
                ResumeButtonWidth;

            int buttonY =
                ActualHeight -
                ResumeButtonBottomMargin -
                ResumeButtonHeight;

            return
                x >= buttonX &&
                x < buttonX + ResumeButtonWidth &&
                y >= buttonY &&
                y < buttonY + ResumeButtonHeight;
        }

        // --------------------------------------------------------
        // Diagnostics
        // --------------------------------------------------------

        public int DiagnosticBufferCount
        {
            get
            {
                DataSeries series =
                    GetNavigationSeries();

                return series == null
                    ? 0
                    : series.Count;
            }
        }

        public int DiagnosticFirstIndex
        {
            get
            {
                DataSeries series =
                    GetNavigationSeries();

                if (series == null)
                {
                    return -1;
                }

                int firstIndex;
                int count;

                GetVisibleRange(
                    series,
                    out firstIndex,
                    out count);

                return count > 0
                    ? firstIndex
                    : -1;
            }
        }

        public int DiagnosticLastIndex
        {
            get
            {
                DataSeries series =
                    GetNavigationSeries();

                if (series == null)
                {
                    return -1;
                }

                int firstIndex;
                int count;

                GetVisibleRange(
                    series,
                    out firstIndex,
                    out count);

                return count > 0
                    ? firstIndex + count - 1
                    : -1;
            }
        }

        public double DiagnosticPausedLastX
        {
            get { return _pausedLastX; }
        }


    }
}