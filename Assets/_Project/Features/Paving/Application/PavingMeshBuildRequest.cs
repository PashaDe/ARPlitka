using ARPlitka.Features.Paving.Domain;

namespace ARPlitka.Features.Paving.Application
{
    public readonly struct PavingMeshBuildRequest
    {
        public PavingMeshBuildRequest(PavingPolygon polygon)
        {
            Polygon = polygon;
        }

        public PavingPolygon Polygon { get; }
    }
}
