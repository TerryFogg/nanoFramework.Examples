using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;

namespace nanoFramework.Visualisations
{
    public abstract class Visualisation : Control
    {
        protected Visualisation()
        {
        }

        protected override void MeasureOverride(
            int availableWidth,
            int availableHeight,
            out int desiredWidth,
            out int desiredHeight)
        {
            desiredWidth = Width > 0 ? Width : availableWidth;
            desiredHeight = Height > 0 ? Height : availableHeight;
        }

        protected override void ArrangeOverride(
            int arrangeWidth,
            int arrangeHeight)
        {
        }

        public override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            Render(dc);
        }

        protected abstract void Render(DrawingContext dc);

        public void Refresh()
        {
            Invalidate();
        }
    }
}
