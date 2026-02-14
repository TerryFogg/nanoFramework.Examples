using nanoFramework.Networking;
using System;
using System.Diagnostics;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;

namespace SecureServer
{
    internal class SecureClient
    {
        private long Ipaddress;
        private int Port;
        private Socket ClientSocket = null;

        internal SecureClient(string MySsid, string SsidPassword, string DNSServer, long IpAddress, int port, X509Certificate clientCertificate = null)
        {
            try
            {
                string targetHost = "s";
                this.Ipaddress = IpAddress;
                this.Port = port;
                CancellationTokenSource cs = new(60000);
                NetworkSetup.Setup(MySsid, SsidPassword);
                IPHostEntry hostEntry = Dns.GetHostEntry(DNSServer);
                IPEndPoint ep = new IPEndPoint(IpAddress, port);
                ClientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                using (SslStream sslStream = new SslStream(ClientSocket))
                {
                    if (clientCertificate == null)
                    {
                        sslStream.UseStoredDeviceCertificate = true;
                        sslStream.AuthenticateAsClient(targetHost, SslProtocols.Tls12 | SslProtocols.Tls13);
                    }
                    else
                    {
                        sslStream.UseStoredDeviceCertificate = false;
                        sslStream.AuthenticateAsClient(targetHost, clientCertificate, SslProtocols.Tls12 | SslProtocols.Tls13);
                    }

                    ClientSocket.Connect(ep);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"** Exception occurred: {ex.Message}!**");
            }
        }

        internal void SendAndReceive(IPEndPoint ep, X509Certificate clientCertificate = null)
        {
            try
            {
                byte[] buffer = Encoding.UTF8.GetBytes("GET / HTTP/1.0\r\n\r\n");
                ClientSocket.Send(buffer);
                buffer = new byte[1024];
                int bytes = ClientSocket.Receive(buffer);
                if (bytes > 0)
                {
                    Debug.WriteLine(new String(Encoding.UTF8.GetChars(buffer)));
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"** Socket exception occurred: {ex.Message}");
            }
            finally
            {
                if (ClientSocket !=null)
                {
                    ClientSocket.Close();
                }
            }
        }
    }
}