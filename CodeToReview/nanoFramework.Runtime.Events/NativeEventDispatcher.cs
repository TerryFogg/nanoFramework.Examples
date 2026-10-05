using System;
using System.Runtime.CompilerServices;

namespace nanoFramework.Runtime.Events;

/// <summary>
/// Initializes a new instance of the <see cref="T:nanoFramework.Runtime.Events.NativeEventDispatcher" /> class.
/// </summary>
public class NativeEventDispatcher : IDisposable
{
	/// <summary>
	/// The event handler for this <see cref="T:nanoFramework.Runtime.Events.NativeEventDispatcher" /> object (a multicast combinable delegate).
	/// </summary>
	protected NativeEventHandler threadSpawn;

	/// <summary>
	/// The event handler for this <see cref="T:nanoFramework.Runtime.Events.NativeEventDispatcher" /> object (a multicast combinable delegate).
	/// </summary>
	protected NativeEventHandler callbacks;

	/// <summary>
	/// Set to <code>true</code> if this <see cref="T:nanoFramework.Runtime.Events.NativeEventDispatcher" /> object has been disposed, or <code>false</code> if not.
	/// </summary>
	protected bool disposed;

	private object _NativeEventDispatcher;

	/// <summary>
	/// Adds or removes callback methods for native events.
	/// </summary>
	/// <remarks>Applications can subscribe to this event to be notified when an interrupt event occurs.</remarks>
	public event NativeEventHandler OnInterrupt
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			if (disposed)
			{
				throw new ObjectDisposedException();
			}
			NativeEventHandler callbacksOld = callbacks;
			NativeEventHandler callbacksNew = (NativeEventHandler)Delegate.Combine(callbacksOld, value);
			try
			{
				callbacks = callbacksNew;
				if (callbacksNew != null)
				{
					if (callbacksOld == null)
					{
						EnableInterrupt();
					}
					if (!callbacksNew.Equals(value))
					{
						callbacksNew = MultiCastCase;
					}
				}
				threadSpawn = callbacksNew;
			}
			catch
			{
				callbacks = callbacksOld;
				if (callbacksOld == null)
				{
					DisableInterrupt();
				}
				throw;
			}
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			if (disposed)
			{
				throw new ObjectDisposedException();
			}
			NativeEventHandler callbacksOld = callbacks;
			NativeEventHandler callbacksNew = (NativeEventHandler)Delegate.Remove(callbacksOld, value);
			try
			{
				callbacks = callbacksNew;
				if (callbacksNew == null && callbacksOld != null)
				{
					DisableInterrupt();
				}
			}
			catch
			{
				callbacks = callbacksOld;
				throw;
			}
		}
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="T:nanoFramework.Runtime.Events.NativeEventDispatcher" /> class.
	/// </summary>
	/// <param name="driverName">The name of a registered driver.</param>
	/// <param name="driverData">Driver data to be used when initializing the driver.</param>
	[MethodImpl(MethodImplOptions.InternalCall)]
	public extern NativeEventDispatcher(string driverName, ulong driverData);

	/// <summary>
	/// Enables the interrupt for this <see cref="T:nanoFramework.Runtime.Events.NativeEventDispatcher" /> object.
	/// </summary>
	[MethodImpl(MethodImplOptions.InternalCall)]
	public virtual extern void EnableInterrupt();

	/// <summary>
	/// Disables the interrupt for this <see cref="T:nanoFramework.Runtime.Events.NativeEventDispatcher" /> object.
	/// </summary>
	[MethodImpl(MethodImplOptions.InternalCall)]
	public virtual extern void DisableInterrupt();

	/// <summary>
	/// Releases resources used by this <see cref="T:nanoFramework.Runtime.Events.NativeEventDispatcher" /> object.
	/// </summary>
	/// <param name="disposing"><code>true</code> if in the process of disposing, or <code>false</code> otherwise.</param>
	[MethodImpl(MethodImplOptions.InternalCall)]
	protected virtual extern void Dispose(bool disposing);

	virtual ~NativeEventDispatcher()
	{
		Dispose(disposing: false);
	}

	/// <summary>
	/// Releases resources used by this <see cref="T:nanoFramework.Runtime.Events.NativeEventDispatcher" /> object.
	/// </summary>
	[MethodImpl(MethodImplOptions.Synchronized)]
	public void Dispose()
	{
		if (!disposed)
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
			disposed = true;
		}
	}

	private void MultiCastCase(uint port, uint state, DateTime time)
	{
		callbacks?.Invoke(port, state, time);
	}
}
