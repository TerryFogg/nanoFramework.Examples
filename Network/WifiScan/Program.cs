using System;
using System.Device.Wifi;
using System.Diagnostics;
using System.Threading;

namespace WifiScan
{
    public class Program
    {
        static bool NetworksAvailable = false;
        public static void Main()
        {
            try
            {
                // Get the default adapter, usually only one on a device.
                WifiAdapter wifi = GetWirelessAdapter();

                // Connect event
                wifi.AvailableNetworksChanged += Wifi_AvailableNetworksChanged;

                // Wait for networks to be found
                while (!NetworksAvailable)
                {
                    Debug.WriteLine("Waiting for Wifi connections");
                    Thread.Sleep(5000);
                }

                // Loop forever scanning every 30 seconds
                while (true)
                {
                    try
                    {
                        Debug.WriteLine($"{DateTime.UtcNow.ToString("HH:mm:ss")} ");
                        wifi.ScanAsync();
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Failure starting a scan operation: {ex}");
                    }

                    Thread.Sleep(30000);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("message:" + ex.Message);
                Debug.WriteLine("stack:" + ex.StackTrace);
            }

            Thread.Sleep(Timeout.Infinite);
        }

        private static bool IsWifiConnected()
        {
            Thread.Sleep(10_000);
            // Need to add a native method to determine if connected
            return true;
        }
        private static WifiAdapter GetWirelessAdapter()
        {
            int SingleWirelessAdapterIndex = 0;
            WifiAdapter[] wifi = WifiAdapter.FindAllAdapters();
            return wifi[SingleWirelessAdapterIndex];
        }
        private static void Wifi_AvailableNetworksChanged(WifiAdapter sender, object e)
        {
            NetworksAvailable = true;
        }
    }
}



/*
 *                 // If its our Network then try to connect
                if (net.Ssid == MYSSID)
                {
                    // Disconnect in case we are already connected
                    sender.Disconnect();

                    // Connect to network
                    WifiConnectionResult result = sender.Connect(net, WifiReconnectionKind.Automatic, MYPASSWORD);

                    // Display status
                    if (result.ConnectionStatus == WifiConnectionStatus.Success)
                    {
                        Debug.WriteLine("Connected to Wifi network");
                    }
                    else
                    {
                        Debug.WriteLine($"Error {result.ConnectionStatus.ToString()} connecting o Wifi network");
                    }
                }

*/

