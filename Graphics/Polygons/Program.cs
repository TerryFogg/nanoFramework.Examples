using nanoFramework.Presentation.Media;
using nanoFramework.Presentation.Shapes;
using nanoFramework.UI;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading;

namespace Polygons
{
    public class Program
    {
        static  Bitmap fullScreenBitmap = new Bitmap(DisplayControl.ScreenWidth, DisplayControl.ScreenHeight);
        public static void Main()
        {
            fullScreenBitmap.Clear();
            Random rand = new Random();

            for (int i = 2; i <= 10; i++)
            {
                int[] pts = new int[i * 2];
                System.Drawing.Point[] chkPoints = new System.Drawing.Point[i];

                for (int j = 0; j < pts.Length; j+=2)
                {
                    pts[j] = rand.Next(DisplayControl.ScreenWidth);
                    pts[j + 1] = rand.Next(DisplayControl.ScreenHeight);

                    chkPoints[j/2] = new System.Drawing.Point(pts[j], pts[j+1]);
                }
                DrawPolygon(pts);
            }
            fullScreenBitmap.Flush();

        }
        static void DrawPolygon(object arg)
        {
            Polygon _polygon = null;
            int[] pts = arg as int[];
            _polygon = new Polygon();
            _polygon.Points = pts;
            _polygon.Stroke = new Pen(Color.AliceBlue, 2);
            _polygon.Fill = new SolidColorBrush(Color.AliceBlue);

        }
    }
}
