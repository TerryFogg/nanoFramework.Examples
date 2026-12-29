using System;
using System.Collections;
using System.Drawing;

using nanoFramework.Presentation.Media;
using nanoFramework.UI;

namespace nanoFramework.Visualisations
{
    public abstract class Graph : Visualisation
    {
        private const int ResumeButtonWidth = 90;
        private const int ResumeButtonSpacing = 10;
        public Color NavigatorLiveColor { get; set; }

        public Color NavigatorPausedColor { get; set; }
        public bool ShowBufferNavigator { get; set; }

        public Color NavigatorTrackColor { get; set; }

        public Color NavigatorWindowColor { get; set; }

        private const int Padding = 6;
        private const int MinimumPlotWidth = 60;
        private const int MinimumPlotHeight = 40;
        private const int LegendLineWidth = 20;
        private const int LegendItemSpacing = 12;
        private const int MaximumTicks = 100;

        private const int NavigatorHeight = 12;
        private const int NavigatorSpacing = 8;

        private int _navigatorY;
        private bool _drawNavigator;

        private GraphViewMode _viewMode = GraphViewMode.FullScale;
        private int _visiblePointCount = 100;

        private WindowFillMode _windowFillMode =
            WindowFillMode.Stretch;

        private double _expectedSampleInterval = 1.0;

        private readonly ArrayList _series;

        private Pen _gridPen;
        private Pen _axisPen;
        private SolidColorBrush _backgroundBrush;

        private Color _cachedGridColor;
        private Color _cachedAxisColor;
        private Color _cachedBackgroundColor;

        private int _marginLeft = 10;
        private int _marginRight = 10;
        private int _marginTop = 10;
        private int _marginBottom = 10;

        private int _titleY;
        private int _yAxisTitleY;
        private int _xAxisTitleY;
        private int _legendY;
        private int _legendRowHeight;

        private int _xTickCount;
        private int _yTickCount;

        private double _xTickInterval;
        private double _yTickInterval;

        private bool _drawTitle;
        private bool _drawXAxisTitle;
        private bool _drawYAxisTitle;
        private bool _drawLegend;
        private bool _drawXAxisLabels;
        private bool _drawYAxisLabels;

        protected GraphRect PlotArea;

        public Axis XAxis { get; private set; }
        public Axis YAxis { get; private set; }

        public GraphFonts Fonts { get; set; }

        public string Title { get; set; }

        public bool ShowTitle { get; set; }
        public bool ShowLegend { get; set; }

        public Color BackgroundColor { get; set; }
        public Color GridColor { get; set; }
        public Color AxisColor { get; set; }
        public Color TitleColor { get; set; }
        public Color LegendTextColor { get; set; }

        // ------------------------------------------------------------
        // View configuration
        // ------------------------------------------------------------

        public GraphViewMode ViewMode
        {
            get
            {
                return _viewMode;
            }

            set
            {
                if (_viewMode != value)
                {
                    _viewMode = value;
                    Refresh();
                }
            }
        }

        public int VisiblePointCount
        {
            get
            {
                return _visiblePointCount;
            }

            set
            {
                if (value < 1)
                {
                    throw new ArgumentOutOfRangeException(
                        "VisiblePointCount");
                }

                if (_visiblePointCount != value)
                {
                    _visiblePointCount = value;
                    Refresh();
                }
            }
        }

        public WindowFillMode WindowFillMode
        {
            get
            {
                return _windowFillMode;
            }

            set
            {
                if (_windowFillMode != value)
                {
                    _windowFillMode = value;
                    Refresh();
                }
            }
        }

        public double ExpectedSampleInterval
        {
            get
            {
                return _expectedSampleInterval;
            }

            set
            {
                if (!AxisHelper.IsFinite(value) || value <= 0)
                {
                    throw new ArgumentOutOfRangeException(
                        "ExpectedSampleInterval");
                }

                if (_expectedSampleInterval != value)
                {
                    _expectedSampleInterval = value;
                    Refresh();
                }
            }
        }

        public int SeriesCount
        {
            get
            {
                return _series.Count;
            }
        }

        // ------------------------------------------------------------
        // Construction
        // ------------------------------------------------------------

        protected Graph()
        {

            NavigatorLiveColor = Color.Lime;
            NavigatorPausedColor = Color.Orange;

            _series = new ArrayList();

            XAxis = new Axis();
            YAxis = new Axis();

            Fonts = new GraphFonts();

            Title = "";
            ShowTitle = true;
            ShowLegend = true;

            BackgroundColor = Color.Black;
            GridColor = Color.DarkGray;
            AxisColor = Color.White;
            TitleColor = Color.White;
            LegendTextColor = Color.White;

            ShowBufferNavigator = false;

            NavigatorTrackColor = Color.DarkGray;
            NavigatorWindowColor = Color.Cyan;
        }

