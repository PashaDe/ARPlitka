namespace ARPlitka.Features.Paving.Domain
{
    public sealed class PavingFormat
    {
        public PavingFormat(string id, string displayName, float widthMeters, float heightMeters, float thicknessMeters)
        {
            Id = id;
            DisplayName = displayName;
            WidthMeters = widthMeters;
            HeightMeters = heightMeters;
            ThicknessMeters = thicknessMeters;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public float WidthMeters { get; }

        public float HeightMeters { get; }

        public float ThicknessMeters { get; }
    }
}
