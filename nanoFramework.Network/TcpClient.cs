using System;

namespace nanoFramework.Network
{
    public sealed class TcpClient
    {
        private readonly int _socket;

        public bool IsConnected
        {
            get
            {
                return NativeSocket.IsConnected(_socket);
            }
        }

        public TcpClient()
        {
            _socket = NativeSocket.Create(SocketProtocol.Tcp);

            if (_socket < 0)
            {
                throw new InvalidOperationException("Failed to create socket.");
            }
        }

        internal TcpClient(int socket)
        {
            _socket = socket;
        }

        public bool Connect(string host, ushort port, int timeoutMs = 5000)
        {
            return NativeSocket.Connect(_socket, host, port, timeoutMs);
        }

        public int Send(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            return NativeSocket.Send(_socket, data, 0, data.Length);
        }

        public int Send(byte[] data, int offset, int length)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            return NativeSocket.Send(_socket, data, offset, length);
        }

        public int Receive(byte[] buffer, int timeoutMs = 5000)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException(nameof(buffer));
            }

            return NativeSocket.Receive(_socket, buffer, 0, buffer.Length, timeoutMs);
        }

        public int Receive(byte[] buffer, int offset, int length, int timeoutMs = 5000)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException(nameof(buffer));
            }

            return NativeSocket.Receive(_socket, buffer, offset, length, timeoutMs);
        }

        public void Disconnect()
        {
            NativeSocket.Close(_socket);
        }

        public void Close()
{
    NativeSocket.Close(_socket);
}
    }
}