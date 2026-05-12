using System.Collections.Generic;
using ARPlitka.Shared.Geometry.Domain;

namespace ARPlitka.Features.Fence.Domain.UseCases
{
    public sealed class CreateFenceLineUseCase
    {
        public FenceLine Execute(IReadOnlyList<MetricPoint3> points, FenceAssembly assembly, FenceAppearance appearance)
        {
            var line = new FenceLine(id: null);
            if (points == null || points.Count < 2)
            {
                return line;
            }

            for (var i = 0; i < points.Count - 1; i++)
            {
                line.AddSegment(new FenceSegment(points[i], points[i + 1], assembly, appearance));
            }

            return line;
        }
    }
}
