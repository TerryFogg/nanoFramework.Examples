using System;

namespace nanoFramework.Visualisations
{
    internal static class AxisHelper
    {
        private const int MaximumDecimalPlaces = 6;

        public static bool IsFinite(double value)
        {
            return !double.IsNaN(value) &&
                   !double.IsInfinity(value);
        }

        public static double CalculateTickInterval(
            double minimum,
            double maximum,
            int targetIntervals,
            bool integerOnly)
        {
            double range = maximum - minimum;

            if (!IsFinite(range) || range <= 0)
            {
                return 1;
            }

            if (targetIntervals < 1)
            {
                targetIntervals = 1;
            }

            double rawInterval = range / targetIntervals;

            if (integerOnly && rawInterval < 1)
            {
                rawInterval = 1;
            }

            if (!IsFinite(rawInterval) || rawInterval <= 0)
            {
                return 1;
            }

            double exponent = Math.Floor(Math.Log10(rawInterval));
            double magnitude = Math.Pow(10, exponent);

            if (!IsFinite(magnitude) || magnitude <= 0)
            {
                return 1;
            }

            double normalized = rawInterval / magnitude;
            double multiplier;

            if (normalized <= 1)
            {
                multiplier = 1;
            }
            else if (normalized <= 2)
            {
                multiplier = 2;
            }
            else if (normalized <= 5)
            {
                multiplier = 5;
            }
            else
            {
                multiplier = 10;
            }

            double interval = multiplier * magnitude;

            if (integerOnly && interval < 1)
            {
                interval = 1;
            }

            return IsFinite(interval) && interval > 0
                ? interval
                : 1;
        }

        public static double GetFirstTick(
            double minimum,
            double interval)
        {
            if (!IsFinite(minimum) ||
                !IsFinite(interval) ||
                interval <= 0)
            {
                return minimum;
            }

            return Math.Ceiling(minimum / interval) * interval;
        }

        public static int GetDecimalPlaces(double interval)
        {
            if (!IsFinite(interval) || interval <= 0)
            {
                return 0;
            }

            int places = 0;
            double scaled = interval;

            while (places < MaximumDecimalPlaces)
            {
                double rounded = Math.Floor(scaled + 0.5);

                if (Math.Abs(scaled - rounded) < 0.000001)
                {
                    break;
                }

                scaled *= 10;
                places++;
            }

            return places;
        }

        public static string FormatValue(
            double value,
            AxisLabelFormat format,
            int decimalPlaces,
            double interval)
        {
            if (!IsFinite(value))
            {
                return "?";
            }

            int places;

            switch (format)
            {
                case AxisLabelFormat.Integer:
                    places = 0;
                    break;

                case AxisLabelFormat.Decimal:
                    places = decimalPlaces;
                    break;

                default:
                    places = GetDecimalPlaces(interval);
                    break;
            }

            if (places < 0) { places = 0; }
            if (places > MaximumDecimalPlaces)
            {
                places = MaximumDecimalPlaces;
            }

            return FormatFixed(value, places);
        }

        private static string FormatFixed(double value, int places)
        {
            if (!IsFinite(value))
            {
                return "?";
            }

            double scale = Math.Pow(10, places);

            if (!IsFinite(scale) || scale <= 0)
            {
                return "?";
            }

            double scaled = Math.Abs(value) * scale;

            // Avoid overflow when converting to a 64-bit integer.
            if (!IsFinite(scaled) || scaled > 9000000000000000.0)
            {
                return value.ToString();
            }

            long rounded = (long)Math.Floor(scaled + 0.5);

            long whole = rounded / (long)scale;
            long fraction = rounded % (long)scale;

            string result = whole.ToString();

            if (places > 0)
            {
                string fractionText = fraction.ToString();

                while (fractionText.Length < places)
                {
                    fractionText = "0" + fractionText;
                }

                result += "." + fractionText;
            }

            if (value < 0 && rounded != 0)
            {
                result = "-" + result;
            }

            return result;
        }
    }
}