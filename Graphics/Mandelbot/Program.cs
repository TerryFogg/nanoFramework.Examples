using nanoFramework.UI;
using System;
using System.Diagnostics;
using System.Threading;

namespace nf_Mandelbrot
{
    public class Program
    {
        public static void Main()
        {
            int iterations = 8;
            DisplayControl.ChangeOrientation(DisplayOrientation.Portrait);
            Bitmap fullScreenBitmap = new Bitmap(DisplayControl.ScreenWidth, DisplayControl.ScreenHeight);
            fullScreenBitmap.Clear();
            Mandelbrot mb = new Mandelbrot(fullScreenBitmap,iterations);

            Thread.Sleep(Timeout.Infinite);
        }
    }
}
