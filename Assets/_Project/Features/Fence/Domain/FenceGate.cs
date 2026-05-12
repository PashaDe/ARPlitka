using ARPlitka.Shared.Geometry.Domain;

namespace ARPlitka.Features.Fence.Domain
{
    public sealed class FenceGate
    {
        public FenceGate(MetricPoint3 center, float widthMeters, FenceAssembly assembly)
        {
            Center = center;
            WidthMeters = widthMeters;
            Assembly = assembly;
        }

        public MetricPoint3 Center { get; }

        public float WidthMeters { get; }

        public FenceAssembly Assembly { get; }
    }
}
