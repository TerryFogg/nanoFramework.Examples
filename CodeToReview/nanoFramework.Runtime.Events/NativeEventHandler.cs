using System;

namespace nanoFramework.Runtime.Events;

/// <summary>
/// A multicast (combinable) delegate that defines the event handler for a native event.
/// </summary>
/// <param name="data1">First parameter (can be the port).</param>
/// <param name="data2">First parameter (can be the port).</param>
/// <param name="time">Time of the event.</param>
public delegate void NativeEventHandler(uint data1, uint data2, DateTime time);
