using System;
using ARPlitka.Shared.Geometry.Domain;

namespace ARPlitka.Features.Paving.Domain
{
    public sealed class PavingPolygon
    {
        public PavingPolygon(string id, Polygon2D geometry, PavingMaterial material)
        {
            Id = string.IsNullOrWhiteSpace(id) ? Guid.NewGuid().ToString("N") : id;
            Geometry = geometry ?? throw new ArgumentNullException(nameof(geometry));
            Material = material;
        }

        public string Id { get; }

        public Polygon2D Geometry { get; }

        public PavingMaterial Material { get; }

        public float AreaSquareMeters => Geometry.AreaSquareMeters;

        public float PerimeterMeters => Geometry.PerimeterMeters;

        public bool IsValidForEstimate => Geometry.IsClosed && !Geometry.HasSelfIntersections && AreaSquareMeters > 0.01f;
    }
}
