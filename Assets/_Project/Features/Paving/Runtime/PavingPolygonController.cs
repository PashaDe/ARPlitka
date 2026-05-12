using System.Collections.Generic;
using ARPlitka.Features.Paving.Domain;
using ARPlitka.Features.Paving.Domain.UseCases;
using ARPlitka.Shared.Geometry.Domain;
using UnityEngine;

namespace ARPlitka.Features.Paving.Runtime
{
    public sealed class PavingPolygonController : MonoBehaviour
    {
        private readonly List<MetricPoint2> _draftPoints = new List<MetricPoint2>();
        private readonly CreatePavingPolygonUseCase _createPolygon = new CreatePavingPolygonUseCase();

        public PavingPolygon CurrentPolygon { get; private set; }

        public void AddDraftPoint(float localX, float localY)
        {
            _draftPoints.Add(new MetricPoint2(localX, localY));
        }

        public void CompletePolygon(PavingMaterial material)
        {
            CurrentPolygon = _createPolygon.Execute(_draftPoints, material);
        }

        public void ClearDraft()
        {
            _draftPoints.Clear();
            CurrentPolygon = null;
        }
    }
}
