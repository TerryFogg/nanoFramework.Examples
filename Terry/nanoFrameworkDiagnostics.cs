using System;
using System.Drawing;
using System.Reflection;
using System.Diagnostics;
using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;

namespace nanoFramework.Diagnostics
{
    public sealed class nanoFrameworkDiagnostics : Window
    {
        // ----------------------------------------------------
        // Layout
        // ----------------------------------------------------

        private readonly int _navigationWidth;

        private readonly Canvas _root;

        // ----------------------------------------------------
        // Registry and diagnostic instances
        // ----------------------------------------------------

        private readonly DiagnosticRegistry _registry;

        private readonly IDiagnosticTest[] _tests;

        private readonly NavigationPanel _navigationPanel;

        private IDiagnosticTest _runningTest;

        private int _activeIndex = -1;

        // ----------------------------------------------------
        // Special gesture handling
        // ----------------------------------------------------

        private TouchDisplayDrawingPanel _touchDrawingPanel;

        // ----------------------------------------------------
        // Construction
        // ----------------------------------------------------

        public nanoFrameworkDiagnostics()
        {
            Background = new SolidColorBrush(Color.Black);
            Visibility = Visibility.Visible;

            Width = DisplayControl.ScreenWidth;
            Height = DisplayControl.ScreenHeight;

            // ------------------------------------------------
            // Navigation width
            // ------------------------------------------------

            _navigationWidth = Width * 45 / 100;

            if (_navigationWidth < 120 && Width >= 240)
            {
                _navigationWidth = 120;
            }

            if (_navigationWidth > 180)
            {
                _navigationWidth = 180;
            }

            if (_navigationWidth > Width - 100)
            {
                _navigationWidth = Width - 100;
            }

            int contentWidth = Width - _navigationWidth;

            // ------------------------------------------------
            // Root canvas
            // ------------------------------------------------

            _root = new Canvas();
            Child = _root;

            // ------------------------------------------------
            // Discover diagnostics
            // ------------------------------------------------

            _registry = new DiagnosticRegistry();

            DiagnosticEntry[] entries = _registry.Entries;

            _tests = new IDiagnosticTest[entries.Length];

            // ------------------------------------------------
            // Standard constructor signature
            // ------------------------------------------------

            Type[] constructorTypes = new Type[]
            {
                typeof(int),
                typeof(int),
                typeof(int)
            };

            // ------------------------------------------------
            // Construct diagnostic instances
            // ------------------------------------------------

            for (int i = 0; i < entries.Length; i++)
            {
                DiagnosticEntry entry = entries[i];

                try
                {
                    ConstructorInfo constructor =
                        entry.Type.GetConstructor(constructorTypes);

                    if (constructor == null)
                    {
                        Debug.WriteLine(
                            "Missing constructor: " +
                            entry.Type.FullName);

                        continue;
                    }

                    object instance = constructor.Invoke(
                        new object[]
                        {
                            _navigationWidth,
                            contentWidth,
                            Height
                        });

                    IDiagnosticTest test =
                        instance as IDiagnosticTest;

                    UIElement element =
                        instance as UIElement;

                    if (test == null || element == null)
                    {
                        Debug.WriteLine(
                            "Invalid diagnostic: " +
                            entry.Type.FullName);

                        continue;
                    }

                    // Position test in content area.
                    Canvas.SetLeft(element, _navigationWidth);
                    Canvas.SetTop(element, 0);

                    _root.Children.Add(element);

                    _tests[i] = test;

                    // Remember touch drawing diagnostic.
                    TouchDisplayDrawingPanel touchPanel =
                        instance as TouchDisplayDrawingPanel;

                    if (touchPanel != null)
                    {
                        _touchDrawingPanel = touchPanel;
                    }

                    Debug.WriteLine(
                        "Registered: " +
                        entry.Order.ToString() +
                        " " +
                        entry.Label);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(
                        "Failed to create " +
                        entry.Type.FullName +
                        ": " +
                        ex.ToString());
                }
            }

            // ------------------------------------------------
            // Navigation
            // ------------------------------------------------

            string[] labels = _registry.GetNavigationLabels();

            _navigationPanel = new NavigationPanel(
                _navigationWidth,
                Height,
                labels);

            _navigationPanel.SelectedTestChanged +=
                OnSelectedTestChanged;

            Canvas.SetLeft(_navigationPanel, 0);
            Canvas.SetTop(_navigationPanel, 0);

            _root.Children.Add(_navigationPanel);

            TouchGestureChanged += OnTouchGestureChanged;

            // ------------------------------------------------
            // Start first diagnostic
            // ------------------------------------------------

            if (_tests.Length > 0)
            {
                SelectTest(0);
            }
        }

        // ----------------------------------------------------
        // Navigation selection
        //
        // NavigationPanel.SelectedTest is 1-based.
        // Registry entries are 0-based.
        // ----------------------------------------------------

        private void OnSelectedTestChanged(
            object sender,
            EventArgs e)
        {
            int index =
                _navigationPanel.SelectedTest - 1;

            SelectTest(index);
        }

        // ----------------------------------------------------
        // Select diagnostic
        // ----------------------------------------------------

        private void SelectTest(int index)
        {
            if (index < 0 || index >= _tests.Length)
                return;

            if (_activeIndex == index)
                return;

            IDiagnosticTest selected = _tests[index];

            if (selected == null)
                return;

            // Stop previous diagnostic.
            if (_runningTest != null)
            {
                _runningTest.Stop();
                _runningTest = null;
            }

            _activeIndex = index;
            _runningTest = selected;

            // Keep navigation selection synchronised.
            int navigationNumber = index + 1;

            if (_navigationPanel.SelectedTest != navigationNumber)
            {
                _navigationPanel.SelectedTest =
                    navigationNumber;
            }

            _runningTest.Start();
        }

        // ----------------------------------------------------
        // Gesture forwarding
        // ----------------------------------------------------

        private void OnTouchGestureChanged(
            object sender,
            TouchGestureEventArgs e)
        {
            if (_touchDrawingPanel != null &&
                _runningTest == _touchDrawingPanel)
            {
                _touchDrawingPanel.ShowGesture(e.Gesture);
            }
        }
    }
}