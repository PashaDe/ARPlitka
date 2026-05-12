namespace ARPlitka.Features.Fence.Domain
{
    public sealed class FenceModelReference
    {
        public FenceModelReference(string modelId, string glbUrl, float realWidthMeters, float realHeightMeters, float realDepthMeters)
        {
            ModelId = modelId;
            GlbUrl = glbUrl;
            RealWidthMeters = realWidthMeters;
            RealHeightMeters = realHeightMeters;
            RealDepthMeters = realDepthMeters;
        }

        public string ModelId { get; }

        public string GlbUrl { get; }

        public float RealWidthMeters { get; }

        public float RealHeightMeters { get; }

        public float RealDepthMeters { get; }
    }
}
