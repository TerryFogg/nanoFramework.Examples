using System;
using System.Drawing;
using nanoFramework.Presentation.Media;

namespace nanoFramework.Visualisations
{
    public enum XYPlotStyle
    {
        Lines,
        Points,
        LinesAndPoints
    }

    public enum XYMarkerStyle
    {
        None,
        Circle,
        Square,
        Cross
    }

    public class XYPlot : Graph
    {
        private XYPlotStyle _plotStyle =
            XYPlotStyle.LinesAndPoints;

        private XYMarkerStyle _markerStyle =
            XYMarkerStyle.Circle;

        private int _markerSize = 5;

        public XYPlotStyle PlotStyle
        {
            get { return _plotStyle; }
            set
            {
                if (_plotStyle != value)
                {
                    _plotStyle = value;
                    Refresh();
                }
            }
        }

        public XYMarkerStyle MarkerStyle
        {
            get { return _markerStyle; }
            set
            {
                if (_markerStyle != value)
                {
                    _markerStyle = value;
                    Refresh();
                }
            }
        }

        public int MarkerSize
        {
            get { return _markerSize; }
            set
            {
                if (value < 1)
                {
                    throw new ArgumentOutOfRangeException(
                        "MarkerSize");
                }

                if (_markerSize != value)
                {
                    _markerSize = value;
                    Refresh();
                }
            }
        }

        protected override void DrawSeries(DrawingContext dc)
        {
            int left = PlotArea.X;
            int top = PlotArea.Y;
            int right = left + PlotArea.Width - 1;
            int bottom = top + PlotArea.Height - 1;

            bool drawLines =
                _plotStyle == XYPlotStyle.Lines ||
                _plotStyle == XYPlotStyle.LinesAndPoints;

            bool drawPoints =
                _plotStyle == XYPlotStyle.Points ||
                _plotStyle == XYPlotStyle.LinesAndPoints;

            for (int s = 0; s < SeriesCount; s++)
            {
                DataSeries series = GetSeries(s);

                if (series == null ||
                    !series.Visible ||
                    series.Count == 0)
                {
                    continue;
                }

                Pen pen = series.LinePen;

                bool previousValid = false;
                int previousX = 0;
                int previousY = 0;

                for (int i = 0; i < series.Count; i++)
                {
                    DataPoint point = series.GetPoint(i);

                    if (!AxisHelper.IsFinite(point.X) ||
                        !AxisHelper.IsFinite(point.Y))
                    {
                        previousValid = false;
                        continue;
                    }

                    int x = TransformX(point.X);
                    int y = TransformY(point.Y);

                    if (drawLines && previousValid)
                    {
                        DrawClippedLine(
                            dc,
                            pen,
                            previousX,
                            previousY,
                            x,
                            y,
                            left,
                            top,
                            right,
                            bottom);
                    }

                    if (drawPoints &&
                        x >= left && x <= right &&
                        y >= top && y <= bottom)
                    {
                        DrawMarker(
                            dc,
                            pen,
                            x,
                            y,
                            left,
                            top,
                            right,
                            bottom);
                    }

                    previousX = x;
                    previousY = y;
                    previousValid = true;
                }
            }
        }

