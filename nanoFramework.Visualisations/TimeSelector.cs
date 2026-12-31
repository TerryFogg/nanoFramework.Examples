using System;
using System.Drawing;

using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Input;

namespace nanoFramework.Visualisations
{
    public class TimeSelector : Visualisation
    {
        private int _hour;
        private int _minute;

        private Color _accentColor =
            Color.FromArgb(0, 105, 15);

        public event EventHandler TimeChanged;

        public GraphFonts Fonts { get; set; }

        public int Hour
        {
            get { return _hour; }
            set
            {
                if (value < 0 || value > 23)
                {
                    throw new ArgumentOutOfRangeException("Hour");
                }

                if (_hour == value)
                {
                    return;
                }

                _hour = value;
                Refresh();
                RaiseTimeChanged();
            }
        }

        public int Minute
        {
            get { return _minute; }
            set
            {
                if (value < 0 || value > 59)
                {
                    throw new ArgumentOutOfRangeException("Minute");
                }

                if (_minute == value)
                {
                    return;
                }

                _minute = value;
                Refresh();
                RaiseTimeChanged();
            }
        }

        public int MinuteStep { get; set; }

        public Color AccentColor
        {
            get { return _accentColor; }
            set
            {
                _accentColor = value;
                Refresh();
            }
        }

        public TimeSelector()
        {
            Fonts = new GraphFonts();

            // Default to 12:00.
            // The application can set the time later.
            _hour = 12;
            _minute = 0;

            MinuteStep = 1;
        }

        private void GetTimeArea(int width,
                        out int left,
                        out int areaWidth)
        {
            areaWidth = width * 60 / 100;
            left = (width - areaWidth) / 2;
        }

        private void RaiseTimeChanged()
        {
            if (TimeChanged != null)
            {
                TimeChanged(this, EventArgs.Empty);
            }
        }

        protected override void Render(DrawingContext dc)
        {
            int width = ActualWidth;
            int height = ActualHeight;

            if (width < 100 || height < 30)
            {
                return;
            }

            int left;
            int areaWidth;

            GetTimeArea(width, out left, out areaWidth);

            // --------------------------------------------------------
            // Full-width green background.
            // --------------------------------------------------------

            dc.DrawRectangle(
                new SolidColorBrush(_accentColor),
                null,
                0, 0, width, height);

            // --------------------------------------------------------
            // Central white time area.
            // --------------------------------------------------------

            dc.DrawRectangle(
                new SolidColorBrush(Color.White),
                null,
                left, 0, areaWidth, height);

            // --------------------------------------------------------
            // Seven time-control cells.
            // --------------------------------------------------------

            for (int i = 0; i < 7; i++)
            {
                int cellLeft =
                    left + i * areaWidth / 7;

                int cellRight =
                    left + (i + 1) * areaWidth / 7;

                bool button =
                    i == 0 || i == 2 ||
                    i == 4 || i == 6;

                if (button)
                {
                    dc.DrawRectangle(
                        new SolidColorBrush(
                            Color.FromArgb(225, 235, 225)),
                        new Pen(_accentColor, 1),
                        cellLeft,
                        0,
                        cellRight - cellLeft,
                        height);
                }
            }

            // --------------------------------------------------------
            // Time labels.
            // --------------------------------------------------------

            DrawCentered(dc, "-", 0, left, areaWidth, height);
            DrawCentered(dc, Format2(_hour), 1, left, areaWidth, height);
            DrawCentered(dc, "+", 2, left, areaWidth, height);
            DrawCentered(dc, ":", 3, left, areaWidth, height);
            DrawCentered(dc, "-", 4, left, areaWidth, height);
            DrawCentered(dc, Format2(_minute), 5, left, areaWidth, height);
            DrawCentered(dc, "+", 6, left, areaWidth, height);
        }

        private void DrawCentered(
            DrawingContext dc,
            string text,
            int column,
            int left,
            int areaWidth,
            int height)
        {
            if (Fonts == null || Fonts.AxisValues == null)
            {
                return;
            }

            int cellLeft =
                left + column * areaWidth / 7;

            int cellRight =
                left + (column + 1) * areaWidth / 7;

            int textWidth =
                TextHelper.GetTextWidth(
                    Fonts.AxisValues, text);

            int textHeight =
                TextHelper.GetTextHeight(
                    Fonts.AxisValues);

            dc.DrawText(
                text,
                Fonts.AxisValues,
                Color.Black,
                (cellLeft + cellRight - textWidth) / 2,
                (height - textHeight) / 2);
        }

        private string Format2(int value)
        {
            if (value < 10)
            {
                return "0" + value.ToString();
            }

            return value.ToString();
        }

        protected override void OnTouchDown(TouchEventArgs e)
        {
            base.OnTouchDown(e);

            TouchInput[] touches = e.Touches;

            if (touches == null || touches.Length == 0)
            {
                return;
            }

            int x = touches[0].X;
            int y = touches[0].Y;

            PointToClient(ref x, ref y);

            int width = ActualWidth;
            int height = ActualHeight;

            if (width <= 0 || height <= 0)
            {
                return;
            }

            if (x < 0 || x >= width ||
                y < 0 || y >= height)
            {
                return;
            }

            int left;
            int areaWidth;

            GetTimeArea(width, out left, out areaWidth);

            // Ignore touches in the green side areas.
            if (x < left || x >= left + areaWidth)
            {
                return;
            }

            int column =
                (x - left) * 7 / areaWidth;

            int step = MinuteStep;

            if (step < 1)
            {
                step = 1;
            }

            switch (column)
            {
                case 0:
                    Hour = (_hour + 23) % 24;
                    break;

                case 2:
                    Hour = (_hour + 1) % 24;
                    break;

                case 4:
                    Minute = (_minute - step + 60) % 60;
                    break;

                case 6:
                    Minute = (_minute + step) % 60;
                    break;
            }
        }
    }
}