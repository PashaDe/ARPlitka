namespace ARPlitka.Features.Paving.Domain
{
    public sealed class PavingMaterial
    {
        public PavingMaterial(
            string id,
            string displayName,
            PavingTileKind kind,
            PavingFormat format,
            PavingColorVariant colorVariant,
            decimal pricePerSquareMeter)
        {
            Id = id;
            DisplayName = displayName;
            Kind = kind;
            Format = format;
            ColorVariant = colorVariant;
            PricePerSquareMeter = pricePerSquareMeter;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public PavingTileKind Kind { get; }

        public PavingFormat Format { get; }

        public PavingColorVariant ColorVariant { get; }

        public decimal PricePerSquareMeter { get; }

        public float TileWidthMeters => Format == null ? 1f : Format.WidthMeters;

        public float TileHeightMeters => Format == null ? 1f : Format.HeightMeters;
    }
}
