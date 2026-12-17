using YamlDotNet.Serialization;

public sealed class SocInfo
{
    public string Family { get; set; } = "";
    public string Device { get; set; } = "";
    public string Package { get; set; } = "";
}
public sealed class BoardMetadata
{
    public string Name { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public string Revision { get; set; } = "";
}

public sealed class Board
{
    public int SchemaVersion { get; set; }
    public SocInfo Soc { get; set; } = new SocInfo();
    [YamlMember(Alias = "board")]
    public BoardMetadata Metadata { get; set; } = new();
    public List<Pin> Pins { get; set; } = new List<Pin>();
}

public sealed class Pin
{
    public string Name { get; set; } = "";
    public int Number { get; set; }
    public string Description { get; set; } = "";
    public List<string>? Notes { get; set; }
    public bool Accessible { get; set; }
    public Connector? Connector { get; set; }
    public List<string>? Capabilities { get; set; }
    public List<PeripheralCapability>? PeripheralCapabilities { get; set; }
    public List<BoardFunction>? BoardFunctions { get; set; }
    public List<Adc>? Adc { get; set; }
    public List<Dac>? Dac { get; set; }
    public List<Touch>? Touch { get; set; }
    public List<Pwm>? Pwm { get; set; }
    public List<Uart>? Uart { get; set; }
    public Reserved? Reserved { get; set; }
}

public sealed class Connector
{
    public string Name { get; set; } = "";
    public int Pin { get; set; }
}

public sealed class PeripheralCapability
{
    public string Peripheral { get; set; } = "";
    public string Signal { get; set; } = "";
    public string? Interface { get; set; }
}
public sealed class BoardFunction
{
    public string Subsystem { get; set; } = "";
    public string Signal { get; set; } = "";
}

public sealed class Adc
{
    public string Unit { get; set; } = "";
    public int Channel { get; set; }
}

public sealed class Dac
{
    public int Channel { get; set; }
}

public sealed class Touch
{
    public int Channel { get; set; }
}

public sealed class Reserved
{
    public string Owner { get; set; } = "";
    public string Reason { get; set; } = "";
    public bool PreventUsage { get; set; }
}
public sealed class Pwm
{
    public string? Unit { get; set; } = "";
    public int Operator { get; set; }
    public string Signal { get; set; } = "";
}
public sealed class Uart
{
    public string? Unit { get; set; } = "";
    public string Signal { get; set; } = "";
}





