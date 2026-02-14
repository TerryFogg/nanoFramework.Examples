using nanoFramework.Runtime.Events;
using System;
using System.Net.NetworkInformation;
using static System.Net.NetworkInformation.Wireless80211Configuration;

namespace SecureServer
{
    internal static class NetworkSetup
    {

        internal static bool NetworkUp { get; private set; } = false;

        /// <summary>
        /// Only supporting systems with at least one network interface for now.
        /// </summary>
        /// <exception cref="Exception"></exception>
        internal static void Setup(string Ssid, string SsidPassword)
        {
            if (NetworkUp)
            {
                return;
            }

            try
            {
                Wireless80211Configuration wifiConfig = Wireless80211Configuration.GetAllWireless80211Configurations()[0];
                wifiConfig.Authentication = AuthenticationType.WPA2;
                wifiConfig.Encryption = EncryptionType.WPA;
                wifiConfig.Ssid = Ssid;
                wifiConfig.Password = SsidPassword;
                wifiConfig.Radio = RadioType._802_11a;
                wifiConfig.Options =  ConfigurationOptions.AutoConnect;
                wifiConfig.SaveConfiguration();

                NetworkInterface[] nis = NetworkInterface.GetAllNetworkInterfaces();
                if (nis.Length == 0)
                {
                    throw new Exception("No network interfaces found.");
                }
                nis[0].EnableDhcp();
            }
            catch (Exception ex)
            {
                throw new Exception($"Network setup failed: {ex.Message}");
            }
        }
    }
}