using System;
using System.Collections;
using System.Threading;

using nanoFramework.UI.Threading;

namespace nanoFramework.Visualisations
{
    /// <summary>
    /// Coordinates frame updates for multiple RawPanel instances
    /// and scheduled callbacks using one timer and dispatcher.
    ///
    /// Scheduling uses actual elapsed time rather than counting
    /// nominal timer ticks.
    /// </summary>
    public sealed class RawFrameScheduler : IDisposable
    {
        // ------------------------------------------------------------
        // Callback delegate
        // ------------------------------------------------------------

        public delegate void RawFrameCallback();

        // ------------------------------------------------------------
        // Registration records
        // ------------------------------------------------------------

        private sealed class FrameRegistration
        {
            public RawPanel Panel;
            public int IntervalMs;
            public int ElapsedMs;
        }

        private sealed class CallbackRegistration
        {
            public RawFrameCallback Callback;
            public int IntervalMs;
            public int ElapsedMs;
        }

        // ------------------------------------------------------------
        // Fields
        // ------------------------------------------------------------

        private readonly Dispatcher _dispatcher;
        private readonly int _baseIntervalMs;

        private readonly ArrayList _registrations =
            new ArrayList();

        private readonly ArrayList _callbacks =
            new ArrayList();

        private readonly object _sync = new object();

        private Timer _timer;

        private bool _running;
        private bool _frameQueued;
        private bool _disposed;

        private long _lastFrameTicks;

        // ------------------------------------------------------------
        // Construction
        // ------------------------------------------------------------

        public RawFrameScheduler(
            Dispatcher dispatcher,
            int baseIntervalMs)
        {
            if (dispatcher == null)
            {
                throw new ArgumentNullException("dispatcher");
            }

            if (baseIntervalMs <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    "baseIntervalMs");
            }

            _dispatcher = dispatcher;
            _baseIntervalMs = baseIntervalMs;
        }

        // ------------------------------------------------------------
        // RawPanel registration
        // ------------------------------------------------------------

        public void Register(
            RawPanel panel,
            int intervalMs)
        {
            CheckDisposed();

            if (panel == null)
            {
                throw new ArgumentNullException("panel");
            }

            if (intervalMs <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    "intervalMs");
            }

