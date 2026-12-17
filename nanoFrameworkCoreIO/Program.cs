using System;
using System.Diagnostics;
using System.Threading;

namespace nanoFrameworkCoreIO
{
    public class Program
    {
        public static void Main()
        {
            Debug.WriteLine("Starting Tests");


            
            GpioExample gpioExample = new();
            gpioExample.RunExamples();


            Thread.Sleep(Timeout.Infinite);

            // Browse our samples repository: https://github.com/nanoframework/samples
            // Check our documentation online: https://docs.nanoframework.net/
            // Join our lively Discord community: https://discord.gg/gCyBu8T
        }
    }
}
