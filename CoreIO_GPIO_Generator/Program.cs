

string YAML_File = @"C:\repos\TerryFogg\nanoFramework.Terry\CoreIO_GPIO_Generator\ESP32-P4NRW32.yaml";
string outputFile = @"C:\repos\TerryFogg\nanoFramework.Terry\nanoFrameworkCoreIO\ESP32P4.cs";

SocDefinitionGenerator.Generate(YAML_File, outputFile);

