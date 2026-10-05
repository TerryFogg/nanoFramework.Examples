namespace nanoFramework.Runtime.Events;

/// <summary>
/// Provides an event handler that is called when a custom event is posted.
/// </summary>
/// <param name="sender">Specifies the object that sent the custom event. </param>
/// <param name="e">Contains the custom event arguments. </param>
public delegate void CustomEventPostedEventHandler(object sender, CustomEventArgs e);
