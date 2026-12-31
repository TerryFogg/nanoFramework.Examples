using System;
using System.Drawing;

using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Input;

namespace nanoFramework.Visualisations
{
    public class DatePicker : Visualisation
    {
        // --------------------------------------------------------
        // Static text resources
        // --------------------------------------------------------

        private static readonly string[] MonthNames =
        {
            "January", "February", "March",
            "April", "May", "June",
            "July", "August", "September",
            "October", "November", "December"
        };

        private static readonly string[] WeekdayNames =
        {
            "Su", "Mo", "Tu", "We",
            "Th", "Fr", "Sa"
        };

        // --------------------------------------------------------
        // Fields
        // --------------------------------------------------------

        private DateTime _selectedDate = DateTime.Today;
        private DateTime _displayMonth;

        private Color _accentColor =
            Color.FromArgb(0, 105, 15);

        private Color _selectionColor =
            Color.FromArgb(75, 235, 20);

        // --------------------------------------------------------
        // Events
        // --------------------------------------------------------

        public event EventHandler DateChanged;

        // --------------------------------------------------------
        // Properties
        // --------------------------------------------------------

        public GraphFonts Fonts { get; set; }

        public bool ShowAdjacentMonthDays { get; set; }

        public bool ShowTodayHighlight { get; set; }

        public DateTime SelectedDate
        {
            get { return _selectedDate; }
            set
            {
                DateTime date = value.Date;

                if (date == _selectedDate)
                {
                    return;
                }

                _selectedDate = date;

                // Keep the displayed month unchanged.
                Refresh();

                if (DateChanged != null)
                {
                    DateChanged(this, EventArgs.Empty);
                }
            }
        }

        public Color AccentColor
        {
            get { return _accentColor; }
            set
            {
                _accentColor = value;
                Refresh();
            }
        }

        public Color SelectionColor
        {
            get { return _selectionColor; }
            set
            {
                _selectionColor = value;
                Refresh();
            }
        }

        // --------------------------------------------------------
        // Construction
        // --------------------------------------------------------

        public DatePicker()
        {
            Fonts = new GraphFonts();

            _displayMonth = new DateTime(
                _selectedDate.Year,
                _selectedDate.Month,
                1);

            ShowAdjacentMonthDays = true;
            ShowTodayHighlight = true;
        }

        // --------------------------------------------------------
        // Layout dimensions
        // --------------------------------------------------------

        private int HeaderHeight
        {
            get { return 28; }
        }

        private int WeekHeight
        {
            get { return 22; }
        }

        private int GridTop
        {
            get { return HeaderHeight + WeekHeight; }
        }

        private int FirstOffset
        {
            get
            {
                return (int)_displayMonth.DayOfWeek;
            }
        }

        // --------------------------------------------------------
        // Month navigation
        // --------------------------------------------------------

        public void PreviousMonth()
        {
            int year = _displayMonth.Year;
            int month = _displayMonth.Month;

            month--;

            if (month < 1)
            {
                month = 12;
                year--;
            }

            if (year < 1)
            {
                return;
            }

            _displayMonth = new DateTime(year, month, 1);

            Refresh();
        }

        public void NextMonth()
        {
            int year = _displayMonth.Year;
            int month = _displayMonth.Month;

            month++;

            if (month > 12)
            {
                month = 1;
                year++;
            }

            if (year > 9999)
            {
                return;
            }

            _displayMonth = new DateTime(year, month, 1);

            Refresh();
        }

        public void GoToToday()
        {
            SelectedDate = DateTime.Today;

            _displayMonth = new DateTime(
                _selectedDate.Year,
                _selectedDate.Month,
                1);

            Refresh();
        }

        // --------------------------------------------------------
        // Calendar date calculations
        // --------------------------------------------------------

        private DateTime CellDate(int index)
        {
            return _displayMonth.AddDays(
                index - FirstOffset);
        }

