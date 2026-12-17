# nanoFramework.Graphics event routing

This guide explains how routed input reaches a control and how to handle or define routed events in a nanoFramework.Graphics application.

## Event routing

nanoFramework.Graphics routes input events through the visual tree. A routed event can travel from its source to ancestors, from the root down to its source, or stay on the source, depending on its routing strategy.

## Routing strategies

| Strategy | Invocation order | Typical use |
| --- | --- | --- |
| `Tunnel` | Root → source | Preview or interception before the target handles input |
| `Bubble` | Source → root | Let the target handle input and allow ancestors to observe it |
| `Direct` | Source only | Notify one element without walking the tree |

`UIElement.RaiseEvent` builds the route by following the source element's parent links. Each element's class handlers are included before its instance handlers. A handler can set `e.Handled = true`; ordinary later handlers on that route are skipped. A handler registered with `AddHandler(..., handledEventsToo: true)` can still receive a handled event.

Buttons and touch input choose their initial targets differently:

- **Buttons** are sent to the focused `UIElement`. They are not hit-tested against the screen position. Call `Buttons.Focus(element)` to choose the button-input target.
- **Touch** is normally hit-tested using the touch coordinates. The visual tree search selects the deepest visible element at that point; if no element is found, the application falls back to the main window.

## Dispatcher

The `Dispatcher` queues work for execution on the thread it was created on. The graphics input and UI objects are associated with a dispatcher, so input providers should marshal work onto that dispatcher before reporting input or changing UI state from another thread.

`BeginInvoke(callback, argument)` queues a callback and returns without waiting for it to run. The dispatcher executes queued callbacks as its message loop processes work. In the GPIO example, the pin-change callback creates an input report and uses `Dispatcher.BeginInvoke` to call `InputProviderSite.ReportInput` on the dispatcher thread. The input manager can then stage and route the report safely with the UI.

Use `Invoke` only when synchronous execution is required and account for its timeout/wait behavior; avoid blocking the dispatcher thread waiting for work that itself needs that dispatcher to run.

## Touch input lifecycle

The application resolves the touch target from the touch coordinates, then submits a raw touch report to the input manager. `TouchDevice` converts it to `TouchDown`, `TouchMove`, or `TouchUp` and raises it on the resolved target. All three touch routed events use the `Tunnel` strategy, so handlers run from the root down to the target. A control can subscribe to its `TouchDown`, `TouchMove`, and `TouchUp` events or override the corresponding `UIElement` hooks.

`TouchCapture.Capture(element)` requests that touch input be directed to that element instead of selecting the target solely from the coordinates. Capture is limited to an element; `TouchCaptureMode.SubTree` is not implemented. The application may re-hit-test a new touch-down that falls outside the captured element's bounds.

## Button input lifecycle

An input provider translates hardware activity into an input report and submits it to the `InputManager`. The manager processes that report, and `ButtonDevice` promotes button reports into routed button events:

1. A provider reports the raw input to the `InputManager` (typically through `InputProviderSite.ReportInput`).
2. The `ButtonDevice` targets the currently focused element.
3. `PreviewButtonDown` or `PreviewButtonUp` is raised first. These are **tunnelling** events, routed from the root of the visual tree down to the focused element.
4. If the preview event is not marked handled, the corresponding `ButtonDown` or `ButtonUp` event is raised. These are **bubbling** events, routed from the focused element up to the root.

The GPIO-provider example follows this path from the hardware pin through the dispatcher and input manager. The final steps show how preview handling controls whether the normal button event is promoted:

```mermaid
flowchart TD
    A["GPIO pin ValueChanged"] --> B["GPIOButtonInputProvider creates RawButtonInputReport"]
    B --> C["Dispatcher.BeginInvoke"]
    C --> D["InputProviderSite.ReportInput"]
    D --> E["InputManager stages PreviewInputReport"]
    E --> F["InputManager resolves source: report source, else InputDevice.Target"]
    F --> G["ButtonDevice.Target is the focused UIElement"]
    G --> H["ButtonDevice processes raw input and emits PreviewButtonDown or PreviewButtonUp"]
    H --> I["Tunnel route: root → focused element"]
    I --> J{"Preview event handled?"}
    J -- No --> K["ButtonDevice promotes it to ButtonDown or ButtonUp"]
    K --> L["Bubble route: focused element → root"]
    J -- Yes --> M["Promotion is skipped"]
```

