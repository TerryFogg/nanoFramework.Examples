using nanoFramework.Presentation;
using nanoFramework.Presentation.Controls;
using nanoFramework.Presentation.Media;
using nanoFramework.UI;
using nanoFramework.UI.Threading;
using System;
using System.Drawing;
using System.Threading;
using static nanoFramework.Diagnostics.nanoFrameworkDiagnostics;

namespace nanoFramework.Diagnostics
{
    [Diagnostic("Fireworks", 7)]
    public sealed class FireworksPanel : Canvas, IDiagnosticTest
    {
        private const int FireworkCount = 16;
        private const int HeaderHeight = 84;
        private const int GroundMargin = 8;
        private const int DotSpacing = 2;
        private const int FadeOpacity = 14;
        private const int SparkCount = 32;
        private const int SparkLifetime = 32;
        private const int LaunchStaggerFrames = 5;
        private const int MaximumCurveVelocity = 140;
        private const int CurveVelocityScale = 100;
        private static readonly int[] RayX = new int[] { 100, 92, 71, 38, 0, -38, -71, -92, -100, -92, -71, -38, 0, 38, 71, 92 };
        private static readonly int[] RayY = new int[] { 0, 38, 71, 92, 100, 92, 71, 38, 0, -38, -71, -92, -100, -92, -71, -38 };
        private static readonly Color[] SparkColors = new Color[] { Color.White, Color.Yellow, Color.Orange, Color.Red, Color.Cyan, Color.Magenta, Color.LightBlue, Color.Lime };

        private enum FireworkPhase
        {
            Rising,
            Exploding
        }

        private sealed class Spark
        {
            public int X;
            public int Y;
            public int VelocityX;
            public int VelocityY;
            public int Age;
            public Color Color;
        }

        private sealed class Firework
        {
            public int X;
            public int Y;
            public int TargetY;
            public int LaunchDelay;
            public int CurveVelocity;
            public int CurveAcceleration;
            public int TrailCount;
            public int TrailAge;
            public int[] TrailX;
            public int[] TrailY;
            public int[] TrailAges;
            public Spark[] Sparks;
            public Color Color;
            public FireworkPhase Phase;
        }

        private readonly int _screenLeft;
        private readonly int _panelWidth;
        private readonly int _panelHeight;
        private readonly int _groundY;
        private readonly Bitmap _frameBitmap;
        private readonly Random _random = new Random();
        private readonly Firework[] _fireworks = new Firework[FireworkCount];
        private Timer _frameTimer;
        private bool _frameQueued;
        private bool _isAnimating;

        public FireworksPanel(int screenLeft, int panelWidth, int panelHeight)
        {
            _screenLeft = screenLeft;
            _panelWidth = panelWidth;
            _panelHeight = panelHeight;
            _groundY = panelHeight - GroundMargin;
            Width = panelWidth;
            Height = panelHeight;
            _frameBitmap = new Bitmap(panelWidth, panelHeight);
            _frameBitmap.FillRectangle(0, 0, panelWidth, panelHeight, Color.Black, Bitmap.OpacityOpaque);
            Visibility = Visibility.Collapsed;
        }

        public void Start()
        {
            if (_isAnimating)
            {
                return;
            }

            _frameBitmap.FillRectangle(0, 0, _panelWidth, _panelHeight, Color.Black, Bitmap.OpacityOpaque);
            DiagnosticSample.DrawHeader(_frameBitmap, 0, _panelWidth, "9 - FIREWORKS", "Rising rockets", "Bursts at 50-90% height");
            _frameBitmap.Flush(0, 0, _panelWidth, HeaderHeight, _screenLeft, 0);

            for (int index = 0; index < _fireworks.Length; index++)
            {
                _fireworks[index] = CreateFirework(index * LaunchStaggerFrames);
            }

            _isAnimating = true;
            Visibility = Visibility.Visible;
            _frameTimer = new Timer(OnFrameTimer, null, 0, 50);
        }

        public void Stop()
        {
            _isAnimating = false;
            if (_frameTimer != null)
            {
                _frameTimer.Dispose();
                _frameTimer = null;
            }

            _frameQueued = false;
            Visibility = Visibility.Collapsed;
        }

