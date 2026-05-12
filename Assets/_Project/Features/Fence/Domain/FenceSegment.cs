using ARPlitka.Shared.Geometry.Domain;

namespace ARPlitka.Features.Fence.Domain
{
    public sealed class FenceSegment
    {
        public FenceSegment(MetricPoint3 start, MetricPoint3 end, FenceAssembly assembly, FenceAppearance appearance)
        {
            Start = start;
            End = end;
            Assembly = assembly;
            Appearance = appearance;
        }

        public MetricPoint3 Start { get; }

        public MetricPoint3 End { get; }

        public FenceAssembly Assembly { get; }

        public FenceAppearance Appearance { get; }
    }
}
