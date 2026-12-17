using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nf_Fonts;
using System.Drawing;
using GraphicsDiagnostics;

public sealed class GraphicsDiagnosticsView : Panel
{

    private int _currentTest = 1;

    public int CurrentTest
    {
        get { return _currentTest; }
        set
        {
            _currentTest = value;
            Invalidate();
        }
    }

    public GraphicsDiagnosticsView()
    {
    }

    protected override void MeasureOverride(int availableWidth, int availableHeight, out int desiredWidth, out int desiredHeight)
    {
        desiredWidth = availableWidth;
        desiredHeight = availableHeight;
    }

    protected override void ArrangeOverride(int arrangeWidth, int arrangeHeight)
    {
    }

    public override void OnRender(DrawingContext dc)
    {
        Font font = Resources.GetFont(Resources.FontResources.small);

        dc.Bitmap.FillRectangle(0, 0, ActualWidth, ActualHeight, Color.Black);

        switch (_currentTest)
        {
            case 1:
                DrawOpacityTest(dc);
                break;

            case 2:
                DrawArgbTest(dc);
                break;

            case 3:
                DrawLineTest(dc);
                break;

            case 4:
                DrawOutlineRectangleTest(dc);
                break;

            case 5:
                DrawGradientRectangleTest(dc);
                break;

            case 6:
                DrawRoundedRectangleTest(dc);
                break;

            case 7:
                DrawAeroButtonTest(dc);
                break;

            case 8:
                DrawGlassButtonTest(dc);
                break;
        }
    }
    private void DrawOpacityTest(DrawingContext dc)
    {
        dc.Bitmap.DrawText("TEST 1 - OPACITY", Program.TitleFont, Color.White, 5, 5);

        dc.Bitmap.DrawText("Purpose", Program.NinaBFont, Color.Yellow, 5, 30);
        dc.Bitmap.DrawText("Verify opacity blending", Program.SmallFont, Color.White, 10, 45);

        dc.Bitmap.DrawText("Expected", Program.NinaBFont, Color.Yellow, 5, 65);
        dc.Bitmap.DrawText("0 invisible", Program.SmallFont, Color.White, 10, 80);
        dc.Bitmap.DrawText("64 faint", Program.SmallFont, Color.White, 10, 92);
        dc.Bitmap.DrawText("128 medium", Program.SmallFont, Color.White, 10, 104);
        dc.Bitmap.DrawText("192 strong", Program.SmallFont, Color.White, 10, 116);
        dc.Bitmap.DrawText("256 opaque", Program.SmallFont, Color.White, 10, 128);

        dc.Bitmap.DrawText("Pass", Program.NinaBFont, Color.Yellow, 5, 150);
        dc.Bitmap.DrawText("Brightness increases", Program.SmallFont, Color.White, 10, 165);
        dc.Bitmap.DrawText("left to right", Program.SmallFont, Color.White, 10, 177);

        dc.Bitmap.FillRectangle(140, 80, 30, 20, Color.Blue, 0);
        dc.Bitmap.FillRectangle(180, 80, 30, 20, Color.Blue, 64);
        dc.Bitmap.FillRectangle(220, 80, 30, 20, Color.Blue, 128);
        dc.Bitmap.FillRectangle(140, 110, 30, 20, Color.Blue, 192);
        dc.Bitmap.FillRectangle(180, 110, 30, 20, Color.Blue, 256);
    }

