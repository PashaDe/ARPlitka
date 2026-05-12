using ARPlitka.Shared.Geometry.Domain;

namespace ARPlitka.Features.Fence.Domain
{
    public sealed class FenceComponentTransform
    {
        public FenceComponentTransform(MetricPoint3 localPosition, MetricPoint3 localEulerDegrees, MetricPoint3 localScale)
        {
            LocalPosition = localPosition;
            LocalEulerDegrees = localEulerDegrees;
            LocalScale = localScale;
        }

        public MetricPoint3 LocalPosition { get; }

        public MetricPoint3 LocalEulerDegrees { get; }

        public MetricPoint3 LocalScale { get; }

        public static FenceComponentTransform Identity { get; } = new FenceComponentTransform(
            new MetricPoint3(0f, 0f, 0f),
            new MetricPoint3(0f, 0f, 0f),
            new MetricPoint3(1f, 1f, 1f));
    }
}
