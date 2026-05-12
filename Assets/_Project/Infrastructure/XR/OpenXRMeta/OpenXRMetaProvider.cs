using System.Collections.Generic;
using ARPlitka.Shared.Geometry.Domain;
using ARPlitka.Shared.XR.Application;
using ARPlitka.Shared.XR.Domain;

namespace ARPlitka.Infrastructure.XR.OpenXRMeta
{
    public sealed class OpenXRMetaProvider : IXRSessionService, IXRPlaneService, IXRRaycastService, IXRAnchorService
    {
        public XRSessionState State { get; private set; } = XRSessionState.None;

        public XRPlatformKind Platform => XRPlatformKind.OpenXRMeta;

        public void StartSession()
        {
            State = XRSessionState.Initializing;
        }

        public void PauseSession()
        {
            State = XRSessionState.Paused;
        }

        public IReadOnlyList<XRSurface> GetTrackedSurfaces(XRSurfaceKind kind)
        {
            return new List<XRSurface>();
        }

        public void SetPlaneDetectionEnabled(XRSurfaceKind kind, bool enabled)
        {
        }

        public XRRaycastHit RaycastFromScreen(MetricPoint2 screenPoint, XRSurfaceKind targetSurfaceKind)
        {
            return XRRaycastHit.None;
        }

        public XRRaycastHit RaycastFromPointer(string pointerId, XRSurfaceKind targetSurfaceKind)
        {
            return XRRaycastHit.None;
        }

        public string CreateAnchor(MetricPoint3 worldPoint, MetricPoint3 worldNormal)
        {
            return string.Empty;
        }

        public void RemoveAnchor(string anchorId)
        {
        }
    }
}
