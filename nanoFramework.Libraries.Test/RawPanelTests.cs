using System;
using System.Drawing;

using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Threading;
using nanoFramework.Visualisations;

namespace nanoFramework.Libraries.Test
{
    internal static class RawPanelTests
    {
        private static TestBar _statusBar;
        private static int _statusUpdateCount;

        private static RawFrameScheduler _scheduler;

        public static void RunRawPanelTest()
        {
            int screenWidth = DisplayControl.ScreenWidth;
            int screenHeight = DisplayControl.ScreenHeight;

            const int menuHeight = 45;
            const int statusHeight = 30;
            const int panelGap = 4;

            int availableHeight =
                screenHeight - menuHeight - statusHeight - panelGap;

            int panel1Height = availableHeight / 2;
            int panel2Height = availableHeight - panel1Height;

            int panel1Top = menuHeight;
            int panel2Top = panel1Top + panel1Height + panelGap;

            Window window = new Window
            {
                Width = screenWidth,
                Height = screenHeight,
                Background = new SolidColorBrush(Color.Black),
                Visibility = Visibility.Visible
            };

            Canvas root = new Canvas
            {
                Width = screenWidth,
                Height = screenHeight
            };

            window.Child = root;

            GraphFonts fonts = new GraphFonts();

            // --------------------------------------------------------
            // Menu bar
            // --------------------------------------------------------

            TestBar menuBar = new TestBar(
                screenWidth,
                menuHeight,
                "File     View     Tools     Help",
                fonts.AxisValues,
                Color.FromArgb(35, 35, 45));

            Canvas.SetLeft(menuBar, 0);
            Canvas.SetTop(menuBar, 0);

            root.Children.Add(menuBar);

            // --------------------------------------------------------
            // RawPanel 1
            // --------------------------------------------------------

            RawPanelTest rawPanel1 = new RawPanelTest(
                0,
                panel1Top,
                screenWidth,
                panel1Height);

            Canvas.SetLeft(rawPanel1, 0);
            Canvas.SetTop(rawPanel1, panel1Top);

            root.Children.Add(rawPanel1);

            // --------------------------------------------------------
            // RawPanel 2
            // --------------------------------------------------------

            RawPanelTest rawPanel2 = new RawPanelTest(
                0,
                panel2Top,
                screenWidth,
                panel2Height);

            Canvas.SetLeft(rawPanel2, 0);
            Canvas.SetTop(rawPanel2, panel2Top);

            root.Children.Add(rawPanel2);

            // --------------------------------------------------------
            // Status bar
            // --------------------------------------------------------

            _statusBar = new TestBar(
                screenWidth,
                statusHeight,
                "Ready     Two RawPanels - Shared Scheduler",
                fonts.AxisValues,
                Color.FromArgb(30, 30, 35));

            Canvas.SetLeft(_statusBar, 0);

            Canvas.SetTop(
                _statusBar,
                screenHeight - statusHeight);

            root.Children.Add(_statusBar);

            // --------------------------------------------------------
            // Application
            // --------------------------------------------------------

            Application app = new Application();

            Touch.Initialize(app);

            _scheduler = new RawFrameScheduler(
                rawPanel1.Dispatcher,
                3);

            _scheduler.Register(rawPanel1, 1);
            _scheduler.Register(rawPanel2, 3);

            _scheduler.Register(
                new RawFrameScheduler.RawFrameCallback(
                    UpdateStatusText),
                50);

            rawPanel1.Dispatcher.BeginInvoke(
                new DispatcherOperationCallback(
                    StartRawRendering),
                new RawPanelTest[]
                {
                    rawPanel1,
                    rawPanel2
                });

            app.Run(window);
        }

        private static void UpdateStatusText()
        {
            _statusUpdateCount++;

            _statusBar.SetRedrawCount(_statusUpdateCount);
        }

        private static object StartRawRendering(object state)
        {
            RawPanelTest[] panels = (RawPanelTest[])state;

            for (int i = 0; i < panels.Length; i++)
            {
                panels[i].Refresh();
            }

            _scheduler.Start();

            return null;
        }
    }
}