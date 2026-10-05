using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace nanoFramework.Runtime.Events;

/// <summary>
/// Provides a dispatcher for handling events.
/// </summary>
public class EventSink : NativeEventDispatcher
{
	private class EventInfo
	{
		public IEventListener EventListener;

		public IEventListener EventFilter;

		public IEventProcessor EventProcessor;

		public EventCategory Category;

		public EventInfo()
		{
			EventListener = null;
			EventFilter = null;
		}
	}

	private static EventSink s_eventSink;

	private static ArrayList s_eventInfoTable;

	static EventSink()
	{
		s_eventSink = null;
		s_eventInfoTable = null;
		s_eventSink = new EventSink();
		s_eventSink.OnInterrupt += s_eventSink.EventDispatchCallback;
	}

	private EventSink()
		: base("EventSink", 0uL)
	{
	}

	private void ProcessEvent(EventInfo eventInfo, BaseEvent ev)
	{
		if (eventInfo != null && (eventInfo.EventFilter == null || eventInfo.EventFilter.OnEvent(ev)) && eventInfo.EventListener != null)
		{
			eventInfo.EventListener.OnEvent(ev);
		}
	}

	private void EventDispatchCallback(uint data1, uint data2, DateTime time)
	{
		EventInfo eventInfo = null;
		BaseEvent ev = null;
		GetEvent(data1, data2, time, ref eventInfo, ref ev);
		ProcessEvent(eventInfo, ev);
	}

	/// <summary>
	/// Adds a listener for particular types of events.
	/// </summary>
	/// <param name="eventCategory">Selects the event category.</param>
	/// <param name="eventListener">Specifies the event listener.</param>
	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void AddEventListener(EventCategory eventCategory, IEventListener eventListener)
	{
		EventInfo eventInfo = GetEventInfo(eventCategory);
		eventInfo.EventListener = eventListener;
		eventListener.InitializeForEventSource();
	}

	/// <summary>
	/// Adds an event filter to the dispatcher.
	/// </summary>
	/// <param name="eventCategory">Selects the event category.</param>
	/// <param name="eventFilter">Specifies the event filter.</param>
	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void AddEventFilter(EventCategory eventCategory, IEventListener eventFilter)
	{
		EventInfo eventInfo = GetEventInfo(eventCategory);
		eventInfo.EventFilter = eventFilter;
		eventFilter.InitializeForEventSource();
	}

	/// <summary>
	/// Adds an event processing routine.
	/// </summary>
	/// <param name="eventCategory">Selects the event category.</param>
	/// <param name="eventProcessor">Specifies the event processor.</param>
	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void AddEventProcessor(EventCategory eventCategory, IEventProcessor eventProcessor)
	{
		EventInfo eventInfo = GetEventInfo(eventCategory);
		eventInfo.EventProcessor = eventProcessor;
	}

	/// <summary>
	/// Removes an event listener.
	/// </summary>
	/// <param name="eventCategory">Selects an event category.</param>
	/// <param name="eventListener">Specifies the event listener to be removed.</param>
	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void RemoveEventListener(EventCategory eventCategory, IEventListener eventListener)
	{
		EventInfo eventInfo = GetEventInfo(eventCategory);
		if (eventInfo.EventListener == eventListener)
		{
			eventInfo.EventListener = null;
		}
	}

	/// <summary>
	/// Removes an event filter.
	/// </summary>
	/// <param name="eventCategory">Selects an event category.</param>
	/// <param name="eventFilter">Specifies the event filter to be removed.</param>
	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void RemoveEventFilter(EventCategory eventCategory, IEventListener eventFilter)
	{
		EventInfo eventInfo = GetEventInfo(eventCategory);
		if (eventInfo.EventFilter == eventFilter)
		{
			eventInfo.EventFilter = null;
		}
	}

	/// <summary>
	/// Removes an event processor.
	/// </summary>
	/// <param name="eventCategory">Selects an event category.</param>
	/// <param name="eventProcessor">Specifies the event processor to be removed.</param>
	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void RemoveEventProcessor(EventCategory eventCategory, IEventProcessor eventProcessor)
	{
		EventInfo eventInfo = GetEventInfo(eventCategory);
		if (eventInfo.EventProcessor == eventProcessor)
		{
			eventInfo.EventProcessor = null;
		}
	}

	/// <summary>
	/// Processes event information.
	/// </summary>
	/// <param name="category">The event category.</param>
	/// <param name="subCategory">The event subcategory.</param>
	/// <param name="data1">Data related to the event.</param>
	/// <param name="data2">Data related to the event.</param>
	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void PostManagedEvent(byte category, byte subCategory, ushort data1, uint data2)
	{
		if (s_eventSink != null)
		{
			uint d = (uint)((data1 << 16) | (category << 8) | subCategory);
			DateTime time = DateTime.UtcNow;
			s_eventSink.EventDispatchCallback(d, data2, time);
		}
	}

	private static EventInfo GetEventInfo(EventCategory category)
	{
		if (s_eventInfoTable == null)
		{
			s_eventInfoTable = new ArrayList();
		}
		EventInfo myEvent = FindEvent(category);
		if (myEvent != null)
		{
			return myEvent;
		}
		EventInfo eventInfo = new EventInfo
		{
			Category = category
		};
		s_eventInfoTable.Add(eventInfo);
		return eventInfo;
	}

	private static void GetEvent(uint data1, uint data2, DateTime time, ref EventInfo eventInfo, ref BaseEvent ev)
	{
		byte category = (byte)((data1 >> 8) & 0xFF);
		eventInfo = GetEventInfo((EventCategory)category);
		if (eventInfo.EventProcessor != null)
		{
			ev = eventInfo.EventProcessor.ProcessEvent(data1, data2, time);
			ev.Message = (byte)(data1 & 0xFF);
			return;
		}
		GenericEvent genericEvent = new GenericEvent
		{
			Y = (int)(data2 & 0xFFFF),
			X = (int)((data2 >> 16) & 0xFFFF),
			Time = time,
			Message = (byte)(data1 & 0xFF),
			Category = category,
			Data = ((data1 >> 16) & 0xFFFF)
		};
		ev = genericEvent;
	}

	private static EventInfo FindEvent(EventCategory category)
	{
		for (int i = 0; i < s_eventInfoTable.Count; i++)
		{
			if (((EventInfo)s_eventInfoTable[i]).Category == category)
			{
				return (EventInfo)s_eventInfoTable[i];
			}
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private extern void EventConfig();
}
