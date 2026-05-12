using System;

namespace ARPlitka.Shared.Geometry.Domain
{
    /// <summary>
    /// A 2D point measured in real-world meters on a local construction plane.
    /// </summary>
    public readonly struct MetricPoint2 : IEquatable<MetricPoint2>
    {
        public MetricPoint2(float x, float y)
        {
            X = x;
            Y = y;
        }

        public float X { get; }

        public float Y { get; }

        public float DistanceTo(MetricPoint2 other)
        {
            var dx = X - other.X;
            var dy = Y - other.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        public bool Equals(MetricPoint2 other)
        {
            return X.Equals(other.X) && Y.Equals(other.Y);
        }

        public override bool Equals(object obj)
        {
            return obj is MetricPoint2 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }
    }
}