## Handle button input in a control

For most controls, override `OnButtonDown` or `OnButtonUp`. These are `UIElement` hooks called as routed button events pass through the element. Keep the control focused to receive button input:


```csharp
using nanoFramework.Presentation.Controls;
using nanoFramework.UI.Input;

public sealed class SelectControl : Control
{
    protected override void OnButtonDown(ButtonEventArgs e)
    {
        if (e.Button == Button.VK_SELECT)
        {
            Activate();
            e.Handled = true;
        }
    }

    private void Activate()
    {
        // Perform the control's action.
    }
}
```


Add the control to the visual tree, then focus it:

```csharp
SelectControl control = new SelectControl();
panel.Children.Add(control);
Buttons.Focus(control);
```

Setting `e.Handled` prevents the `ButtonDown` event from being promoted when done during `PreviewButtonDown`. When handling the bubbling `ButtonDown` as above, it prevents handlers further up the route from responding to that event. Omit it if a parent should also react.

## Example: three touch targets and three GPIO buttons

The complete example below is structured as a `Program.cs`, including an interrupt-driven GPIO input provider. It uses each pin's `ValueChanged` event rather than polling. The sample assumes active-low buttons connected with pull-ups; adapt pin numbers and electrical configuration for your board.

```csharp
using System;
using System.Device.Gpio;
using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Runtime.Events;
using nanoFramework.UI;
using nanoFramework.UI.Input;
using nanoFramework.UI.Threading;

public sealed class ThreeActionProgram
{
    public static void Main()
    {
        // Initialize the board display here, for example with DisplayControl.Initialize(...).

        Application application = new Application();

        // Replace these example pin numbers with supported GPIOs; the provider enables pull-ups for active-low buttons.
        GPIOButtonInputProvider inputProvider = new GPIOButtonInputProvider();
        inputProvider.AddButton(12, Button.VK_LEFT);
        inputProvider.AddButton(13, Button.VK_SELECT);
        inputProvider.AddButton(14, Button.VK_RIGHT);

        ThreeActionWindow window = new ThreeActionWindow();
        application.Run(window);
    }
}

// Minimal input provider: GPIO pin-change interrupts are translated into button reports.
public sealed class GPIOButtonInputProvider
{
    private readonly GpioController gpio = new GpioController();
    private readonly Dispatcher dispatcher;
    private readonly InputProviderSite site;
    private readonly ButtonDevice buttonDevice;

    public GPIOButtonInputProvider()
    {
        dispatcher = Dispatcher.CurrentDispatcher;
        InputManager inputManager = InputManager.CurrentInputManager;
        site = inputManager.RegisterInputProvider(this);
        buttonDevice = inputManager.ButtonDevice;
    }

    public void AddButton(int pinNumber, Button button)
    {
        GpioPin pin = gpio.OpenPin(pinNumber);
        pin.SetPinMode(PinMode.InputPullUp);
        pin.DebounceTimeout = TimeSpan.FromMilliseconds(50);
        pin.ValueChanged += delegate (object sender, PinValueChangedEventArgs e)
        {
            // With a pull-up, pressing the button drives the pin low (falling edge).
            RawButtonActions action = e.ChangeType == PinEventTypes.Falling ? RawButtonActions.ButtonDown : RawButtonActions.ButtonUp;
            RawButtonInputReport report = new RawButtonInputReport(null, DateTime.UtcNow, button, action);

            // GPIO callbacks may run off-thread; report input on the UI dispatcher.
            dispatcher.BeginInvoke(delegate (object state) { site.ReportInput(buttonDevice, report); return null; }, null);
        };
    }
}

public sealed class ThreeActionWindow : Window
{
    public ThreeActionWindow()
    {
        Width = DisplayControl.ScreenWidth;
        Height = DisplayControl.ScreenHeight;
        Visibility = Visibility.Visible;
        Buttons.Focus(this);

        StackPanel panel = new StackPanel(Orientation.Vertical);

        Border first = CreateTouchTarget("Action 1");
        first.TouchDown += First_TouchDown;
        panel.Children.Add(first);

        Border second = CreateTouchTarget("Action 2");
        second.TouchDown += Second_TouchDown;
        panel.Children.Add(second);

        Border third = CreateTouchTarget("Action 3");
        third.TouchDown += Third_TouchDown;
        panel.Children.Add(third);

        Child = panel;
    }

    private Border CreateTouchTarget(string label)
    {
        Border target = new Border();
        target.Width = 200;
        target.Height = 60;
        target.SetMargin(4);
        target.Child = new Text(label);
        return target;
    }

    private void First_TouchDown(object sender, TouchEventArgs e)
    {
        PerformAction(1);
        e.Handled = true;
    }

    private void Second_TouchDown(object sender, TouchEventArgs e)
    {
        PerformAction(2);
        e.Handled = true;
    }

    private void Third_TouchDown(object sender, TouchEventArgs e)
    {
        PerformAction(3);
        e.Handled = true;
    }

    protected override void OnButtonDown(ButtonEventArgs e)
    {
        switch (e.Button)
        {
            case Button.VK_LEFT:
                PerformAction(1);
                e.Handled = true;
                break;
            case Button.VK_SELECT:
                PerformAction(2);
                e.Handled = true;
                break;
            case Button.VK_RIGHT:
                PerformAction(3);
                e.Handled = true;
                break;
        }
    }

    private void PerformAction(int action)
    {
        // Replace this with the action or state update for the selected item.
    }
}
```

