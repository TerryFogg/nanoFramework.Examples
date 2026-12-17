using nanoFramework.IO;
using System;
using System.Collections;
using System.Diagnostics;

namespace nanoFrameworkCoreIO
{
    internal class GpioExample
    {
        internal void RunExamples()
        {
            //
            // Digital Output Example
            //
            var outputPin = Soc.GPIO2.AsOutput(SignalPolarity.ActiveHigh);
            outputPin.On();
            outputPin.Off();
            outputPin.Toggle();

            //
            // Active low example
            //
            var outputPinActiveLow = Soc.GPIO2.AsOutput(SignalPolarity.ActiveLow);
            outputPinActiveLow.On();
            outputPinActiveLow.Off();
            outputPinActiveLow.Toggle();

            //
            // DigitalOutputOpenDrain
            //
            var openDrainPin = Soc.GPIO2.AsOpenDrain(SignalPolarity.ActiveHigh);
            openDrainPin.On();
            openDrainPin.Off();
            openDrainPin.Toggle();

            //
            // DigitalInputExample
            //

            Debug.WriteLine($"Starting a 50 second loop ");

            var inputPinActiveLow = Soc.GPIO2.AsInput(GpioBias.NoBias, SignalPolarity.ActiveLow);
            for (int i = 0; i < 10; i++)
            {
                bool PinIsOn = inputPinActiveLow.IsOn;
                Debug.WriteLine($"Pin is {(PinIsOn ? "ON" : "OFF")}");
                System.Threading.Thread.Sleep(50000);
            }

            //
            // DigitalInterruptExample
            //

            var button2 = Soc.GPIO2.AsInterrupt(GpioInterruptMode.EdgeHigh);

            button2.OnGpioInterrupt += (s, e) =>
            {
                Debug.WriteLine("State changed");
            };


        }


    }
}
