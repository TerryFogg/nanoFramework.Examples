using System;
using System.Collections;
using System.Threading;

using nanoFramework.UI.Threading;

namespace nanoFramework.Visualisations
{
    /// <summary>
    /// Coordinates frame updates for multiple RawPanel instances
    /// using a single timer and dispatcher.
    /// </summary>
    public sealed class RawFrameScheduler : IDisposable
    {
        private sealed class FrameRegistration
        {
            public RawPanel Panel;
            public int IntervalMs;
            public int ElapsedMs;
        }

        private readonly Dispatcher _dispatcher;
        private readonly int _baseIntervalMs;

        private readonly ArrayList _registrations =
            new ArrayList();

        private readonly object _sync = new object();

        private Timer _timer;

        private bool _running;
        private bool _frameQueued;
        private bool _disposed;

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
        // Registration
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

                // A previously queued dispatcher operation
                // will check _running before processing.
            }
        }

        // ------------------------------------------------------------
        // Timer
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

                    for (int i = 0;
                        i < _registrations.Count;
                        i++)
                    {
                        FrameRegistration registration =
                            (FrameRegistration)_registrations[i];

                        registration.ElapsedMs += _baseIntervalMs;

                        if (registration.ElapsedMs < registration.IntervalMs)
                        {
                            continue;
                        }

                        // Preserve fractional scheduling progress.
                        registration.ElapsedMs -= registration.IntervalMs;

                        // Process one frame only.
                        // Do not attempt to catch up by drawing multiple frames.
                        registration.Panel.ProcessFrame();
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
                _disposed = true;
            }
        }
    }
}
