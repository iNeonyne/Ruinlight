using System;

namespace Eclipsia.Core
{
    /// <summary>Pure ground-plane vector (x = east, y = north), in world units.
    /// Core/Data never reference UnityEngine so rules stay unit-testable headless.</summary>
    public struct Vec2 : IEquatable<Vec2>
    {
        public float X;
        public float Y;

        public Vec2(float x, float y) { X = x; Y = y; }

        public static Vec2 Zero { get { return new Vec2(0f, 0f); } }
        public float Length { get { return (float)Math.Sqrt(X * X + Y * Y); } }
        public float LengthSquared { get { return X * X + Y * Y; } }

        public Vec2 Normalized
        {
            get
            {
                float len = Length;
                return len > 1e-6f ? new Vec2(X / len, Y / len) : Zero;
            }
        }

        public static Vec2 operator +(Vec2 a, Vec2 b) { return new Vec2(a.X + b.X, a.Y + b.Y); }
        public static Vec2 operator -(Vec2 a, Vec2 b) { return new Vec2(a.X - b.X, a.Y - b.Y); }
        public static Vec2 operator *(Vec2 a, float s) { return new Vec2(a.X * s, a.Y * s); }
        public static Vec2 operator *(float s, Vec2 a) { return a * s; }

        public bool Equals(Vec2 other) { return X == other.X && Y == other.Y; }
        public override bool Equals(object obj) { return obj is Vec2 && Equals((Vec2)obj); }
        public override int GetHashCode() { return X.GetHashCode() * 397 ^ Y.GetHashCode(); }
        public override string ToString() { return "(" + X.ToString("0.00") + ", " + Y.ToString("0.00") + ")"; }
    }

    /// <summary>Axis-aligned ground-plane rectangle. Min corner + size.</summary>
    public struct Rect2
    {
        public float X;
        public float Y;
        public float W;
        public float H;

        public Rect2(float x, float y, float w, float h) { X = x; Y = y; W = w; H = h; }

        public float MaxX { get { return X + W; } }
        public float MaxY { get { return Y + H; } }
        public Vec2 Center { get { return new Vec2(X + W * 0.5f, Y + H * 0.5f); } }

        public bool Contains(Vec2 p)
        {
            return p.X >= X && p.X <= MaxX && p.Y >= Y && p.Y <= MaxY;
        }

        public bool Overlaps(Rect2 o)
        {
            return X < o.MaxX && MaxX > o.X && Y < o.MaxY && MaxY > o.Y;
        }

        public Rect2 Expanded(float dx, float dy)
        {
            return new Rect2(X - dx, Y - dy, W + dx * 2f, H + dy * 2f);
        }
    }
}
