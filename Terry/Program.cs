using nanoFramework.Presentation;
using nanoFramework.UI;
using nanoFramework.UI.Input;
using GraphicsDiagnostics;
using nanoFramework.Diagnostics;

namespace Terry
{
    public class Program : Application
    {
        private Window mainWindow;

        public static Font NinaBFont;
        public static Font SmallFont;
        public static Font TitleFont;

        public static void Main()
        {
            Program myApplication = new Program();
            Font testFont = Resource1.GetFont(Resource1.FontResources.comicsansms16);
            NinaBFont = testFont;
            SmallFont = testFont;
            TitleFont = testFont;

            Touch.Initialize(myApplication);
            Window mainWindow = myApplication.CreateWindow();
            myApplication.Run(mainWindow);
        }

        public Window CreateWindow()
        {
            mainWindow = new nanoFrameworkDiagnostics();
            mainWindow.Height = DisplayControl.ScreenHeight;
            mainWindow.Width = DisplayControl.ScreenWidth;
            mainWindow.Visibility = Visibility.Visible;

            return mainWindow;
        }
    }
}
