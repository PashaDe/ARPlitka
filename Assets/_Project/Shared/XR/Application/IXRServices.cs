using System.Collections.Generic;
using ARPlitka.Shared.Geometry.Domain;
using ARPlitka.Shared.XR.Domain;

namespace ARPlitka.Shared.XR.Application
{
    public interface IXRSessionService
    {
        XRSessionState State { get; }

        XRPlatformKind Platform { get; }

        void StartSession();

        void PauseSession();
    }

    public interface IXRPlaneService
    {
        IReadOnlyList<XRSurface> GetTrackedSurfaces(XRSurfaceKind kind);

        void SetPlaneDetectionEnabled(XRSurfaceKind kind, bool enabled);
    }

    public interface IXRRaycastService
    {
        XRRaycastHit RaycastFromScreen(MetricPoint2 screenPoint, XRSurfaceKind targetSurfaceKind);

        XRRaycastHit RaycastFromPointer(string pointerId, XRSurfaceKind targetSurfaceKind);
    }

    public interface IXRAnchorService
    {
        string CreateAnchor(MetricPoint3 worldPoint, MetricPoint3 worldNormal);

        void RemoveAnchor(string anchorId);
    }
}
