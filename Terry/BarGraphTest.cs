using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.UI;
using nanoFramework.Visualisations;
using System;
using System.Drawing;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Bar Graphs", 22)]
    public sealed class BarGraphTest : Canvas, IDiagnosticTest
    {
        private const int GraphCount = 3;
        private const int Margin = 12;
        private const int Spacing = 12;

        private readonly BarGraph[] _graphs =
            new BarGraph[GraphCount];

        private bool _running;

        public BarGraphTest(int screenLeft,int width, int height)
        {
            Width = width;
            Height = height;
            Visibility = Visibility.Collapsed;

            int graphWidth =
                (width - Margin * 2 -
                 Spacing * (GraphCount - 1)) / GraphCount;

            int graphHeight =
                height - Margin * 2;

            for (int i = 0; i < GraphCount; i++)
            {
                BarGraph graph = CreateGraph(i);

                graph.Width = graphWidth;
                graph.Height = graphHeight;

                Canvas.SetLeft(
                    graph,
                    Margin + i * (graphWidth + Spacing));

                Canvas.SetTop(graph, Margin);

                Children.Add(graph);
                _graphs[i] = graph;
            }
        }

        private static BarGraph CreateGraph(int index)
        {
            BarGraph graph = new BarGraph();

            graph.BackgroundColor = Color.Black;
            graph.GridColor = Color.DarkGray;
            graph.AxisColor = Color.White;

            graph.ShowTitle = true;
            graph.ShowLegend = true;

            graph.XAxis.ShowGrid = true;
            graph.YAxis.ShowGrid = true;

            graph.BarGap = 3;
            graph.GroupGap = 10;

            switch (index)
            {
                case 0:
                    ConfigureGroupedGraph(graph);
                    break;

                case 1:
                    ConfigurePositiveNegativeGraph(graph);
                    break;

                default:
                    ConfigureHorizontalGraph(graph);
                    break;
            }

            return graph;
        }

        // ------------------------------------------------------------
        // Graph 1: Vertical grouped bars
        // ------------------------------------------------------------

        private static void ConfigureGroupedGraph(BarGraph graph)
        {
            graph.Title = "Grouped Bars";

            graph.Orientation = BarOrientation.Vertical;

            graph.XAxis.Title = "Category";
            graph.YAxis.Title = "Value";

            graph.XAxis.AutoScale = false;
            graph.XAxis.Minimum = 0;
            graph.XAxis.Maximum = 5;

            graph.YAxis.AutoScale = false;
            graph.YAxis.Minimum = 0;
            graph.YAxis.Maximum = 100;

            DataPoint[] firstPoints = new DataPoint[]
            {
                new DataPoint(0, 45),
                new DataPoint(1, 62),
                new DataPoint(2, 38),
                new DataPoint(3, 78),
                new DataPoint(4, 55)
            };

            DataPoint[] secondPoints = new DataPoint[]
            {
                new DataPoint(0, 35),
                new DataPoint(1, 70),
                new DataPoint(2, 48),
                new DataPoint(3, 65),
                new DataPoint(4, 82)
            };

            DataSeries first =
                new DataSeries("Series A", firstPoints);

            first.Color = Color.Lime;
            first.LineWidth = 1;

            DataSeries second =
                new DataSeries("Series B", secondPoints);

            second.Color = Color.Cyan;
            second.LineWidth = 1;

            graph.AddSeries(first);
            graph.AddSeries(second);
        }

        // ------------------------------------------------------------
        // Graph 2: Positive and negative values
        // ------------------------------------------------------------

        private static void ConfigurePositiveNegativeGraph(
            BarGraph graph)
        {
            graph.Title = "Positive / Negative";

            graph.Orientation = BarOrientation.Vertical;

            graph.XAxis.Title = "Category";
            graph.YAxis.Title = "Value";

            graph.XAxis.AutoScale = false;
            graph.XAxis.Minimum = 0;
            graph.XAxis.Maximum = 5;

            graph.YAxis.AutoScale = false;
            graph.YAxis.Minimum = -50;
            graph.YAxis.Maximum = 50;

            DataPoint[] points = new DataPoint[]
            {
                new DataPoint(0, 35),
                new DataPoint(1, -20),
                new DataPoint(2, 42),
                new DataPoint(3, -35),
                new DataPoint(4, 18)
            };

            DataSeries series =
                new DataSeries("Variation", points);

            series.Color = Color.Orange;
            series.LineWidth = 1;

            graph.AddSeries(series);
        }

        // ------------------------------------------------------------
        // Graph 3: Horizontal grouped bars
        // ------------------------------------------------------------

        private static void ConfigureHorizontalGraph(
            BarGraph graph)
        {
            graph.Title = "Horizontal Bars";

            graph.Orientation = BarOrientation.Horizontal;

            graph.XAxis.Title = "Value";
            graph.YAxis.Title = "Category";

            graph.XAxis.AutoScale = false;
            graph.XAxis.Minimum = 0;
            graph.XAxis.Maximum = 100;

            graph.YAxis.AutoScale = false;
            graph.YAxis.Minimum = 0;
            graph.YAxis.Maximum = 5;

            DataPoint[] firstPoints = new DataPoint[]
            {
                new DataPoint(0, 30),
                new DataPoint(1, 55),
                new DataPoint(2, 75),
                new DataPoint(3, 45),
                new DataPoint(4, 65)
            };

            DataPoint[] secondPoints = new DataPoint[]
            {
                new DataPoint(0, 48),
                new DataPoint(1, 40),
                new DataPoint(2, 60),
                new DataPoint(3, 80),
                new DataPoint(4, 52)
            };

            DataSeries first =
                new DataSeries("Actual", firstPoints);

            first.Color = Color.Lime;
            first.LineWidth = 1;

            DataSeries second =
                new DataSeries("Target", secondPoints);

            second.Color = Color.Cyan;
            second.LineWidth = 1;

            graph.AddSeries(first);
            graph.AddSeries(second);
        }

        // ------------------------------------------------------------
        // Start / Stop
        // ------------------------------------------------------------

        public void Start()
        {
            if (_running)
            {
                return;
            }

            _running = true;
            Visibility = Visibility.Visible;

            for (int i = 0; i < _graphs.Length; i++)
            {
                _graphs[i].Refresh();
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