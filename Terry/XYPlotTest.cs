using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.UI;
using nanoFramework.Visualisations;
using System;
using System.Drawing;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("XY Plots", 21)]
    public sealed class XYPlotTest : Canvas, IDiagnosticTest
    {
        private const int PlotCount = 3;
        private const int Margin = 12;
        private const int Spacing = 12;

        private readonly XYPlot[] _plots =
            new XYPlot[PlotCount];

        private bool _running;

        public XYPlotTest(int screenLeft,int width, int height)
        {
            Width = width;
            Height = height;
            Visibility = Visibility.Collapsed;

            int plotWidth =
                (width - Margin * 2 -
                 Spacing * (PlotCount - 1)) / PlotCount;

            int plotHeight =
                height - Margin * 2;

            for (int i = 0; i < PlotCount; i++)
            {
                XYPlot plot = CreatePlot(i);

                plot.Width = plotWidth;
                plot.Height = plotHeight;

                Canvas.SetLeft(
                    plot,
                    Margin + i * (plotWidth + Spacing));

                Canvas.SetTop(plot, Margin);

                Children.Add(plot);
                _plots[i] = plot;
            }
        }

        private static XYPlot CreatePlot(int index)
        {
            XYPlot plot = new XYPlot();

            plot.BackgroundColor = Color.Black;
            plot.GridColor = Color.DarkGray;
            plot.AxisColor = Color.White;

            plot.ShowTitle = true;
            plot.ShowLegend = true;

            plot.XAxis.AutoScale = true;
            plot.YAxis.AutoScale = true;

            plot.XAxis.ShowGrid = true;
            plot.YAxis.ShowGrid = true;

            plot.MarkerSize = 5;

            switch (index)
            {
                case 0:
                    ConfigureVoltagePlot(plot);
                    break;

                case 1:
                    ConfigureSinePlot(plot);
                    break;

                default:
                    ConfigureLoopPlot(plot);
                    break;
            }

            return plot;
        }

        private static void ConfigureVoltagePlot(XYPlot plot)
        {
            plot.Title = "Voltage / Current";

            plot.XAxis.Title = "Current";
            plot.YAxis.Title = "Voltage";

            plot.PlotStyle =
                XYPlotStyle.LinesAndPoints;

            plot.MarkerStyle =
                XYMarkerStyle.Circle;

            DataPoint[] points = new DataPoint[]
            {
    new DataPoint(0.0, 0.0),
    new DataPoint(0.5, 1.2),
    new DataPoint(1.0, 2.5),
    new DataPoint(1.5, 3.6),
    new DataPoint(2.0, 4.9),
    new DataPoint(2.5, 6.1),
    new DataPoint(3.0, 7.4)
            };

            DataSeries series = new DataSeries("Measured", points);

            plot.AddSeries(series);
        }

        private static void ConfigureSinePlot(XYPlot plot)
        {
            plot.Title = "Sine Samples";

            plot.XAxis.Title = "Angle";
            plot.YAxis.Title = "Amplitude";

            plot.PlotStyle = XYPlotStyle.Points;
            plot.MarkerStyle = XYMarkerStyle.Square;

            DataPoint[] points = new DataPoint[25];

            for (int i = 0; i < points.Length; i++)
            {
                double x = i * Math.PI / 12.0;
                double y = Math.Sin(x);

                points[i] = new DataPoint(x, y);
            }

            DataSeries series =
                new DataSeries("Sine", points);

            series.Color = Color.Cyan;
            series.LineWidth = 1;

            plot.AddSeries(series);
        }

        private static void ConfigureLoopPlot(XYPlot plot)
        {
            plot.Title = "Parametric Loop";

            plot.XAxis.Title = "X";
            plot.YAxis.Title = "Y";

            plot.PlotStyle = XYPlotStyle.LinesAndPoints;
            plot.MarkerStyle = XYMarkerStyle.Cross;
            plot.MarkerSize = 3;

            DataPoint[] points = new DataPoint[61];

            for (int i = 0; i < points.Length; i++)
            {
                double angle = i * Math.PI * 2.0 / 60.0;

                double x = Math.Cos(angle) * 10.0;
                double y = Math.Sin(angle) * 5.0;

                points[i] = new DataPoint(x, y);
            }

            DataSeries series =
                new DataSeries("Loop", points);

            series.Color = Color.Orange;
            series.LineWidth = 2;

            plot.AddSeries(series);
        }

        public void Start()
        {
            if (_running)
            {
                return;
            }

            _running = true;
            Visibility = Visibility.Visible;

            for (int i = 0; i < _plots.Length; i++)
            {
                _plots[i].Refresh();
            }
        }

        public void Stop()
        {
            if (!_running)
            {
                return;
            }

            _running = false;
            Visibility = Visibility.Collapsed;
        }
    }
}