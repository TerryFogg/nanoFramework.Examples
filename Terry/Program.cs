using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nf_Fonts;
using System.Drawing;
using WpfDemoApplication.Resources;

namespace Terry
{
    public class Program : Application
    {
        private Window mainWindow;
        public static void Main()
        {
            Program myApplication = new Program();
            Window mainWindow = myApplication.CreateWindow();
            myApplication.Run(mainWindow);
        }


        public Window CreateWindow()
        {
            // Create a window object and set its size to the
            // size of the display.
            mainWindow = new Window();
            mainWindow.Height = DisplayControl.ScreenHeight;
            mainWindow.Width = DisplayControl.ScreenWidth;

            StackPanel panel = new StackPanel(Orientation.Vertical);

            //// Create a single text control and add it to the panel
            //Font font = Resources.GetFont(Resources.FontResources.small);
            //Text text = new Text(font, "I am a racer.");
            //text.HorizontalAlignment = HorizontalAlignment.Left;
            //panel.Children.Add(text);

            // Create an image and add it to the panel
            Bitmap racer = new Bitmap(Canvas_Panel_IconJpg.Canvas_Panel_Icon,Bitmap.BitmapImageType.Jpeg);
            Image image = new Image(racer);
            image.HorizontalAlignment = HorizontalAlignment.Left;
            panel.Children.Add(image);

            // Create a rectangle shape and add it to the panel
            nanoFramework.Presentation.Shapes.Rectangle rect = new();
            rect.HorizontalAlignment = HorizontalAlignment.Left;
            rect.Fill = new SolidColorBrush(Color.Blue);
            rect.Width = 100;
            rect.Height = 50;
            panel.Children.Add(rect);

            // Add the panel to the window.
            mainWindow.Child = panel;

            // Set the window visibility to visible.
            mainWindow.Visibility = Visibility.Visible;

            return mainWindow;
        }
    }
}