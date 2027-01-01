using System;
using System.Drawing;

using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;

namespace nanoFramework.Visualisations
{
    public sealed class StripChart : Canvas
    {
        private const int MaxChannels = 4;
        private readonly int _screenTop;


        // ----------------------------------------------------
        // Dimensions
        // ----------------------------------------------------

        private readonly int _screenLeft;
        private readonly int _capacity;

        // ----------------------------------------------------
        // Circular sample buffers
        // ----------------------------------------------------

        private readonly float[][] _samples;
        private readonly bool[] _enabled;

        private int _head;
        private int _count;

        // ----------------------------------------------------
        // Channel configuration
        // ----------------------------------------------------

        private readonly string[] _channelNames;
        private readonly Color[] _channelColors;
        private readonly Pen[] _channelPens;

        private float _minimum = 0f;
        private float _maximum = 100f;

        // ----------------------------------------------------
        // Chart configuration
        // ----------------------------------------------------

        private bool _showGrid = true;
        private bool _showTimeAxis = true;

        private int _gridSpacing = 40;
        private int _sampleIntervalMs = 50;
        private int _timeLabelIntervalSeconds = 2;

        private int _leftMargin = 60;
        private int _rightMargin = 8;
        private int _topMargin = 8;
        private int _bottomMargin = 28;

        private Font _labelFont;

        // ----------------------------------------------------
        // Cached drawing resources
        // ----------------------------------------------------

        private readonly SolidColorBrush _backgroundBrush =
            new SolidColorBrush(Color.Black);

        private readonly Pen _backgroundPen =
            new Pen(Color.Black);

        private readonly Pen _gridPen =
            new Pen(Color.FromArgb(40, 65, 55));

        private readonly Pen _axisPen =
            new Pen(Color.FromArgb(100, 130, 115));

        // ----------------------------------------------------
        // Construction
        // ----------------------------------------------------

        public StripChart(
            int screenLeft,
            int screenTop,
            int width,
            int height,
            int capacity)
        {
            _screenLeft = screenLeft;
            _screenTop = screenTop;

            Width = width;
            Height = height;

            if (capacity < 2)
                capacity = 2;

            _capacity = capacity;

            _samples = new float[MaxChannels][];
            _enabled = new bool[MaxChannels];

            _channelNames = new string[MaxChannels];
            _channelColors = new Color[MaxChannels];
            _channelPens = new Pen[MaxChannels];

            Color[] defaultColors = new Color[]
            {
                Color.Lime,
                Color.Cyan,
                Color.Yellow,
                Color.Magenta
            };

            for (int i = 0; i < MaxChannels; i++)
            {
                _samples[i] = new float[_capacity];
                _enabled[i] = true;

                _channelNames[i] = "CH" + (i + 1).ToString();

                _channelColors[i] = defaultColors[i];
                _channelPens[i] = new Pen(defaultColors[i], 1);
            }
        }

        // ----------------------------------------------------
        // Properties
        //
        // Avoid unnecessary invalidations when values
        // have not changed.
        // ----------------------------------------------------

        public float Minimum
        {
            get { return _minimum; }
            set
            {
                if (_minimum == value)
                    return;

                _minimum = value;
                Invalidate();
            }
        }

        public float Maximum
        {
            get { return _maximum; }
            set
            {
                if (_maximum == value)
                    return;

                _maximum = value;
                Invalidate();
            }
        }

        public bool ShowGrid
        {
            get { return _showGrid; }
            set
            {
                if (_showGrid == value)
                    return;

                _showGrid = value;
                Invalidate();
            }
        }

        public bool ShowTimeAxis
        {
            get { return _showTimeAxis; }
            set
            {
                if (_showTimeAxis == value)
                    return;

                _showTimeAxis = value;
                Invalidate();
            }
        }

        public int SampleIntervalMilliseconds
        {
            get { return _sampleIntervalMs; }
            set
            {
                if (value <= 0 || _sampleIntervalMs == value)
                    return;

                _sampleIntervalMs = value;
                Invalidate();
            }
        }

        public int TimeLabelIntervalSeconds
        {
            get { return _timeLabelIntervalSeconds; }
            set
            {
                if (value <= 0 || _timeLabelIntervalSeconds == value)
                    return;

                _timeLabelIntervalSeconds = value;
                Invalidate();
            }
        }

