using System;
using System.Drawing;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Input;

namespace nanoFramework.Visualisations
{
    public enum HeatMapPalette { Thermal, Rainbow, Grayscale, RedBlue }
    public enum HeatMapScaleMode { Automatic, Fixed }
    public enum HeatMapCellStyle { Solid, Separated }

    public class HeatMap : Visualisation
    {
        private readonly int _rows;
        private readonly int _columns;
        private readonly float[] _values;
        private readonly Color[] _palette = new Color[256];
        private readonly SolidColorBrush[] _brushes = new SolidColorBrush[256];
        private HeatMapPalette _paletteType = HeatMapPalette.Thermal;
        private HeatMapScaleMode _scaleMode = HeatMapScaleMode.Automatic;
        private HeatMapCellStyle _cellStyle = HeatMapCellStyle.Solid;
        private int _cellGap = 2;
        private float _minimum = 0f;
        private float _maximum = 100f;
        private bool _showColorScale = true;
        private int _updateDepth;
        private bool _dirty;
        private string _title = "";
        private string _unit = "";
        private bool _showTitle = true;
        private bool _showTouchValue = true;
        private int _selectedRow = -1;
        private int _selectedColumn = -1;
        private bool _touching;
        private const int HeaderHeight = 30;
        private readonly Pen _selectionPen = new Pen(Color.White, 2);
        public GraphFonts Fonts { get; set; }
        public string Title { get { return _title; } set { _title = value ?? ""; Changed(); } }
        public string Unit { get { return _unit; } set { _unit = value ?? ""; Changed(); } }
        public bool ShowTitle { get { return _showTitle; } set { _showTitle = value; Changed(); } }
        public bool ShowTouchValue { get { return _showTouchValue; } set { _showTouchValue = value; Changed(); } }
        public int SelectedRow { get { return _selectedRow; } }
        public int SelectedColumn { get { return _selectedColumn; } }
        public float SelectedValue { get { return _selectedRow < 0 ? float.NaN : GetValue(_selectedRow, _selectedColumn); } }
        private readonly SolidColorBrush _background = new SolidColorBrush(Color.Black);

        public int Rows { get { return _rows; } }
        public int Columns { get { return _columns; } }
        public HeatMapPalette Palette
        {
            get { return _paletteType; }
            set { if (_paletteType != value) { _paletteType = value; BuildPalette(); Changed(); } }
        }
        public HeatMapScaleMode ScaleMode
        {
            get { return _scaleMode; }
            set { if (_scaleMode != value) { _scaleMode = value; Changed(); } }
        }
        public HeatMapCellStyle CellStyle
        {
            get { return _cellStyle; }
            set { if (_cellStyle != value) { _cellStyle = value; Changed(); } }
        }
        public int CellGap
        {
            get { return _cellGap; }
            set
            {
                if (value < 0) { throw new ArgumentOutOfRangeException("CellGap"); }
                if (_cellGap != value) { _cellGap = value; Changed(); }
            }
        }
        public float Minimum
        {
            get { return _minimum; }
            set { if (_minimum != value) { _minimum = value; Changed(); } }
        }
        public float Maximum
        {
            get { return _maximum; }
            set { if (_maximum != value) { _maximum = value; Changed(); } }
        }
        public bool ShowColorScale
        {
            get { return _showColorScale; }
            set { if (_showColorScale != value) { _showColorScale = value; Changed(); } }
        }

        public HeatMap(int rows, int columns)
        {
            if (rows <= 0 || columns <= 0 || (long)rows * columns > int.MaxValue)
            {
                throw new ArgumentOutOfRangeException("rows/columns");
            }
            _rows = rows;
            _columns = columns;
            _values = new float[rows * columns];
            Fonts = new GraphFonts();
            BuildPalette();
        }

