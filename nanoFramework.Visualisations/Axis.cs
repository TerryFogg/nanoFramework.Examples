namespace nanoFramework.Visualisations
{
    public enum AxisLabelFormat
    {
        Automatic,
        Integer,
        Decimal
    }

    public class Axis
    {
        public string Title { get; set; }

        public double Minimum { get; set; }
        public double Maximum { get; set; }

        public bool AutoScale { get; set; }

        public bool AutoTickInterval { get; set; }
        public double TickInterval { get; set; }

        public int TickCount { get; set; }

        public bool ShowGrid { get; set; }
        public bool ShowLabels { get; set; }

        public AxisLabelFormat LabelFormat { get; set; }
        public int DecimalPlaces { get; set; }

        public Axis()
        {
            Title = "";

            Minimum = 0;
            Maximum = 100;

            AutoScale = true;

            AutoTickInterval = true;
            TickInterval = 10;
            TickCount = 5;

            ShowGrid = true;
            ShowLabels = true;

            LabelFormat = AxisLabelFormat.Automatic;
            DecimalPlaces = 2;
        }
    }
}