        // ------------------------------------------------------------
        // Series management
        // ------------------------------------------------------------

        public void AddSeries(DataSeries series)
        {
            if (series == null)
            {
                return;
            }

            _series.Add(series);
            Refresh();
        }

        public void ClearSeries()
        {
            _series.Clear();
            Refresh();
        }

        public DataSeries GetSeries(int index)
        {
            if (index < 0 || index >= _series.Count)
            {
                return null;
            }

            return (DataSeries)_series[index];
        }

        public void SetMargins(
            int left,
            int top,
            int right,
            int bottom)
        {
            if (left < 0 || top < 0 ||
                right < 0 || bottom < 0)
            {
                throw new ArgumentOutOfRangeException();
            }

            _marginLeft = left;
            _marginTop = top;
            _marginRight = right;
            _marginBottom = bottom;

            Refresh();
        }

        // ------------------------------------------------------------
        // Rendering
        // ------------------------------------------------------------

        protected override void Render(DrawingContext dc)
        {
            UpdateDrawingResources();

            CalculateAxisRanges();

            // First pass estimates the available plot area.
            CalculateLayout();
            CalculateTickIntervals();
            AlignAxisRanges();

            // Second pass uses the aligned ranges.
            CalculateLayout();
            CalculateTickIntervals();
            AlignAxisRanges();

            // Final layout uses the resulting axis limits.
            CalculateLayout();

            DrawBackground(dc);
            DrawTitle(dc);

            if (PlotArea.Width <= 1 ||
                PlotArea.Height <= 1)
            {
                return;
            }

            DrawGrid(dc);
            DrawAxes(dc);
            DrawSeries(dc);

            DrawXAxisTitle(dc);
            DrawYAxisTitle(dc);
            DrawLegend(dc);

            // Retain the bottom buffer navigator.
            DrawBufferNavigator(dc);

            // Retain the Resume button.
            DrawOverlay(dc);
        }

        protected virtual void DrawOverlay(DrawingContext dc)
        {
        }

        // ------------------------------------------------------------
        // Layout
        // ------------------------------------------------------------

