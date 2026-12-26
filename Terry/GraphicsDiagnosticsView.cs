using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using System.Drawing;
using GraphicsDiagnostics;
using Terry;

public sealed class GraphicsDiagnosticsView : Panel
{

    private int _currentTest = 1;
    private readonly int _contentLeft;
    private readonly int _contentWidth;

    public int CurrentTest
    {
        get { return _currentTest; }
        set
        {
            _currentTest = value;
            Invalidate();
        }
    }

    public GraphicsDiagnosticsView(int contentLeft, int screenWidth)
    {
        _contentLeft = contentLeft;
        _contentWidth = screenWidth - contentLeft;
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
        if (_currentTest != 10 && _currentTest != 13 && _currentTest != 14)
        {
            dc.Bitmap.FillRectangle(_contentLeft, 0, _contentWidth, ActualHeight, Color.Black);
            DrawCompactTest(dc);
        }
    }

    private void DrawCompactTest(DrawingContext dc)
    {
        switch (_currentTest)
        {
            case 1:
                DrawOpacitySamples.Render(dc, _contentLeft, _contentWidth);
                break;
            case 2:
                DrawArgbSamples.Render(dc, _contentLeft, _contentWidth);
                break;
            case 3:
                DrawLineSamples.Render(dc, _contentLeft, _contentWidth);
                break;
            case 4:
                DrawOutlineSamples.Render(dc, _contentLeft, _contentWidth);
                break;
            case 5:
                GradientPanel.Render(dc, _contentLeft, _contentWidth);
                break;
            case 6:
                DrawRoundedSamples.Render(dc, _contentLeft, _contentWidth);
                break;
            case 7:
                DrawAeroSamples.Render(dc, _contentLeft, _contentWidth);
                break;
            case 8:
                DrawGlassSamples.Render(dc, _contentLeft, _contentWidth);
                break;
        }
    }

}