        protected override void MeasureOverride(int availableWidth, int availableHeight, out int desiredWidth, out int desiredHeight)
        {
            desiredWidth = _panelWidth;
            desiredHeight = _panelHeight;
        }

        protected override void ArrangeOverride(int arrangeWidth, int arrangeHeight)
        {
        }

        private Firework CreateFirework(int launchDelay)
        {
            int launchMargin = _panelWidth > 20 ? 10 : 0;
            int launchWidth = _panelWidth - launchMargin * 2;
            int launchX = launchWidth > 0 ? launchMargin + _random.Next(launchWidth) : _panelWidth / 2;
            int heightRange = _groundY - HeaderHeight;
            int minimumRise = heightRange * 30 / 100;
            int maximumRise = heightRange * 90 / 100;
            int rise = minimumRise + _random.Next(maximumRise - minimumRise + 1);
            int trailCapacity = heightRange / 5 + 2;

            return new Firework
            {
                X = launchX,
                Y = _groundY,
                TargetY = _groundY - rise,
                LaunchDelay = launchDelay,
                CurveVelocity = _random.Next(161) - 80,
                CurveAcceleration = _random.Next(17) - 8,
                TrailX = new int[trailCapacity],
                TrailY = new int[trailCapacity],
                TrailAges = new int[trailCapacity],
                Sparks = new Spark[SparkCount],
                Color = Color.FromArgb(_random.Next(128) + 128, _random.Next(128) + 128, _random.Next(128) + 128),
                Phase = FireworkPhase.Rising
            };
        }

        private void OnFrameTimer(object state)
        {
            if (_isAnimating && !_frameQueued)
            {
                _frameQueued = true;
                Dispatcher.BeginInvoke(new DispatcherOperationCallback(RenderFrameOnDispatcher), null);
            }
        }

        private object RenderFrameOnDispatcher(object state)
        {
            _frameQueued = false;
            if (!_isAnimating)
            {
                return null;
            }

            _frameBitmap.FillRectangle(0, HeaderHeight, _panelWidth, _panelHeight - HeaderHeight, Color.Black, FadeOpacity);
            for (int index = 0; index < _fireworks.Length; index++)
            {
                UpdateAndDrawFirework(_fireworks[index]);
            }

            _frameBitmap.Flush(0, HeaderHeight, _panelWidth, _panelHeight - HeaderHeight, _screenLeft, HeaderHeight);
            return null;
        }

        private void UpdateAndDrawFirework(Firework firework)
        {
            if (firework.LaunchDelay > 0)
            {
                firework.LaunchDelay--;
                return;
            }

            DrawDottedTrail(firework);

            if (firework.Phase == FireworkPhase.Rising)
            {
                UpdateRocket(firework);
                return;
            }

            UpdateAndDrawSparks(firework);
            firework.TrailAge++;
            if (firework.TrailAge > SparkLifetime && !HasLiveSparks(firework))
            {
                ReplaceFirework(firework);
            }
        }

        private void UpdateRocket(Firework firework)
        {
            int minimumX = _panelWidth > 20 ? 10 : 0;
            int maximumX = _panelWidth - minimumX - 1;
            firework.CurveVelocity += firework.CurveAcceleration;
            if (firework.CurveVelocity > MaximumCurveVelocity)
            {
                firework.CurveVelocity = MaximumCurveVelocity;
            }
            else if (firework.CurveVelocity < -MaximumCurveVelocity)
            {
                firework.CurveVelocity = -MaximumCurveVelocity;
            }

            firework.X += firework.CurveVelocity / CurveVelocityScale;
            if (firework.X < minimumX)
            {
                firework.X = minimumX;
                firework.CurveVelocity = -firework.CurveVelocity;
            }
            else if (firework.X > maximumX)
            {
                firework.X = maximumX;
                firework.CurveVelocity = -firework.CurveVelocity;
            }

            firework.Y -= 9;
            if (firework.Y <= firework.TargetY)
            {
                firework.Y = firework.TargetY;
                firework.Phase = FireworkPhase.Exploding;
                CreateSparks(firework);
            }
        }

