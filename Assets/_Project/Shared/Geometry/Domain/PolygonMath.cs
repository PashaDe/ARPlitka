using System;
using System.Collections.Generic;

namespace ARPlitka.Shared.Geometry.Domain
{
    public static class PolygonMath
    {
        private const float Epsilon = 0.0001f;

        public static float CalculateAreaSquareMeters(IReadOnlyList<MetricPoint2> points)
        {
            if (points == null || points.Count < 3)
            {
                return 0f;
            }

            var sum = 0f;
            for (var i = 0; i < points.Count; i++)
            {
                var current = points[i];
                var next = points[(i + 1) % points.Count];
                sum += current.X * next.Y - next.X * current.Y;
            }

            return Math.Abs(sum) * 0.5f;
        }

        public static float CalculatePerimeterMeters(IReadOnlyList<MetricPoint2> points, bool close)
        {
            if (points == null || points.Count < 2)
            {
                return 0f;
            }

            var perimeter = 0f;
            var lastIndex = close ? points.Count : points.Count - 1;
            for (var i = 0; i < lastIndex; i++)
            {
                perimeter += points[i].DistanceTo(points[(i + 1) % points.Count]);
            }

            return perimeter;
        }

        public static bool HasSelfIntersections(IReadOnlyList<MetricPoint2> points)
        {
            if (points == null || points.Count < 4)
            {
                return false;
            }

            for (var a = 0; a < points.Count; a++)
            {
                var aNext = (a + 1) % points.Count;
                for (var b = a + 1; b < points.Count; b++)
                {
                    var bNext = (b + 1) % points.Count;
                    if (SharesEndpoint(a, aNext, b, bNext, points.Count))
                    {
                        continue;
                    }

                    if (SegmentsIntersect(points[a], points[aNext], points[b], points[bNext]))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool SharesEndpoint(int a, int aNext, int b, int bNext, int count)
        {
            return a == b || a == bNext || aNext == b || aNext == bNext;
        }

        private static bool SegmentsIntersect(MetricPoint2 p1, MetricPoint2 p2, MetricPoint2 q1, MetricPoint2 q2)
        {
            var o1 = Orientation(p1, p2, q1);
            var o2 = Orientation(p1, p2, q2);
            var o3 = Orientation(q1, q2, p1);
            var o4 = Orientation(q1, q2, p2);

            return o1 * o2 < -Epsilon && o3 * o4 < -Epsilon;
        }

        private static float Orientation(MetricPoint2 a, MetricPoint2 b, MetricPoint2 c)
        {
            return (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
        }
    }
}
