using System;
using System.Collections;
using System.Drawing;
using System.Threading;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Threading;

namespace nanoFramework.Visualisations
{
    public enum StatusIndicatorStyle
    {
        LED,
        PanelLight,
        Badge
    }

    public enum StatusIndicatorState
    {
        Off,
        On,
        Warning,
        Alarm,
        Unknown,
        Disabled
    }

    public enum StatusLabelPosition
    {
        Left,
        Right,
        Top,
        Bottom
    }

    public class StatusIndicator : Visualisation
    {
        private StatusIndicatorStyle _style =
            StatusIndicatorStyle.LED;

        private StatusIndicatorState _state =
            StatusIndicatorState.Off;

        private StatusLabelPosition _labelPosition =
            StatusLabelPosition.Right;

        private string _label = "";
        private string _stateText = "";

        private bool _showLabel = true;
        private bool _showStateText = true;

        private bool _flashEnabled;
        private bool _flashVisible = true;
        private int _flashInterval = 1000;

        private Color _backgroundColor = Color.Black;
        private Color _textColor = Color.White;

        private Color _onColor = Color.Lime;
        private Color _warningColor = Color.Yellow;
        private Color _alarmColor = Color.Red;
        private Color _offColor = Color.DarkGray;
        private Color _unknownColor = Color.Cyan;
        private Color _disabledColor = Color.Gray;

        private Color _cachedFillColor;
        private SolidColorBrush _fillBrush;
        private Pen _fillPen;

        private Color _cachedBackgroundColor;
        private SolidColorBrush _backgroundBrush;

        private readonly SolidColorBrush _bezelBrush =
            new SolidColorBrush(
                Color.FromArgb(35, 39, 43));

        private readonly SolidColorBrush _innerBrush =
            new SolidColorBrush(
                Color.FromArgb(13, 17, 20));

        private readonly SolidColorBrush _badgeBrush =
            new SolidColorBrush(
                Color.FromArgb(28, 32, 37));

        private readonly Pen _darkPen =
            new Pen(Color.FromArgb(12, 12, 12), 1);

        private readonly Pen _lightPen =
            new Pen(Color.FromArgb(115, 120, 125), 1);

        public GraphFonts Fonts { get; set; }

        public StatusIndicator()
        {
            Fonts = new GraphFonts();
        }

        // ------------------------------------------------------------
        // Properties
        // ------------------------------------------------------------

        public StatusIndicatorStyle Style
        {
            get { return _style; }
            set
            {
                if (_style != value)
                {
                    _style = value;
                    Refresh();
                }
            }
        }

        public StatusIndicatorState State
        {
            get { return _state; }
            set
            {
                if (_state != value)
                {
                    _state = value;
                    Refresh();
                }
            }
        }

        public StatusLabelPosition LabelPosition
        {
            get { return _labelPosition; }
            set
            {
                if (_labelPosition != value)
                {
                    _labelPosition = value;
                    Refresh();
                }
            }
        }

        public string Label
        {
            get { return _label; }
            set
            {
                _label = value ?? "";
                Refresh();
            }
        }

        public string StateText
        {
            get { return _stateText; }
            set
            {
                _stateText = value ?? "";
                Refresh();
            }
        }

        public bool ShowLabel
        {
            get { return _showLabel; }
            set
            {
                _showLabel = value;
                Refresh();
            }
        }

        public bool ShowStateText
        {
            get { return _showStateText; }
            set
            {
                _showStateText = value;
                Refresh();
            }
        }

        public Color BackgroundColor
        {
            get { return _backgroundColor; }
            set
            {
                _backgroundColor = value;
                Refresh();
            }
        }

        public Color TextColor
        {
            get { return _textColor; }
            set
            {
                _textColor = value;
                Refresh();
            }
        }

        public Color OnColor
        {
            get { return _onColor; }
            set
            {
                _onColor = value;
                Refresh();
            }
        }

        public Color WarningColor
        {
            get { return _warningColor; }
            set
            {
                _warningColor = value;
                Refresh();
            }
        }

        public Color AlarmColor
        {
            get { return _alarmColor; }
            set
            {
                _alarmColor = value;
                Refresh();
            }
        }

        public Color OffColor
        {
            get { return _offColor; }
            set
            {
                _offColor = value;
                Refresh();
            }
        }