        private void DrawMarker(
            DrawingContext dc,
            Pen pen,
            int x,
            int y,
            int left,
            int top,
            int right,
            int bottom)
        {
            if (_markerStyle == XYMarkerStyle.None)
            {
                return;
            }

            int radius = _markerSize / 2;

            switch (_markerStyle)
            {
                case XYMarkerStyle.Circle:
                    // A small outlined marker using line segments.
                    // Avoids relying on additional ellipse APIs.
                    DrawClippedLine(
                        dc, pen,
                        x - radius, y,
                        x, y - radius,
                        left, top, right, bottom);

                    DrawClippedLine(
                        dc, pen,
                        x, y - radius,
                        x + radius, y,
                        left, top, right, bottom);

                    DrawClippedLine(
                        dc, pen,
                        x + radius, y,
                        x, y + radius,
                        left, top, right, bottom);

                    DrawClippedLine(
                        dc, pen,
                        x, y + radius,
                        x - radius, y,
                        left, top, right, bottom);
                    break;

                case XYMarkerStyle.Square:
                    DrawClippedLine(
                        dc, pen,
                        x - radius, y - radius,
                        x + radius, y - radius,
                        left, top, right, bottom);

                    DrawClippedLine(
                        dc, pen,
                        x + radius, y - radius,
                        x + radius, y + radius,
                        left, top, right, bottom);

                    DrawClippedLine(
                        dc, pen,
                        x + radius, y + radius,
                        x - radius, y + radius,
                        left, top, right, bottom);

                    DrawClippedLine(
                        dc, pen,
                        x - radius, y + radius,
                        x - radius, y - radius,
                        left, top, right, bottom);
                    break;

                case XYMarkerStyle.Cross:
                    DrawClippedLine(
                        dc, pen,
                        x - radius, y,
                        x + radius, y,
                        left, top, right, bottom);

                    DrawClippedLine(
                        dc, pen,
                        x, y - radius,
                        x, y + radius,
                        left, top, right, bottom);
                    break;
            }
        }

        // Cohen-Sutherland line clipping.
        private const int Inside = 0;
        private const int Left = 1;
        private const int Right = 2;
        private const int Bottom = 4;
        private const int Top = 8;

        private static int ComputeOutCode(
            double x,
            double y,
            int left,
            int top,
            int right,
            int bottom)
        {
            int code = Inside;

            if (x < left)
            {
                code |= Left;
            }
            else if (x > right)
            {
                code |= Right;
            }

            if (y < top)
            {
                code |= Top;
            }
            else if (y > bottom)
            {
                code |= Bottom;
            }

            return code;
        }

        private static void DrawClippedLine(
            DrawingContext dc,
            Pen pen,
            int x0,
            int y0,
            int x1,
            int y1,
            int left,
            int top,
            int right,
            int bottom)
        {
            double ax = x0;
            double ay = y0;
            double bx = x1;
            double by = y1;

            int codeA = ComputeOutCode(
                ax, ay, left, top, right, bottom);

            int codeB = ComputeOutCode(
                bx, by, left, top, right, bottom);

            while (true)
            {
                if ((codeA | codeB) == 0)
                {
                    dc.DrawLine(
                        pen,
                        (int)ax,
                        (int)ay,
                        (int)bx,
                        (int)by);
                    return;
                }

                if ((codeA & codeB) != 0)
                {
                    return;
                }

                int codeOut =
                    codeA != 0 ? codeA : codeB;

                double x = 0;
                double y = 0;

                if ((codeOut & Top) != 0)
                {
                    if (by == ay)
                    {
                        return;
                    }

                    x = ax + (bx - ax) *
                        (top - ay) / (by - ay);
                    y = top;
                }
                else if ((codeOut & Bottom) != 0)
                {
                    if (by == ay)
                    {
                        return;
                    }

                    x = ax + (bx - ax) *
                        (bottom - ay) / (by - ay);
                    y = bottom;
                }
                else if ((codeOut & Right) != 0)
                {
                    if (bx == ax)
                    {
                        return;
                    }

                    y = ay + (by - ay) *
                        (right - ax) / (bx - ax);
                    x = right;
                }
                else
                {
                    if (bx == ax)
                    {
                        return;
                    }

                    y = ay + (by - ay) *
                        (left - ax) / (bx - ax);
                    x = left;
                }

                if (codeOut == codeA)
                {
                    ax = x;
                    ay = y;
                    codeA = ComputeOutCode(
                        ax, ay, left, top, right, bottom);
                }
                else
                {
                    bx = x;
                    by = y;
                    codeB = ComputeOutCode(
                        bx, by, left, top, right, bottom);
                }
            }
        }
    }
}