        private bool TryCellDate(
            int index,
            out DateTime date)
        {
            int delta = index - FirstOffset;

            // Protect the lower DateTime boundary.
            if (delta < 0 &&
                _displayMonth.Year == 1 &&
                _displayMonth.Month == 1)
            {
                date = _displayMonth;
                return false;
            }

            // Protect the upper DateTime boundary.
            if (delta > 0 &&
                _displayMonth.Year == 9999 &&
                _displayMonth.Month == 12 &&
                delta > 30)
            {
                date = _displayMonth;
                return false;
            }

            date = CellDate(index);

            return true;
        }

        // --------------------------------------------------------
        // Rendering
        // --------------------------------------------------------

        protected override void Render(DrawingContext dc)
        {
            int w = ActualWidth;
            int h = ActualHeight;

            if (w < 70 || h <= GridTop + 6)
            {
                return;
            }

            // ----------------------------------------------------
            // Background
            // ----------------------------------------------------

            dc.DrawRectangle(
                new SolidColorBrush(Color.White),
                null,
                0, 0, w, h);

            // ----------------------------------------------------
            // Month header
            // ----------------------------------------------------

            dc.DrawRectangle(
                new SolidColorBrush(_accentColor),
                null,
                0, 0, w, HeaderHeight);

            // ----------------------------------------------------
            // Weekday header
            // ----------------------------------------------------

            dc.DrawRectangle(
                new SolidColorBrush(_accentColor),
                null,
                0,
                HeaderHeight,
                w,
                WeekHeight);

            // ----------------------------------------------------
            // Navigation arrows
            // ----------------------------------------------------

            Pen whitePen = new Pen(Color.White, 3);

            int midY = HeaderHeight / 2;

            // Previous month.
            dc.DrawLine(
                whitePen,
                23, midY - 7,
                13, midY);

            dc.DrawLine(
                whitePen,
                13, midY,
                23, midY + 7);

            // Next month.
            dc.DrawLine(
                whitePen,
                w - 24, midY - 7,
                w - 14, midY);

            dc.DrawLine(
                whitePen,
                w - 14, midY,
                w - 24, midY + 7);

            // ----------------------------------------------------
            // Month and year title
            // ----------------------------------------------------

            if (Fonts != null &&
                Fonts.AxisValues != null)
            {
                string title =
                    MonthNames[_displayMonth.Month - 1] +
                    " " +
                    _displayMonth.Year.ToString();

                DrawCentered(
                    dc,
                    title,
                    Color.White,
                    w / 2,
                    midY);
            }

            // ----------------------------------------------------
            // Weekday names
            // ----------------------------------------------------

            for (int col = 0; col < 7; col++)
            {
                int left = col * w / 7;
                int right = (col + 1) * w / 7;

                if (Fonts != null &&
                    Fonts.AxisValues != null)
                {
                    DrawCentered(
                        dc,
                        WeekdayNames[col],
                        Color.White,
                        (left + right) / 2,
                        HeaderHeight + WeekHeight / 2);
                }
            }

            // ----------------------------------------------------
            // Calendar grid
            // ----------------------------------------------------

            int gridHeight = h - GridTop;

            Pen gridPen = new Pen(
                Color.FromArgb(90, 165, 95), 1);

            for (int row = 0; row < 6; row++)
            {
                int top =
                    GridTop + row * gridHeight / 6;

                int bottom =
                    GridTop + (row + 1) * gridHeight / 6;

                for (int col = 0; col < 7; col++)
                {
                    int index = row * 7 + col;

                    int left = col * w / 7;
                    int right = (col + 1) * w / 7;

                    DateTime date;

                    if (!TryCellDate(index, out date))
                    {
                        continue;
                    }

                    bool adjacent =
                        date.Month != _displayMonth.Month ||
                        date.Year != _displayMonth.Year;

                    bool selected =
                        date == _selectedDate;

                    bool today =
                        date == DateTime.Today;

                    // --------------------------------------------
                    // Selected date background
                    // --------------------------------------------

                    if (selected)
                    {
                        dc.DrawRectangle(
                            new SolidColorBrush(
                                _selectionColor),
                            null,
                            left,
                            top,
                            right - left,
                            bottom - top);
                    }

                    // --------------------------------------------
                    // Today outline
                    // --------------------------------------------

                    if (ShowTodayHighlight &&
                        today &&
                        !selected)
                    {
                        dc.DrawRectangle(
                            null,
                            new Pen(_accentColor, 2),
                            left + 2,
                            top + 2,
                            right - left - 4,
                            bottom - top - 4);
                    }

                    // --------------------------------------------
                    // Day number
                    // --------------------------------------------

                    if ((!adjacent ||
                         ShowAdjacentMonthDays) &&
                        Fonts != null &&
                        Fonts.AxisValues != null)
                    {
                        Color textColor = adjacent
                            ? Color.Gray
                            : Color.Black;

                        DrawCentered(
                            dc,
                            date.Day.ToString(),
                            textColor,
                            (left + right) / 2,
                            (top + bottom) / 2);
                    }
                }
            }

            // ----------------------------------------------------
            // Vertical grid lines
            // ----------------------------------------------------

            for (int col = 0; col <= 7; col++)
            {
                int x = col * w / 7;

                if (x >= w)
                {
                    x = w - 1;
                }

                dc.DrawLine(
                    gridPen,
                    x,
                    GridTop,
                    x,
                    h - 1);
            }

            // ----------------------------------------------------
            // Horizontal grid lines
            // ----------------------------------------------------

            for (int row = 0; row <= 6; row++)
            {
                int y =
                    GridTop + row * gridHeight / 6;

                if (y >= h)
                {
                    y = h - 1;
                }

                dc.DrawLine(
                    gridPen,
                    0,
                    y,
                    w - 1,
                    y);
            }
        }

