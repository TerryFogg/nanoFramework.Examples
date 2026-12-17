public sealed class BluetoothDevice
{
    internal BluetoothDevice(string address, string name, int rssi)
    {
        Address = address;
        Name = name;
        Rssi = rssi;
    }

    internal int Handle { get; set; }
    public string Address { get; }
    public string Name { get; private set; }
    public int Rssi { get; private set; }
    public bool IsConnected => Handle > 0;

    public bool Connect(int timeoutMs = 5000)
    {
        if (Handle > 0)
        {
            return true;
        }
        Handle = NativeBluetooth.Connect(Address, timeoutMs);
        return Handle > 0;
    }

    public bool Disconnect()
    {
        if (Handle <= 0)
        {
            return true;
        }
        bool result = NativeBluetooth.Disconnect(Handle);
        if (result)
        {
            Handle = 0;
        }
        return result;
    }

    public BluetoothCharacteristic FindCharacteristic(string uuid)
    {
        int characteristicHandle = NativeBluetooth.FindCharacteristic(Handle, uuid);
        if (characteristicHandle <= 0)
        {
            return null;
        }
        return new BluetoothCharacteristic(this, characteristicHandle, uuid);
    }

    internal void Update(string name, int rssi)
    {
        Name = name;
        Rssi = rssi;
    }

    public override string ToString() => $"{Name} ({Address})";
}