## Define and raise a custom routed event

Use a `RoutedEvent` and `RoutedEventArgs` when the event should travel through the visual tree. Choose the routing strategy to match the desired direction, then call `RaiseEvent` on the source element:

```csharp
using nanoFramework.Presentation.Controls;
using nanoFramework.UI;

public sealed class StatusControl : Control
{
    public static readonly RoutedEvent StatusChangedEvent = new RoutedEvent("StatusChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler));

    public void NotifyStatusChanged()
    {
        RaiseEvent(new RoutedEventArgs(StatusChangedEvent));
    }
}
```

An element can observe a bubbling event by registering a handler with `AddHandler`. The registering element must be on the source element's ancestor route. For example, a parent control can attach the handler in its constructor after adding the source control to its visual tree:

```csharp
public sealed class StatusPanel : StackPanel
{
    public StatusPanel()
    {
        StatusControl statusControl = new StatusControl();
        Children.Add(statusControl);

        AddHandler(StatusControl.StatusChangedEvent, OnStatusChanged, false);
    }

    private void OnStatusChanged(object sender, RoutedEventArgs e)
    {
        // sender is the element whose handler is being invoked on this route.
        // OriginalSource is the element that raised the event.
        StatusControl source = e.OriginalSource as StatusControl;
        if (source != null)
        {
            // Respond to the status change.
        }
    }
}
```

Register handlers when constructing or initializing the element that owns the subscription, not at class scope. The handler method must be a member of that element's class so it can access the instance state it needs. In the example, `StatusPanel` registers its own instance method, `OnStatusChanged`, and the event source is its child, so the bubble route includes the panel. If the event were `Tunnel`, the ancestor would still be on the route, but it would receive the event before the source. `Direct` events do not travel to ancestors.

The `false` argument means this handler is skipped if an earlier handler has already set `e.Handled = true`. Pass `true` if the observer must receive the event even when already handled. `AddHandler` takes a `RoutedEventHandler`; keep that delegate type consistent with the event's declared handler type when defining custom events.

Give every `RoutedEvent` a distinct name. In this implementation, `RoutedEvent` names are not automatically registered or checked for uniqueness, so avoid reusing a name for a different event.

`RaiseEvent` sets `Source` to the element that raises the event and stores that element as `OriginalSource`. While handlers run, `sender` identifies the current route element, whereas `e.OriginalSource` identifies the original raising element. The current implementation does not retarget `Source` at each ancestor; after routing, it restores `Source` to `OriginalSource`.

`UIElement.AddHandler` has no corresponding public `RemoveHandler` method in this implementation. Register once for the lifetime of the observing element; avoid repeatedly adding the same handler during updates, since duplicate registrations cause duplicate calls and cannot be removed through this API.