        protected virtual void CalculateLayout()
        {
            int width = ActualWidth;
            int height = ActualHeight;

            _drawNavigator = false;
            _drawTitle = false;
            _drawXAxisTitle = false;
            _drawYAxisTitle = false;
            _drawLegend = false;
            _drawXAxisLabels = false;
            _drawYAxisLabels = false;

            _xTickCount = GetTickCount(XAxis);
            _yTickCount = GetTickCount(YAxis);

            if (width <= 0 || height <= 0)
            {
                PlotArea = new GraphRect(0, 0, 0, 0);
                return;
            }

            int left = _marginLeft;
            int right = _marginRight;
            int top = _marginTop;
            int bottom = _marginBottom;

            Font titleFont =
                Fonts == null ? null : Fonts.Title;

            Font axisFont =
                Fonts == null ? null : Fonts.AxisTitle;

            Font valueFont =
                Fonts == null ? null : Fonts.AxisValues;

            Font legendFont =
                Fonts == null ? null : Fonts.Legend;

            // Graph title.
            if (ShowTitle && HasText(Title) &&
                titleFont != null)
            {
                int textWidth =
                    TextHelper.GetTextWidth(titleFont, Title);

                int textHeight =
                    TextHelper.GetTextHeight(titleFont);

                if (textWidth <= width - left - right &&
                    height - top - bottom -
                    textHeight - Padding >= MinimumPlotHeight)
                {
                    _drawTitle = true;
                    _titleY = top;
                    top += textHeight + Padding;
                }
            }

            // Horizontal Y-axis title.
            if (HasText(YAxis.Title) && axisFont != null)
            {
                int textWidth =
                    TextHelper.GetTextWidth(
                        axisFont, YAxis.Title);

                int textHeight =
                    TextHelper.GetTextHeight(axisFont);

                if (textWidth <= width - left - right &&
                    height - top - bottom -
                    textHeight - Padding >= MinimumPlotHeight)
                {
                    _drawYAxisTitle = true;
                    _yAxisTitleY = top;
                    top += textHeight + Padding;
                }
            }

            // Y-axis numerical labels.
            if (YAxis.ShowLabels && valueFont != null)
            {
                int requiredWidth =
                    GetMaximumYAxisLabelWidth() +
                    Padding + 4;

                if (width - requiredWidth - right >=
                    MinimumPlotWidth)
                {
                    _drawYAxisLabels = true;

                    if (requiredWidth > left)
                    {
                        left = requiredWidth;
                    }
                }
            }

            // X-axis numerical labels.
            if (XAxis.ShowLabels && valueFont != null)
            {
                int requiredHeight =
                    TextHelper.GetTextHeight(valueFont) +
                    Padding + 4;

                if (height - top - bottom -
                    requiredHeight >= MinimumPlotHeight)
                {
                    _drawXAxisLabels = true;
                    bottom += requiredHeight;
                }
            }

            // X-axis title.
            if (HasText(XAxis.Title) && axisFont != null)
            {
                int textWidth =
                    TextHelper.GetTextWidth(
                        axisFont, XAxis.Title);

                int textHeight =
                    TextHelper.GetTextHeight(axisFont);

                if (textWidth <= width - left - right &&
                    height - top - bottom -
                    textHeight - Padding >= MinimumPlotHeight)
                {
                    _drawXAxisTitle = true;
                    bottom += textHeight + Padding;
                }
            }

            // Legend.
            int availableWidth = width - left - right;

            if (ShowLegend && legendFont != null &&
                availableWidth >= MinimumPlotWidth)
            {
                int rows = CalculateLegendRows(availableWidth);

                _legendRowHeight =
                    TextHelper.GetTextHeight(legendFont) +
                    Padding;

                int requiredHeight =
                    rows * _legendRowHeight;

                if (rows > 0 &&
                    height - top - bottom -
                    requiredHeight - Padding >=
                    MinimumPlotHeight)
                {
                    _drawLegend = true;
                    bottom += requiredHeight + Padding;
                }
            }

            if (ShowBufferNavigator && ViewMode == GraphViewMode.Windowed)
            {
                int requiredHeight =
                    NavigatorHeight + NavigatorSpacing;

                if (height - top - bottom -
                    requiredHeight >= MinimumPlotHeight)
                {
                    _drawNavigator = true;
                    bottom += requiredHeight;
                }
            }

            int plotWidth = width - left - right;
            int plotHeight = height - top - bottom;

            if (plotWidth < 0)
            {
                plotWidth = 0;
            }

            if (plotHeight < 0)
            {
                plotHeight = 0;
            }

            PlotArea = new GraphRect(
                left,
                top,
                plotWidth,
                plotHeight);

            CalculateResponsiveTickCounts();

            // Position text below the plot.
            int nextY =
                PlotArea.Y + PlotArea.Height + Padding;

            if (_drawXAxisLabels)
            {
                nextY +=
                    TextHelper.GetTextHeight(valueFont) +
                    Padding;
            }

            if (_drawXAxisTitle)
            {
                _xAxisTitleY = nextY;

                nextY +=
                    TextHelper.GetTextHeight(axisFont) +
                    Padding;
            }

            if (_drawLegend)
            {
                _legendY = nextY;
            }

            if (_drawNavigator)
            {
                _navigatorY =
                    height - _marginBottom - NavigatorHeight;
            }

        }

        private static bool HasText(string text)
        {
            return text != null && text.Length > 0;
        }

        private static int GetTickCount(Axis axis)
        {
            int count = axis.TickCount;

            if (count < 1)
            {
                count = 1;
            }

            if (count > 20)
            {
                count = 20;
            }

            return count;
        }

        private void CalculateResponsiveTickCounts()
        {
            _xTickCount = GetTickCount(XAxis);
            _yTickCount = GetTickCount(YAxis);

            Font font =
                Fonts == null ? null : Fonts.AxisValues;

            if (font == null)
            {
                return;
            }

            if (_drawXAxisLabels)
            {
                int maximumWidth = 0;

                for (int i = 0; i <= _xTickCount; i++)
                {
                    double value =
                        XAxis.Minimum +
                        (XAxis.Maximum - XAxis.Minimum) *
                        i / _xTickCount;

                    double interval = _xTickInterval;

                    if (!AxisHelper.IsFinite(interval) ||
                        interval <= 0)
                    {
                        interval = 1;
                    }

                    string label = AxisHelper.FormatValue(
                        value,
                        XAxis.LabelFormat,
                        XAxis.DecimalPlaces,
                        interval);

                    int labelWidth =
                        TextHelper.GetTextWidth(font, label);

                    if (labelWidth > maximumWidth)
                    {
                        maximumWidth = labelWidth;
                    }
                }

                int spacing =
                    maximumWidth + Padding * 2;

                if (spacing > 0)
                {
                    int maximumTicks =
                        PlotArea.Width / spacing;

                    if (maximumTicks < 1)
                    {
                        maximumTicks = 1;
                    }

                    if (_xTickCount > maximumTicks)
                    {
                        _xTickCount = maximumTicks;
                    }
                }
            }

            if (_drawYAxisLabels)
            {
                int spacing =
                    TextHelper.GetTextHeight(font) +
                    Padding * 2;

                if (spacing > 0)
                {
                    int maximumTicks =
                        PlotArea.Height / spacing;

                    if (maximumTicks < 1)
                    {
                        maximumTicks = 1;
                    }

                    if (_yTickCount > maximumTicks)
                    {
                        _yTickCount = maximumTicks;
                    }
                }
            }
        }

