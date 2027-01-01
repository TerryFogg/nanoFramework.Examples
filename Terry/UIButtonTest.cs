using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.Visualisations;
using System;
using System.Drawing;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("UI Buttons", 15)]
    public sealed class UIButtonTest : Canvas, IDiagnosticTest
    {
        private const int Columns = 3;
        private const int GalleryRows = 7;
        private const int GalleryCount = Columns * GalleryRows;

        private const int Margin = 10;
        private const int GallerySpacing = 6;
        private const int KeyboardSpacing = 3;

        private const int KeyboardRows = 3;
        private const int StatusHeight = 65;

        private readonly int _panelWidth;
        private readonly int _panelHeight;

        private readonly UIButton[] _galleryButtons =
            new UIButton[GalleryCount];

        private readonly UIButton[] _keyboardButtons =
            new UIButton[29];

        private int _clickCount;
        private string _lastClicked = "None";

        // ------------------------------------------------------------
        // Construction
        // ------------------------------------------------------------

        public UIButtonTest(int screenLeft,int width, int height)
        {
            _panelWidth = width;
            _panelHeight = height;

            Width = width;
            Height = height;

            Visibility = Visibility.Collapsed;

            // --------------------------------------------------------
            // Overall layout
            // --------------------------------------------------------

            int keyboardHeight = 32;

            int keyboardAreaHeight =
                KeyboardRows * keyboardHeight +
                (KeyboardRows - 1) * KeyboardSpacing;

            int galleryAreaHeight =
                height -
                StatusHeight -
                keyboardAreaHeight -
                Margin * 3;

            int buttonWidth =
                (width - Margin * 2 -
                 GallerySpacing * (Columns - 1)) / Columns;

            int buttonHeight =
                (galleryAreaHeight -
                 GallerySpacing * (GalleryRows - 1)) /
                GalleryRows;

            if (buttonHeight > 56)
            {
                buttonHeight = 56;
            }

            if (buttonHeight < 20)
            {
                buttonHeight = 20;
            }

            // --------------------------------------------------------
            // Gallery: 7 rows x 3 columns
            // --------------------------------------------------------

            AddButton(0, "Classic", UIButtonStyle.Classic,
                buttonWidth, buttonHeight,
                Color.FromArgb(60, 100, 160), Color.White);

            AddButton(1, "Flat", UIButtonStyle.Flat,
                buttonWidth, buttonHeight,
                Color.FromArgb(45, 110, 180), Color.White);

            AddButton(2, "Rounded", UIButtonStyle.Rounded,
                buttonWidth, buttonHeight,
                Color.FromArgb(50, 135, 190), Color.White);

            AddButton(3, "Outline", UIButtonStyle.Outline,
                buttonWidth, buttonHeight,
                Color.Black, Color.Cyan);

            AddButton(4, "Vista", UIButtonStyle.VistaGlass,
                buttonWidth, buttonHeight,
                Color.Blue, Color.White);

            AddButton(5, "OK", UIButtonStyle.Round,
                buttonWidth, buttonHeight,
                Color.FromArgb(35, 155, 90), Color.White);

            AddButton(6, "Red", UIButtonStyle.Flat,
                buttonWidth, buttonHeight,
                Color.FromArgb(190, 45, 45), Color.White);

            AddButton(7, "Green", UIButtonStyle.Rounded,
                buttonWidth, buttonHeight,
                Color.FromArgb(35, 145, 75), Color.White);

            AddButton(8, "Orange", UIButtonStyle.Rounded,
                buttonWidth, buttonHeight,
                Color.FromArgb(225, 125, 35), Color.Black);

            // --------------------------------------------------------
            // Gradient examples
            // --------------------------------------------------------

            AddGradientButton(9, "Ocean", buttonWidth, buttonHeight,
                Color.FromArgb(85, 205, 245),
                Color.FromArgb(10, 65, 155), Color.White);

            AddGradientButton(10, "Sunset", buttonWidth, buttonHeight,
                Color.FromArgb(255, 185, 65),
                Color.FromArgb(195, 45, 65), Color.White);

            AddGradientButton(11, "Forest", buttonWidth, buttonHeight,
                Color.FromArgb(120, 215, 105),
                Color.FromArgb(15, 95, 65), Color.White);

            AddGradientButton(12, "Purple", buttonWidth, buttonHeight,
                Color.FromArgb(195, 125, 245),
                Color.FromArgb(75, 35, 145), Color.White);

            AddGradientButton(13, "Steel", buttonWidth, buttonHeight,
                Color.FromArgb(225, 235, 245),
                Color.FromArgb(65, 85, 110), Color.Black);

            AddGradientButton(14, "Fire", buttonWidth, buttonHeight,
                Color.FromArgb(255, 95, 45),
                Color.FromArgb(115, 15, 25), Color.White);

            AddGradientButton(15, "Emerald", buttonWidth, buttonHeight,
                Color.FromArgb(95, 235, 185),
                Color.FromArgb(10, 105, 95), Color.White);

            AddGradientButton(16, "Midnight", buttonWidth, buttonHeight,
                Color.FromArgb(65, 105, 185),
                Color.FromArgb(10, 20, 55), Color.White);

            AddGradientButton(17, "Gold", buttonWidth, buttonHeight,
                Color.FromArgb(255, 225, 105),
                Color.FromArgb(155, 95, 15), Color.Black);

            AddGradientButton(18, "Rose", buttonWidth, buttonHeight,
                Color.FromArgb(255, 175, 195),
                Color.FromArgb(165, 55, 105), Color.White);

            AddGradientButton(19, "Sky", buttonWidth, buttonHeight,
                Color.FromArgb(175, 225, 255),
                Color.FromArgb(45, 125, 205), Color.Black);

            AddGradientButton(20, "Lime", buttonWidth, buttonHeight,
                Color.FromArgb(205, 245, 115),
                Color.FromArgb(85, 155, 25), Color.Black);

            // --------------------------------------------------------
            // Keyboard
            // --------------------------------------------------------

            int keyboardTop =
                Margin +
                GalleryRows * (buttonHeight + GallerySpacing) +
                Margin;

            CreateKeyboard(
                width,
                keyboardTop,
                keyboardHeight);
        }

        // ------------------------------------------------------------
        // Standard gallery button
        // ------------------------------------------------------------

        private void AddButton(
            int index,
            string caption,
            UIButtonStyle style,
            int width,
            int height,
            Color background,
            Color foreground)
        {
            UIButton button = new UIButton(
                caption,
                Program.SmallFont,
                width,
                height)
            {
                Style = style,
                BackgroundColor = background,
                ForegroundColor = foreground
            };

            PositionGalleryButton(button, index, width, height);
        }

        // ------------------------------------------------------------
        // Gradient gallery button
        // ------------------------------------------------------------

        private void AddGradientButton(
            int index,
            string caption,
            int width,
            int height,
            Color top,
            Color bottom,
            Color foreground)
        {
            UIButton button = new UIButton(
                caption,
                Program.SmallFont,
                width,
                height)
            {
                Style = UIButtonStyle.Gradient,
                GradientTop = top,
                GradientBottom = bottom,
                ForegroundColor = foreground
            };

            PositionGalleryButton(button, index, width, height);
        }

        // ------------------------------------------------------------
        // Gallery positioning
        // ------------------------------------------------------------

        private void PositionGalleryButton(
            UIButton button,
            int index,
            int width,
            int height)
        {
            int column = index % Columns;
            int row = index / Columns;

            int left =
                Margin + column * (width + GallerySpacing);

            int top =
                Margin + row * (height + GallerySpacing);

            Canvas.SetLeft(button, left);
            Canvas.SetTop(button, top);

            button.Click += OnButtonClick;

            Children.Add(button);
            _galleryButtons[index] = button;
        }

        // ------------------------------------------------------------
        // Keyboard creation
        // ------------------------------------------------------------

        private void CreateKeyboard(
            int width,
            int top,
            int keyHeight)
        {
            string[] row1 =
            {
                "Q", "W", "E", "R", "T",
                "Y", "U", "I", "O", "P"
            };

            string[] row2 =
            {
                "A", "S", "D", "F", "G",
                "H", "J", "K", "L"
            };

            string[] row3 =
            {
                "Z", "X", "C", "V", "B",
                "N", "M", "<", "Space", "Enter"
            };

            int keyIndex = 0;

            keyIndex = AddKeyboardRow(
                row1, top, width, keyHeight, keyIndex);

            keyIndex = AddKeyboardRow(
                row2,
                top + keyHeight + KeyboardSpacing,
                width,
                keyHeight,
                keyIndex);

            AddKeyboardRow(
                row3,
                top + (keyHeight + KeyboardSpacing) * 2,
                width,
                keyHeight,
                keyIndex);
        }

        // ------------------------------------------------------------
        // Keyboard row
        // ------------------------------------------------------------

        private int AddKeyboardRow(
            string[] keys,
            int top,
            int width,
            int height,
            int startIndex)
        {
            int count = keys.Length;

            int keyWidth =
                (width - Margin * 2 -
                 KeyboardSpacing * (count - 1)) / count;

            int rowWidth =
                count * keyWidth +
                KeyboardSpacing * (count - 1);

            int left =
                (width - rowWidth) / 2;

            for (int i = 0; i < count; i++)
            {
                UIButton button = new UIButton(
                    keys[i],
                    Program.SmallFont,
                    keyWidth,
                    height)
                {
                    Style = UIButtonStyle.Classic,
                    BackgroundColor =
                        Color.FromArgb(85, 90, 100),
                    ForegroundColor = Color.White,
                    BorderColor =
                        Color.FromArgb(145, 150, 160)
                };

                Canvas.SetLeft(
                    button,
                    left + i * (keyWidth + KeyboardSpacing));

                Canvas.SetTop(button, top);

                button.Click += OnButtonClick;

                Children.Add(button);

                _keyboardButtons[startIndex + i] = button;
            }

            return startIndex + count;
        }

        // ------------------------------------------------------------
        // Click handling
        // ------------------------------------------------------------

        private void OnButtonClick(object sender, EventArgs e)
        {
            UIButton button = (UIButton)sender;

            _clickCount++;
            _lastClicked = button.Caption;

            Invalidate();
        }

        // ------------------------------------------------------------
        // Start / Stop
        // ------------------------------------------------------------

        public void Start()
        {
            _clickCount = 0;
            _lastClicked = "None";

            Visibility = Visibility.Visible;
            Invalidate();
        }

        public void Stop()
        {
            Visibility = Visibility.Collapsed;
        }

        // ------------------------------------------------------------
        // Rendering
        // ------------------------------------------------------------

        public override void OnRender(DrawingContext dc)
        {
            dc.DrawRectangle(
                new SolidColorBrush(Color.Black),
                null,
                0,
                0,
                _panelWidth,
                _panelHeight);

            int statusTop =
                _panelHeight - StatusHeight + 5;

            dc.DrawText(
                "UI BUTTON TEST",
                Program.TitleFont,
                Color.White,
                Margin,
                statusTop);

            dc.DrawText(
                "Clicks: " + _clickCount,
                Program.SmallFont,
                Color.Cyan,
                Margin,
                statusTop + 25);

            dc.DrawText(
                "Last: " + _lastClicked,
                Program.SmallFont,
                Color.Yellow,
                Margin,
                statusTop + 43);
        }
    }
}