        public Font LabelFont
        {
            get { return _labelFont; }
            set
            {
                if (_labelFont == value)
                    return;

                _labelFont = value;
                Invalidate();
            }
        }

        // ----------------------------------------------------
        // Channel configuration
        // ----------------------------------------------------

        public void SetChannelName(int channel, string name)
        {
            if (channel < 0 || channel >= MaxChannels)
                return;

            if (_channelNames[channel] == name)
                return;

            _channelNames[channel] = name;
            Invalidate();
        }

        public void SetChannelColor(int channel, Color color)
        {
            if (channel < 0 || channel >= MaxChannels)
                return;

            if (_channelColors[channel] == color)
                return;

            _channelColors[channel] = color;

            // Recreate the pen only when the colour changes.
            _channelPens[channel] = new Pen(color, 1);

            Invalidate();
        }

        public void SetChannelEnabled(int channel, bool enabled)
        {
            if (channel < 0 || channel >= MaxChannels)
                return;

            if (_enabled[channel] == enabled)
                return;

            _enabled[channel] = enabled;
            Invalidate();
        }

        // ----------------------------------------------------
        // Sample management
        // ----------------------------------------------------

        // ------------------------------------------------------------
        // Add sample without triggering a redraw
        // ------------------------------------------------------------

        public void AddSample(
            float channel0,
            float channel1,
            float channel2,
            float channel3)
        {
            _samples[0][_head] = channel0;
            _samples[1][_head] = channel1;
            _samples[2][_head] = channel2;
            _samples[3][_head] = channel3;

            _head++;

            if (_head >= _capacity)
                _head = 0;

            if (_count < _capacity)
                _count++;
        }

        // ------------------------------------------------------------
        // Request screen redraw
        // ------------------------------------------------------------

        public void Refresh()
        {
            Invalidate();
        }

        public void Clear()
        {
            _head = 0;
            _count = 0;

            Invalidate();
        }

        // ----------------------------------------------------
        // Layout
        // ----------------------------------------------------

        protected override void MeasureOverride(
            int availableWidth,
            int availableHeight,
            out int desiredWidth,
            out int desiredHeight)
        {
            desiredWidth = Width;
            desiredHeight = Height;
        }

        protected override void ArrangeOverride(
            int arrangeWidth,
            int arrangeHeight)
        {
        }

        // ----------------------------------------------------
        // Rendering
        // ----------------------------------------------------

        public override void OnRender(DrawingContext dc)
        {
            int width = ActualWidth;
            int height = ActualHeight;

            if (width <= 1 || height <= 1)
                return;

            // Clear only this chart's local area.
            dc.DrawRectangle(
                _backgroundBrush,
                _backgroundPen,
                0,
                0,
                width,
                height);

            int plotLeft = _leftMargin;
            int plotRight = width - _rightMargin;
            int plotTop = _topMargin;

            int plotBottom =
                height -
                (_showTimeAxis ? _bottomMargin : 8);

            int plotWidth = plotRight - plotLeft;
            int plotHeight = plotBottom - plotTop;

            if (plotWidth <= 1 || plotHeight <= 8)
                return;

            int zoneHeight = plotHeight / MaxChannels;

            if (zoneHeight <= 6)
                return;

            if (_showGrid)
            {
                DrawGrid(
                    dc,
                    plotLeft,
                    plotTop,
                    plotWidth,
                    plotHeight,
                    zoneHeight);
            }

            DrawChannelLabels(
                dc.Bitmap,
                plotTop,
                zoneHeight);

            if (_count >= 2 && _maximum > _minimum)
            {
                DrawTraces(
                    dc,
                    plotLeft,
                    plotTop,
                    plotWidth,
                    zoneHeight);
            }

            if (_showTimeAxis)
            {
                DrawTimeAxis(
                    dc,
                    plotLeft,
                    plotBottom,
                    plotWidth);
            }
        }

        // ----------------------------------------------------
        // Grid
        // ----------------------------------------------------

