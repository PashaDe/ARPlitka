namespace ARPlitka.Features.Paving.Domain
{
    public sealed class PavingColorVariant
    {
        public PavingColorVariant(string id, string displayName, string colorHex, string textureAssetId)
        {
            Id = id;
            DisplayName = displayName;
            ColorHex = colorHex;
            TextureAssetId = textureAssetId;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public string ColorHex { get; }

        public string TextureAssetId { get; }
    }
}