        public Color UnknownColor
        {
            get { return _unknownColor; }
            set
            {
                _unknownColor = value;
                Refresh();
            }
        }

        public Color DisabledColor
        {
            get { return _disabledColor; }
            set
            {
                _disabledColor = value;
                Refresh();
            }
        }

        // ------------------------------------------------------------
        // Flashing properties
        // ------------------------------------------------------------

        public bool FlashEnabled
        {
            get { return _flashEnabled; }
            set
            {
                if (_flashEnabled == value)
                {
                    return;
                }

                _flashEnabled = value;

                if (_flashEnabled)
                {
                    StatusIndicatorClock.Register(this);
                }
                else
                {
                    StatusIndicatorClock.Unregister(this);

                    _flashVisible = true;
                    Refresh();
                }
            }
        }

        public int FlashInterval
        {
            get { return _flashInterval; }
            set
            {
                if (value < 100)
                {
                    throw new ArgumentOutOfRangeException(
                        "FlashInterval");
                }

                if (_flashInterval == value)
                {
                    return;
                }

                _flashInterval = value;

                if (_flashEnabled)
                {
                    StatusIndicatorClock.UpdateIndicator(this);
                }
            }
        }

        public bool FlashVisible
        {
            get { return _flashVisible; }
            set
            {
                if (_flashVisible != value)
                {
                    _flashVisible = value;
                    Refresh();
                }
            }
        }

        public void StopFlashing()
        {
            FlashEnabled = false;
        }

        // Called only by the shared clock on the UI thread.
        internal void UpdateFlashFromClock(
            long elapsedMilliseconds)
        {
            if (!_flashEnabled)
            {
                return;
            }

            long phase =
                elapsedMilliseconds / _flashInterval;

            bool visible = (phase % 2) == 0;

            FlashVisible = visible;
        }

        // ------------------------------------------------------------
        // State colours
        // ------------------------------------------------------------

        private Color StateColor()
        {
            switch (_state)
            {
                case StatusIndicatorState.On:
                    return _onColor;

                case StatusIndicatorState.Warning:
                    return _warningColor;

                case StatusIndicatorState.Alarm:
                    return _alarmColor;

                case StatusIndicatorState.Unknown:
                    return _unknownColor;

                case StatusIndicatorState.Disabled:
                    return _disabledColor;

                default:
                    return _offColor;
            }
        }

        private string DefaultStateText()
        {
            switch (_state)
            {
                case StatusIndicatorState.On:
                    return "ON";

                case StatusIndicatorState.Warning:
                    return "WARN";

                case StatusIndicatorState.Alarm:
                    return "ALARM";

                case StatusIndicatorState.Unknown:
                    return "UNKNOWN";

                case StatusIndicatorState.Disabled:
                    return "DISABLED";

                default:
                    return "OFF";
            }
        }

        private string Caption()
        {
            return _stateText.Length > 0
                ? _stateText
                : DefaultStateText();
        }

        // ------------------------------------------------------------
        // Cached drawing resources
        // ------------------------------------------------------------

        private void UpdateFill(Color color)
        {
            if (_fillBrush == null ||
                _cachedFillColor != color)
            {
                _cachedFillColor = color;

                _fillBrush =
                    new SolidColorBrush(color);

                _fillPen =
                    new Pen(color, 1);
            }
        }

        private void UpdateBackground()
        {
            if (_backgroundBrush == null ||
                _cachedBackgroundColor != _backgroundColor)
            {
                _cachedBackgroundColor = _backgroundColor;

                _backgroundBrush =
                    new SolidColorBrush(_backgroundColor);
            }
        }

        // ------------------------------------------------------------
        // Rendering
        // ------------------------------------------------------------

        protected override void Render(DrawingContext dc)
        {
            int width = ActualWidth;
            int height = ActualHeight;

            if (width <= 0 || height <= 0)
            {
                return;
            }

            UpdateBackground();
            UpdateFill(StateColor());

            dc.DrawRectangle(
                _backgroundBrush,
                null,
                0,
                0,
                width,
                height);

            switch (_style)
            {
                case StatusIndicatorStyle.LED:
                    RenderLed(dc, width, height);
                    break;

                case StatusIndicatorStyle.PanelLight:
                    RenderPanelLight(dc, width, height);
                    break;

                case StatusIndicatorStyle.Badge:
                    RenderBadge(dc, width, height);
                    break;
            }
        }

