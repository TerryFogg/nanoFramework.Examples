using System.Drawing;

namespace nanoFramework.Visualisations
{
    public sealed class GaugeZone
    {
        public double Minimum { get; set; }
        public double Maximum { get; set; }

        public string Label { get; set; }
        public Color Color { get; set; }
    }
}