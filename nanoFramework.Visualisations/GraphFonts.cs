using nanoFramework.UI;
using System.Drawing;

namespace nanoFramework.Visualisations
{
    public class GraphFonts
    {
        public Font Title { get; set; }
        public Font AxisTitle { get; set; }
        public Font AxisValues { get; set; }
        public Font Legend { get; set; }
        public Font PointLabels { get; set; }
        public Font Notes { get; set; }

        public GraphFonts()
        {
            Font robotoRegular = Resource1.GetFont(
                Resource1.FontResources.RobotoRegular12);

            Font robotoBold = Resource1.GetFont(
                Resource1.FontResources.RobotoBold18);

            Font small = Resource1.GetFont(
                Resource1.FontResources.small);

            Font courier = Resource1.GetFont(
                Resource1.FontResources.CourierNew);

            Title = robotoBold;
            AxisTitle = robotoRegular;
            AxisValues = small;
            Legend = robotoRegular;
            PointLabels = robotoRegular;
            Notes = courier;
        }
    }
}