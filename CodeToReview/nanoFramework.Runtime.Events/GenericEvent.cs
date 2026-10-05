using System;

namespace nanoFramework.Runtime.Events;

/// <summary>
/// Creates an instance of the <see cref="T:nanoFramework.Runtime.Events.GenericEvent" /> class.
/// </summary>
public class GenericEvent : BaseEvent
{
	/// <summary>
	/// Specifies the event category.
	/// </summary>
	public byte Category;

	/// <summary>
	/// Contains the data associated with the event.
	/// </summary>
	public uint Data;

	/// <summary>
	/// Contains the X location asociated with the event
	/// </summary>
	public int X;

	/// <summary>
	/// Contains the Y location asociated with the event
	/// </summary>
	public int Y;

	/// <summary>
	/// Holds the event's time stamp.
	/// </summary>
	public DateTime Time;
}
