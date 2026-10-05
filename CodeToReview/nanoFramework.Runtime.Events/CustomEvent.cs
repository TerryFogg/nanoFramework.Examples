using System;

namespace nanoFramework.Runtime.Events;

/// <summary>
/// Provides handling for custom native events. 
/// </summary>
public static class CustomEvent
{
	internal class CustomEventInternal : BaseEvent
	{
		public ushort Data1;

		public uint Data2;

		public DateTime Time;
	}

	internal class CustomEventListener : IEventListener, IEventProcessor
	{
		public void InitializeForEventSource()
		{
		}

		public BaseEvent ProcessEvent(uint data1, uint data2, DateTime time)
		{
			return new CustomEventInternal
			{
				Data1 = (ushort)(data1 >> 16),
				Data2 = data2,
				Time = time
			};
		}

		public bool OnEvent(BaseEvent ev)
		{
			if (ev is CustomEventInternal myEvent)
			{
				OnCustomEventFiredCallback(myEvent);
			}
			return true;
		}
	}

	/// <summary>
	/// Event occurs when a custom event is posted.
	/// </summary>
	/// <remarks>
	/// The <see cref="T:nanoFramework.Runtime.Events.CustomEvent" /> class raises <see cref="E:nanoFramework.Runtime.Events.CustomEvent.CustomEventPosted" /> event when a custom event is posted. 
	///
	/// To have a <see cref="T:nanoFramework.Runtime.Events.CustomEvent" /> object call an event-handling method when a <see cref="E:nanoFramework.Runtime.Events.CustomEvent.CustomEventPosted" /> event occurs, 
	/// you must associate the method with a <see cref="T:nanoFramework.Runtime.Events.CustomEventPostedEventHandler" /> delegate, and add this delegate to this event. 
	/// </remarks>
	public static event CustomEventPostedEventHandler CustomEventPosted;

	static CustomEvent()
	{
		CustomEventListener customEventListener = new CustomEventListener();
		EventSink.AddEventProcessor(EventCategory.Custom, customEventListener);
		EventSink.AddEventListener(EventCategory.Custom, customEventListener);
	}

	internal static void OnCustomEventFiredCallback(CustomEventInternal ev)
	{
		CustomEventPosted(null, new CustomEventArgs(ev.Data1, ev.Data2));
	}
}
