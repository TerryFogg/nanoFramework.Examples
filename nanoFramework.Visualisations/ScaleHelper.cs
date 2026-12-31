using System;

namespace nanoFramework.Visualisations
{
    public static class ScaleHelper
    {
        // ------------------------------------------------------------
        // Choose a convenient major tick interval.
        // ------------------------------------------------------------

        public static double NiceInterval(
            double minimum,
            double maximum,
            int targetIntervals)
        {
            if (targetIntervals < 1)
            {
                targetIntervals = 1;
            }

            double range = maximum - minimum;

            if (range <= 0 ||
                double.IsNaN(range) ||
                double.IsInfinity(range))
            {
                return 1;
            }

            double raw = range / targetIntervals;

            double exponent =
                Math.Floor(Math.Log10(raw));

            double magnitude =
                Math.Pow(10, exponent);

            double fraction = raw / magnitude;

            double nice;

            if (fraction <= 1)
            {
                nice = 1;
            }
            else if (fraction <= 2)
            {
                nice = 2;
            }
            else if (fraction <= 5)
            {
                nice = 5;
            }
            else
            {
                nice = 10;
            }

            return nice * magnitude;
        }

        // ------------------------------------------------------------
        // Round scale boundaries to the tick interval.
        // ------------------------------------------------------------

        public static void NiceRange(
            double minimum,
            double maximum,
            int targetIntervals,
            out double scaleMinimum,
            out double scaleMaximum,
            out double interval)
        {
            interval = NiceInterval(
                minimum, maximum, targetIntervals);

            scaleMinimum =
                Math.Floor(minimum / interval) * interval;

            scaleMaximum =
                Math.Ceiling(maximum / interval) * interval;

            if (scaleMaximum <= scaleMinimum)
            {
                scaleMaximum = scaleMinimum + interval;
            }
        }

        // ------------------------------------------------------------
        // Convert a value to a normalised fraction.
        // ------------------------------------------------------------

        public static double Fraction(
            double value,
            double minimum,
            double maximum)
        {
            if (maximum <= minimum)
            {
                return 0;
            }

            double fraction =
                (value - minimum) / (maximum - minimum);

            if (fraction < 0)
            {
                return 0;
            }

            if (fraction > 1)
            {
                return 1;
            }

            return fraction;
        }

        // ------------------------------------------------------------
        // Convert a value into a vertical pixel coordinate.
        // ------------------------------------------------------------

        public static int VerticalPosition(
            double value,
            double minimum,
            double maximum,
            int top,
            int height)
        {
            double fraction =
                Fraction(value, minimum, maximum);

            return top + height -
                (int)(height * fraction + 0.5);
        }

        public static int HorizontalPosition(
    double value,
    double minimum,
    double maximum,
    int left,
    int width)
        {
            double fraction =
                Fraction(value, minimum, maximum);

            return left +
                (int)(width * fraction + 0.5);
        }
    }
}