        // ------------------------------------------------------------
        // LED
        // ------------------------------------------------------------

        private void RenderLed(
            DrawingContext dc,
            int width,
            int height)
        {
            int captionHeight =
                _showLabel && _label.Length > 0
                ? FontHeight() + 6
                : 0;

            int available =
                height - captionHeight - 8;

            int diameter =
                available < width - 12
                ? available
                : width - 12;

            if (diameter < 12)
            {
                return;
            }

            int x = (width - diameter) / 2;
            int y = 4 + (available - diameter) / 2;

            // Outer bezel.
            DrawFilledEllipse(
                dc,
                x,
                y,
                diameter,
                Color.FromArgb(55, 60, 65));

            // Recessed housing.
            DrawFilledEllipse(
                dc,
                x + 2,
                y + 2,
                diameter - 4,
                Color.FromArgb(15, 19, 22));

            int lensX = x + 5;
            int lensY = y + 5;
            int lensDiameter = diameter - 10;

            // Permanent coloured lens.
            Color lensColor = GetLensColor();

            DrawFilledEllipse(
                dc,
                lensX,
                lensY,
                lensDiameter,
                lensColor);

            // Flashing affects the central illumination only.
            bool illuminated =
                !_flashEnabled || _flashVisible;

            if (illuminated &&
                _state != StatusIndicatorState.Off &&
                _state != StatusIndicatorState.Disabled)
            {
                // 69% of lens diameter.
                int glowDiameter =
                    lensDiameter * 69 / 100;

                int glowX =
                    lensX +
                    (lensDiameter - glowDiameter) / 2;

                int glowY =
                    lensY +
                    (lensDiameter - glowDiameter) / 2;

                DrawCentralGlow(
                    dc,
                    glowX,
                    glowY,
                    glowDiameter,
                    lensColor);
            }

            if (captionHeight > 0)
            {
                int labelY = height - captionHeight;

                int gap =
                    labelY - (y + diameter);

                if (gap > 0)
                {
                    labelY -= gap / 2;
                }

                DrawCenteredText(
                    dc,
                    _label,
                    0,
                    labelY,
                    width,
                    captionHeight,
                    _textColor);
            }
        }

        private Color GetLensColor()
        {
            switch (_state)
            {
                case StatusIndicatorState.On:
                    return Color.FromArgb(0, 125, 0);

                case StatusIndicatorState.Warning:
                    return Color.FromArgb(175, 115, 0);

                case StatusIndicatorState.Alarm:
                    return Color.FromArgb(165, 20, 0);

                case StatusIndicatorState.Unknown:
                    return Color.FromArgb(0, 90, 145);

                case StatusIndicatorState.Disabled:
                    return Color.FromArgb(45, 45, 45);

                default:
                    return Color.FromArgb(65, 65, 65);
            }
        }

        // ------------------------------------------------------------
        // Native filled ellipse
        // ------------------------------------------------------------

        private void DrawFilledEllipse(
            DrawingContext dc,
            int x,
            int y,
            int diameter,
            Color color)
        {
            if (diameter <= 0)
            {
                return;
            }

            int cx = x + diameter / 2;
            int cy = y + diameter / 2;

            PointToScreen(ref cx, ref cy);

            int radius = diameter / 2;

            dc.Bitmap.DrawRadialGradientEllipse(
                Color.Black,
                0,
                cx,
                cy,
                radius,
                radius,
                color,
                color,
                0,
                0,
                Bitmap.OpacityOpaque);
        }

        // ------------------------------------------------------------
        // Native central glow
        // ------------------------------------------------------------

