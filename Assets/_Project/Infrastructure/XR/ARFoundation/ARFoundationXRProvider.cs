using System.Collections.Generic;
using ARPlitka.Shared.Geometry.Domain;
using ARPlitka.Shared.XR.Application;
using ARPlitka.Shared.XR.Domain;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using DomainXRRaycastHit = ARPlitka.Shared.XR.Domain.XRRaycastHit;

namespace ARPlitka.Infrastructure.XR.ARFoundation
{
    public sealed class ARFoundationXRProvider : IXRSessionService, IXRPlaneService, IXRRaycastService, IXRAnchorService
    {
        private static readonly List<ARRaycastHit> RaycastHits = new List<ARRaycastHit>();

        public XRSessionState State { get; private set; } = XRSessionState.None;

        public XRPlatformKind Platform => XRPlatformKind.ARFoundationMobile;

        public void StartSession()
        {
            var session = Object.FindFirstObjectByType<ARSession>();
            if (session != null)
            {
                session.enabled = true;
            }

            State = ARSession.state == ARSessionState.SessionTracking
                ? XRSessionState.Tracking
                : XRSessionState.Initializing;
        }

        public void PauseSession()
        {
            var session = Object.FindFirstObjectByType<ARSession>();
            if (session != null)
            {
                session.enabled = false;
            }

            State = XRSessionState.Paused;
        }

        public IReadOnlyList<XRSurface> GetTrackedSurfaces(XRSurfaceKind kind)
        {
            var planeManager = Object.FindFirstObjectByType<ARPlaneManager>();
            var surfaces = new List<XRSurface>();
            if (planeManager == null)
            {
                return surfaces;
            }

            foreach (var plane in planeManager.trackables)
            {
                var surfaceKind = ToSurfaceKind(plane.alignment);
                if (surfaceKind != kind)
                {
                    continue;
                }

                surfaces.Add(ToSurface(plane, surfaceKind));
            }

            return surfaces;
        }

        public void SetPlaneDetectionEnabled(XRSurfaceKind kind, bool enabled)
        {
            var planeManager = Object.FindFirstObjectByType<ARPlaneManager>();
            if (planeManager == null)
            {
                return;
            }

            var mode = planeManager.requestedDetectionMode;
            var targetMode = ToPlaneDetectionMode(kind);
            planeManager.requestedDetectionMode = enabled ? mode | targetMode : mode & ~targetMode;
        }

        public DomainXRRaycastHit RaycastFromScreen(MetricPoint2 screenPoint, XRSurfaceKind targetSurfaceKind)
        {
            var raycastManager = Object.FindFirstObjectByType<ARRaycastManager>();
            var planeManager = Object.FindFirstObjectByType<ARPlaneManager>();
            if (raycastManager == null || planeManager == null)
            {
                return DomainXRRaycastHit.None;
            }

            RaycastHits.Clear();
            var point = new Vector2(screenPoint.X, screenPoint.Y);
            if (!raycastManager.Raycast(point, RaycastHits, TrackableType.PlaneWithinPolygon))
            {
                return DomainXRRaycastHit.None;
            }

            foreach (var hit in RaycastHits)
            {
                if (!planeManager.trackables.TryGetTrackable(hit.trackableId, out var plane))
                {
                    continue;
                }

                var surfaceKind = ToSurfaceKind(plane.alignment);
                if (surfaceKind != targetSurfaceKind)
                {
                    continue;
                }

                var pose = hit.pose;
                var normal = plane.transform.up;
                return new DomainXRRaycastHit(
                    true,
                    ToMetricPoint(pose.position),
                    ToMetricPoint(normal.normalized),
                    plane.trackableId.ToString());
            }

            return DomainXRRaycastHit.None;
        }

        public DomainXRRaycastHit RaycastFromPointer(string pointerId, XRSurfaceKind targetSurfaceKind)
        {
            return DomainXRRaycastHit.None;
        }

        public string CreateAnchor(MetricPoint3 worldPoint, MetricPoint3 worldNormal)
        {
            return string.Empty;
        }

        public void RemoveAnchor(string anchorId)
        {
        }

        private static XRSurface ToSurface(ARPlane plane, XRSurfaceKind surfaceKind)
        {
            return new XRSurface(
                plane.trackableId.ToString(),
                surfaceKind,
                ToMetricPoint(plane.transform.TransformPoint(plane.center)),
                ToMetricPoint(plane.transform.up.normalized),
                XRPlatformKind.ARFoundationMobile);
        }

        private static XRSurfaceKind ToSurfaceKind(PlaneAlignment alignment)
        {
            return alignment == PlaneAlignment.Vertical
                ? XRSurfaceKind.Vertical
                : XRSurfaceKind.Horizontal;
        }

        private static PlaneDetectionMode ToPlaneDetectionMode(XRSurfaceKind kind)
        {
            return kind == XRSurfaceKind.Vertical
                ? PlaneDetectionMode.Vertical
                : PlaneDetectionMode.Horizontal;
        }

        private static MetricPoint3 ToMetricPoint(Vector3 point)
        {
            return new MetricPoint3(point.x, point.y, point.z);
        }
    }
}
