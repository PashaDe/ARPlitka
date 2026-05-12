using System;
using System.Collections.Generic;

namespace ARPlitka.App.Domain
{
    public sealed class ProjectSession
    {
        private readonly List<string> _pavingPolygonIds = new List<string>();
        private readonly List<string> _fenceLineIds = new List<string>();
        private readonly List<string> _captureAssetIds = new List<string>();

        public ProjectSession(string projectId)
        {
            ProjectId = string.IsNullOrWhiteSpace(projectId) ? Guid.NewGuid().ToString("N") : projectId;
        }

        public string ProjectId { get; }

        public IReadOnlyList<string> PavingPolygonIds => _pavingPolygonIds;

        public IReadOnlyList<string> FenceLineIds => _fenceLineIds;

        public IReadOnlyList<string> CaptureAssetIds => _captureAssetIds;

        public void RegisterPavingPolygon(string polygonId)
        {
            _pavingPolygonIds.Add(polygonId);
        }

        public void RegisterFenceLine(string fenceLineId)
        {
            _fenceLineIds.Add(fenceLineId);
        }

        public void RegisterCaptureAsset(string captureAssetId)
        {
            _captureAssetIds.Add(captureAssetId);
        }
    }
}
