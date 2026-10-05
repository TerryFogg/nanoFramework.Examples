using nanoFramework.UI;
using System;
using System.Diagnostics;
using System.Threading;

namespace GraphicsPrimitiveTest
{
    public class Program
    {
        public static void Main()
        {
            DisplayControl.ChangeOrientation(DisplayOrientation.Portrait);
            Bitmap fullScreenBitmap = new Bitmap(DisplayControl.ScreenWidth, DisplayControl.ScreenHeight);
            fullScreenBitmap.Clear();

            SetPixel sp = new SetPixel();
            sp.SetPixelTest(fullScreenBitmap);
            Thread.Sleep(1500);
            PolygonTest polygonTest = new PolygonTest();
            polygonTest.PolygonTest1(fullScreenBitmap);

        }
    }
}
