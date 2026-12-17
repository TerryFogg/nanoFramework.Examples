using nanoFramework.IO;
using System;

namespace nanoFrameworkCoreIO
{
    internal class I2cExample
    {
        void RunExamples()
        {
            //
            // Open I2C bus 0 at default speed (100kHz)
            //
            const int Bus = 0;
            const int SDA = 8;
            const int SCL = 9;

            bool opened = I2c.Open(Bus, SDA, SCL);

            Console.WriteLine($"Bus opened: {opened}");

            //
            // Probe for devices
            //
            for (ushort address = 0; address < 128; address++)
            {
                bool deviceFound = I2c.Probe(Bus, address, 100);
                if (deviceFound)
                {
                    Console.WriteLine($"Device found at address: {address}");
                }
            }

            //
            // Add a slave device
            //
            const ushort MPU6050 = 0x68;

            bool added = I2c.AddSlaveDevice(bus: 0,
                                            i2cSpeed: BusSpeed.Standard,
                                            slaveAddress: MPU6050);

            Console.WriteLine($"Added: {added}");

            //
            // Read Who am I register from MPU6050
            // MPU6050 I2C address is 0x68
            //
            byte[] result = I2c.WriteRead(
                bus: 0,
                slaveAddress: MPU6050,
                writeBuffer: new byte[] { 0x75 },
                readSize: 1);

            Console.WriteLine($"WHO_AM_I = 0x{result[0]:X2}");




        }
    }
}
