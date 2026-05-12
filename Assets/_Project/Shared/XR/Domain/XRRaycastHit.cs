using ARPlitka.Shared.Geometry.Domain;

namespace ARPlitka.Shared.XR.Domain
{
    public readonly struct XRRaycastHit
    {
        public XRRaycastHit(bool hasHit, MetricPoint3 worldPoint, MetricPoint3 worldNormal, string surfaceId)
        {
            HasHit = hasHit;
            WorldPoint = worldPoint;
            WorldNormal = worldNormal;
            SurfaceId = surfaceId;
        }

        public bool HasHit { get; }

        public MetricPoint3 WorldPoint { get; }

        public MetricPoint3 WorldNormal { get; }

        public string SurfaceId { get; }

        public static XRRaycastHit None { get; } = new XRRaycastHit(false, default, default, string.Empty);
    }
}
