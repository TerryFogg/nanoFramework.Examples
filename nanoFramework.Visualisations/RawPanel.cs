using System;
using System.Drawing;

using nanoFramework.Presentation;
using nanoFramework.UI;

namespace nanoFramework.Visualisations
{
    /// <summary>
    /// Provides a raw bitmap drawing surface with
    /// automatic background restoration, dirty-region
    /// tracking and display flushing.
    /// </summary>
    public abstract class RawPanel : UIElement, IDisposable
    {
        private Bitmap _drawingBitmap;
        private Bitmap _backgroundBitmap;

        private RawDrawingContext _drawingContext;
        private RawDrawingContext _backgroundContext;

        private readonly int _screenX;
        private readonly int _screenY;
        private readonly int _panelWidth;
        private readonly int _panelHeight;

        private bool _backgroundValid;
        private bool _disposed;

        private bool _hasDirtyRegion;
        private int _dirtyLeft;
        private int _dirtyTop;
        private int _dirtyRight;
        private int _dirtyBottom;

        // ------------------------------------------------------------
        // Construction
        // ------------------------------------------------------------

        /// <summary>
        /// Creates a raw panel without background caching.
        /// </summary>
        protected RawPanel(
            int screenX,
            int screenY,
            int width,
            int height)
            : this(screenX, screenY, width, height, false)
        {
        }

        /// <summary>
        /// Creates a raw panel with optional background caching.
        /// </summary>
        protected RawPanel(
            int screenX,
            int screenY,
            int width,
            int height,
            bool cacheBackground)
        {
            if (width <= 0 || height <= 0)
            {
                throw new ArgumentOutOfRangeException();
            }

            _screenX = screenX;
            _screenY = screenY;
            _panelWidth = width;
            _panelHeight = height;

            Width = width;
            Height = height;

            // Create the primary drawing bitmap.
            _drawingBitmap = new Bitmap(width, height);

            // Create its drawing context.
            _drawingContext = new RawDrawingContext(
                this,
                _drawingBitmap,
                true);

            // Background caching is optional.
            if (cacheBackground)
            {
                _backgroundBitmap = new Bitmap(width, height);

                _backgroundContext = new RawDrawingContext(
                    this,
                    _backgroundBitmap,
                    false);
            }
        }

        // ------------------------------------------------------------
        // Properties
        // ------------------------------------------------------------

        public int PanelWidth
        {
            get
            {
                return _panelWidth;
            }
        }

        public int PanelHeight
        {
            get
            {
                return _panelHeight;
            }
        }

        public bool HasBackground
        {
            get
            {
                return _backgroundBitmap != null;
            }
        }

        public bool HasDirtyRegion
        {
            get
            {
                return _hasDirtyRegion;
            }
        }

        // ------------------------------------------------------------
        // Frame scheduling
        // ------------------------------------------------------------

        /// <summary>
        /// Called by the frame scheduler when this panel is due
        /// for an animation update.
        /// </summary>
        protected virtual void OnFrame()
        {
        }

        /// <summary>
        /// Entry point used by RawFrameScheduler.
        /// </summary>
        public void ProcessFrame()
        {
            VerifyAccess();
            CheckDisposed();

            OnFrame();
        }

        // ------------------------------------------------------------
        // Drawing methods
        // ------------------------------------------------------------

        /// <summary>
        /// Draws the foreground into the supplied context.
        /// </summary>
        protected abstract void DrawFrame(
            RawDrawingContext rawDC);

        /// <summary>
        /// Draws the foreground for a selected region.
        ///
        /// The default implementation redraws the complete
        /// foreground. Derived classes should override this
        /// method for efficient partial rendering.
        /// </summary>
        protected virtual void DrawFrame(
            RawDrawingContext rawDC,
            int x,
            int y,
            int width,
            int height)
        {
            DrawFrame(rawDC);
        }

        /// <summary>
        /// Draws the static background.
        /// </summary>
        protected virtual void DrawBackground(
            RawDrawingContext rawDC)
        {
            rawDC.Clear(Color.Black);
        }

        // ------------------------------------------------------------
        // Refresh
        // ------------------------------------------------------------

