using System;
using System.Drawing;

namespace nanoFramework.UI.Test
{
    public static class GraphicsDiagnostics
    {
        private static Font _font;

        public static void Run(Bitmap bmp, Font font)
        {
            _font = font;

            bmp.Clear();

            DrawOpacityTests(bmp);
            DrawAlphaTests(bmp);
            DrawGradientTests(bmp);
            DrawRoundedRectangleTests(bmp);
            DrawGlossTests(bmp);

            bmp.Flush();
        }

        private static void DrawOpacityTests(Bitmap bmp)
        {
            //
            // TEST 1
            //
            // Opacity behaviour.
            //
            // Expected:
            //
            // 0     = invisible
            // 64    = faint
            // 128   = medium
            // 192   = strong
            // 256   = fully opaque
            //

            bmp.DrawText("Opacity", _font, Color.White, 10, 5);

            bmp.FillRectangle(10, 20, 40, 25, Color.Blue, 0);
            bmp.FillRectangle(60, 20, 40, 25, Color.Blue, 64);
            bmp.FillRectangle(110, 20, 40, 25, Color.Blue, 128);
            bmp.FillRectangle(160, 20, 40, 25, Color.Blue, 192);
            bmp.FillRectangle(210, 20, 40, 25, Color.Blue, 256);

            bmp.DrawText("0", _font, Color.White, 20, 50);
            bmp.DrawText("64", _font, Color.White, 65, 50);
            bmp.DrawText("128", _font, Color.White, 110, 50);
            bmp.DrawText("192", _font, Color.White, 160, 50);
            bmp.DrawText("256", _font, Color.White, 208, 50);
        }

        private static void DrawAlphaTests(Bitmap bmp)
        {
            //
            // TEST 2
            //
            // Alpha channel behaviour.
            //
            // Expected:
            //
            // All three rectangles should appear
            // the same red colour.
            //
            // If true, ARGB alpha is ignored.
            //

            bmp.DrawText("ARGB", _font, Color.White, 10, 75);

            bmp.FillRectangle(
                10,
                95,
                60,
                30,
                Color.FromArgb(255, 255, 0, 0),
                Bitmap.OpacityOpaque);

            bmp.FillRectangle(
                80,
                95,
                60,
                30,
                Color.FromArgb(64, 255, 0, 0),
                Bitmap.OpacityOpaque);

            bmp.FillRectangle(
                150,
                95,
                60,
                30,
                Color.FromArgb(1, 255, 0, 0),
                Bitmap.OpacityOpaque);

            bmp.DrawText("A255", _font, Color.White, 15, 130);
            bmp.DrawText("A64", _font, Color.White, 90, 130);
            bmp.DrawText("A1", _font, Color.White, 165, 130);
        }

        private static void DrawGradientTests(Bitmap bmp)
        {
            //
            // TEST 3
            //
            // Horizontal gradient.
            //
            // Expected:
            //
            // Red -> Purple -> Blue
            //

            bmp.DrawText("Gradients", _font, Color.White, 10, 155);

            bmp.DrawRectangle(
                Color.White,
                1,
                10,
                175,
                140,
                40,
                0,
                0,
                Color.Red,
                10,
                175,
                Color.Blue,
                150,
                175,
                Bitmap.OpacityOpaque);

            //
            // Vertical gradient.
            //
            // Expected:
            //
            // White
            // Grey
            // Black
            //

            bmp.DrawRectangle(
                Color.White,
                1,
                170,
                175,
                80,
                40,
                0,
                0,
                Color.White,
                170,
                175,
                Color.Black,
                170,
                215,
                Bitmap.OpacityOpaque);
        }

        private static void DrawRoundedRectangleTests(Bitmap bmp)
        {
            //
            // TEST 4
            //
            // Rounded rectangle gradient.
            //
            // Expected:
            //
            // Proper rounded corners.
            // Gradient clipped correctly.
            // No square corners visible.
            //

            bmp.DrawText("Rounded", _font, Color.White, 10, 225);

            bmp.DrawRectangle(
                Color.Black,
                2,
                10,
                245,
                120,
                55,
                12,
                12,
                Color.LightBlue,
                10,
                245,
                Color.DarkBlue,
                10,
                300,
                Bitmap.OpacityOpaque);
        }

        private static void DrawGlossTests(Bitmap bmp)
        {
            //
            // TEST 5
            //
            // Simulated Aero button.
            //
            // Expected:
            //
            // Rounded blue body.
            // White gloss strip.
            // White inner border.
            //

            bmp.DrawRectangle(
                Color.Navy,
                1,
                160,
                245,
                130,
                55,
                12,
                12,
                Color.LightBlue,
                160,
                245,
                Color.Blue,
                160,
                300,
                Bitmap.OpacityOpaque);

            //
            // Gloss layer.
            //
            // Try:
            //
            // 32
            // 64
            // 96
            // 128
            //
            // to determine best Aero look.
            //

            bmp.DrawRectangle(
                Color.White,
                0,
                164,
                249,
                122,
                18,
                10,
                10,
                Color.White,
                0,
                0,
                Color.White,
                0,
                0,
                96);

            //
            // Inner highlight border.
            //

            bmp.DrawRoundRectangle(
                161,
                246,
                128,
                53,
                1,
                11,
                11,
                Color.White);

            bmp.DrawText("Aero", _font, Color.White, 205, 267);
        }
    }
}