        // --------------------------------------------------------
        // Text helper
        // --------------------------------------------------------

        private void DrawCentered(
            DrawingContext dc,
            string text,
            Color color,
            int cx,
            int cy)
        {
            int textWidth =
                TextHelper.GetTextWidth(
                    Fonts.AxisValues,
                    text);

            int textHeight =
                TextHelper.GetTextHeight(
                    Fonts.AxisValues);

            dc.DrawText(
                text,
                Fonts.AxisValues,
                color,
                cx - textWidth / 2,
                cy - textHeight / 2);
        }

        // --------------------------------------------------------
        // Touch handling
        // --------------------------------------------------------

        protected override void OnTouchDown(TouchEventArgs e)
        {
            base.OnTouchDown(e);

            TouchInput[] touches = e.Touches;

            if (touches == null ||
                touches.Length == 0)
            {
                return;
            }

            int x = touches[0].X;
            int y = touches[0].Y;

            PointToClient(ref x, ref y);

            int w = ActualWidth;
            int h = ActualHeight;

            if (x < 0 || y < 0 ||
                x >= w || y >= h ||
                w < 70 || h <= GridTop + 6)
            {
                return;
            }

            // ----------------------------------------------------
            // Month navigation
            // ----------------------------------------------------

            if (y < HeaderHeight)
            {
                int navigationWidth = 60;

                if (navigationWidth > w / 3)
                {
                    navigationWidth = w / 3;
                }

                if (x < navigationWidth)
                {
                    PreviousMonth();
                }
                else if (x >= w - navigationWidth)
                {
                    NextMonth();
                }

                return;
            }

            // ----------------------------------------------------
            // Ignore weekday header
            // ----------------------------------------------------

            if (y < GridTop)
            {
                return;
            }

            // ----------------------------------------------------
            // Determine selected cell
            // ----------------------------------------------------

            int col = x * 7 / w;

            int row =
                (y - GridTop) * 6 /
                (h - GridTop);

            if (row > 5)
            {
                row = 5;
            }

            DateTime date;

            if (TryCellDate(
                row * 7 + col,
                out date))
            {
                // Selecting an adjacent-month date
                // does not navigate the calendar.
                SelectedDate = date;
            }
        }
    }
}