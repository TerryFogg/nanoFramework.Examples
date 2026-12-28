using System;
using System.Drawing;

using nanoFramework.UI;

namespace nanoFramework.Visualisations
{
    /// <summary>
    /// Lightweight drawing context for direct bitmap rendering.
    /// The owning RawPanel manages the bitmap and flushing.
    /// </summary>
    public sealed class RawDrawingContext
    {
        private readonly RawPanel _panel;
        private readonly Bitmap _bitmap;
        private readonly bool _trackChanges;

        internal RawDrawingContext(
            RawPanel panel,
            Bitmap bitmap,
            bool trackChanges)
        {
            _panel = panel;
            _bitmap = bitmap;
            _trackChanges = trackChanges;
        }

        // ------------------------------------------------------------
        // Properties
        // ------------------------------------------------------------

        public int Width
        {
            get
            {
                return _bitmap.Width;
            }
        }

        public int Height
        {
            get
            {
                return _bitmap.Height;
            }
        }

        // ------------------------------------------------------------
        // Clear
        // ------------------------------------------------------------

        public void Clear(Color color)
        {
            _bitmap.FillRectangle(
                0,
                0,
                Width,
                Height,
                color,
                Bitmap.OpacityOpaque);

            MarkDirty(0, 0, Width, Height);
        }

        // ------------------------------------------------------------
        // Lines
        // ------------------------------------------------------------

        public void DrawLine(
            Color color,
            int thickness,
            int x1,
            int y1,
            int x2,
            int y2)
        {
            if (thickness <= 0)
            {
                return;
            }

            _bitmap.DrawLine(
                color,
                thickness,
                x1,
                y1,
                x2,
                y2);

            int left = x1 < x2 ? x1 : x2;
            int top = y1 < y2 ? y1 : y2;

            int right = x1 > x2 ? x1 : x2;
            int bottom = y1 > y2 ? y1 : y2;

            // Allow for line thickness.
            int padding = thickness + 1;

            MarkDirty(
                left - padding,
                top - padding,
                right - left + padding * 2 + 1,
                bottom - top + padding * 2 + 1);
        }

        // ------------------------------------------------------------
        // Rectangle outline
        // ------------------------------------------------------------

        public void DrawRectangle(
            Color color,
            int thickness,
            int x,
            int y,
            int width,
            int height)
        {
            if (width <= 0 || height <= 0 ||
                thickness <= 0)
            {
                return;
            }

            _bitmap.DrawRectangle(
                x,
                y,
                width,
                height,
                thickness,
                color);

            MarkDirty(
                x - thickness,
                y - thickness,
                width + thickness * 2,
                height + thickness * 2);
        }

        // ------------------------------------------------------------
        // Filled rectangle
        // ------------------------------------------------------------

        public void FillRectangle(
            Color color,
            int x,
            int y,
            int width,
            int height)
        {
            if (width <= 0 || height <= 0)
            {
                return;
            }

            _bitmap.FillRectangle(
                x,
                y,
                width,
                height,
                color,
                Bitmap.OpacityOpaque);

            MarkDirty(x, y, width, height);
        }

        // ------------------------------------------------------------
        // Text
        // ------------------------------------------------------------

        public void DrawText(
            string text,
            Font font,
            Color color,
            int x,
            int y)
        {
            if (text == null || text.Length == 0 ||
                font == null)
            {
                return;
            }

            _bitmap.DrawText(
                text,
                font,
                color,
                x,
                y);

            // Conservative text bounds.
            // TextHelper provides the measured dimensions.
            int width = TextHelper.GetTextWidth(font, text);
            int height = TextHelper.GetTextHeight(font);

            MarkDirty(x, y, width, height);
        }

        // ------------------------------------------------------------
        // Dirty-region tracking
        // ------------------------------------------------------------

        private void MarkDirty(
            int x,
            int y,
            int width,
            int height)
        {
            if (!_trackChanges)
            {
                return;
            }

            _panel.MarkDirty(
                x,
                y,
                width,
                height);
        }
    }
}