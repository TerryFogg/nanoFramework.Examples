using System;

public sealed class BluetoothCharacteristic
{
    private readonly BluetoothDevice _device;
    private readonly int _handle;
    private readonly string _uuid;

    internal BluetoothCharacteristic(BluetoothDevice device, int handle, string uuid)
    {
        _device = device;
        _handle = handle;
        _uuid = uuid;
    }

    public BluetoothDevice Device { get { return _device; } }

    public string Uuid { get { return _uuid; } }

    internal int Handle { get { return _handle; } }

    public byte[] Read()
    {
        byte[] buffer = new byte[256];
        int length = NativeBluetooth.Read(_handle, buffer, buffer.Length);
        if (length <= 0)
        {
            return new byte[0];
        }
        byte[] result = new byte[length];
        Array.Copy(buffer, result, length);
        return result;
    }

    public bool Write(byte[] data)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }
        return NativeBluetooth.Write(_handle, data, data.Length);
    }

    public bool Subscribe()
    {
        return NativeBluetooth.Subscribe(_handle);
    }

    public bool Unsubscribe()
    {
        return NativeBluetooth.Unsubscribe(_handle);
    }

    public byte ReadByte()
    {
        byte[] data = Read();
        return data.Length > 0 ? data[0] : (byte)0;
    }

    public bool WriteByte(byte value)
    {
        return Write(new byte[] { value });
    }

    public override string ToString()
    {
        return _uuid;
    }
}