using System;
using System.Diagnostics;
using System.Threading;

namespace SecureStream
{
    public class Program
    {
        public static void Main()
        {
            Debug.WriteLine("Hello from nanoFramework!");
            SecureServer Mss = new SecureServer();


            Thread SecureServerListenerThread = new Thread(Mss.AcceptSocketClients);
            SecureServerListenerThread.Start();

            Thread.Sleep(Timeout.Infinite);
        }
    }
}