    private void DrawArgbTest(DrawingContext dc)
    {
        dc.Bitmap.DrawText("TEST 2 - ARGB ALPHA", Program.TitleFont, Color.White, 5, 5);

        dc.Bitmap.DrawText("Purpose", Program.NinaBFont, Color.Yellow, 5, 30);
        dc.Bitmap.DrawText("Verify ARGB alpha support", Program.SmallFont, Color.White, 10, 45);

        dc.Bitmap.DrawText("Expected", Program.NinaBFont, Color.Yellow, 5, 65);
        dc.Bitmap.DrawText("A255 solid red", Program.SmallFont, Color.White, 10, 80);
        dc.Bitmap.DrawText("A128 half transparent", Program.SmallFont, Color.White, 10, 92);
        dc.Bitmap.DrawText("A1 almost invisible", Program.SmallFont, Color.White, 10, 104);

        dc.Bitmap.DrawText("Pass", Program.NinaBFont, Color.Yellow, 5, 126);
        dc.Bitmap.DrawText("Each box visibly different", Program.SmallFont, Color.White, 10, 141);
        dc.Bitmap.DrawText("Lower alpha more transparent", Program.SmallFont, Color.White, 10, 153);

        dc.Bitmap.DrawText("Fail", Program.NinaBFont, Color.Yellow, 5, 175);
        dc.Bitmap.DrawText("All boxes look identical", Program.SmallFont, Color.White, 10, 190);
        dc.Bitmap.DrawText("Alpha channel ignored", Program.SmallFont, Color.White, 10, 202);

        dc.Bitmap.FillRectangle(170, 80, 50, 40, Color.FromArgb(255, 255, 0, 0), Bitmap.OpacityOpaque);

        dc.Bitmap.FillRectangle(230, 80, 50, 40, Color.FromArgb(128, 255, 0, 0), Bitmap.OpacityOpaque);

        dc.Bitmap.FillRectangle(290, 80, 50, 40, Color.FromArgb(1, 255, 0, 0), Bitmap.OpacityOpaque);

        dc.Bitmap.DrawText("A255", Program.SmallFont, Color.White, 175, 125);
        dc.Bitmap.DrawText("A128", Program.SmallFont, Color.White, 235, 125);
        dc.Bitmap.DrawText("A1", Program.SmallFont, Color.White, 300, 125);
    }
    private void DrawLineTest(DrawingContext dc)
    {
        dc.Bitmap.DrawText("TEST 3 - LINES", Program.TitleFont, Color.White, 5, 5);

        dc.Bitmap.DrawText("Purpose", Program.NinaBFont, Color.Yellow, 5, 30);
        dc.Bitmap.DrawText("Verify native line drawing", Program.SmallFont, Color.White, 10, 45);

        dc.Bitmap.DrawText("Expected", Program.NinaBFont, Color.Yellow, 5, 65);
        dc.Bitmap.DrawText("Red horizontal line", Program.SmallFont, Color.White, 10, 80);
        dc.Bitmap.DrawText("Green diagonal line", Program.SmallFont, Color.White, 10, 92);
        dc.Bitmap.DrawText("Blue diagonal line", Program.SmallFont, Color.White, 10, 104);

        dc.Bitmap.DrawText("Pass", Program.NinaBFont, Color.Yellow, 5, 126);
        dc.Bitmap.DrawText("Continuous lines", Program.SmallFont, Color.White, 10, 141);
        dc.Bitmap.DrawText("Correct colours", Program.SmallFont, Color.White, 10, 153);
        dc.Bitmap.DrawText("Correct endpoints", Program.SmallFont, Color.White, 10, 165);

        dc.Bitmap.DrawText("Fail", Program.NinaBFont, Color.Yellow, 5, 187);
        dc.Bitmap.DrawText("Broken segments", Program.SmallFont, Color.White, 10, 202);
        dc.Bitmap.DrawText("Missing pixels", Program.SmallFont, Color.White, 10, 214);

        dc.Bitmap.DrawLine(Color.Red, 1, 150, 80, 300, 80);
        dc.Bitmap.DrawLine(Color.Green, 1, 150, 110, 300, 160);
        dc.Bitmap.DrawLine(Color.Blue, 1, 150, 160, 300, 110);
    }
    private void DrawOutlineRectangleTest(DrawingContext dc)
    {
        dc.Bitmap.DrawText("TEST 4 - OUTLINES", Program.TitleFont, Color.White, 5, 5);

        dc.Bitmap.DrawText("Purpose", Program.NinaBFont, Color.Yellow, 5, 30);
        dc.Bitmap.DrawText("Verify rectangle borders", Program.SmallFont, Color.White, 10, 45);

        dc.Bitmap.DrawText("Expected", Program.NinaBFont, Color.Yellow, 5, 65);
        dc.Bitmap.DrawText("Yellow outline", Program.SmallFont, Color.White, 10, 80);
        dc.Bitmap.DrawText("2 pixel border", Program.SmallFont, Color.White, 10, 92);
        dc.Bitmap.DrawText("Square corners", Program.SmallFont, Color.White, 10, 104);

        dc.Bitmap.DrawText("Pass", Program.NinaBFont, Color.Yellow, 5, 126);
        dc.Bitmap.DrawText("All sides visible", Program.SmallFont, Color.White, 10, 141);
        dc.Bitmap.DrawText("Uniform thickness", Program.SmallFont, Color.White, 10, 153);

        dc.Bitmap.DrawText("Fail", Program.NinaBFont, Color.Yellow, 5, 175);
        dc.Bitmap.DrawText("Missing edges", Program.SmallFont, Color.White, 10, 190);
        dc.Bitmap.DrawText("Corner gaps", Program.SmallFont, Color.White, 10, 202);

        dc.Bitmap.DrawRectangle(Color.Yellow, 2, 170, 90, 120, 80, 0, 0, Color.Black, 0, 0, Color.Black, 0, 0, Bitmap.OpacityTransparent);
    }
    private void DrawGradientRectangleTest(DrawingContext dc)
    {
        dc.Bitmap.DrawText("TEST 5 - GRADIENTS", Program.TitleFont, Color.White, 5, 5);

        dc.Bitmap.DrawText("Purpose", Program.NinaBFont, Color.Yellow, 5, 30);
        dc.Bitmap.DrawText("Verify colour interpolation", Program.SmallFont, Color.White, 10, 45);

        dc.Bitmap.DrawText("Expected", Program.NinaBFont, Color.Yellow, 5, 65);
        dc.Bitmap.DrawText("Red to blue blend", Program.SmallFont, Color.White, 10, 80);
        dc.Bitmap.DrawText("Smooth transition", Program.SmallFont, Color.White, 10, 92);
        dc.Bitmap.DrawText("No abrupt steps", Program.SmallFont, Color.White, 10, 104);

        dc.Bitmap.DrawText("Pass", Program.NinaBFont, Color.Yellow, 5, 126);
        dc.Bitmap.DrawText("Continuous colour change", Program.SmallFont, Color.White, 10, 141);
        dc.Bitmap.DrawText("No solid fill", Program.SmallFont, Color.White, 10, 153);

        dc.Bitmap.DrawText("Fail", Program.NinaBFont, Color.Yellow, 5, 175);
        dc.Bitmap.DrawText("Gradient reversed", Program.SmallFont, Color.White, 10, 190);
        dc.Bitmap.DrawText("Single colour only", Program.SmallFont, Color.White, 10, 202);
        dc.Bitmap.DrawText("Visible banding", Program.SmallFont, Color.White, 10, 214);

        dc.Bitmap.DrawRectangle(Color.White, 1, 150, 80, 150, 60, 0, 0, Color.Red, 150, 80, Color.Blue, 300, 80, Bitmap.OpacityOpaque);
    }
    private void DrawRoundedRectangleTest(DrawingContext dc)
    {
        dc.Bitmap.DrawText("TEST 6 - ROUNDED", Program.TitleFont, Color.White, 5, 5);

        dc.Bitmap.DrawText("Purpose", Program.NinaBFont, Color.Yellow, 5, 30);
        dc.Bitmap.DrawText("Verify rounded corner clipping", Program.SmallFont, Color.White, 10, 45);

        dc.Bitmap.DrawText("Expected", Program.NinaBFont, Color.Yellow, 5, 65);
        dc.Bitmap.DrawText("Smooth corners", Program.SmallFont, Color.White, 10, 80);
        dc.Bitmap.DrawText("Gradient stays inside", Program.SmallFont, Color.White, 10, 92);
        dc.Bitmap.DrawText("Uniform border", Program.SmallFont, Color.White, 10, 104);

        dc.Bitmap.DrawText("Pass", Program.NinaBFont, Color.Yellow, 5, 126);
        dc.Bitmap.DrawText("Symmetric radius", Program.SmallFont, Color.White, 10, 141);
        dc.Bitmap.DrawText("No clipping defects", Program.SmallFont, Color.White, 10, 153);

        dc.Bitmap.DrawText("Fail", Program.NinaBFont, Color.Yellow, 5, 175);
        dc.Bitmap.DrawText("Square corners", Program.SmallFont, Color.White, 10, 190);
        dc.Bitmap.DrawText("Missing corner pixels", Program.SmallFont, Color.White, 10, 202);
        dc.Bitmap.DrawText("Gradient leaks", Program.SmallFont, Color.White, 10, 214);

        dc.Bitmap.DrawRectangle(Color.White, 2, 150, 70, 140, 90, 16, 16, Color.LightBlue, 150, 70, Color.DarkBlue, 150, 160, Bitmap.OpacityOpaque);
    }
    private void DrawAeroButtonTest(DrawingContext dc)
    {
        dc.Bitmap.DrawText("TEST 7 - AERO BUTTON", Program.TitleFont, Color.White, 5, 5);

        dc.Bitmap.DrawText("Purpose", Program.NinaBFont, Color.Yellow, 5, 30);
        dc.Bitmap.DrawText("Validate Aero composition", Program.SmallFont, Color.White, 10, 45);
        dc.Bitmap.DrawText("Expected", Program.NinaBFont, Color.Yellow, 5, 65);
        dc.Bitmap.DrawText("Soft gloss reflection", Program.SmallFont, Color.White, 10, 80);
        dc.Bitmap.DrawText("Rounded corners", Program.SmallFont, Color.White, 10, 92);
        dc.Bitmap.DrawText("Inner highlight border", Program.SmallFont, Color.White, 10, 104);
        dc.Bitmap.DrawText("Centered caption", Program.SmallFont, Color.White, 10, 116);

        int x = 170;
        int y = 75;
        int width = 150;
        int height = 60;

        dc.Bitmap.DrawRectangle(Color.Cyan, 1, x, y, width, height, 10, 10, Color.DeepSkyBlue, x, y, Color.DarkBlue, x, y + height, Bitmap.OpacityOpaque);
        dc.Bitmap.DrawRectangle(Color.Blue, 1, x + 2, y + 2, width - 4, height - 4, 8, 8, Color.LightSkyBlue, x + 2, y + 2, Color.MediumBlue, x + 2, y + height - 2, Bitmap.OpacityOpaque);
        dc.Bitmap.DrawRectangle(Color.White, 0, x + 6, y + 4, width - 12, 5, 6, 6, Color.White, 0, 0, Color.White, 0, 0, 160);
        dc.Bitmap.DrawRectangle(Color.White, 0, x + 6, y + 9, width - 12, 5, 4, 4, Color.White, 0, 0, Color.White, 0, 0, 128);
        dc.Bitmap.DrawRectangle(Color.White, 0, x + 6, y + 14, width - 12, 4, 2, 2, Color.White, 0, 0, Color.White, 0, 0, 64);
        dc.Bitmap.DrawRectangle(Color.White, 0, x + 6, y + 18, width - 12, 3, 1, 1, Color.White, 0, 0, Color.White, 0, 0, 32);
        dc.Bitmap.DrawRoundRectangle(x + 1, y + 1, width - 2, height - 2, 1, 9, 9, Color.White);
        dc.Bitmap.DrawText("Aero", Program.NinaBFont, Color.White, x + 52, y + 33);
    }

