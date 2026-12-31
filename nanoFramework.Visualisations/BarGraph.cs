using System;
using System.Drawing;
using nanoFramework.Presentation.Media;

namespace nanoFramework.Visualisations
{
    public enum BarOrientation
    {
        Vertical,
        Horizontal
    }

    public class BarGraph : Graph
    {
        private BarOrientation _orientation =
            BarOrientation.Vertical;

        private int _barGap = 3;
        private int _groupGap = 10;

        public BarOrientation Orientation
        {
            get { return _orientation; }
            set
            {
                if (_orientation != value)
                {
                    _orientation = value;
                    Refresh();
                }
            }
        }

        public int BarGap
        {
            get { return _barGap; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        "BarGap");
                }

                _barGap = value;
                Refresh();
            }
        }

        public int GroupGap
        {
            get { return _groupGap; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        "GroupGap");
                }

                _groupGap = value;
                Refresh();
            }
        }

        protected override void DrawSeries(DrawingContext dc)
        {
            int seriesCount = SeriesCount;

            if (seriesCount == 0)
            {
                return;
            }

            int categoryCount = 0;
            int visibleSeriesCount = 0;

            for (int s = 0; s < seriesCount; s++)
            {
                DataSeries series = GetSeries(s);

                if (series == null || !series.Visible)
                {
                    continue;
                }

                visibleSeriesCount++;

                if (series.Count > categoryCount)
                {
                    categoryCount = series.Count;
                }
            }

            if (categoryCount == 0 ||
                visibleSeriesCount == 0)
            {
                return;
            }

            if (_orientation == BarOrientation.Vertical)
            {
                DrawVerticalBars(
                    dc,
                    categoryCount,
                    visibleSeriesCount);
            }
            else
            {
                DrawHorizontalBars(
                    dc,
                    categoryCount,
                    visibleSeriesCount);
            }
        }

        private void DrawVerticalBars(
            DrawingContext dc,
            int categoryCount,
            int visibleSeriesCount)
        {
            int plotWidth = PlotArea.Width;

            int groupWidth = plotWidth / categoryCount;

            int usableWidth = groupWidth - _groupGap;

            if (usableWidth < 1)
            {
                usableWidth = 1;
            }

            int barWidth =
                (usableWidth -
                 _barGap * (visibleSeriesCount - 1)) /
                visibleSeriesCount;

            if (barWidth < 1)
            {
                barWidth = 1;
            }

            int zeroY = TransformY(0);

            int seriesPosition = 0;

            for (int s = 0; s < SeriesCount; s++)
            {
                DataSeries series = GetSeries(s);

                if (series == null || !series.Visible)
                {
                    continue;
                }

                SolidColorBrush brush =
                    new SolidColorBrush(series.Color);

                for (int i = 0; i < series.Count; i++)
                {
                    DataPoint point = series.GetPoint(i);

                    if (!AxisHelper.IsFinite(point.Y))
                    {
                        continue;
                    }

                    int groupX =
                        PlotArea.X + i * groupWidth;

                    int x =
                        groupX +
                        _groupGap / 2 +
                        seriesPosition *
                        (barWidth + _barGap);

                    int valueY = TransformY(point.Y);

                    int top =
                        valueY < zeroY ? valueY : zeroY;

                    int height =
                        Math.Abs(valueY - zeroY);

                    DrawBar(
                        dc,
                        brush,
                        x,
                        top,
                        barWidth,
                        height);
                }

                seriesPosition++;
            }
        }

        private void DrawHorizontalBars(
            DrawingContext dc,
            int categoryCount,
            int visibleSeriesCount)
        {
            int plotHeight = PlotArea.Height;

            int groupHeight =
                plotHeight / categoryCount;

            int usableHeight =
                groupHeight - _groupGap;

            if (usableHeight < 1)
            {
                usableHeight = 1;
            }

            int barHeight =
                (usableHeight -
                 _barGap * (visibleSeriesCount - 1)) /
                visibleSeriesCount;

            if (barHeight < 1)
            {
                barHeight = 1;
            }

            int zeroX = TransformX(0);

            int seriesPosition = 0;

            for (int s = 0; s < SeriesCount; s++)
            {
                DataSeries series = GetSeries(s);

                if (series == null || !series.Visible)
                {
                    continue;
                }

                SolidColorBrush brush =
                    new SolidColorBrush(series.Color);

                for (int i = 0; i < series.Count; i++)
                {
                    DataPoint point = series.GetPoint(i);

                    if (!AxisHelper.IsFinite(point.Y))
                    {
                        continue;
                    }

                    int groupY =
                        PlotArea.Y + i * groupHeight;

                    int y =
                        groupY +
                        _groupGap / 2 +
                        seriesPosition *
                        (barHeight + _barGap);

                    int valueX = TransformX(point.Y);

                    int left =
                        valueX < zeroX ? valueX : zeroX;

                    int width =
                        Math.Abs(valueX - zeroX);

                    DrawBar(
                        dc,
                        brush,
                        left,
                        y,
                        width,
                        barHeight);
                }

                seriesPosition++;
            }
        }

        private void DrawBar(
            DrawingContext dc,
            SolidColorBrush brush,
            int x,
            int y,
            int width,
            int height)
        {
            if (width <= 0 || height <= 0)
            {
                return;
            }

            int left = PlotArea.X;
            int top = PlotArea.Y;
            int right = left + PlotArea.Width;
            int bottom = top + PlotArea.Height;

            if (x < left)
            {
                width -= left - x;
                x = left;
            }

            if (y < top)
            {
                height -= top - y;
                y = top;
            }

            if (x + width > right)
            {
                width = right - x;
            }

            if (y + height > bottom)
            {
                height = bottom - y;
            }

            if (width <= 0 || height <= 0)
            {
                return;
            }

            dc.DrawRectangle(
                brush,
                null,
                x,
                y,
                width,
                height);
        }
    }
}