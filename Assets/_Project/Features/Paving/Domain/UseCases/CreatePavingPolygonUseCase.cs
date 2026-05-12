using System.Collections.Generic;
using ARPlitka.Shared.Geometry.Domain;

namespace ARPlitka.Features.Paving.Domain.UseCases
{
    public sealed class CreatePavingPolygonUseCase
    {
        public PavingPolygon Execute(IEnumerable<MetricPoint2> planePoints, PavingMaterial material)
        {
            var polygon = new Polygon2D(planePoints);
            return new PavingPolygon(null, polygon, material);
        }
    }
}
