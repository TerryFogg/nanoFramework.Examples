using nanoFramework.Network;
using System;
using System.Text;
using System.Threading;

public static class TcpClientEcho
{
    public static void Run()
    {
        TcpClient client = new TcpClient();
        if (client.Connect("192.168.1.100", 5000))
        {
            byte[] txBuffer = Encoding.UTF8.GetBytes("Hello World");
            client.Send(txBuffer);
            byte[] rxBuffer = new byte[1024];
            int received = client.Receive(rxBuffer, 5000);
            client.Disconnect();
        }
    }

}

public static class TcpServerEcho
{
    public static void Run()
    {
        TcpServer server = new TcpServer();
        if (server.Start(5000))
        {
            while (true)
            {
                TcpClient client = server.Accept(1000);

                if (client == null)
                {
                    continue;
                }
                byte[] buffer = new byte[1024];
                while (client.IsConnected)
                {
                    int received = client.Receive(buffer, 1000);

                    if (received > 0)
                    {
                        client.Send(buffer, 0, received);
                    }
                }
                client.Disconnect();
            }
        }
    }
}

public static class UdpEchoServer
{
    public static void Run()
    {
        UdpSocket udp = new UdpSocket();
        if (udp.Bind(5000))
        {
            byte[] buffer = new byte[1024];
            byte[] address = new byte[4];
            byte[] port = new byte[2];
            while (true)
            {
                int received = udp.ReceiveFrom(buffer, 0, buffer.Length, 1000, address, port);
                if (received > 0)
                {
                    ushort remotePort = (ushort)((port[0] << 8) | port[1]);
                    string host = address[0] + "." + address[1] + "." + address[2] + "." + address[3];
                    udp.SendTo(host, remotePort, buffer, 0, received);
                }
            }
        }
    }
}

public static class HttpServerExample
{
    public static void Run()
    {
        HttpServer server = new HttpServer();
        server.RequestHandler = HandleRequest;
        if (!server.Start(80))
        {
            return;
        }
        while (true)
        {
            server.Poll();
        }
    }

    private static void HandleRequest(HttpContext context)
    {
        if (context.Request.Path == "/")
        {
            context.Response.ContentType = "text/plain";
            context.Response.Body = "Hello World";
        }
        else if (context.Request.Path == "/status")
        {
            context.Response.ContentType = "application/json";
            context.Response.Body = "{ \"status\": \"ok\" }";
        }
        else
        {
            context.Response.StatusCode = 404;
            context.Response.ContentType = "text/plain";
            context.Response.Body = "Not Found";
        }
    }
}

public static class HttpClientExample
{
    public static void Run()
    {
        HttpClient client = new HttpClient();
        string response = client.Get("192.168.1.100", 80, "/status");
    }
}

