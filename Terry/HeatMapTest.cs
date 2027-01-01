using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.UI;
using nanoFramework.Visualisations;
using System;
using System.Drawing;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Heat Maps", 23)]
    public sealed class HeatMapTest : Canvas, IDiagnosticTest
    {
        private const int MapCount = 3;
        private const int Margin = 12;
        private const int Spacing = 12;
        private readonly HeatMap[] _maps = new HeatMap[MapCount];
        private bool _running;

        public HeatMapTest(int screenLeft,int width, int height)
        {
            Width = width;
            Height = height;
            Visibility = Visibility.Collapsed;
            int mapWidth = (width - 2 * Margin - (MapCount - 1) * Spacing) / MapCount;
            int mapHeight = height - 2 * Margin;
            for (int index = 0; index < MapCount; index++)
            {
                HeatMap map = CreateMap(index);
                map.Width = mapWidth;
                map.Height = mapHeight;
                Canvas.SetLeft(map, Margin + index * (mapWidth + Spacing));
                Canvas.SetTop(map, Margin);
                Children.Add(map);
                _maps[index] = map;
            }
        }

        private static HeatMap CreateMap(int index)
        {
            int rows = index == 0 ? 16 : 8;
            int columns = index == 0 ? 12 : 10;
            HeatMap map = new HeatMap(rows, columns);
            map.ShowColorScale = true;
            map.ShowTitle = true;
            map.ShowTouchValue = true;
            map.Title = index == 0 ? "Thermal" : (index == 1 ? "Battery" : "Deviation");
            map.Unit = index == 2 ? "" : " C";
            if (index == 0)
            {
                map.Palette = HeatMapPalette.Thermal;
                map.CellStyle = HeatMapCellStyle.Solid;
                map.ScaleMode = HeatMapScaleMode.Automatic;
            }
            else if (index == 1)
            {
                map.Palette = HeatMapPalette.Rainbow;
                map.CellStyle = HeatMapCellStyle.Separated;
                map.CellGap = 3;
                map.ScaleMode = HeatMapScaleMode.Fixed;
                map.Minimum = 15f;
                map.Maximum = 65f;
            }
            else
            {
                map.Palette = HeatMapPalette.RedBlue;
                map.CellStyle = HeatMapCellStyle.Separated;
                map.CellGap = 1;
                map.ScaleMode = HeatMapScaleMode.Fixed;
                map.Minimum = -20f;
                map.Maximum = 20f;
            }
            map.BeginUpdate();
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    float value;
                    if (index == 0)
                    {
                        float dx = (col - 5.5f) / 6f;
                        float dy = (row - 7.5f) / 8f;
                        value = 20f + 65f / (1f + 5f * (dx * dx + dy * dy));
                    }
                    else if (index == 1)
                    {
                        value = 22f + row * 2f + col * 1.2f + ((row + col) % 3) * 3f;
                    }
                    else
                    {
                        value = (col - 4.5f) * 3f + (row - 3.5f) * 1.5f;
                    }
                    map.SetValue(row, col, value);
                }
            }
            map.EndUpdate();
            return map;
        }

        public void Start()
        {
            if (_running) { return; }
            _running = true;
            Visibility = Visibility.Visible;
            for (int i = 0; i < _maps.Length; i++) { _maps[i].Refresh(); }
        }

        public void Stop()
        {
            if (!_running) { return; }
            _running = false;
            Visibility = Visibility.Collapsed;
        }
    }
}
