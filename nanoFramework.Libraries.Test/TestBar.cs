using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.Visualisations;
using System.Drawing;

namespace nanoFramework.Libraries.Test
{
    internal sealed class TestBar : Panel
    {
        private readonly int _barWidth;
        private readonly int _barHeight;
        private readonly string _text;
        private readonly Font _font;

        private readonly SolidColorBrush _background;
        private readonly Pen _border;

        private int _redrawCount;

        public TestBar(
            int width,
            int height,
            string text,
            Font font,
            Color background)
        {
            _barWidth = width;
            _barHeight = height;
            _text = text;
            _font = font;

            Width = width;
            Height = height;

            _background = new SolidColorBrush(background);
            _border = new Pen(Color.DarkGray, 1);
        }

        public void SetRedrawCount(int count)
        {
            _redrawCount = count;
            Invalidate();
        }

        protected override void MeasureOverride(
            int availableWidth,
            int availableHeight,
            out int desiredWidth,
            out int desiredHeight)
        {
            desiredWidth = _barWidth;
            desiredHeight = _barHeight;
        }

        protected override void ArrangeOverride(
            int arrangeWidth,
            int arrangeHeight)
        {
        }

        public override void OnRender(DrawingContext dc)
        {
            dc.DrawRectangle(
                _background,
                _border,
                0,
                0,
                _barWidth,
                _barHeight);

            if (_font == null)
            {
                return;
            }

            int textY =
                (_barHeight - _font.Height) / 2;

            dc.DrawText(
                _text,
                _font,
                Color.White,
                12,
                textY);

            string counter =
                "Redraws: " + _redrawCount;

            int counterWidth =
                TextHelper.GetTextWidth(
                    _font,
                    counter);

            int counterX =
                _barWidth - counterWidth - 12;

            if (counterX > 12)
            {
                dc.DrawText(
                    counter,
                    _font,
                    Color.Cyan,
                    counterX,
                    textY);
            }
        }
    }
}