        private int GetMaximumYAxisLabelWidth()
        {
            Font font =
                Fonts == null ? null : Fonts.AxisValues;

            if (font == null)
            {
                return 0;
            }

            int maximumWidth = 0;

            double interval = _yTickInterval;

            if (!AxisHelper.IsFinite(interval) ||
                interval <= 0)
            {
                interval = AxisHelper.CalculateTickInterval(
                    YAxis.Minimum,
                    YAxis.Maximum,
                    GetTickCount(YAxis),
                    YAxis.LabelFormat ==
                        AxisLabelFormat.Integer);
            }

            double first = AxisHelper.GetFirstTick(
                YAxis.Minimum, interval);

            for (int i = 0; i < MaximumTicks; i++)
            {
                double value = first + i * interval;

                if (!AxisHelper.IsFinite(value) ||
                    value > YAxis.Maximum)
                {
                    break;
                }

                string label = AxisHelper.FormatValue(
                    value,
                    YAxis.LabelFormat,
                    YAxis.DecimalPlaces,
                    interval);

                int width =
                    TextHelper.GetTextWidth(font, label);

                if (width > maximumWidth)
                {
                    maximumWidth = width;
                }
            }

            return maximumWidth;
        }

        // ------------------------------------------------------------
        // Legend layout
        // ------------------------------------------------------------

        private int GetLegendItemWidth(DataSeries series)
        {
            if (series == null ||
                !HasText(series.Name) ||
                Fonts == null ||
                Fonts.Legend == null)
            {
                return 0;
            }

            return LegendLineWidth + Padding +
                TextHelper.GetTextWidth(
                    Fonts.Legend, series.Name) +
                LegendItemSpacing;
        }

        private int CalculateLegendRows(int availableWidth)
        {
            int rows = 0;
            int rowWidth = 0;

            for (int i = 0; i < SeriesCount; i++)
            {
                DataSeries series = GetSeries(i);

                if (series == null || !series.Visible)
                {
                    continue;
                }

                int itemWidth = GetLegendItemWidth(series);

                if (itemWidth <= 0 ||
                    itemWidth > availableWidth)
                {
                    continue;
                }

                if (rowWidth == 0)
                {
                    rows++;
                }
                else if (rowWidth + itemWidth > availableWidth)
                {
                    rows++;
                    rowWidth = 0;
                }

                rowWidth += itemWidth;
            }

            return rows;
        }

        // ------------------------------------------------------------
        // Drawing
        // ------------------------------------------------------------

        protected virtual void DrawBackground(DrawingContext dc)
        {
            if (ActualWidth <= 0 || ActualHeight <= 0)
            {
                return;
            }

            dc.DrawRectangle(
                _backgroundBrush,
                _axisPen,
                0,
                0,
                ActualWidth,
                ActualHeight);
        }

        protected virtual void DrawGrid(DrawingContext dc)
        {
            int left = PlotArea.X;
            int top = PlotArea.Y;
            int right = left + PlotArea.Width - 1;
            int bottom = top + PlotArea.Height - 1;

            if (XAxis.ShowGrid)
            {
                double first = AxisHelper.GetFirstTick(
                    XAxis.Minimum, _xTickInterval);

                for (int i = 0; i < MaximumTicks; i++)
                {
                    double value =
                        first + i * _xTickInterval;

                    if (!AxisHelper.IsFinite(value) ||
                        value > XAxis.Maximum)
                    {
                        break;
                    }

                    int x = TransformX(value);

                    dc.DrawLine(
                        _gridPen, x, top, x, bottom);
                }
            }

            if (YAxis.ShowGrid)
            {
                double first = AxisHelper.GetFirstTick(
                    YAxis.Minimum, _yTickInterval);

                for (int i = 0; i < MaximumTicks; i++)
                {
                    double value =
                        first + i * _yTickInterval;

                    if (!AxisHelper.IsFinite(value) ||
                        value > YAxis.Maximum)
                    {
                        break;
                    }

                    int y = TransformY(value);

                    dc.DrawLine(
                        _gridPen, left, y, right, y);
                }
            }
        }