        private void DrawCentralGlow(
            DrawingContext dc,
            int x,
            int y,
            int diameter,
            Color lensColor)
        {
            if (diameter <= 2)
            {
                return;
            }

            int cx = x + diameter / 2;
            int cy = y + diameter / 2;

            PointToScreen(ref cx, ref cy);

            int radius = diameter / 2;

            Color centerColor;

            switch (_state)
            {
                case StatusIndicatorState.Warning:
                    centerColor =
                        Color.FromArgb(255, 235, 100);
                    break;

                case StatusIndicatorState.Alarm:
                    centerColor =
                        Color.FromArgb(255, 140, 65);
                    break;

                case StatusIndicatorState.On:
                    centerColor =
                        Color.FromArgb(80, 255, 80);
                    break;

                case StatusIndicatorState.Unknown:
                    centerColor =
                        Color.FromArgb(60, 210, 255);
                    break;

                default:
                    centerColor = lensColor;
                    break;
            }

            dc.Bitmap.DrawRadialGradientEllipse(
                Color.Black,
                0,
                cx,
                cy,
                radius,
                radius,
                centerColor,
                lensColor,
                0,
                0,
                Bitmap.OpacityOpaque);
        }

        // ------------------------------------------------------------
        // PanelLight
        // ------------------------------------------------------------

        private void RenderPanelLight(
            DrawingContext dc,
            int width,
            int height)
        {
            int left = 5;
            int top = height / 4;

            int boxWidth = width - 10;
            int boxHeight = height / 2;

            if (boxWidth <= 12 || boxHeight <= 12)
            {
                return;
            }

            dc.DrawRectangle(
                _bezelBrush,
                _lightPen,
                left,
                top,
                boxWidth,
                boxHeight);

            dc.DrawRectangle(
                _innerBrush,
                _darkPen,
                left + 3,
                top + 3,
                boxWidth - 6,
                boxHeight - 6);

            Color faceColor = StateColor();

            if (_flashEnabled && !_flashVisible)
            {
                faceColor = Darken(faceColor, 65);
            }

            UpdateFill(faceColor);

            dc.DrawRectangle(
                _fillBrush,
                null,
                left + 6,
                top + 6,
                boxWidth - 12,
                boxHeight - 12);

            string text =
                _showStateText ? Caption() : _label;

            DrawCenteredText(
                dc,
                text,
                left + 6,
                top + 6,
                boxWidth - 12,
                boxHeight - 12,
                Color.Black);
        }

        // ------------------------------------------------------------
        // Badge
        // ------------------------------------------------------------

        private void RenderBadge(
            DrawingContext dc,
            int width,
            int height)
        {
            int left = 4;
            int top = (height - 42) / 2;

            if (top < 4)
            {
                top = 4;
            }

            int badgeHeight = height - 2 * top;
            int badgeWidth = width - 8;

            if (badgeWidth <= 12 || badgeHeight <= 8)
            {
                return;
            }

            Color markerColor = StateColor();

            if (_flashEnabled && !_flashVisible)
            {
                markerColor = Darken(markerColor, 65);
            }

            UpdateFill(markerColor);

            dc.DrawRectangle(
                _badgeBrush,
                _fillPen,
                left,
                top,
                badgeWidth,
                badgeHeight);

            int markerSize = badgeHeight - 12;

            if (markerSize > 14)
            {
                markerSize = 14;
            }

            if (markerSize > 2)
            {
                DrawFilledEllipse(
                    dc,
                    left + 7,
                    top + (badgeHeight - markerSize) / 2,
                    markerSize,
                    markerColor);
            }

            string text =
                _showStateText ? Caption() : _label;

            int textLeft =
                left + markerSize + 13;

            DrawCenteredText(
                dc,
                text,
                textLeft,
                top,
                badgeWidth - (textLeft - left) - 2,
                badgeHeight,
                _textColor);
        }

        // ------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------

        private static Color Darken(
            Color color,
            int percentage)
        {
            return Color.FromArgb(
                color.R * percentage / 100,
                color.G * percentage / 100,
                color.B * percentage / 100);
        }

        private int FontHeight()
        {
            if (Fonts == null ||
                Fonts.AxisValues == null)
            {
                return 0;
            }

            return TextHelper.GetTextHeight(
                Fonts.AxisValues);
        }

        private void DrawCenteredText(
            DrawingContext dc,
            string text,
            int x,
            int y,
            int width,
            int height,
            Color color)
        {
            if (Fonts == null ||
                Fonts.AxisValues == null ||
                text == null ||
                text.Length == 0)
            {
                return;
            }

            int textWidth =
                TextHelper.GetTextWidth(
                    Fonts.AxisValues,
                    text);

            int textHeight =
                TextHelper.GetTextHeight(
                    Fonts.AxisValues);

            int tx =
                x + (width - textWidth) / 2;

            int ty =
                y + (height - textHeight) / 2;

            if (tx < x + 2)
            {
                tx = x + 2;
            }

            dc.DrawText(
                text,
                Fonts.AxisValues,
                color,
                tx,
                ty);
        }
    }

