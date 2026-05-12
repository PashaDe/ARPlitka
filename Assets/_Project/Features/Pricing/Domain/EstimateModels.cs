using System.Collections.Generic;

namespace ARPlitka.Features.Pricing.Domain
{
    public sealed class EstimateRequest
    {
        public string ProjectId { get; set; }

        public float PavingAreaSquareMeters { get; set; }

        public float PavingPerimeterMeters { get; set; }

        public float FenceLengthMeters { get; set; }

        public IReadOnlyList<string> MaterialIds { get; set; }
    }

    public sealed class EstimateResponse
    {
        public decimal TotalPrice { get; set; }

        public string Currency { get; set; }

        public IReadOnlyList<EstimateLineItem> LineItems { get; set; }
    }

    public sealed class EstimateLineItem
    {
        public string Name { get; set; }

        public decimal Price { get; set; }
    }
}
