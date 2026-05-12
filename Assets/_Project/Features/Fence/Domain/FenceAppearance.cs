namespace ARPlitka.Features.Fence.Domain
{
    public sealed class FenceAppearance
    {
        public FenceAppearance(string colorHex, string textureAssetId)
        {
            ColorHex = colorHex;
            TextureAssetId = textureAssetId;
        }

        public string ColorHex { get; }

        public string TextureAssetId { get; }
    }
}