        private void DrawGrid(
            DrawingContext dc,
            int left,
            int top,
            int width,
            int height,
            int zoneHeight)
        {
            int right = left + width;
            int bottom = top + height;

            for (int i = 0; i <= MaxChannels; i++)
            {
                int y = top + i * zoneHeight;

                dc.DrawLine(
                    _axisPen,
                    left,
                    y,
                    right,
                    y);
            }

            for (int x = left; x <= right; x += _gridSpacing)
            {
                dc.DrawLine(
                    _gridPen,
                    x,
                    top,
                    x,
                    bottom);
            }
        }

        // ----------------------------------------------------
        // Channel labels
        // ----------------------------------------------------

        // ----------------------------------------------------
        // Channel labels
        //
        // Bitmap.DrawText uses absolute screen coordinates.
        // DrawingContext uses panel-relative coordinates.
        // ----------------------------------------------------

        private void DrawChannelLabels(
            Bitmap bitmap,
            int top,
            int zoneHeight)
        {
            if (_labelFont == null)
                return;

            for (int i = 0; i < MaxChannels; i++)
            {
                int y =
                    top + i * zoneHeight +
                    (zoneHeight - _labelFont.Height) / 2;

                bitmap.DrawText(
                    _channelNames[i],
                    _labelFont,
                    _channelColors[i],
                    _screenLeft + 4,
                    _screenTop + y);
            }
        }

        // ----------------------------------------------------
        // Optimised trace rendering
        // ----------------------------------------------------

        private void DrawTraces(
            DrawingContext dc,
            int left,
            int top,
            int width,
            int zoneHeight)
        {
            float range = _maximum - _minimum;

            if (range <= 0f || _count < 2)
                return;

            float xScale =
                (float)width / (_capacity - 1);

            int oldestIndex = _head - _count;

            if (oldestIndex < 0)
                oldestIndex += _capacity;

            int startX =
                left + width -
                (int)((_count - 1) * xScale);

            for (int channel = 0;
                 channel < MaxChannels;
                 channel++)
            {
                if (!_enabled[channel])
                    continue;

                int zoneTop =
                    top + channel * zoneHeight;

                int innerTop = zoneTop + 3;
                int innerHeight = zoneHeight - 6;

                if (innerHeight <= 1)
                    continue;

                float yScale =
                    (float)(innerHeight - 1) / range;

                float[] samples = _samples[channel];

                int index = oldestIndex;

                int previousX = 0;
                int previousY = 0;

                for (int i = 0; i < _count; i++)
                {
                    float value = samples[index];

                    if (value < _minimum)
                        value = _minimum;
                    else if (value > _maximum)
                        value = _maximum;

                    int x =
                        startX + (int)(i * xScale);

                    int y =
                        innerTop + innerHeight - 1 -
                        (int)((value - _minimum) * yScale);

                    if (i > 0)
                    {
                        dc.DrawLine(
                            _channelPens[channel],
                            previousX,
                            previousY,
                            x,
                            y);
                    }

                    previousX = x;
                    previousY = y;

                    index++;

                    if (index >= _capacity)
                        index = 0;
                }
            }
        }

        // ----------------------------------------------------
        // Time axis
        // ----------------------------------------------------

        private void DrawTimeAxis(
            DrawingContext dc,
            int left,
            int bottom,
            int width)
        {
            if (_labelFont == null)
                return;

            int totalMilliseconds =
                (_capacity - 1) * _sampleIntervalMs;

            if (totalMilliseconds <= 0)
                return;

            int interval = _timeLabelIntervalSeconds;

            if (interval <= 0)
                return;

            int totalSeconds =
                totalMilliseconds / 1000;

            for (int seconds = 0;
                 seconds <= totalSeconds;
                 seconds += interval)
            {
                int x =
                    left + width -
                    seconds * width * 1000 /
                    totalMilliseconds;

                // Tick mark: local coordinates.
                dc.DrawLine(
                    _axisPen,
                    x,
                    bottom,
                    x,
                    bottom + 5);

                // Label: absolute framebuffer coordinates.
                dc.Bitmap.DrawText(
                    "-" + seconds.ToString() + "s",
                    _labelFont,
                    Color.White,
                    _screenLeft + x - 10,
                    _screenTop + bottom + 8);
            }
        }
    }
}