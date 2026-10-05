using System;

namespace nanoFramework.Configuration
{
    public class Network
    {
        // 192.168.0.4 internally is 0xC0A80004
        public const uint IPAddress = 0xC0A80004u;
        public const float ConnectionTimeout = 30.0f;
        public const string Ssid = "DefaultNetwork";
        public const string SsidPassword = "DefaultPassword";
    }
}