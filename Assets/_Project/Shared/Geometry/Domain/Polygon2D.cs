using System;
using System.Collections.Generic;

namespace ARPlitka.Shared.Geometry.Domain
{
    public sealed class Polygon2D
    {
        private readonly List<MetricPoint2> _points;

        public Polygon2D(IEnumerable<MetricPoint2> points)
        {
            if (points == null)
            {
                throw new ArgumentNullException(nameof(points));
            }

            _points = new List<MetricPoint2>(points);
        }

        public IReadOnlyList<MetricPoint2> Points => _points;

        public bool IsClosed => _points.Count >= 3;

        public float AreaSquareMeters => PolygonMath.CalculateAreaSquareMeters(_points);

        public float PerimeterMeters => PolygonMath.CalculatePerimeterMeters(_points, close: true);

        public bool HasSelfIntersections => PolygonMath.HasSelfIntersections(_points);
    }
}