        protected virtual void DrawAxes(DrawingContext dc)
        {
            int left = PlotArea.X;
            int top = PlotArea.Y;
            int right = left + PlotArea.Width - 1;
            int bottom = top + PlotArea.Height - 1;

            dc.DrawLine(
                _axisPen, left, bottom, right, bottom);

            dc.DrawLine(
                _axisPen, left, top, left, bottom);

            DrawXAxisLabels(dc);
            DrawYAxisLabels(dc);
        }

        private void DrawXAxisLabels(DrawingContext dc)
        {
            if (!_drawXAxisLabels ||
                Fonts == null ||
                Fonts.AxisValues == null)
            {
                return;
            }

            Font font = Fonts.AxisValues;

            int bottom =
                PlotArea.Y + PlotArea.Height - 1;

            int lastRight = -1;

            double first = AxisHelper.GetFirstTick(
                XAxis.Minimum, _xTickInterval);

            for (int i = 0; i < MaximumTicks; i++)
            {
                double value =
                    first + i * _xTickInterval;

                if (!AxisHelper.IsFinite(value) ||
                    value > XAxis.Maximum)
                {
                    break;
                }

                string label = AxisHelper.FormatValue(
                    value,
                    XAxis.LabelFormat,
                    XAxis.DecimalPlaces,
                    _xTickInterval);

                int textWidth =
                    TextHelper.GetTextWidth(font, label);

                int textHeight =
                    TextHelper.GetTextHeight(font);

                int x = TransformX(value);

                int textX = x - textWidth / 2;
                int textY = bottom + Padding;

                if (textX < 0)
                {
                    textX = 0;
                }

                if (textX + textWidth > ActualWidth)
                {
                    textX = ActualWidth - textWidth;
                }

                if (textX < 0 ||
                    textX <= lastRight + Padding ||
                    textY + textHeight > ActualHeight)
                {
                    continue;
                }

                dc.DrawText(
                    label,
                    font,
                    AxisColor,
                    textX,
                    textY);

                lastRight = textX + textWidth;
            }
        }

        private void DrawYAxisLabels(DrawingContext dc)
        {
            if (!_drawYAxisLabels ||
                Fonts == null ||
                Fonts.AxisValues == null)
            {
                return;
            }

            Font font = Fonts.AxisValues;

            int previousTop = ActualHeight + 1;

            double first = AxisHelper.GetFirstTick(
                YAxis.Minimum, _yTickInterval);

            for (int i = 0; i < MaximumTicks; i++)
            {
                double value =
                    first + i * _yTickInterval;

                if (!AxisHelper.IsFinite(value) ||
                    value > YAxis.Maximum)
                {
                    break;
                }

                string label = AxisHelper.FormatValue(
                    value,
                    YAxis.LabelFormat,
                    YAxis.DecimalPlaces,
                    _yTickInterval);

                int textWidth =
                    TextHelper.GetTextWidth(font, label);

                int textHeight =
                    TextHelper.GetTextHeight(font);

                int y = TransformY(value);

                int textX =
                    PlotArea.X - textWidth - Padding;

                int textY = y - textHeight / 2;

                if (textX < 0 ||
                    textY < 0 ||
                    textY + textHeight > ActualHeight ||
                    textY + textHeight + Padding >
                        previousTop)
                {
                    continue;
                }

                dc.DrawText(
                    label,
                    font,
                    AxisColor,
                    textX,
                    textY);

                previousTop = textY;
            }
        }

        protected virtual void DrawTitle(DrawingContext dc)
        {
            if (!_drawTitle ||
                Fonts == null ||
                Fonts.Title == null)
            {
                return;
            }

            int width =
                TextHelper.GetTextWidth(Fonts.Title, Title);

            int x = (ActualWidth - width) / 2;

            dc.DrawText(
                Title,
                Fonts.Title,
                TitleColor,
                x,
                _titleY);
        }

        protected virtual void DrawXAxisTitle(
            DrawingContext dc)
        {
            if (!_drawXAxisTitle ||
                Fonts == null ||
                Fonts.AxisTitle == null)
            {
                return;
            }

            int width = TextHelper.GetTextWidth(
                Fonts.AxisTitle, XAxis.Title);

            int x =
                PlotArea.X + (PlotArea.Width - width) / 2;

            dc.DrawText(
                XAxis.Title,
                Fonts.AxisTitle,
                AxisColor,
                x,
                _xAxisTitleY);
        }

        protected virtual void DrawYAxisTitle(
            DrawingContext dc)
        {
            if (!_drawYAxisTitle ||
                Fonts == null ||
                Fonts.AxisTitle == null)
            {
                return;
            }

            int width = TextHelper.GetTextWidth(
                Fonts.AxisTitle, YAxis.Title);

            int x =
                PlotArea.X + (PlotArea.Width - width) / 2;

            dc.DrawText(
                YAxis.Title,
                Fonts.AxisTitle,
                AxisColor,
                x,
                _yAxisTitleY);
        }

