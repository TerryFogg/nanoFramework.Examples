using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.UI;
using nanoFramework.UI.Input;
using nanoFramework.Widgets;

namespace GraphicsDiagnostics
{
    public sealed class GraphicsDiagnosticsWindow : Window
    {
        public GraphicsDiagnosticsWindow()
        {
            Visibility = Visibility.Visible;

            Width = DisplayControl.ScreenWidth;
            Height = DisplayControl.ScreenHeight;

            Canvas root = new Canvas();

            Child = root;

            GraphicsDiagnosticsView diagnosticsView = new GraphicsDiagnosticsView();

            Canvas.SetLeft(diagnosticsView, 95);
            Canvas.SetTop(diagnosticsView, 0);

            diagnosticsView.Width = Width - 95;
            diagnosticsView.Height = Height;

            root.Children.Add(diagnosticsView);

            UIButton opacityButton = new UIButton("Opacity", Program.NinaBFont, 85, 48);
            Canvas.SetLeft(opacityButton, 5);
            Canvas.SetTop(opacityButton, 5);
            opacityButton.Click += delegate { diagnosticsView.CurrentTest = 1; };

            UIButton argbButton = new UIButton("ARGB", Program.NinaBFont, 85, 48);
            Canvas.SetLeft(argbButton, 5);
            Canvas.SetTop(argbButton, 38);
            argbButton.Click += delegate { diagnosticsView.CurrentTest = 2; };

            UIButton linesButton = new UIButton("Lines", Program.NinaBFont, 85, 48);
            Canvas.SetLeft(linesButton, 5);
            Canvas.SetTop(linesButton, 71);
            linesButton.Click += delegate { diagnosticsView.CurrentTest = 3; };

            UIButton outlineButton = new UIButton("Outline", Program.NinaBFont, 85, 48);
            Canvas.SetLeft(outlineButton, 5);
            Canvas.SetTop(outlineButton, 104);
            outlineButton.Click += delegate { diagnosticsView.CurrentTest = 4; };

            UIButton gradientButton = new UIButton("Gradient", Program.NinaBFont, 85, 48);
            Canvas.SetLeft(gradientButton, 5);
            Canvas.SetTop(gradientButton, 137);
            gradientButton.Click += delegate { diagnosticsView.CurrentTest = 5; };

            UIButton roundedButton = new UIButton("Rounded", Program.NinaBFont, 85, 48);
            Canvas.SetLeft(roundedButton, 5);
            Canvas.SetTop(roundedButton, 170);
            roundedButton.Click += delegate { diagnosticsView.CurrentTest = 6; };

            UIButton aeroButton = new UIButton("Aero", Program.NinaBFont, 85, 48);
            Canvas.SetLeft(aeroButton, 5);
            Canvas.SetTop(aeroButton, 203);
            aeroButton.Click += delegate { diagnosticsView.CurrentTest = 7; };

            UIButton glassButton = new UIButton("Glass", Program.NinaBFont, 85, 48);
            Canvas.SetLeft(glassButton, 5);
            Canvas.SetTop(glassButton, 236);
            glassButton.Click += delegate { diagnosticsView.CurrentTest = 8; };

            root.Children.Add(opacityButton);
            root.Children.Add(argbButton);
            root.Children.Add(linesButton);
            root.Children.Add(outlineButton);
            root.Children.Add(gradientButton);
            root.Children.Add(roundedButton);
            root.Children.Add(aeroButton);
            root.Children.Add(glassButton);

            Buttons.Focus(this);
        }
    }
}
