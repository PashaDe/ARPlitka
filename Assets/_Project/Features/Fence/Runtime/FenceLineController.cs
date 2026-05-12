using System.Collections.Generic;
using ARPlitka.Features.Fence.Domain;
using ARPlitka.Features.Fence.Domain.UseCases;
using ARPlitka.Shared.Geometry.Domain;
using UnityEngine;

namespace ARPlitka.Features.Fence.Runtime
{
    public sealed class FenceLineController : MonoBehaviour
    {
        private readonly List<MetricPoint3> _draftPoints = new List<MetricPoint3>();
        private readonly CreateFenceLineUseCase _createFenceLine = new CreateFenceLineUseCase();

        public FenceLine CurrentLine { get; private set; }

        public void AddDraftPoint(float x, float y, float z)
        {
            _draftPoints.Add(new MetricPoint3(x, y, z));
        }

        public void CompleteLine(FenceAssembly assembly, FenceAppearance appearance)
        {
            CurrentLine = _createFenceLine.Execute(_draftPoints, assembly, appearance);
        }

        public void ClearDraft()
        {
            _draftPoints.Clear();
            CurrentLine = null;
        }
    }
}
