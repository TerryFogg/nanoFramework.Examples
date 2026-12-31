using System;
using System.Drawing;

using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.UI;
using nanoFramework.Visualisations;

using Terry;

namespace GraphicsDiagnostics
{
    public sealed class NavigationPanel : Canvas
    {
        private const int HeaderHeight = 28;
        private const int ArrowHeight = 50;
        private const int ButtonHeight = 64;
        private const int ButtonMargin = 4;

        private readonly int _panelWidth;
        private readonly int _panelHeight;
        private readonly string[] _testLabels;

        private readonly UIButton _upButton;
        private readonly UIButton _downButton;
        private readonly UIButton[] _testButtons;

        private int _selectedTest = 1;
        private int _firstVisibleTest;

        public event EventHandler SelectedTestChanged;

        // ------------------------------------------------------------
        // Construction
        // ------------------------------------------------------------

        public NavigationPanel(
            int panelWidth,
            int panelHeight,
            string[] testLabels)
        {
            _panelWidth = panelWidth;
            _panelHeight = panelHeight;
            _testLabels = testLabels;

            Width = panelWidth;
            Height = panelHeight;

            int buttonWidth = panelWidth - ButtonMargin * 2;

            // --------------------------------------------------------
            // Up arrow
            // --------------------------------------------------------

            _upButton = CreateButton(
                "UP",
                buttonWidth,
                ArrowHeight);

            Canvas.SetLeft(_upButton, ButtonMargin);
            Canvas.SetTop(_upButton, HeaderHeight);

            _upButton.Click += OnUpClicked;
            Children.Add(_upButton);

            // --------------------------------------------------------
            // Down arrow
            // --------------------------------------------------------

            _downButton = CreateButton(
                "DOWN",
                buttonWidth,
                ArrowHeight);

            Canvas.SetLeft(_downButton, ButtonMargin);

            Canvas.SetTop(
                _downButton,
                panelHeight - ArrowHeight);

            _downButton.Click += OnDownClicked;
            Children.Add(_downButton);

            // --------------------------------------------------------
            // Test buttons
            // --------------------------------------------------------

            int visibleCount = GetVisibleTestCount();

            _testButtons = new UIButton[visibleCount];

            int listTop = HeaderHeight + ArrowHeight + ButtonMargin;

            for (int i = 0; i < visibleCount; i++)
            {
                UIButton button = CreateButton(
                    "",
                    buttonWidth,
                    ButtonHeight - 4);

                Canvas.SetLeft(button, ButtonMargin);

                Canvas.SetTop(
                    button,
                    listTop + i * ButtonHeight + 2);

                button.Click += OnTestClicked;

                Children.Add(button);

                _testButtons[i] = button;
            }

            UpdateButtons();
        }

        // ------------------------------------------------------------
        // Button factory
        // ------------------------------------------------------------

        private UIButton CreateButton(
            string caption,
            int width,
            int height)
        {
            return new UIButton(
                caption,
                Program.SmallFont,
                width,
                height)
            {
                Style = UIButtonStyle.Classic,
                BackgroundColor = Color.FromArgb(38, 48, 62),
                ForegroundColor = Color.White,
                BorderColor = Color.Gray
            };
        }

        // ------------------------------------------------------------
        // Properties
        // ------------------------------------------------------------

        public int SelectedTest
        {
            get { return _selectedTest; }
            set
            {
                _selectedTest = value;
                EnsureSelectedTestVisible();
                UpdateButtons();
            }
        }

        public int FirstVisibleTest
        {
            get { return _firstVisibleTest; }
        }

        // ------------------------------------------------------------
        // Scrolling
        // ------------------------------------------------------------

        private void OnUpClicked(object sender, EventArgs e)
        {
            Scroll(-1);
        }

        private void OnDownClicked(object sender, EventArgs e)
        {
            Scroll(1);
        }

        public void Scroll(int direction)
        {
            int maximumFirstTest =
                _testLabels.Length - _testButtons.Length;

            if (maximumFirstTest < 0)
            {
                maximumFirstTest = 0;
            }

            _firstVisibleTest += direction;

            if (_firstVisibleTest < 0)
            {
                _firstVisibleTest = 0;
            }

            if (_firstVisibleTest > maximumFirstTest)
            {
                _firstVisibleTest = maximumFirstTest;
            }

            UpdateButtons();
        }

        // ------------------------------------------------------------
        // Test selection
        // ------------------------------------------------------------

        private void OnTestClicked(object sender, EventArgs e)
        {
            UIButton button = (UIButton)sender;

            for (int i = 0; i < _testButtons.Length; i++)
            {
                if (_testButtons[i] == button)
                {
                    int testNumber =
                        _firstVisibleTest + i + 1;

                    SelectedTest = testNumber;

                    if (SelectedTestChanged != null)
                    {
                        SelectedTestChanged(
                            this,
                            EventArgs.Empty);
                    }

                    return;
                }
            }
        }

        // ------------------------------------------------------------
        // Update button appearance
        // ------------------------------------------------------------

        private void UpdateButtons()
        {
            _upButton.IsEnabled = _firstVisibleTest > 0;

            _downButton.IsEnabled =
                _firstVisibleTest + _testButtons.Length <
                _testLabels.Length;

            for (int i = 0; i < _testButtons.Length; i++)
            {
                int index = _firstVisibleTest + i;

                UIButton button = _testButtons[i];

                if (index >= _testLabels.Length)
                {
                    button.Visibility = Visibility.Collapsed;
                    continue;
                }

                button.Visibility = Visibility.Visible;
                button.Caption = _testLabels[index];

                bool selected = index + 1 == _selectedTest;

                button.BackgroundColor = selected
                    ? Color.DarkBlue
                    : Color.FromArgb(38, 48, 62);

                button.BorderColor = selected
                    ? Color.Cyan
                    : Color.Gray;
            }
        }

        // ------------------------------------------------------------
        // Visible button count
        // ------------------------------------------------------------

        private int GetVisibleTestCount()
        {
            int listHeight =
                _panelHeight -
                HeaderHeight -
                2 * ArrowHeight -
                ButtonMargin * 2;

            int count = listHeight / ButtonHeight;

            if (count < 1)
            {
                count = 1;
            }

            if (count > _testLabels.Length)
            {
                count = _testLabels.Length;
            }

            return count;
        }

        // ------------------------------------------------------------
        // Ensure selected test is visible
        // ------------------------------------------------------------

        private void EnsureSelectedTestVisible()
        {
            int selectedIndex = _selectedTest - 1;

            if (selectedIndex < _firstVisibleTest)
            {
                _firstVisibleTest = selectedIndex;
            }
            else if (selectedIndex >=
                     _firstVisibleTest + _testButtons.Length)
            {
                _firstVisibleTest =
                    selectedIndex - _testButtons.Length + 1;
            }

            int maximumFirstTest =
                _testLabels.Length - _testButtons.Length;

            if (maximumFirstTest < 0)
            {
                maximumFirstTest = 0;
            }

            if (_firstVisibleTest > maximumFirstTest)
            {
                _firstVisibleTest = maximumFirstTest;
            }
        }
    }
}
