using nanoFramework.Network;
using System;
using System.Text;

public sealed class HttpRequest
{
    public string Method { get; set; }
    public string Path { get; set; }
    public string QueryString { get; set; }
    public string Body { get; set; }
    public HttpRequest()
    {
        Method = string.Empty;
        Path = string.Empty;
        QueryString = string.Empty;
        Body = string.Empty;
    }
}

public sealed class HttpResponse
{
    public int StatusCode { get; set; }
    public string ContentType { get; set; }
    public string Body { get; set; }
    public HttpResponse()
    {
        StatusCode = 200;
        ContentType = "text/plain";
        Body = string.Empty;
    }
}

public sealed class HttpContext
{
    public HttpRequest Request { get; set; }
    public HttpResponse Response { get; set; }
    internal TcpClient Client { get; set; }
}

public delegate void HttpRequestHandler(HttpContext context);

public sealed class HttpClient
{
    private static string ReadResponse(TcpClient client)
    {
        byte[] buffer = new byte[4096];
        StringBuilder response = new StringBuilder();
        while (client.IsConnected)
        {
            int received = client.Receive(buffer, 1000);
            if (received <= 0)
            {
                break;
            }
            response.Append(Encoding.UTF8.GetString(buffer, 0, received));
        }
        return response.ToString();
    }

    public string Get(string host, ushort port, string path)
    {
        TcpClient client = new TcpClient();
        if (!client.Connect(host, port))
        {
            return string.Empty;
        }
        string request = "GET " + path + " HTTP/1.1\r\n" + "Host: " + host + "\r\n" + "Connection: close\r\n" + "\r\n";
        byte[] requestData = Encoding.UTF8.GetBytes(request);
        client.Send(requestData, 0, requestData.Length);
        string response = ReadResponse(client);
        client.Close();
        return response;
    }

    public string Post(string host, ushort port, string path, string body)
    {
        TcpClient client = new TcpClient();
        if (!client.Connect(host, port))
        {
            return string.Empty;
        }
        byte[] bodyData = Encoding.UTF8.GetBytes(body);
        string headers =
            "POST " + path + " HTTP/1.1\r\n" +
            "Host: " + host + "\r\n" +
            "Content-Length: " + bodyData.Length + "\r\n" +
            "Connection: close\r\n" +
            "\r\n";

        byte[] headerData = Encoding.UTF8.GetBytes(headers);
        client.Send(headerData, 0, headerData.Length);
        client.Send(bodyData, 0, bodyData.Length);
        string response = ReadResponse(client);
        client.Close();
        return response;
    }
}

public sealed class HttpServer
{
    private readonly TcpServer _server;
    public HttpRequestHandler RequestHandler { get; set; }
    public HttpServer()
    {
        _server = new TcpServer();
    }

    public bool Start(ushort port)
    {
        return _server.Start(port);
    }

    public void Poll()
    {
        TcpClient client = _server.Accept(10);
        if (client == null)
        {
            return;
        }
        byte[] buffer = new byte[2048];
        int received = client.Receive(buffer, 1000);
        if (received <= 0)
        {
            client.Close();
            return;
        }
        string requestText = Encoding.UTF8.GetString(buffer, 0, received);
        HttpContext context = CreateContext(client, requestText);
        if (RequestHandler != null)
        {
            RequestHandler(context);
        }
        SendResponse(context);
        client.Close();
    }

    private HttpContext CreateContext(TcpClient client, string requestText)
    {
        HttpRequest request = new HttpRequest();
        string[] lines = requestText.Split('\n');
        if (lines.Length > 0)
        {
            string[] parts = lines[0].Trim().Split(' ');

            if (parts.Length > 0)
            {
                request.Method = parts[0];
            }
            if (parts.Length > 1)
            {
                string url = parts[1];
                int queryIndex = url.IndexOf('?');

                if (queryIndex >= 0)
                {
                    request.Path = url.Substring(0, queryIndex);

                    request.QueryString = url.Substring(queryIndex + 1);
                }
                else
                {
                    request.Path = url;
                }
            }
        }
        HttpContext context = new HttpContext();
        context.Client = client;
        context.Request = request;
        context.Response = new HttpResponse();
        return context;
    }

    private static string GetReasonPhrase(int statusCode)
    {
        switch (statusCode)
        {
            case 200:
                return "OK";
            case 404:
                return "Not Found";
            case 500:
                return "Internal Server Error";
            default:
                return "OK";
        }
    }

    private static void SendResponse(
        HttpContext context)
    {
        byte[] bodyData = Encoding.UTF8.GetBytes(context.Response.Body);

        string headers = "HTTP/1.1 " +
            context.Response.StatusCode + " " + GetReasonPhrase(context.Response.StatusCode) + "\r\n" +
            "Content-Type: " + context.Response.ContentType + "\r\n" +
            "Content-Length: " + bodyData.Length + "\r\n" +
            "Connection: close\r\n" +
            "\r\n";
        byte[] headerData = Encoding.UTF8.GetBytes(headers);
        context.Client.Send(headerData, 0, headerData.Length);
        context.Client.Send(bodyData, 0, bodyData.Length);
    }

    public void Close()
    {
        _server.Close();
    }
}

