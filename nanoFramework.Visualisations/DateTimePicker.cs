using System;

using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.UI;

namespace nanoFramework.Visualisations
{
    public class DateTimePicker : Canvas
    {
        private int _layoutWidth;
        private int _layoutHeight;
        private const int TimeHeight = 42;
        private const int Spacing = 4;

        private readonly DatePicker _datePicker;
        private readonly TimeSelector _timeSelector;

        private bool _showTime = true;
        private bool _updating;

        public event EventHandler DateTimeChanged;

        private DateTimePickerSize _sizeStyle = DateTimePickerSize.Medium;

        public DateTimePickerSize SizeStyle
        {
            get { return _sizeStyle; }
            set
            {
                if (_sizeStyle == value)
                {
                    return;
                }

                _sizeStyle = value;
                ApplySizeStyle();
            }
        }

        public DateTimePicker()
        {
            _datePicker = new DatePicker();
            _timeSelector = new TimeSelector();

            _datePicker.DateChanged += OnDateChanged;
            _timeSelector.TimeChanged += OnTimeChanged;

            Children.Add(_datePicker);
            Children.Add(_timeSelector);

            _timeSelector.Visibility = Visibility.Visible;

            ApplySizeStyle();
        }

        // --------------------------------------------------------
        // Properties
        // --------------------------------------------------------

        public bool ShowTime
        {
            get { return _showTime; }
            set
            {
                if (_showTime == value)
                {
                    return;
                }

                _showTime = value;

                _timeSelector.Visibility = value
                    ? Visibility.Visible
                    : Visibility.Collapsed;

                // Only rearrange after dimensions have been assigned.
                if (_layoutWidth > 0 && _layoutHeight > 0)
                {
                    SetSize(_layoutWidth, _layoutHeight);
                }
            }
        }

        public DateTime SelectedDateTime
        {
            get
            {
                DateTime date = _datePicker.SelectedDate;

                if (!_showTime)
                {
                    return date.Date;
                }

                return new DateTime(
                    date.Year,
                    date.Month,
                    date.Day,
                    _timeSelector.Hour,
                    _timeSelector.Minute,
                    0);
            }

            set
            {
                _updating = true;

                _datePicker.SelectedDate = value.Date;
                _timeSelector.Hour = value.Hour;
                _timeSelector.Minute = value.Minute;

                _updating = false;

                RaiseChanged();
            }
        }

        public int MinuteStep
        {
            get { return _timeSelector.MinuteStep; }
            set { _timeSelector.MinuteStep = value; }
        }

        // --------------------------------------------------------
        // Explicit layout.
        // --------------------------------------------------------

        public void SetSize(int width, int height)
        {
            if (width <= 0 || height <= 0)
            {
                return;
            }

            _layoutWidth = width;
            _layoutHeight = height;

            Width = width;
            Height = height;

            int calendarHeight = height;

            if (_showTime)
            {
                calendarHeight -= TimeHeight + Spacing;
            }

            if (calendarHeight < 0)
            {
                calendarHeight = 0;
            }

            // Calendar.
            _datePicker.Width = width;
            _datePicker.Height = calendarHeight;

            Canvas.SetLeft(_datePicker, 0);
            Canvas.SetTop(_datePicker, 0);

            // Time selector.
            _timeSelector.Width = width;
            _timeSelector.Height = TimeHeight;

            Canvas.SetLeft(_timeSelector, 0);

            Canvas.SetTop(
                _timeSelector,
                calendarHeight + Spacing);
        }

        // --------------------------------------------------------
        // Events
        // --------------------------------------------------------

        private void OnDateChanged(
            object sender,
            EventArgs e)
        {
            if (!_updating)
            {
                RaiseChanged();
            }
        }

        private void OnTimeChanged(
            object sender,
            EventArgs e)
        {
            if (!_updating)
            {
                RaiseChanged();
            }
        }

        private void RaiseChanged()
        {
            if (DateTimeChanged != null)
            {
                DateTimeChanged(this, EventArgs.Empty);
            }
        }

        public void ApplySizeStyle()
        {
            int width;
            int height;

            switch (_sizeStyle)
            {
                case DateTimePickerSize.Small:
                    width = 240;
                    height = 200;
                    break;

                case DateTimePickerSize.Large:
                    width = 360;
                    height = 280;
                    break;

                default:
                    width = 300;
                    height = 240;
                    break;
            }

            SetSize(width, height);
        }

    }
}