        protected virtual void DrawLegend(DrawingContext dc)
        {
            if (!_drawLegend ||
                Fonts == null ||
                Fonts.Legend == null)
            {
                return;
            }

            int left = PlotArea.X;
            int right = PlotArea.X + PlotArea.Width;

            int x = left;
            int y = _legendY;

            for (int i = 0; i < SeriesCount; i++)
            {
                DataSeries series = GetSeries(i);

                if (series == null || !series.Visible)
                {
                    continue;
                }

                int itemWidth = GetLegendItemWidth(series);

                if (itemWidth <= 0 ||
                    itemWidth > PlotArea.Width)
                {
                    continue;
                }

                if (x + itemWidth > right)
                {
                    x = left;
                    y += _legendRowHeight;
                }

                int lineY =
                    y + Fonts.Legend.Height / 2;

                dc.DrawLine(
                    series.LinePen,
                    x,
                    lineY,
                    x + LegendLineWidth,
                    lineY);

                dc.DrawText(
                    series.Name,
                    Fonts.Legend,
                    LegendTextColor,
                    x + LegendLineWidth + Padding,
                    y);

                x += itemWidth;
            }
        }

        // ------------------------------------------------------------
        // Axis scaling
        // ------------------------------------------------------------

        protected virtual void CalculateAxisRanges()
        {
            bool autoX = XAxis.AutoScale;
            bool autoY = YAxis.AutoScale;

            if (!autoX && !autoY)
            {
                ValidateAxisRange(XAxis);
                ValidateAxisRange(YAxis);
                return;
            }

            bool hasX = false;
            bool hasY = false;

            double minX = 0;
            double maxX = 0;
            double minY = 0;
            double maxY = 0;

            for (int i = 0; i < _series.Count; i++)
            {
                DataSeries series = (DataSeries)_series[i];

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

                int endIndex = firstIndex + count;

                for (int j = firstIndex; j < endIndex; j++)
                {
                    DataPoint point = series.GetPoint(j);

                    double x = point.X;
                    double y = point.Y;

                    if (!AxisHelper.IsFinite(x) ||
                        !AxisHelper.IsFinite(y))
                    {
                        continue;
                    }

                    if (autoX)
                    {
                        if (!hasX)
                        {
                            minX = x;
                            maxX = x;
                            hasX = true;
                        }
                        else
                        {
                            if (x < minX)
                            {
                                minX = x;
                            }

                            if (x > maxX)
                            {
                                maxX = x;
                            }
                        }
                    }

                    if (autoY)
                    {
                        if (!hasY)
                        {
                            minY = y;
                            maxY = y;
                            hasY = true;
                        }
                        else
                        {
                            if (y < minY)
                            {
                                minY = y;
                            }

                            if (y > maxY)
                            {
                                maxY = y;
                            }
                        }
                    }
                }
            }

            if (autoX)
            {
                if (hasX)
                {
                    ApplyProgressiveXRange(
                        ref minX,
                        ref maxX);
                }

                SetAutoRange(
                    XAxis,
                    minX,
                    maxX,
                    hasX,
                    false);
            }
            else
            {
                ValidateAxisRange(XAxis);
            }

            if (autoY)
            {
                SetAutoRange(
                    YAxis,
                    minY,
                    maxY,
                    hasY,
                    true);
            }
            else
            {
                ValidateAxisRange(YAxis);
            }
        }

        // ------------------------------------------------------------
        // Progressive window scaling
        // ------------------------------------------------------------

        private void ApplyProgressiveXRange(
            ref double minimum,
            ref double maximum)
        {
            if (_viewMode != GraphViewMode.Windowed)
            {
                return;
            }

            if (_windowFillMode != WindowFillMode.Progressive)
            {
                return;
            }

            if (_visiblePointCount <= 1)
            {
                return;
            }

            // Progressive mode currently supports one
            // visible rolling data series.

            DataSeries rollingSeries = null;

            for (int i = 0; i < SeriesCount; i++)
            {
                DataSeries series = GetSeries(i);

                if (series == null || !series.Visible)
                {
                    continue;
                }

                if (series.Buffer == null)
                {
                    return;
                }

                if (rollingSeries != null)
                {
                    return;
                }

                rollingSeries = series;
            }

            if (rollingSeries == null ||
                rollingSeries.Count == 0)
            {
                return;
            }

            // Once enough readings exist, the normal
            // windowed X-axis scaling takes over.

            if (rollingSeries.Count >= _visiblePointCount)
            {
                return;
            }

            double windowDuration =
                (_visiblePointCount - 1) *
                _expectedSampleInterval;

            if (!AxisHelper.IsFinite(windowDuration) ||
                windowDuration <= 0)
            {
                return;
            }

            double firstX =
                rollingSeries.GetPoint(0).X;

            if (!AxisHelper.IsFinite(firstX))
            {
                return;
            }

            double windowMaximum =
                firstX + windowDuration;

            if (!AxisHelper.IsFinite(windowMaximum) ||
                windowMaximum <= firstX)
            {
                return;
            }

            minimum = firstX;
            maximum = windowMaximum;
        }

