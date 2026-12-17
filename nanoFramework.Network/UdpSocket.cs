using System;

namespace nanoFramework.Network
{
    public sealed class UdpSocket
    {
        private readonly int _socket;

        public UdpSocket()
        {
            _socket = NativeSocket.Create(SocketProtocol.Udp);

            if (_socket < 0)
            {
                throw new InvalidOperationException("Failed to create socket.");
            }
        }

        public bool Bind(ushort port)
        {
            return NativeSocket.Bind(_socket, port);
        }

        public int SendTo(string host, ushort port, byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }
            return NativeSocket.SendTo(_socket, host, port, data, 0, data.Length);
        }

        public int SendTo(string host, ushort port, byte[] data, int offset, int length)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }
            return NativeSocket.SendTo(_socket, host, port, data, offset, length);
        }

        public int Receive(byte[] buffer, int timeoutMs = 100)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException(nameof(buffer));
            }
            return NativeSocket.Receive(_socket, buffer, 0, buffer.Length, timeoutMs);
        }

        public int Receive(byte[] buffer, int offset, int length, int timeoutMs = 100)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException(nameof(buffer));
            }
            return NativeSocket.Receive(_socket, buffer, offset, length, timeoutMs);
        }

        public int ReceiveFrom(byte[] buffer, int offset, int length, int timeoutMs, byte[] address, byte[] port)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException(nameof(buffer));
            }

            if (address == null)
            {
                throw new ArgumentNullException(nameof(address));
            }

            if (port == null)
            {
                throw new ArgumentNullException(nameof(port));
            }

            return NativeSocket.ReceiveFrom(_socket, buffer, offset, length, timeoutMs, address, port);
        }

        public bool IsConnected
        {
            get
            {
                return NativeSocket.IsConnected(_socket);
            }
        }

        public void Close()
        {
            NativeSocket.Close(_socket);
        }
    }
}
