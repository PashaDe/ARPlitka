using ARPlitka.Shared.Geometry.Domain;

namespace ARPlitka.Shared.XR.Domain
{
    public enum XRSurfaceKind
    {
        Unknown = 0,
        Horizontal = 1,
        Vertical = 2
    }

    public enum XRPlatformKind
    {
        Unknown = 0,
        ARFoundationMobile = 1,
        OpenXRMeta = 2
    }

    public readonly struct XRSurface
    {
        public XRSurface(string id, XRSurfaceKind kind, MetricPoint3 center, MetricPoint3 normal, XRPlatformKind provider)
        {
            Id = id;
            Kind = kind;
            Center = center;
            Normal = normal;
            Provider = provider;
        }

        public string Id { get; }

        public XRSurfaceKind Kind { get; }

        public MetricPoint3 Center { get; }

        public MetricPoint3 Normal { get; }

        public XRPlatformKind Provider { get; }
    }
}