        private static void SetAutoRange(
            Axis axis,
            double minimum,
            double maximum,
            bool hasData,
            bool addPadding)
        {
            if (!hasData)
            {
                axis.Minimum = 0;
                axis.Maximum = 100;
                return;
            }

            if (minimum == maximum)
            {
                double padding =
                    Math.Abs(minimum) * 0.05;

                if (padding < 1)
                {
                    padding = 1;
                }

                minimum -= padding;
                maximum += padding;
            }

            double range = maximum - minimum;

            if (!AxisHelper.IsFinite(range) ||
                range <= 0)
            {
                axis.Minimum = 0;
                axis.Maximum = 100;
                return;
            }

            if (addPadding)
            {
                double paddingAmount = range * 0.05;

                double paddedMinimum =
                    minimum - paddingAmount;

                double paddedMaximum =
                    maximum + paddingAmount;

                // Preserve zero when data starts at zero.
                if (minimum == 0 && paddedMinimum < 0)
                {
                    paddedMinimum = 0;
                }

                if (AxisHelper.IsFinite(paddedMinimum) &&
                    AxisHelper.IsFinite(paddedMaximum) &&
                    paddedMinimum < paddedMaximum)
                {
                    minimum = paddedMinimum;
                    maximum = paddedMaximum;
                }
            }

            axis.Minimum = minimum;
            axis.Maximum = maximum;

            ValidateAxisRange(axis);
        }

        private static void ValidateAxisRange(Axis axis)
        {
            if (!AxisHelper.IsFinite(axis.Minimum) ||
                !AxisHelper.IsFinite(axis.Maximum) ||
                axis.Maximum <= axis.Minimum ||
                !AxisHelper.IsFinite(
                    axis.Maximum - axis.Minimum))
            {
                axis.Minimum = 0;
                axis.Maximum = 100;
            }
        }

        // ------------------------------------------------------------
        // Tick intervals and alignment
        // ------------------------------------------------------------

        private void CalculateTickIntervals()
        {
            _xTickInterval = XAxis.AutoTickInterval
                ? AxisHelper.CalculateTickInterval(
                    XAxis.Minimum,
                    XAxis.Maximum,
                    _xTickCount,
                    XAxis.LabelFormat ==
                        AxisLabelFormat.Integer)
                : XAxis.TickInterval;

            _yTickInterval = YAxis.AutoTickInterval
                ? AxisHelper.CalculateTickInterval(
                    YAxis.Minimum,
                    YAxis.Maximum,
                    _yTickCount,
                    YAxis.LabelFormat ==
                        AxisLabelFormat.Integer)
                : YAxis.TickInterval;

            if (!AxisHelper.IsFinite(_xTickInterval) ||
                _xTickInterval <= 0)
            {
                _xTickInterval = 1;
            }

            if (!AxisHelper.IsFinite(_yTickInterval) ||
                _yTickInterval <= 0)
            {
                _yTickInterval = 1;
            }
        }

        private void AlignAxisRanges()
        {
            // Preserve exact X-axis data boundaries.
            AlignAxisRange(
                XAxis,
                _xTickInterval,
                false);

            // Align Y-axis to convenient tick boundaries.
            AlignAxisRange(
                YAxis,
                _yTickInterval,
                true);
        }

        private static void AlignAxisRange(
            Axis axis,
            double interval,
            bool alignToTicks)
        {
            if (!alignToTicks)
            {
                return;
            }

            if (!axis.AutoScale ||
                !axis.AutoTickInterval)
            {
                return;
            }

            if (!AxisHelper.IsFinite(interval) ||
                interval <= 0)
            {
                return;
            }

            double minimum =
                Math.Floor(axis.Minimum / interval) *
                interval;

            double maximum =
                Math.Ceiling(axis.Maximum / interval) *
                interval;

            if (!AxisHelper.IsFinite(minimum) ||
                !AxisHelper.IsFinite(maximum) ||
                maximum <= minimum)
            {
                return;
            }

            axis.Minimum = minimum;
            axis.Maximum = maximum;
        }

        // ------------------------------------------------------------
        // Coordinate transformations
        // ------------------------------------------------------------

