namespace ARPlitka.Features.Catalog.Domain
{
    public enum CatalogItemKind
    {
        PavingMaterial = 0,
        FencePanel = 1,
        FencePost = 2,
        FenceGate = 3,
        FenceWicket = 4,
        FenceAccessory = 5,
        PavingFormat = 6,
        PavingColor = 7,
        PavingTexture = 8
    }

    public sealed class CatalogItem
    {
        public CatalogItem(string id, CatalogItemKind kind, string displayName, string assetUrl, string thumbnailUrl)
        {
            Id = id;
            Kind = kind;
            DisplayName = displayName;
            AssetUrl = assetUrl;
            ThumbnailUrl = thumbnailUrl;
        }

        public string Id { get; }

        public CatalogItemKind Kind { get; }

        public string DisplayName { get; }

        public string AssetUrl { get; }

        public string ThumbnailUrl { get; }
    }
}
