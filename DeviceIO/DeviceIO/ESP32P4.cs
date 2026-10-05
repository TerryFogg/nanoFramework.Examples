using System;
using System.ComponentModel;



[AttributeUsage(AttributeTargets.Field)]
public sealed class DisplayTextAttribute : Attribute
{
    public string Text;

    public DisplayTextAttribute(string text)
    {
        Text = text;
    }
}

namespace DeviceIO
{

    internal class GpioPin
    {
        public int PinNumber { get; set; }
    }


    internal class ESP32P4 : GpioPin
    {
        public enum GPIO
        {
            [DisplayText("Jumper J8-J16")]
            GPIO28 = 28,

            [DisplayText("Jumper J8- J20")]
            GPIO3 =20,

            [DisplayText("Jumper J8-J7")]
            GPIO4 = 37,

            [DisplayText("Jumper J8-J9")]
            GPIO5 = 38,


            // Wifi(Reserved)
            GPIO6 = 6,
            // I2C SDA
            GPIO7 = 7,
            // I2C SCL
            GPIO8 = 8,
            // I2S(Reserved)
            GPIO9 = 9,
            // I2S(Reserved)
            GPIO10 = 10,
            // I2S(Reserved)
            GPIO11 = 11,
            // I2S(Reserved)
            GPIO12 = 12,
            // I2S(Reserved)
            GPIO13 = 13,
            // Wifi(Reserved)
            GPIO14 = 14,
            // Wifi(Reserved)
            GPIO15 = 15,
            // Wifi(Reserved)
            GPIO16 = 16,
            // Wifi(Reserved)
            GPIO17 = 17,
            // Wifi(Reserved)
            GPIO18 = 18,
            // Wifi(Reserved)
            GPIO19 = 19,
            // BATTERY
            GPIO20 = 20,
            // J8 - 15
            GPIO21 = 21,
            // J8 - 17
            GPIO22 = 22,
            // Touch Reset
            GPIO23 = 23,
            // USB1_N
            GPIO24 = 24,
            // USB1_P
            GPIO25 = 25,
            // LCD Backlight (PWM)
            GPIO26 = 26,
            // LCD_RST
            GPIO27 = 27,
            // J8 - 16
            GPIO28 = 28,
            // J8 - 20
            GPIO29 = 29,
            // J8 - 22
            GPIO30 = 30,
            // J8 - 24
            GPIO31 = 31,
            // J8 - 31
            GPIO32 = 32,
            // Touch Interrupt
            GPIO33 = 33,
            // J8 - 28
            GPIO34 = 34,
            // J8 - 30
            GPIO35 = 35,
            // Pullup?
            GPIO36 = 36,
            // J8 - 7
            GPIO37 = 37,
            // J8 - 9
            GPIO38 = 38,
            // SD(Reserved)
            GPIO39 = 39,
            // SD(Reserved)
            GPIO40 = 40,
            // SD(Reserved)
            GPIO41 = 41,
            // SD(Reserved)
            GPIO42 = 42,
            // SD(Reserved)
            GPIO43 = 43,
            // SD(Reserved)
            GPIO44 = 44,
            // SD(Reserved)
            GPIO45 = 45,
            // J8 - 35
            GPIO46 = 46,
            // J8 - 37
            GPIO47 = 47,
            // J8 - 39
            GPIO48 = 48,
            // J8 - 32
            GPIO49 = 49,
            // J8 - 34
            GPIO50 = 50,
            // J8 - 36
            GPIO51 = 51,
            // J8 - 38
            GPIO52 = 52,
            // PA CTRL
            GPIO53 = 53,
            // WIFI(Reserved)
            GPIO54 = 54,
        }
    }