        protected int TransformX(double x)
        {
            double range =
                XAxis.Maximum - XAxis.Minimum;

            if (!AxisHelper.IsFinite(x) ||
                !AxisHelper.IsFinite(range) ||
                range <= 0 ||
                PlotArea.Width <= 1)
            {
                return PlotArea.X;
            }

            double normalized =
                (x - XAxis.Minimum) / range;

            if (!AxisHelper.IsFinite(normalized))
            {
                return PlotArea.X;
            }

            return PlotArea.X +
                (int)(normalized * (PlotArea.Width - 1));
        }

        protected int TransformY(double y)
        {
            double range =
                YAxis.Maximum - YAxis.Minimum;

            if (!AxisHelper.IsFinite(y) ||
                !AxisHelper.IsFinite(range) ||
                range <= 0 ||
                PlotArea.Height <= 1)
            {
                return PlotArea.Y;
            }

            double normalized =
                (y - YAxis.Minimum) / range;

            if (!AxisHelper.IsFinite(normalized))
            {
                return PlotArea.Y;
            }

            return PlotArea.Y +
                PlotArea.Height - 1 -
                (int)(normalized * (PlotArea.Height - 1));
        }

        // ------------------------------------------------------------
        // Drawing resources
        // ------------------------------------------------------------

        private void UpdateDrawingResources()
        {
            if (_gridPen == null ||
                _cachedGridColor != GridColor)
            {
                _gridPen = new Pen(GridColor, 1);
                _cachedGridColor = GridColor;
            }

            if (_axisPen == null ||
                _cachedAxisColor != AxisColor)
            {
                _axisPen = new Pen(AxisColor, 1);
                _cachedAxisColor = AxisColor;
            }

            if (_backgroundBrush == null ||
                _cachedBackgroundColor != BackgroundColor)
            {
                _backgroundBrush =
                    new SolidColorBrush(BackgroundColor);

                _cachedBackgroundColor = BackgroundColor;
            }
        }

        // ------------------------------------------------------------
        // Visible data range
        // ------------------------------------------------------------

        protected virtual void GetVisibleRange(
            DataSeries series,
            out int firstIndex,
            out int count)
        {
            firstIndex = 0;
            count = 0;

            if (series == null)
            {
                return;
            }

            count = series.Count;

            if (count <= 0)
            {
                return;
            }

            if (_viewMode == GraphViewMode.FullScale)
            {
                return;
            }

            if (count > _visiblePointCount)
            {
                firstIndex = count - _visiblePointCount;
                count = _visiblePointCount;
            }
        }

        private void DrawBufferNavigator(DrawingContext dc)
        {
            if (!_drawNavigator || SeriesCount == 0)
            {
                return;
            }

            DataSeries series = GetSeries(0);

            if (series == null || series.Count <= 0)
            {
                return;
            }

            int totalCount = series.Count;
            int visibleCount = VisiblePointCount;

            if (visibleCount > totalCount)
            {
                visibleCount = totalCount;
            }

            if (visibleCount <= 0)
            {
                return;
            }

            int firstIndex;
            int count;

            GetVisibleRange(
                series,
                out firstIndex,
                out count);

            int barX = PlotArea.X;
            int barWidth =
                PlotArea.Width -
                ResumeButtonWidth -
                ResumeButtonSpacing;

            if (barWidth <= 0)
            {
                return;
            }

            int indicatorWidth =
                (int)((double)barWidth *
                visibleCount / totalCount);

            if (indicatorWidth < 4)
            {
                indicatorWidth = 4;
            }

            if (indicatorWidth > barWidth)
            {
                indicatorWidth = barWidth;
            }

            int maximumStart = totalCount - visibleCount;

            int indicatorX = barX;

            if (maximumStart > 0)
            {
                indicatorX +=
                    (barWidth - indicatorWidth) *
                    firstIndex / maximumStart;
            }

            dc.DrawRectangle(
                new SolidColorBrush(NavigatorTrackColor),
                new Pen(Color.Gray, 1),
                barX,
                _navigatorY,
                barWidth,
                NavigatorHeight);

            Color indicatorColor = NavigatorIsPaused
                ? NavigatorPausedColor
                : NavigatorLiveColor;


            dc.DrawRectangle(
                new SolidColorBrush(indicatorColor),
                null,
                indicatorX,
                _navigatorY,
                indicatorWidth,
                NavigatorHeight);
        }

        // ------------------------------------------------------------
        // Implemented by derived graph types
        // ------------------------------------------------------------

        protected abstract void DrawSeries(DrawingContext dc);

        protected virtual bool NavigatorIsPaused
        {
            get
            {
                return false;
            }
        }

    }
}