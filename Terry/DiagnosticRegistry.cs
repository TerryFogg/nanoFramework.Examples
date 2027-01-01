using System;
using System.Diagnostics;
using System.Reflection;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    // --------------------------------------------------------
    // Diagnostic registration information
    // --------------------------------------------------------

    public sealed class DiagnosticEntry
    {
        public Type Type;
        public string Label;
        public int Order;

        public DiagnosticEntry(
            Type type,
            string label,
            int order)
        {
            Type = type;
            Label = label;
            Order = order;
        }
    }

    // --------------------------------------------------------
    // Diagnostic registry
    // --------------------------------------------------------

    public sealed class DiagnosticRegistry
    {
        private DiagnosticEntry[] _entries;

        // ----------------------------------------------------
        // Construction
        // ----------------------------------------------------

        public DiagnosticRegistry()
        {
            Discover();
        }

        // ----------------------------------------------------
        // Public access
        // ----------------------------------------------------

        public DiagnosticEntry[] Entries
        {
            get { return _entries; }
        }

        public int Count
        {
            get { return _entries.Length; }
        }

        // ----------------------------------------------------
        // Navigation labels
        // ----------------------------------------------------

        public string[] GetNavigationLabels()
        {
            string[] labels = new string[_entries.Length];

            for (int i = 0; i < _entries.Length; i++)
            {
                labels[i] =
                    _entries[i].Order.ToString() +
                    " " +
                    _entries[i].Label;
            }

            return labels;
        }

        // ----------------------------------------------------
        // Discover diagnostic classes
        // ----------------------------------------------------

        private void Discover()
        {
            Assembly assembly =
                Assembly.GetExecutingAssembly();

            Type[] types = assembly.GetTypes();

            // Temporary array, maximum possible size.
            DiagnosticEntry[] found =
                new DiagnosticEntry[types.Length];

            int count = 0;

            for (int i = 0; i < types.Length; i++)
            {
                Type type = types[i];

                // Must be a concrete diagnostic class.
                if (!type.IsClass ||
                    type.IsAbstract ||
                    !typeof(IDiagnosticTest).IsAssignableFrom(type))
                {
                    continue;
                }

                object[] attributes =
                    type.GetCustomAttributes(false);

                for (int j = 0; j < attributes.Length; j++)
                {
                    DiagnosticAttribute diagnostic =
                        attributes[j] as DiagnosticAttribute;

                    if (diagnostic == null)
                        continue;

                    found[count++] = new DiagnosticEntry(
                        type,
                        diagnostic.Label,
                        diagnostic.Order);

                    break;
                }
            }

            // ------------------------------------------------
            // Copy into correctly sized array
            // ------------------------------------------------

            _entries = new DiagnosticEntry[count];

            for (int i = 0; i < count; i++)
            {
                _entries[i] = found[i];
            }

            // ------------------------------------------------
            // Sort by diagnostic order
            //
            // Insertion sort avoids requiring additional
            // collection libraries.
            // ------------------------------------------------

            for (int i = 1; i < _entries.Length; i++)
            {
                DiagnosticEntry current = _entries[i];

                int j = i - 1;

                while (j >= 0 &&
                       _entries[j].Order > current.Order)
                {
                    _entries[j + 1] = _entries[j];
                    j--;
                }

                _entries[j + 1] = current;
            }
        }

        // ----------------------------------------------------
        // Debug output
        // ----------------------------------------------------

        public void Dump()
        {
            Debug.WriteLine(
                "Diagnostic registry: " +
                Count.ToString() +
                " tests");

            for (int i = 0; i < _entries.Length; i++)
            {
                DiagnosticEntry entry = _entries[i];

                Debug.WriteLine(
                    entry.Order.ToString() +
                    " " +
                    entry.Label +
                    " [" +
                    entry.Type.FullName +
                    "]");
            }
        }
    }
}