namespace ARPlitka.Shared.Geometry.Domain
{
    /// <summary>
    /// A Unity-independent 3D point measured in real-world meters.
    /// </summary>
    public readonly struct MetricPoint3
    {
        public MetricPoint3(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public float X { get; }

        public float Y { get; }

        public float Z { get; }
    }
}