    private void DrawGlassButtonTest(DrawingContext dc)
    {
        dc.Bitmap.DrawText("TEST 8 - GLASS BUTTON", Program.TitleFont, Color.White, 5, 5);

        dc.Bitmap.DrawText("Purpose", Program.NinaBFont, Color.Yellow, 5, 30);
        dc.Bitmap.DrawText("Validate Vista glass style", Program.SmallFont, Color.White, 10, 45);

        dc.Bitmap.DrawText("Expected", Program.NinaBFont, Color.Yellow, 5, 65);
        dc.Bitmap.DrawText("Strong gloss cap", Program.SmallFont, Color.White, 10, 80);
        dc.Bitmap.DrawText("Dark lower body", Program.SmallFont, Color.White, 10, 92);
        dc.Bitmap.DrawText("Bright outer glow", Program.SmallFont, Color.White, 10, 104);

        DrawGlassButton(dc, 170, 60, 150, 44, Color.Cyan, "Blue");
        DrawGlassButtonPressed(dc, 170, 140, 150, 44, Color.Cyan, "Pressed");

        //DrawGlassButton(dc, 170, 120, 150, 44, Color.Lime, "Green");
        //DrawGlassButton(dc, 170, 180, 150, 44, Color.Orange, "Amber");
    }

    private void DrawGlassButton(DrawingContext dc, int x, int y, int width, int height, Color glowColor, string caption)
    {
        // Outer glow.
        dc.Bitmap.DrawRectangle(glowColor, 1, x, y, width, height, 12, 12, glowColor, x, y, glowColor, x, y + height, 192);
        // Dark body.
        dc.Bitmap.DrawRectangle(Color.Black, 1, x + 2, y + 2, width - 4, height - 4, 10, 10, glowColor, x + 2, y + 2, Color.Black, x + 2, y + height - 2, Bitmap.OpacityOpaque);
        // Main glass reflection.
        dc.Bitmap.DrawRectangle(Color.White, 0, x + 4, y + 3, width - 8, 10, 8, 8, Color.White, 0, 0, Color.White, 0, 0, 160);
        // Reflection fade.
        dc.Bitmap.DrawRectangle(Color.White, 0, x + 4, y + 13, width - 8, 6, 4, 4, Color.White, 0, 0, Color.White, 0, 0, 80);
        // Inner highlight border.
        dc.Bitmap.DrawRoundRectangle(x + 1, y + 1, width - 2, height - 2, 1, 11, 11, Color.White);
        // Caption.
        dc.Bitmap.DrawText(caption, Program.NinaBFont, Color.White, x + 55, y + 15);
    }

