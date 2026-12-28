using System.Drawing;
using nanoFramework.Presentation.Media;

namespace nanoFramework.Visualisations
{
    public class DataSeries
    {
        private Pen _linePen;
        private Color _cachedColor;
        private int _cachedLineWidth;

        private DataPoint[] _points;
        private RollingDataBuffer _buffer;

        public string Name { get; set; }

        public Color Color { get; set; }

        public int LineWidth { get; set; }

        public bool Visible { get; set; }

        public DataPoint[] Points
        {
            get { return _points; }

            set
            {
                _points = value;
                _buffer = null;
            }
        }

        public RollingDataBuffer Buffer
        {
            get { return _buffer; }

            set
            {
                _buffer = value;

                if (value != null)
                {
                    _points = null;
                }
            }
        }

        public int Count
        {
            get
            {
                if (_buffer != null)
                {
                    return _buffer.Count;
                }

                return _points == null ? 0 : _points.Length;
            }
        }

        public Pen LinePen
        {
            get
            {
                int width = LineWidth;

                if (width < 1)
                {
                    width = 1;
                }

                if (width > ushort.MaxValue)
                {
                    width = ushort.MaxValue;
                }

                if (_linePen == null ||
                    _cachedColor != Color ||
                    _cachedLineWidth != width)
                {
                    _linePen = new Pen(Color, (ushort)width);

                    _cachedColor = Color;
                    _cachedLineWidth = width;
                }

                return _linePen;
            }
        }

        public DataSeries(string name, DataPoint[] points)
        {
            Name = name;
            Points = points;

            Color = Color.Lime;
            LineWidth = 1;
            Visible = true;
        }

        public DataSeries(string name, RollingDataBuffer buffer)
        {
            Name = name;
            Buffer = buffer;

            Color = Color.Lime;
            LineWidth = 1;
            Visible = true;
        }

        public DataPoint GetPoint(int index)
        {
            if (_buffer != null)
            {
                return _buffer.GetPoint(index);
            }

            return _points[index];
        }
    }
}