        /// <summary>
        /// Redraws and flushes the complete panel.
        /// </summary>
        public void Refresh()
        {
            VerifyAccess();
            CheckDisposed();

            if (_backgroundBitmap != null)
            {
                EnsureBackground();

                RestoreBackgroundInternal(
                    0,
                    0,
                    _panelWidth,
                    _panelHeight);
            }
            else
            {
                DrawBackground(_drawingContext);
            }

            DrawFrame(_drawingContext);

            // A full redraw always requires a full flush.
            InvalidateRegion(
                0,
                0,
                _panelWidth,
                _panelHeight);

            FlushChanges();
        }

        /// <summary>
        /// Redraws and flushes a selected region.
        /// </summary>
        public void Refresh(
            int x,
            int y,
            int width,
            int height)
        {
            VerifyAccess();
            CheckDisposed();

            if (!ClipRegion(
                ref x,
                ref y,
                ref width,
                ref height))
            {
                return;
            }

            // Without a cached background, a full
            // redraw is required.
            if (_backgroundBitmap == null)
            {
                Refresh();
                return;
            }

            EnsureBackground();

            // Restore the original background pixels.
            RestoreBackgroundInternal(
                x,
                y,
                width,
                height);

            // Allow the derived control to redraw
            // its foreground.
            DrawFrame(
                _drawingContext,
                x,
                y,
                width,
                height);

            InvalidateRegion(x, y, width, height);

            FlushChanges();
        }

        /// <summary>
        /// Compatibility method for existing tests.
        /// </summary>
        public void Update()
        {
            Refresh();
        }

        // ------------------------------------------------------------
        // Background management
        // ------------------------------------------------------------

        private void EnsureBackground()
        {
            if (_backgroundBitmap == null)
            {
                return;
            }

            if (_backgroundValid)
            {
                return;
            }

            DrawBackground(_backgroundContext);

            _backgroundValid = true;
        }

        /// <summary>
        /// Marks the cached background for rebuilding.
        /// </summary>
        protected void InvalidateBackground()
        {
            VerifyAccess();
            CheckDisposed();

            _backgroundValid = false;
        }

        /// <summary>
        /// Restores the complete cached background.
        /// </summary>
        protected void RestoreBackground()
        {
            RestoreBackground(
                0,
                0,
                _panelWidth,
                _panelHeight);
        }

        /// <summary>
        /// Restores a selected background region.
        /// </summary>
        protected void RestoreBackground(
            int x,
            int y,
            int width,
            int height)
        {
            VerifyAccess();
            CheckDisposed();

            if (_backgroundBitmap == null)
            {
                return;
            }

            if (!ClipRegion(
                ref x,
                ref y,
                ref width,
                ref height))
            {
                return;
            }

            EnsureBackground();

            RestoreBackgroundInternal(
                x,
                y,
                width,
                height);

            InvalidateRegion(x, y, width, height);
        }

        private void RestoreBackgroundInternal(
            int x,
            int y,
            int width,
            int height)
        {
            _drawingBitmap.DrawImage(
                x,
                y,
                _backgroundBitmap,
                x,
                y,
                width,
                height,
                Bitmap.OpacityOpaque);
        }

        // ------------------------------------------------------------
        // Clearing
        // ------------------------------------------------------------

        /// <summary>
        /// Clears the primary drawing surface.
        /// </summary>
        public void Clear(Color color)
        {
            VerifyAccess();
            CheckDisposed();

            _drawingContext.Clear(color);
        }

        // ------------------------------------------------------------
        // Dirty-region tracking
        // ------------------------------------------------------------

        /// <summary>
        /// Called by RawDrawingContext when pixels change.
        /// </summary>
        internal void MarkDirty(
            int x,
            int y,
            int width,
            int height)
        {
            InvalidateRegion(x, y, width, height);
        }