        public void BeginUpdate() { _updateDepth++; }
        public void EndUpdate()
        {
            if (_updateDepth == 0) { throw new InvalidOperationException("EndUpdate without BeginUpdate"); }
            _updateDepth--;
            if (_updateDepth == 0 && _dirty) { _dirty = false; Refresh(); }
        }
        private void Changed()
        {
            if (_updateDepth > 0) { _dirty = true; }
            else { Refresh(); }
        }
        private int Index(int row, int column)
        {
            if (row < 0 || row >= _rows || column < 0 || column >= _columns)
            {
                throw new ArgumentOutOfRangeException("row/column");
            }
            return row * _columns + column;
        }
        public float GetValue(int row, int column) { return _values[Index(row, column)]; }
        public void SetValue(int row, int column, float value)
        {
            int index = Index(row, column);
            if (_values[index] != value) { _values[index] = value; Changed(); }
        }
        public void SetData(float[] values)
        {
            if (values == null || values.Length != _values.Length)
            {
                throw new ArgumentException("Array length does not match HeatMap dimensions");
            }
            for (int i = 0; i < values.Length; i++)
            {
                _values[i] = values[i];
            }
            Changed();
        }
        public void Clear()
        {
            for (int i = 0; i < _values.Length; i++) { _values[i] = 0f; }
            Changed();
        }
        private static bool Finite(float v) { return !float.IsNaN(v) && !float.IsInfinity(v); }
        private static int ClampByte(int v) { return v < 0 ? 0 : (v > 255 ? 255 : v); }
        private static Color Mix(Color a, Color b, int fraction)
        {
            int inverse = 255 - fraction;
            return Color.FromArgb(
                (a.R * inverse + b.R * fraction) / 255,
                (a.G * inverse + b.G * fraction) / 255,
                (a.B * inverse + b.B * fraction) / 255);
        }
        private void BuildPalette()
        {
            Color[] stops;
            switch (_paletteType)
            {
                case HeatMapPalette.Rainbow:
                    stops = new Color[] { Color.Blue, Color.Cyan, Color.Lime, Color.Yellow, Color.Red };
                    break;
                case HeatMapPalette.Grayscale:
                    stops = new Color[] { Color.Black, Color.White };
                    break;
                case HeatMapPalette.RedBlue:
                    stops = new Color[] { Color.Blue, Color.White, Color.Red };
                    break;
                default:
                    stops = new Color[] { Color.Black, Color.Red, Color.Yellow, Color.White };
                    break;
            }
            for (int i = 0; i < 256; i++)
            {
                int scaled = i * (stops.Length - 1);
                int segment = scaled / 255;
                int fraction = scaled % 255;
                Color color = segment >= stops.Length - 1
                    ? stops[stops.Length - 1]
                    : Mix(stops[segment], stops[segment + 1], fraction);
                _palette[i] = color;
                _brushes[i] = new SolidColorBrush(color);
            }
        }
        protected override void Render(DrawingContext dc)
        {
            int width = ActualWidth;
            int height = ActualHeight;
            if (width <= 0 || height <= 0) { return; }
            dc.DrawRectangle(_background, null, 0, 0, width, height);
            int legendHeight = _showColorScale && height >= 45 ? 18 : 0;
            int header = GetHeaderHeight(); int gridTop = header;
            int gridHeight = height - header - legendHeight;
            if (gridHeight <= 0) { return; }

            float low = _minimum;
            float high = _maximum;
            if (_scaleMode == HeatMapScaleMode.Automatic)
            {
                bool found = false;
                for (int i = 0; i < _values.Length; i++)
                {
                    float value = _values[i];
                    if (!Finite(value)) { continue; }
                    if (!found) { low = high = value; found = true; }
                    else
                    {
                        if (value < low) { low = value; }
                        if (value > high) { high = value; }
                    }
                }
                if (!found) { low = 0f; high = 1f; }
            }
            if (!Finite(low) || !Finite(high) || high <= low) { high = low + 1f; }
            float range = high - low;
            if (!Finite(range) || range <= 0f) { range = 1f; }
            int gap = _cellStyle == HeatMapCellStyle.Separated ? _cellGap : 0;
            for (int row = 0; row < _rows; row++)
            {
                int y0 = gridTop + row * gridHeight / _rows;
                int y1 = gridTop + (row + 1) * gridHeight / _rows;
                for (int column = 0; column < _columns; column++)
                {
                    float value = _values[row * _columns + column];
                    if (!Finite(value)) { continue; }
                    int x0 = column * width / _columns;
                    int x1 = (column + 1) * width / _columns;
                    int cellWidth = x1 - x0 - gap;
                    int cellHeight = y1 - y0 - gap;
                    if (cellWidth <= 0 || cellHeight <= 0) { continue; }
                    float normalized = (value - low) / range;
                    int colorIndex = normalized <= 0f ? 0 : (normalized >= 1f ? 255 : (int)(normalized * 255f));
                    dc.DrawRectangle(_brushes[colorIndex], null, x0, y0, cellWidth, cellHeight);
                }
            }
            if (_selectedRow >= 0 && _selectedColumn >= 0)
            {
                int sx = _selectedColumn * width / _columns;
                int sy = gridTop + _selectedRow * gridHeight / _rows;
                int ex = (_selectedColumn + 1) * width / _columns;
                int ey = gridTop + (_selectedRow + 1) * gridHeight / _rows;
                if (ex > sx && ey > sy)
                {
                    dc.DrawRectangle(null, _selectionPen, sx, sy, ex - sx, ey - sy);
                }
            }
            if (Fonts != null && Fonts.Title != null && header > 0)
            {
                if (_showTitle && _title.Length > 0)
                {
                    dc.DrawText(_title, Fonts.Title, Color.White, 4, 4);
                }
                if (_showTouchValue && _selectedRow >= 0)
                {
                    string label = "R" + (_selectedRow + 1).ToString() + " C" +
                        (_selectedColumn + 1).ToString() + ": " +
                        SelectedValue.ToString("F1") + _unit;
                    int textWidth = TextHelper.GetTextWidth(Fonts.Title, label);
                    int textX = width - textWidth - 4;
                    if (textX < 4) { textX = 4; }
                    dc.DrawText(label, Fonts.Title, Color.Cyan, textX, 4);
                }
            }
            if (legendHeight > 0)
            {
                int legendTop = gridTop + gridHeight + 5;
                int legendWidth = width - 12;
                for (int i = 0; i < 256; i++)
                {
                    int x0 = 6 + i * legendWidth / 256;
                    int x1 = 6 + (i + 1) * legendWidth / 256;
                    if (x1 > x0)
                    {
                        dc.DrawRectangle(_brushes[i], null, x0, legendTop, x1 - x0, 8);
                    }
                }
            }
        }
        protected override void OnTouchDown(TouchEventArgs e)
        {
            base.OnTouchDown(e);
            _touching = true;
            SelectFromTouch(e);
        }
        protected override void OnTouchMove(TouchEventArgs e)
        {
            base.OnTouchMove(e);
            if (_touching) { SelectFromTouch(e); }
        }
        protected override void OnTouchUp(TouchEventArgs e)
        {
            base.OnTouchUp(e);
            _touching = false;
        }
        private void SelectFromTouch(TouchEventArgs e)
        {
            TouchInput[] touches = e.Touches;
            if (touches == null || touches.Length == 0) { return; }
            int x = touches[0].X;
            int y = touches[0].Y;
            PointToClient(ref x, ref y);
            int header = GetHeaderHeight();
            int legend = _showColorScale && ActualHeight >= 45 ? 18 : 0;
            int gridHeight = ActualHeight - header - legend;
            if (x < 0 || x >= ActualWidth || y < header || y >= header + gridHeight || gridHeight <= 0)
            {
                return;
            }
            int row = (y - header) * _rows / gridHeight;
            int column = x * _columns / ActualWidth;
            if (row != _selectedRow || column != _selectedColumn)
            {
                _selectedRow = row;
                _selectedColumn = column;
                Changed();
            }
        }
        private int GetHeaderHeight()
        {
            if (!_showTitle && !_showTouchValue)
            {
                return 0;
            }

            int height = 30;

            if (_showTitle &&
                Fonts != null &&
                Fonts.Title != null)
            {
                int required =
                    TextHelper.GetTextHeight(Fonts.Title) + 8;

                if (required > height)
                {
                    height = required;
                }
            }

            return height;
        }
    }
}
