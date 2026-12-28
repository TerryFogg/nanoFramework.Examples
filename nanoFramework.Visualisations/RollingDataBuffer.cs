using System;

namespace nanoFramework.Visualisations
{
    /// <summary>
    /// Fixed-capacity circular buffer for graph data points.
    /// Supports resizing while preserving the newest readings.
    /// </summary>
    public class RollingDataBuffer
    {
        private DataPoint[] _points;

        private int _start;
        private int _count;

        /// <summary>
        /// Creates a rolling buffer with the specified capacity.
        /// </summary>
        public RollingDataBuffer(int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException("capacity");
            }

            _points = new DataPoint[capacity];
            _start = 0;
            _count = 0;
        }

        /// <summary>
        /// Maximum number of readings retained.
        /// </summary>
        public int Capacity
        {
            get
            {
                return _points.Length;
            }
        }

        /// <summary>
        /// Number of readings currently stored.
        /// </summary>
        public int Count
        {
            get
            {
                return _count;
            }
        }

        /// <summary>
        /// Adds a new reading.
        /// Overwrites the oldest reading when full.
        /// </summary>
        public void Add(double x, double y)
        {
            Add(new DataPoint(x, y));
        }

        /// <summary>
        /// Adds a new data point.
        /// </summary>
        public void Add(DataPoint point)
        {
            int capacity = _points.Length;

            if (_count < capacity)
            {
                int index = (_start + _count) % capacity;

                _points[index] = point;
                _count++;
            }
            else
            {
                // Replace the oldest reading.
                _points[_start] = point;

                // Advance the oldest position.
                _start++;

                if (_start >= capacity)
                {
                    _start = 0;
                }
            }
        }

        /// <summary>
        /// Gets a point by chronological index.
        /// Index 0 is the oldest retained reading.
        /// </summary>
        public DataPoint GetPoint(int index)
        {
            if (index < 0 || index >= _count)
            {
                throw new ArgumentOutOfRangeException("index");
            }

            int physicalIndex =
                (_start + index) % _points.Length;

            return _points[physicalIndex];
        }

        /// <summary>
        /// Changes the capacity of the buffer.
        /// Preserves the newest readings that fit.
        /// </summary>
        public void Resize(int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException("capacity");
            }

            if (capacity == _points.Length)
            {
                return;
            }

            DataPoint[] newPoints = new DataPoint[capacity];

            int newCount = _count;

            if (newCount > capacity)
            {
                newCount = capacity;
            }

            // Skip the oldest readings if shrinking.
            int firstIndex = _count - newCount;

            // Copy retained readings in chronological order.
            for (int i = 0; i < newCount; i++)
            {
                newPoints[i] = GetPoint(firstIndex + i);
            }

            _points = newPoints;
            _start = 0;
            _count = newCount;
        }

        /// <summary>
        /// Removes all readings without changing capacity.
        /// </summary>
        public void Clear()
        {
            _start = 0;
            _count = 0;
        }
    }
}