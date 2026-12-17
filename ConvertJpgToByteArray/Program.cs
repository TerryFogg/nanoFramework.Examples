using System;
using System.IO;
using System.Text;







namespace JpgToByteArrayConverter
{
    internal static class Program
    {
        private static void Main(string[] args)
        {
            string sourceFolder = args.Length > 0
                ? args[0]
                : @"C:\repos\TerryFogg\nanoFramework.Terry\WPF\WpfDemoApplication\Resources";

            string outputFolder = Path.Combine(sourceFolder, "Generated");

            Directory.CreateDirectory(outputFolder);

            string[] jpgFiles = Directory.GetFiles(sourceFolder, "*.jpg");

            foreach (string jpgFile in jpgFiles)
            {
                GenerateClass(jpgFile, outputFolder);
            }

            jpgFiles = Directory.GetFiles(sourceFolder, "*.JPG");

            foreach (string jpgFile in jpgFiles)
            {
                GenerateClass(jpgFile, outputFolder);
            }

            Console.WriteLine("Done");
        }

        private static void GenerateClass(string imageFile, string outputFolder)
        {
            byte[] data = File.ReadAllBytes(imageFile);

            string className = Path.GetFileNameWithoutExtension(imageFile);

            className = MakeSafeIdentifier(className);

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("namespace WpfDemoApplication.Resources");
            sb.AppendLine("{");
            sb.AppendLine($"    public static class {className}Jpg");
            sb.AppendLine("    {");
            sb.AppendLine($"        // unsigned int {className}_size = {data.Length};");
            sb.AppendLine();
            sb.AppendLine($"        public static readonly byte[] {className} = new byte[]");
            sb.AppendLine("        {");

            for (int i = 0; i < data.Length; i++)
            {
                if (i % 16 == 0)
                {
                    sb.Append("            ");
                }

                sb.Append($"0x{data[i]:x2}");

                if (i < data.Length - 1)
                {
                    sb.Append(",");
                }

                if ((i + 1) % 16 == 0)
                {
                    sb.AppendLine();
                }
            }

            if (data.Length % 16 != 0)
            {
                sb.AppendLine();
            }

            sb.AppendLine("        };");
            sb.AppendLine("    }");
            sb.AppendLine("}");

            string outputFile = Path.Combine(outputFolder, $"{className}Jpg.cs");

            File.WriteAllText(outputFile, sb.ToString());

            Console.WriteLine($"{Path.GetFileName(imageFile)} -> {Path.GetFileName(outputFile)}");
        }

        private static string MakeSafeIdentifier(string name)
        {
            StringBuilder sb = new StringBuilder();

            foreach (char c in name)
            {
                if (char.IsLetterOrDigit(c))
                {
                    sb.Append(c);
                }
                else
                {
                    sb.Append('_');
                }
            }

            if (sb.Length > 0 && char.IsDigit(sb[0]))
            {
                sb.Insert(0, '_');
            }

            return sb.ToString();
        }
    }
}