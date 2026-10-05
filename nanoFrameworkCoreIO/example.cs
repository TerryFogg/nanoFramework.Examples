using nanoFramework.CoreIO;
using System;
using System.Collections;

namespace nanoFrameworkCoreIO
{

    internal class example
    {

        void example1()
        {

            var myswitch = new DigitalOutput(SocInfo.xx.GPIO1, SocPin.Capabilities[SocPin.GPIO10]);
            myswitch.SetHigh();

        }


    }
}
