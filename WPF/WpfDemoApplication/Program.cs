using nanoFramework.Presentation;
using nanoFramework.UI;
using nanoFramework.UI.Input;
using System.Threading;
using static nf_WpfDemoApplication.MySimpleWPFApplication;

namespace nf_WpfDemoApplication
{
    public class Program
    {
        /// <summary>
        /// The executable entry point.
        /// </summary>
        // Fields to hold the fonts used by this demo.   
        static public Font NinaBFont;
        static public Font SmallFont;
        static public Bitmap Leaf;

        // Declare the main window.
        static Window mainWindow;

        /// <summary>
        /// The executable entry point.
        /// </summary>
        public static void Main()
        {
            MySimpleWPFApplication myApplication = new MySimpleWPFApplication();

            mainWindow = new MainMenuWindow(myApplication);


            // Load the fonts.
            NinaBFont = Resources.GetFont(Resources.FontResources.NinaB);
            SmallFont = Resources.GetFont(Resources.FontResources.small);


            Touch.Initialize(myApplication);

            // Start the application.
            myApplication.Run(mainWindow);
        }

        /// <summary>
        /// Sets focus on the main window.
        /// </summary>
        public void GoHome()
        {
        }
    }
}
