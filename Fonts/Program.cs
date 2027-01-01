using nanoFramework.UI;
using System;
using System.Diagnostics;
using System.Threading;

namespace Fonts
{
    public class Program
    {
        public static void Main()
        {
            Debug.WriteLine("Hello from nanoFramework!");


            Font font1 = Resource1.GetFont(
                Resource1.FontResources.Arial14);

            Thread.Sleep(Timeout.Infinite);

            // Browse our samples repository: https://github.com/nanoframework/samples
            // Check our documentation online: https://docs.nanoframework.net/
            // Join our lively Discord community: https://discord.gg/gCyBu8T
        }
    }
}
