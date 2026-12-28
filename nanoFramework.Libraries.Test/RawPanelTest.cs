using System;
using System.Drawing;
using System.Threading;
using nanoFramework.UI.Threading;

using nanoFramework.Visualisations;

namespace nanoFramework.Libraries.Test
{
    internal class RawPanelTest : RawPanel
    {
        private const int FrameIntervalMs = 50;
        private const int RectangleWidth = 60;
        private const int RectangleHeight = 30;
        private const int RectangleSpeed = 5;

        private int _rectangleX;
        private int _rectangleY;
        private int _direction = 1;

        private readonly int _minimumX;
        private readonly int _maximumX;

        public RawPanelTest(
            int screenX,
            int screenY,
            int width,
            int height)
            : base(screenX, screenY, width, height, true)
        {
            _minimumX = 20;
            _maximumX = width - RectangleWidth - 20;

            if (_maximumX < _minimumX)
            {
                _maximumX = _minimumX;
            }

            _rectangleX = _minimumX;
            _rectangleY = height - RectangleHeight - 30;
        }

        // ------------------------------------------------------------
        // Static background
        // ------------------------------------------------------------

        protected override void DrawBackground(
            RawDrawingContext rawDC)
        {
            rawDC.Clear(Color.Black);

            // Outer border.
            rawDC.DrawRectangle(
                Color.White,
                2,
                10,
                10,
                PanelWidth - 20,
                PanelHeight - 20);

            // Green diagonal.
            rawDC.DrawLine(
                Color.Lime,
                2,
                20,
                20,
                PanelWidth - 20,
                PanelHeight - 20);

            // Cyan diagonal.
            rawDC.DrawLine(
                Color.Cyan,
                2,
                PanelWidth - 20,
                20,
                20,
                PanelHeight - 20);

            // Yellow horizontal line.
            rawDC.DrawLine(
                Color.Yellow,
                3,
                20,
                PanelHeight / 2,
                PanelWidth - 20,
                PanelHeight / 2);
        }

        // ------------------------------------------------------------
        // Foreground drawing
        // ------------------------------------------------------------

        protected override void DrawFrame(
            RawDrawingContext rawDC)
        {
            DrawRectangle(rawDC);
        }

        protected override void DrawFrame(
            RawDrawingContext rawDC,
            int x,
            int y,
            int width,
            int height)
        {
            // RawPanel restores the background first.
            // Only the moving rectangle needs drawing.
            DrawRectangle(rawDC);
        }

        private void DrawRectangle(
            RawDrawingContext rawDC)
        {
            rawDC.FillRectangle(
                Color.Red,
                _rectangleX,
                _rectangleY,
                RectangleWidth,
                RectangleHeight);
        }


        private void MoveRectangle()
        {
            int previousX = _rectangleX;

            // Calculate the next position.
            _rectangleX += RectangleSpeed * _direction;

            if (_rectangleX >= _maximumX)
            {
                _rectangleX = _maximumX;
                _direction = -1;
            }
            else if (_rectangleX <= _minimumX)
            {
                _rectangleX = _minimumX;
                _direction = 1;
            }

            // Calculate the complete changed region.
            int dirtyX = previousX;

            if (_rectangleX < dirtyX)
            {
                dirtyX = _rectangleX;
            }

            int previousRight =
                previousX + RectangleWidth;

            int currentRight =
                _rectangleX + RectangleWidth;

            int dirtyRight = previousRight;

            if (currentRight > dirtyRight)
            {
                dirtyRight = currentRight;
            }

            int dirtyWidth = dirtyRight - dirtyX;

            // RawPanel handles:
            // 1. Restoring the cached background.
            // 2. Drawing the foreground.
            // 3. Flushing the changed region.
            Refresh(
                dirtyX,
                _rectangleY,
                dirtyWidth,
                RectangleHeight);
        }

        // ------------------------------------------------------------
        // Scheduled animation
        // ------------------------------------------------------------

        protected override void OnFrame()
        {
            MoveRectangle();
        }

    }
}