    // ================================================================
    // Shared flashing clock
    //
    // One timer for every StatusIndicator in the application.
    // This class is internal to the Visualisations library.
    // ================================================================

    internal static class StatusIndicatorClock
    {
        private const int ClockInterval = 50;

        private static readonly ArrayList _indicators =
            new ArrayList();

        private static readonly object _sync =
            new object();

        private static Timer _timer;

        private static Dispatcher _dispatcher;

        private static bool _updateQueued;

        private static long _startTicks;

        // ------------------------------------------------------------
        // Register an indicator
        // ------------------------------------------------------------

        internal static void Register(
            StatusIndicator indicator)
        {
            if (indicator == null)
            {
                return;
            }

            lock (_sync)
            {
                if (_indicators.Contains(indicator))
                {
                    return;
                }

                _indicators.Add(indicator);

                // First indicator establishes the shared clock.
                if (_timer == null)
                {
                    _dispatcher = indicator.Dispatcher;

                    _startTicks = DateTime.UtcNow.Ticks;

                    _updateQueued = false;

                    _timer = new Timer(
                        OnTimer,
                        null,
                        ClockInterval,
                        ClockInterval);
                }
            }

            UpdateIndicator(indicator);
        }

        // ------------------------------------------------------------
        // Unregister an indicator
        // ------------------------------------------------------------

        internal static void Unregister(
            StatusIndicator indicator)
        {
            lock (_sync)
            {
                _indicators.Remove(indicator);

                // Last indicator stops the shared timer.
                if (_indicators.Count == 0)
                {
                    if (_timer != null)
                    {
                        _timer.Dispose();
                        _timer = null;
                    }

                    _dispatcher = null;
                    _updateQueued = false;
                }
            }
        }

        // ------------------------------------------------------------
        // Timer callback
        //
        // Runs on a timer thread.
        // Does not touch UI controls directly.
        // ------------------------------------------------------------

        private static void OnTimer(object state)
        {
            Dispatcher dispatcher;

            lock (_sync)
            {
                if (_timer == null ||
                    _updateQueued ||
                    _indicators.Count == 0)
                {
                    return;
                }

                _updateQueued = true;
                dispatcher = _dispatcher;
            }

            if (dispatcher != null)
            {
                dispatcher.BeginInvoke(
                    new DispatcherOperationCallback(
                        UpdateAllIndicators),
                    null);
            }
        }

        // ------------------------------------------------------------
        // Update all registered indicators together
        //
        // Runs on the UI dispatcher.
        // ------------------------------------------------------------

        private static object UpdateAllIndicators(
            object state)
        {
            long elapsedMilliseconds;
            StatusIndicator[] snapshot;

            lock (_sync)
            {
                _updateQueued = false;

                if (_timer == null)
                {
                    return null;
                }

                elapsedMilliseconds =
                    (DateTime.UtcNow.Ticks - _startTicks) /
                    TimeSpan.TicksPerMillisecond;

                snapshot =
                    new StatusIndicator[_indicators.Count];

                for (int i = 0; i < _indicators.Count; i++)
                {
                    snapshot[i] =
                        (StatusIndicator)_indicators[i];
                }
            }

            for (int i = 0; i < snapshot.Length; i++)
            {
                snapshot[i].UpdateFlashFromClock(
                    elapsedMilliseconds);
            }

            return null;
        }

        // ------------------------------------------------------------
        // Update an indicator when its interval changes
        // or when it first registers.
        // ------------------------------------------------------------

        internal static void UpdateIndicator(
            StatusIndicator indicator)
        {
            long elapsedMilliseconds;

            lock (_sync)
            {
                if (_timer == null)
                {
                    return;
                }

                elapsedMilliseconds =
                    (DateTime.UtcNow.Ticks - _startTicks) /
                    TimeSpan.TicksPerMillisecond;
            }

            indicator.UpdateFlashFromClock(
                elapsedMilliseconds);
        }
    }
}