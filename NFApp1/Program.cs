using System;
using System.Diagnostics;
using System.Threading;
using System.Resources;
using nanoFramework.UI;

namespace NFApp1
{
    public class Program
    {
        public static void Main()
        {
            byte[] touchgfx = Resource1.GetBytes(Resource1.BinaryResources.touchgfx);
            Bitmap jpeg = Resource1.GetBitmap(Resource1.BitmapResources.BestCompression);


            Bitmap Res1 = Resource1.GetBitmap(Resource1.BitmapResources.res1);


            Bitmap Res32 = Resource1.GetBitmap(Resource1.BitmapResources.Res24);
            Bitmap Res24 = Resource1.GetBitmap(Resource1.BitmapResources.Res24);


            string stringResource1 = Resource1.GetString(Resource1.StringResources.String1);
            string stringResource2 = Resource1.GetString(Resource1.StringResources.String2);
            Font font1 = Resource1.GetFont(Resource1.FontResources.comicsansms16);




            Bitmap AFLFootball = Resource1.GetBitmap(Resource1.BitmapResources.Football);

            Debug.WriteLine(stringResource1);
            Debug.WriteLine(stringResource2);
            Thread.Sleep(Timeout.Infinite);
        }
    }
}
