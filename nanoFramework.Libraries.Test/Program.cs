namespace nanoFramework.Libraries.Test
{
    public class Program
    {
        // ------------------------------------------------------------
        // Test selection
        //
        // Set the desired test to true.
        // Only the first enabled test will run.
        // ------------------------------------------------------------

        private static readonly bool[] EnabledTests =
        {
            false,  // 0 - Static graph tests
            false,  // 1 - Multiple-series graph test
            false,  // 2 - Rolling-buffer graph test
            true,   // 3 - Single-graph dragging test
            false   // 4 - RawPanel scheduler test
        };

        public static void Main()
        {
            for (int i = 0; i < EnabledTests.Length; i++)
            {
                if (EnabledTests[i])
                {
                    RunSelectedTest(i);
                    return;
                }
            }
        }

        private static void RunSelectedTest(int testIndex)
        {
            switch (testIndex)
            {
                case 0:
                    GraphTests.RunStaticGraphTests();
                    break;

                case 1:
                    GraphTests.RunMultipleSeriesTest();
                    break;

                case 2:
                    GraphTests.RunRollingGraphTest();
                    break;

                case 3:
                    GraphTests.RunDragTest();
                    break;

                case 4:
                    RawPanelTests.RunRawPanelTest();
                    break;
            }
        }
    }
}