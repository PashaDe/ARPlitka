using System;

namespace ARPlitka.Features.Paving.Domain
{
    public sealed class PavingEstimate
    {
        public PavingEstimate(float areaSquareMeters, float perimeterMeters, int tileCount, decimal materialPrice)
        {
            AreaSquareMeters = areaSquareMeters;
            PerimeterMeters = perimeterMeters;
            TileCount = tileCount;
            MaterialPrice = materialPrice;
        }

        public float AreaSquareMeters { get; }

        public float PerimeterMeters { get; }

        public int TileCount { get; }

        public decimal MaterialPrice { get; }

        public static PavingEstimate FromPolygon(PavingPolygon polygon, float wasteFactor = 1.07f)
        {
            if (polygon == null || polygon.Material == null)
            {
                return new PavingEstimate(0f, 0f, 0, 0m);
            }

            var tileArea = polygon.Material.TileWidthMeters * polygon.Material.TileHeightMeters;
            var count = tileArea <= 0f
                ? 0
                : (int)Math.Ceiling(polygon.AreaSquareMeters * wasteFactor / tileArea);
            var price = (decimal)polygon.AreaSquareMeters * polygon.Material.PricePerSquareMeter;
            return new PavingEstimate(polygon.AreaSquareMeters, polygon.PerimeterMeters, count, price);
        }
    }
}