        /// <summary>
        /// Adds a changed rectangle to the pending
        /// dirty region.
        /// </summary>
        protected void InvalidateRegion(
            int x,
            int y,
            int width,
            int height)
        {
            VerifyAccess();
            CheckDisposed();

            if (!ClipRegion(
                ref x,
                ref y,
                ref width,
                ref height))
            {
                return;
            }

            int right = x + width;
            int bottom = y + height;

            if (!_hasDirtyRegion)
            {
                _dirtyLeft = x;
                _dirtyTop = y;
                _dirtyRight = right;
                _dirtyBottom = bottom;

                _hasDirtyRegion = true;
                return;
            }

            if (x < _dirtyLeft)
            {
                _dirtyLeft = x;
            }

            if (y < _dirtyTop)
            {
                _dirtyTop = y;
            }

            if (right > _dirtyRight)
            {
                _dirtyRight = right;
            }

            if (bottom > _dirtyBottom)
            {
                _dirtyBottom = bottom;
            }
        }

        /// <summary>
        /// Clears the pending dirty-region state.
        /// </summary>
        protected void ClearDirtyRegion()
        {
            VerifyAccess();

            _hasDirtyRegion = false;
        }

        // ------------------------------------------------------------
        // Display flushing
        // ------------------------------------------------------------

        /// <summary>
        /// Flushes the complete drawing bitmap.
        /// </summary>
        public void Flush()
        {
            VerifyAccess();
            CheckDisposed();

            _drawingBitmap.Flush(
                0,
                0,
                _panelWidth,
                _panelHeight,
                _screenX,
                _screenY);

            _hasDirtyRegion = false;
        }

        /// <summary>
        /// Flushes a selected region.
        /// </summary>
        public void Flush(
            int x,
            int y,
            int width,
            int height)
        {
            VerifyAccess();
            CheckDisposed();

            if (x < 0 || y < 0 ||
                width <= 0 || height <= 0 ||
                width > _panelWidth - x ||
                height > _panelHeight - y)
            {
                throw new ArgumentOutOfRangeException();
            }

            _drawingBitmap.Flush(
                x,
                y,
                width,
                height,
                _screenX + x,
                _screenY + y);
        }

        /// <summary>
        /// Flushes the combined dirty region.
        /// </summary>
        public void FlushChanges()
        {
            VerifyAccess();
            CheckDisposed();

            if (!_hasDirtyRegion)
            {
                return;
            }

            int x = _dirtyLeft;
            int y = _dirtyTop;

            int width = _dirtyRight - _dirtyLeft;
            int height = _dirtyBottom - _dirtyTop;

            _drawingBitmap.Flush(
                x,
                y,
                width,
                height,
                _screenX + x,
                _screenY + y);

            _hasDirtyRegion = false;
        }

        // ------------------------------------------------------------
        // Region clipping
        // ------------------------------------------------------------

        private bool ClipRegion(
            ref int x,
            ref int y,
            ref int width,
            ref int height)
        {
            if (width <= 0 || height <= 0)
            {
                return false;
            }

            long left = x;
            long top = y;
            long right = left + width;
            long bottom = top + height;

            if (left < 0)
            {
                left = 0;
            }

            if (top < 0)
            {
                top = 0;
            }

            if (right > _panelWidth)
            {
                right = _panelWidth;
            }

            if (bottom > _panelHeight)
            {
                bottom = _panelHeight;
            }

            if (right <= left || bottom <= top)
            {
                return false;
            }

            x = (int)left;
            y = (int)top;
            width = (int)(right - left);
            height = (int)(bottom - top);

            return true;
        }

        // ------------------------------------------------------------
        // Layout
        // ------------------------------------------------------------

        protected override void MeasureOverride(
            int availableWidth,
            int availableHeight,
            out int desiredWidth,
            out int desiredHeight)
        {
            desiredWidth = _panelWidth;
            desiredHeight = _panelHeight;
        }

        protected override void ArrangeOverride(
            int arrangeWidth,
            int arrangeHeight)
        {
        }

        // ------------------------------------------------------------
        // Resource management
        // ------------------------------------------------------------

        private void CheckDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException("RawPanel");
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            VerifyAccess();

            _disposed = true;

            if (_backgroundBitmap != null)
            {
                _backgroundBitmap.Dispose();
                _backgroundBitmap = null;
            }

            if (_drawingBitmap != null)
            {
                _drawingBitmap.Dispose();
                _drawingBitmap = null;
            }

            _backgroundContext = null;
            _drawingContext = null;

            _hasDirtyRegion = false;
        }
    }
}