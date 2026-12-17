using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Input;
using nanoFramework.UI.Threading;
using System;

namespace Puzzle
{
    class PuzzleBoard : Canvas
    {
        Pen pen = new Pen(System.Drawing.Color.FromArgb(0, 0, 0), 2);
//        Bitmap[] _blockBitmap = new Bitmap[25];
        Bitmap[] _blockBitmap = new Bitmap[6];
        private DispatcherTimer _animationTimer;

        int blockDimension = 0;
        //int[] _blocks = new int[25];
        int[] _blocks = new int[6];

        /// <summary>
        /// Constructs a PuzzleBoard with the specified settings.
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        public PuzzleBoard(int width, int height, int numberRowTiles, int numberColumnTiles)
        {
            blockDimension = (width > height ? height : width) / 6;

            // Load all of the puzzle images.
            _blockBitmap[0] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r1_c1);
            _blockBitmap[1] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r1_c2);
            _blockBitmap[2] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r1_c3);
            _blockBitmap[3] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r1_c4);
            _blockBitmap[4] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r1_c5);
            _blockBitmap[5] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r2_c1);


            //_blockBitmap[6] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r2_c2);
            //_blockBitmap[7] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r2_c3);
            //_blockBitmap[8] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r2_c4);
            //_blockBitmap[9] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r2_c5);
            //_blockBitmap[10] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r3_c1);
            //_blockBitmap[11] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r3_c2);
            //_blockBitmap[12] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r3_c3);
            //_blockBitmap[13] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r3_c4);
            //_blockBitmap[14] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r3_c5);
            //_blockBitmap[15] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r4_c1);
            //_blockBitmap[16] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r4_c2);
            //_blockBitmap[17] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r4_c3);
            //_blockBitmap[18] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r4_c4);
            //_blockBitmap[19] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r4_c5);
            //_blockBitmap[20] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r5_c1);
            //_blockBitmap[21] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r5_c2);
            //_blockBitmap[22] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r5_c3);
            //_blockBitmap[23] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r5_c4);
            //_blockBitmap[24] = Resource1.GetBitmap(Resource1.BitmapResources.tile_r5_c5);

            // Set up the animation timer.
            _animationTimer = new DispatcherTimer(this.Dispatcher);
            _animationTimer.Interval = new TimeSpan(0, 0, 0, 0, 20);
            _animationTimer.Tick += new EventHandler(AnimationTimer_Tick);

            Reset();
        }

        /// <summary>
        /// Handles the animation timer tick.
        /// </summary>
        int _animationStep = 0;
        void AnimationTimer_Tick(object sender, EventArgs e)
        {
            if (_animationStep >= 10)
            {
                _animationTimer.Stop();
            }
            else
            {
                _animationStep++;
                Invalidate();
            }
        }

        // Offset amounts for animation.  These values can be used to change 
        // the X or Y location.  See below for usage.
        int[] anim1 = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        int[] anim2 = new int[] { -5, 0, 5, 0, -5, 0, 5, 0, -5, 0 };
        int[] anim3 = new int[] { 80, 74, 68, 58, 48, 36, 23, 12, 5, 0 };
        int[] anim4 = new int[] { -80, -74, -68, -58, -48, -36, -23, -12, -5, 0 };
        int[] anim5 = new int[] { 2, 6, 11, 15, 16, 15, 11, 6, 2, 0 };
        int[] anim6 = new int[] { -2, -6, -11, -15, -16, -15, -11, -6, -2, 0 };

        int[] activeAnimX = null;
        int[] activeAnimY = null;
        int _animationTargetBlock = -1;

        /// <summary>
        /// Handles gesture animation.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnTouchGestureChanged(TouchGestureEventArgs e)
        {
            // Find the affected block.
            int x = e.X;
            int y = e.Y;
            int c = x / blockDimension;
            int r = y / blockDimension;
            int b = c + r * 5;

            int nc = c;
            int nr = r;

            int[] altAnimX = null;
            int[] altAnimY = null;

            _animationTargetBlock = b;

            // The gesture event tells us what direction the user gestured.
            // Based on the gesture, use the animation offset arrays to move 
            // the block to the appropriate location.
            switch (e.Gesture)
            {
                case TouchGesture.Left:
                    {
                        nc = nc - 1;

                        activeAnimX = anim3;
                        activeAnimY = anim1;

                        altAnimX = anim6;
                        altAnimY = anim1;

                        break;
                    }
                case TouchGesture.Right:
                    {
                        nc = nc + 1;

                        activeAnimX = anim4;
                        activeAnimY = anim1;

                        altAnimX = anim5;
                        altAnimY = anim1;

                        break;
                    }
                case TouchGesture.Up:
                    {
                        nr = nr - 1;

                        activeAnimX = anim1;
                        activeAnimY = anim3;

                        altAnimX = anim1;
                        altAnimY = anim6;

                        break;
                    }
                case TouchGesture.Down:
                    {
                        nr = nr + 1;

                        activeAnimX = anim1;
                        activeAnimY = anim4;

                        altAnimX = anim1;
                        altAnimY = anim5;

                        break;
                    }
                case TouchGesture.UpLeft:
                    {
                        nc = -1;
                        nr = -1;

                        activeAnimX = anim6;
                        activeAnimY = anim6;

                        break;
                    }
                case TouchGesture.UpRight:
                    {
                        nc = -1;
                        nr = -1;

                        activeAnimX = anim5;
                        activeAnimY = anim6;

                        break;
                    }
                case TouchGesture.DownLeft:
                    {
                        nc = -1;
                        nr = -1;

                        activeAnimX = anim6;
                        activeAnimY = anim5;

                        break;
                    }
                case TouchGesture.DownRight:
                    {
                        nc = -1;
                        nr = -1;

                        activeAnimX = anim5;
                        activeAnimY = anim5;

                        break;
                    }

                default:
                    {
                        nc = -1;
                        nr = -1;

                        activeAnimX = anim2;
                        activeAnimY = anim1;

                        break;
                    }
            }

            // Verify that the target block location is empty.
            if ((nc >= 0) && (nc < 5) && (nr >= 0) && (nr < 5))
            {
                int nb = nc + nr * 5;

                if (_blocks[nb] == 24)
                {
                    /// Target location is empty.
                    _blocks[nb] = _blocks[b];
                    _blocks[b] = 24;

                    _animationTargetBlock = nb;
                }
                else
                {
                    activeAnimX = altAnimX;
                    activeAnimY = altAnimY;
                }
            }
            else if (altAnimX != null)
            {
                activeAnimX = altAnimX;
                activeAnimY = altAnimY;
            }

            if (activeAnimX != null && activeAnimY != null)
            {
                _animationStep = 0;
                _animationTimer.Start();
            }
            base.OnTouchGestureChanged(e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="i"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="dc"></param>
        private void DrawBlock(int i, int x, int y, DrawingContext dc)
        {
            dc.DrawImage(_blockBitmap[i], x, y);
        }

        /// <summary>
        /// Handles the render event.
        /// </summary>
        /// <param name="dc"></param>
        public override void OnRender(DrawingContext dc)
        {
            // Loop through all the blocks except the animated block
            // and draw the associated bitmap.
            int i = 0;
            for (i = 0; i < 5; i++)
            {
                int x = (i % 5) * blockDimension;
                int y = (i / 5) * blockDimension;

                if (_animationTargetBlock != i)
                {
                    DrawBlock(_blocks[i], x, y, dc);
                }
            }

            // Draw the animated block if there is one.
            if (_animationTargetBlock >= 0)
            {
                lock (_blockBitmap)
                {
                    int x = (_animationTargetBlock % 5) * blockDimension;
                    int y = (_animationTargetBlock / 5) * blockDimension;

                    dc.DrawImage(_blockBitmap[24], x, y);

                    if (_animationStep < 25 && activeAnimX != null && activeAnimY != null)
                    {
                        x += activeAnimX[_animationStep];
                        y += activeAnimY[_animationStep];
                    }

                    DrawBlock(_blocks[_animationTargetBlock], x, y, dc);
                }
            }

            // Draw a rectangle box around the puzzle.
            dc.DrawLine(pen, 0, 0, 0, 699);
            dc.DrawLine(pen, 0, 0, 700, 0);
            dc.DrawLine(pen, 0, 699, 700, 699);
            dc.DrawLine(pen, 700, 0, 700, 699);
        }

        /// <summary>
        /// Put all of the blocks in the right place automatically for the 
        /// user.
        /// </summary>
        public void Solve()
        {
            int i = 0;
            for (i = 0; i < 25; i++)
            {
                _blocks[i] = i;
            }
            Invalidate();
        }

        /// <summary>
        /// Put all of the blocks in the starting locations.  This is always 
        /// the same, to make sure it is solvable.
        /// <para>
        /// A challenge for the reader would be to come up with an algorithm 
        /// to randomize the blocks in such a way that the puzzle is still 
        /// solvable.
        /// </para>
        /// </summary>
        public void Reset()
        {
            _blocks[0] = 0;
            _blocks[1] = 1;
            _blocks[2] = 2;
            _blocks[3] = 3;
            _blocks[4] = 4;
            _blocks[5] = 5;
            //_blocks[6] = 6;
            //_blocks[7] = 7;
            //_blocks[8] = 8;
            //_blocks[9] = 9;
            //_blocks[10] =10;
            //_blocks[11] = 11;
            //_blocks[12] = 12;
            //_blocks[13] = 13;
            //_blocks[14] = 14;
            //_blocks[15] = 15;
            //_blocks[16] = 16;
            //_blocks[17] = 17;
            //_blocks[18] = 18;
            //_blocks[19] = 19;
            //_blocks[20] = 20;
            //_blocks[21] = 21;
            //_blocks[22] = 22;
            //_blocks[23] = 23;
            //_blocks[24] = 24;
            Invalidate();
        }

        /// <summary>
        /// Handles the touch up event for the InkCanvas.
        /// </summary>
        /// <param name="e">The touch event arguments.</param>
        protected override void OnTouchUp(TouchEventArgs e)
        {
            Invalidate();
        }
    }
}