        private void DrawDottedTrail(Firework firework)
        {
            if (firework.Phase == FireworkPhase.Rising)
            {
                int lastPoint = firework.TrailCount - 1;
                if (lastPoint < 0 || firework.TrailX[lastPoint] != firework.X || firework.TrailY[lastPoint] != firework.Y)
                {
                    if (firework.TrailCount < firework.TrailX.Length)
                    {
                        firework.TrailX[firework.TrailCount] = firework.X;
                        firework.TrailY[firework.TrailCount] = firework.Y;
                        firework.TrailAges[firework.TrailCount] = 0;
                        firework.TrailCount++;
                    }
                }
            }

            for (int point = 0; point < firework.TrailCount; point++)
            {
                int age = firework.TrailAges[point];
                if (age <= SparkLifetime)
                {
                    int alpha = 255 - age * 255 / SparkLifetime;
                    Color trailColor = Color.FromArgb(alpha, firework.Color.R, firework.Color.G, firework.Color.B);
                    if (point % DotSpacing == 0)
                    {
                        _frameBitmap.DrawLine(trailColor, 1, firework.TrailX[point], firework.TrailY[point], firework.TrailX[point], firework.TrailY[point]);
                    }

                    firework.TrailAges[point]++;
                }
            }

            if (firework.Phase == FireworkPhase.Rising)
            {
                _frameBitmap.DrawLine(Color.White, 3, firework.X, firework.Y, firework.X, firework.Y);
            }
        }

        private void CreateSparks(Firework firework)
        {
            for (int index = 0; index < firework.Sparks.Length; index++)
            {
                int ray = index % RayX.Length;
                int speed = 3 + _random.Next(6);
                int directionOffset = _random.Next(9) - 4;
                int spreadRay = (ray + directionOffset + RayX.Length) % RayX.Length;
                firework.Sparks[index] = new Spark
                {
                    X = firework.X * CurveVelocityScale,
                    Y = firework.Y * CurveVelocityScale,
                    VelocityX = RayX[spreadRay] * speed,
                    VelocityY = RayY[spreadRay] * speed,
                    Age = 0,
                    Color = SparkColors[_random.Next(SparkColors.Length)]
                };
            }
        }

        private void UpdateAndDrawSparks(Firework firework)
        {
            for (int index = 0; index < firework.Sparks.Length; index++)
            {
                Spark spark = firework.Sparks[index];
                if (spark == null || spark.Age >= SparkLifetime)
                {
                    continue;
                }

                spark.X += spark.VelocityX;
                spark.Y += spark.VelocityY;
                spark.VelocityY += 35;
                spark.Age++;

                int x = spark.X / CurveVelocityScale;
                int y = spark.Y / CurveVelocityScale;
                if (x >= 0 && x < _panelWidth && y >= HeaderHeight && y < _groundY)
                {
                    int alpha = (SparkLifetime - spark.Age) * 255 / SparkLifetime;
                    Color sparkColor = Color.FromArgb(alpha, spark.Color.R, spark.Color.G, spark.Color.B);
                    _frameBitmap.DrawLine(sparkColor, 2, x, y, x, y);
                }
            }
        }

        private static bool HasLiveSparks(Firework firework)
        {
            for (int index = 0; index < firework.Sparks.Length; index++)
            {
                if (firework.Sparks[index] != null && firework.Sparks[index].Age < SparkLifetime)
                {
                    return true;
                }
            }

            return false;
        }

        private void ReplaceFirework(Firework firework)
        {
            Firework replacement = CreateFirework(_random.Next(LaunchStaggerFrames + 1));
            firework.X = replacement.X;
            firework.Y = replacement.Y;
            firework.TargetY = replacement.TargetY;
            firework.LaunchDelay = replacement.LaunchDelay;
            firework.CurveVelocity = replacement.CurveVelocity;
            firework.CurveAcceleration = replacement.CurveAcceleration;
            firework.TrailCount = replacement.TrailCount;
            firework.TrailAge = replacement.TrailAge;
            firework.TrailX = replacement.TrailX;
            firework.TrailY = replacement.TrailY;
            firework.TrailAges = replacement.TrailAges;
            firework.Sparks = replacement.Sparks;
            firework.Color = replacement.Color;
            firework.Phase = replacement.Phase;
        }

    }
}
