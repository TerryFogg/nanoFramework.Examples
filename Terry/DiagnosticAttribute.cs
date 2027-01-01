using System;

namespace nanoFramework.Diagnostics
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class DiagnosticAttribute : Attribute
    {
        public string Label;
        public int Order;

        public DiagnosticAttribute(string label, int order)
        {
            Label = label;
            Order = order;
        }
    }
}