            lock (_sync)
            {
                for (int i = 0; i < _registrations.Count; i++)
                {
                    FrameRegistration existing =
                        (FrameRegistration)_registrations[i];

                    if (existing.Panel == panel)
                    {
                        existing.IntervalMs = intervalMs;
                        existing.ElapsedMs = 0;
                        return;
                    }
                }

                FrameRegistration registration =
                    new FrameRegistration();

                registration.Panel = panel;
                registration.IntervalMs = intervalMs;
                registration.ElapsedMs = 0;

                _registrations.Add(registration);
            }
        }

        public void Unregister(RawPanel panel)
        {
            CheckDisposed();

            lock (_sync)
            {
                for (int i = 0; i < _registrations.Count; i++)
                {
                    FrameRegistration registration =
                        (FrameRegistration)_registrations[i];

                    if (registration.Panel == panel)
                    {
                        _registrations.RemoveAt(i);
                        return;
                    }
                }
            }
        }

        // ------------------------------------------------------------
        // Callback registration
        // ------------------------------------------------------------

        public void Register(
            RawFrameCallback callback,
            int intervalMs)
        {
            CheckDisposed();

            if (callback == null)
            {
                throw new ArgumentNullException("callback");
            }

            if (intervalMs <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    "intervalMs");
            }

            lock (_sync)
            {
                CallbackRegistration registration =
                    new CallbackRegistration();

                registration.Callback = callback;
                registration.IntervalMs = intervalMs;
                registration.ElapsedMs = 0;

                _callbacks.Add(registration);
            }
        }

        // ------------------------------------------------------------
        // Start / Stop
        // ------------------------------------------------------------

        public void Start()
        {
            CheckDisposed();

            lock (_sync)
            {
                if (_running)
                {
                    return;
                }

                // Reset elapsed-time tracking.
                _lastFrameTicks = DateTime.UtcNow.Ticks;

                for (int i = 0; i < _registrations.Count; i++)
                {
                    FrameRegistration registration =
                        (FrameRegistration)_registrations[i];

                    registration.ElapsedMs = 0;
                }

                for (int i = 0; i < _callbacks.Count; i++)
                {
                    CallbackRegistration registration =
                        (CallbackRegistration)_callbacks[i];

                    registration.ElapsedMs = 0;
                }

                _running = true;
                _frameQueued = false;

                _timer = new Timer(
                    OnTimer,
                    null,
                    _baseIntervalMs,
                    _baseIntervalMs);
            }
        }

        public void Stop()
        {
            lock (_sync)
            {
                _running = false;

                if (_timer != null)
                {
                    _timer.Dispose();
                    _timer = null;
                }
            }
        }

        // ------------------------------------------------------------
        // Timer callback
        // ------------------------------------------------------------

        private void OnTimer(object state)
        {
            lock (_sync)
            {
                if (!_running || _frameQueued)
                {
                    return;
                }

                _frameQueued = true;
            }

            try
            {
                _dispatcher.BeginInvoke(
                    new DispatcherOperationCallback(
                        ProcessFrameOnDispatcher),
                    null);
            }
            catch
            {
                lock (_sync)
                {
                    _frameQueued = false;
                }

                throw;
            }
        }

        // ------------------------------------------------------------
        // Dispatcher processing
        // ------------------------------------------------------------

        private object ProcessFrameOnDispatcher(object state)
        {
            try
            {
                lock (_sync)
                {
                    if (!_running)
                    {
                        return null;
                    }

                    // Measure actual elapsed time.
                    long nowTicks = DateTime.UtcNow.Ticks;

                    long elapsedTicks =
                        nowTicks - _lastFrameTicks;

                    _lastFrameTicks = nowTicks;

                    int elapsedMs =
                        (int)(elapsedTicks /
                        TimeSpan.TicksPerMillisecond);

                    // Protect against clock changes.
                    if (elapsedMs < 0)
                    {
                        elapsedMs = 0;
                    }

                    // Limit unusually large time jumps.
                    if (elapsedMs > 1000)
                    {
                        elapsedMs = 1000;
                    }

                    // ------------------------------------------------
                    // Process RawPanels
                    // ------------------------------------------------

                    for (int i = 0;
                        i < _registrations.Count;
                        i++)
                    {
                        FrameRegistration registration =
                            (FrameRegistration)_registrations[i];

                        registration.ElapsedMs += elapsedMs;

                        if (registration.ElapsedMs <
                            registration.IntervalMs)
                        {
                            continue;
                        }

                        // Preserve scheduling progress.
                        registration.ElapsedMs -=
                            registration.IntervalMs;

                        // Prevent missed-frame accumulation.
                        if (registration.ElapsedMs >=
                            registration.IntervalMs)
                        {
                            registration.ElapsedMs =
                                registration.IntervalMs - 1;
                        }

                        // Draw one frame only.
                        registration.Panel.ProcessFrame();
                    }

                    // ------------------------------------------------
                    // Process scheduled callbacks
                    // ------------------------------------------------

                    for (int i = 0;
                        i < _callbacks.Count;
                        i++)
                    {
                        CallbackRegistration registration =
                            (CallbackRegistration)_callbacks[i];

                        registration.ElapsedMs += elapsedMs;

                        if (registration.ElapsedMs <
                            registration.IntervalMs)
                        {
                            continue;
                        }

                        // Preserve scheduling progress.
                        registration.ElapsedMs -=
                            registration.IntervalMs;

                        // Prevent callback accumulation.
                        if (registration.ElapsedMs >=
                            registration.IntervalMs)
                        {
                            registration.ElapsedMs =
                                registration.IntervalMs - 1;
                        }

                        // Execute on the UI dispatcher.
                        registration.Callback();
                    }
                }
            }
            finally
            {
                lock (_sync)
                {
                    _frameQueued = false;
                }
            }

            return null;
        }

        // ------------------------------------------------------------
        // Disposal
        // ------------------------------------------------------------

        private void CheckDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(
                    "RawFrameScheduler");
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            Stop();

            lock (_sync)
            {
                _registrations.Clear();
                _callbacks.Clear();

                _disposed = true;
            }
        }
    }
}