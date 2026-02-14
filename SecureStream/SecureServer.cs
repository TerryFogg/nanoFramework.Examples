using System;
using System.Diagnostics;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;

namespace SecureStream
{
    internal class SecureServer
    {
        internal byte[] SecureServerCertificateBytes { get; set; }
        internal byte[] SecureServerCertificateKeyBytes { get; set; }
        internal byte[] SecureServerAuthorityCertificateBytes { get; set; }
        internal static X509Certificate2 ServerCertificate { get; set; }

        internal SecureServer()
        {
            // Load certificates from resources strings in base64 with optional PEM clear text headers and footers
            SecureServerCertificateKeyBytes = Convert.FromBase64String(Certificates.GetString(Certificates.StringResources.SecureServerCertificate));
            ServerCertificate = new X509Certificate2(SecureServerCertificateBytes, SecureServerCertificateKeyBytes, "");
            SecureServerAuthorityCertificateBytes = Convert.FromBase64String(Certificates.GetString(Certificates.StringResources.SecureServerCertificate));
            CertificateManager.AddCaCertificateBundle(SecureServerAuthorityCertificateBytes);
        }
        internal void AcceptSocketClients()
        {
            using (Socket serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IPv4))
            {
                serverSocket.Bind(new IPEndPoint(IPAddress.Any, port: 443));
                while (true)
                {
                    serverSocket.Listen(1);
                    Socket listenerSocket = serverSocket.Accept();

                    Thread socketClientThread = new Thread(() =>
                    {
                        new ServeClient(listenerSocket);
                    });
                    socketClientThread.Start();
                }
            }

        }
    }
    internal class ServeClient
    {
        public ServeClient(Socket listenerSocket)
        {
            try
            {
                using (SslStream sslStream = new SslStream(listenerSocket))
                {
                    sslStream.UseStoredDeviceCertificate = true;
                    sslStream.AuthenticateAsServer(SecureServer.ServerCertificate, false, SslProtocols.Tls12 | SslProtocols.Tls13);

                    while (true)
                    {
                        byte[] buffer = new byte[1024];
                        int bytesRead = sslStream.Read(buffer, 0, buffer.Length);
                        if (bytesRead > 0)
                        {
                            Debug.WriteLine(new string(Encoding.UTF8.GetChars(buffer)));
                        }
                        else
                        {
                            Debug.WriteLine("Read returned no data received from client.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception: {ex.Message}");
            }
        }
    }
}
