using FluentAssertions;
using PinCodeGen.Generator;
using PinCodeGen.Models;

namespace PinCodeGen.Tests;

public sealed class CodeGeneratorTests
{
    [Fact]
    public void Namespace_Is_Derived_From_Package()
    {
        var model =
            new SocDefinition
            {
                Package = "ESP32-P4N68"
            };

        var generator =
            new CodeGenerator();

        string source =
            generator.Generate(model);

        source.Should()
            .Contain("namespace ESP32_P4N68;");
    }

    [Fact]
    public void Generates_I2C_Interfaces()
    {
        var model =
            new SocDefinition
            {
                Package = "TEST",

                Pins =
                [
                    new PinDefinition
                    {
                        Name = "GPIO4",
                        Number = 4,

                        Functions =
                        [
                            new FunctionDefinition
                            {
                                Peripheral = "I2C0",
                                Signal = "SDA"
                            }
                        ]
                    }
                ]
            };

        var generator =
            new CodeGenerator();

        string source =
            generator.Generate(model);

        source.Should()
            .Contain("II2C0SdaPin");

        source.Should()
            .Contain(": II2cPin");
    }

    [Fact]
    public void Generates_Spi_Interfaces()
    {
        var model =
            new SocDefinition
            {
                Package = "TEST",

                Pins =
                [
                    new PinDefinition
                    {
                        Name = "GPIO10",
                        Number = 10,

                        Functions =
                        [
                            new FunctionDefinition
                            {
                                Peripheral = "SPI2",
                                Signal = "MOSI"
                            }
                        ]
                    }
                ]
            };

        var generator =
            new CodeGenerator();

        string source =
            generator.Generate(model);

        source.Should()
            .Contain("ISPI2MosiPin");

        source.Should()
            .Contain(": ISpiPin");
    }

    [Fact]
    public void Generates_I2S_Interfaces()
    {
        var model =
            new SocDefinition
            {
                Package = "TEST",

                Pins =
                [
                    new PinDefinition
                    {
                        Name = "GPIO39",
                        Number = 39,

                        Functions =
                        [
                            new FunctionDefinition
                            {
                                Peripheral = "I2S0",
                                Signal = "MCLK"
                            }
                        ]
                    }
                ]
            };

        var generator =
            new CodeGenerator();

        string source =
            generator.Generate(model);

        source.Should()
            .Contain("II2S0MclkPin");

        source.Should()
            .Contain(": II2sPin");
    }

    [Fact]
    public void Generates_Adc_Capability()
    {
        var model =
            new SocDefinition
            {
                Package = "TEST",

                Pins =
                [
                    new PinDefinition
                    {
                        Name = "GPIO1",
                        Number = 1,

                        Adc =
                            new AdcDefinition
                            {
                                Unit = "ADC1",
                                Channel = 0
                            }
                    }
                ]
            };

        var generator =
            new CodeGenerator();

        string source =
            generator.Generate(model);

        source.Should()
            .Contain("IAdcPin");
    }

    [Fact]
    public void Generates_Dac_Capability()
    {
        var model =
            new SocDefinition
            {
                Package = "TEST",

                Pins =
                [
                    new PinDefinition
                    {
                        Name = "GPIO2",
                        Number = 2,

                        Dac =
                            new DacDefinition
                            {
                                Channel = 0
                            }
                    }
                ]
            };

        var generator =
            new CodeGenerator();

        string source =
            generator.Generate(model);

        source.Should()
            .Contain("IDacPin");
    }

    [Fact]
    public void Supports_Interface_Override()
    {
        var model =
            new SocDefinition
            {
                Package = "TEST",

                Pins =
                [
                    new PinDefinition
                    {
                        Name = "GPIO39",
                        Number = 39,

                        Functions =
                        [
                            new FunctionDefinition
                            {
                                Peripheral = "I2S0",
                                Signal = "MCLK",
                                Interface =
                                    "II2S0MasterClockPin"
                            }
                        ]
                    }
                ]
            };

        var generator =
            new CodeGenerator();

        string source =
            generator.Generate(model);

        source.Should()
            .Contain(
                "II2S0MasterClockPin");
    }

    [Fact]
    public void Generates_Pin_ToString()
    {
        var model =
            new SocDefinition
            {
                Package = "TEST",

                Pins =
                [
                    new PinDefinition
                    {
                        Name = "GPIO4",
                        Number = 4
                    }
                ]
            };

        var generator =
            new CodeGenerator();

        string source =
            generator.Generate(model);

        source.Should()
            .Contain("override string ToString");
    }

    [Fact]
    public void Generates_Pin_Catalog()
    {
        var model =
            new SocDefinition
            {
                Package = "TEST",

                Pins =
                [
                    new PinDefinition
                    {
                        Name = "GPIO4",
                        Number = 4
                    }
                ]
            };

        var generator =
            new CodeGenerator();

        string source =
            generator.Generate(model);

        source.Should()
            .Contain(
                "public static readonly GPIO4 GPIO4 = new();");
    }
}