    private void DrawGlassButtonPressed(DrawingContext dc, int x, int y, int width, int height, Color glowColor, string caption)
    {
        //
        // Pressed buttons move slightly downward.
        //

        y += 2;

        // Outer border.
        dc.Bitmap.DrawRectangle(glowColor, 1, x, y, width, height, 12, 12, glowColor, x, y, glowColor, x, y + height, 128);
        // Darker body.
        dc.Bitmap.DrawRectangle(Color.Black, 1, x + 2, y + 2, width - 4, height - 4, 10, 10, Color.DarkBlue, x + 2, y + 2, Color.Navy, x + 2, y + height - 2, Bitmap.OpacityOpaque);
        // Smaller gloss.
        dc.Bitmap.DrawRectangle(Color.White, 0, x + 6, y + 4, width - 12, 4, 6, 6, Color.White, 0, 0, Color.White, 0, 0, 96);
        dc.Bitmap.DrawRectangle(Color.White, 0, x + 6, y + 8, width - 12, 3, 4, 4, Color.White, 0, 0, Color.White, 0, 0, 48);
        // Inner border.
        dc.Bitmap.DrawRoundRectangle(x + 1, y + 1, width - 2, height - 2, 1, 11, 11, Color.LightGray);
        // Caption.
        dc.Bitmap.DrawText(caption, Program.NinaBFont, Color.White, x + 55, y + 17);
    }
}