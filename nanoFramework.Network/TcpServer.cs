using System;

namespace nanoFramework.Network
{
    public sealed class TcpServer
    {
        private readonly int _socket;

        public bool Running { get; private set; }

        public TcpServer()
        {
            _socket = NativeSocket.Create(SocketProtocol.Tcp);

            if (_socket < 0)
            {
                throw new InvalidOperationException("Failed to create socket.");
            }
        }

        public bool Start(ushort port, int maxConnections = 5)
        {
            Running = NativeSocket.Listen(_socket, port, maxConnections);

            return Running;
        }

        public TcpClient Accept(int timeoutMs = 0)
        {
            int clientSocket = NativeSocket.Accept(_socket, timeoutMs);

            if (clientSocket < 0)
            {
                return null;
            }

            return new TcpClient(clientSocket);
        }

        public void Close()
        {
            NativeSocket.Close(_socket);
        }
        public void Stop()
        {
            if (Running)
            {
                NativeSocket.Close(_socket);

                Running = false;
            }
        }
    }
}