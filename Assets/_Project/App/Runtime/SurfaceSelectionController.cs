using System;
using ARPlitka.App.Domain;
using ARPlitka.Shared.Geometry.Domain;
using ARPlitka.Shared.XR.Domain;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ARPlitka.App.Runtime
{
    public sealed class SurfaceSelectionController : MonoBehaviour
    {
        [SerializeField]
        private AppBootstrapper appBootstrapper;

        [SerializeField]
        private XRSessionController xrSessionController;

        public XRSurface? SelectedSurface { get; private set; }

        public XRRaycastHit SelectedHit { get; private set; } = XRRaycastHit.None;

        public event Action<XRSurface, XRRaycastHit> SurfaceSelected;

        private void Awake()
        {
            if (appBootstrapper == null)
            {
                appBootstrapper = GetComponent<AppBootstrapper>();
            }

            if (xrSessionController == null)
            {
                xrSessionController = GetComponent<XRSessionController>();
            }
        }

        private void Update()
        {
            if (!TryGetPressedScreenPoint(out var screenPoint))
            {
                return;
            }

            TrySelectAtScreenPoint(screenPoint);
        }

        public bool TrySelectAtScreenPoint(Vector2 screenPoint)
        {
            if (xrSessionController == null ||
                xrSessionController.RaycastService == null ||
                xrSessionController.SessionService == null)
            {
                return false;
            }

            var targetKind = GetTargetSurfaceKind();
            var hit = xrSessionController.RaycastService.RaycastFromScreen(
                new MetricPoint2(screenPoint.x, screenPoint.y),
                targetKind);
            if (!hit.HasHit)
            {
                return false;
            }

            var surface = new XRSurface(
                hit.SurfaceId,
                targetKind,
                hit.WorldPoint,
                hit.WorldNormal,
                xrSessionController.SessionService.Platform);

            SelectSurface(surface, hit);
            return true;
        }

        public void SelectSurface(XRSurface surface)
        {
            SelectSurface(surface, XRRaycastHit.None);
        }

        public void SelectSurface(XRSurface surface, XRRaycastHit hit)
        {
            SelectedSurface = surface;
            SelectedHit = hit;
            SurfaceSelected?.Invoke(surface, hit);
        }

        public void ClearSelection()
        {
            SelectedSurface = null;
            SelectedHit = XRRaycastHit.None;
        }

        private XRSurfaceKind GetTargetSurfaceKind()
        {
            var mode = appBootstrapper == null || appBootstrapper.StateMachine == null
                ? AppMode.Scan
                : appBootstrapper.StateMachine.CurrentMode;

            return mode == AppMode.Fence ? XRSurfaceKind.Vertical : XRSurfaceKind.Horizontal;
        }

        private static bool TryGetPressedScreenPoint(out Vector2 screenPoint)
        {
            if (Input.touchCount > 0)
            {
                var touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                    {
                        screenPoint = default;
                        return false;
                    }

                    screenPoint = touch.position;
                    return true;
                }
            }

            if (Input.GetMouseButtonDown(0))
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                {
                    screenPoint = default;
                    return false;
                }

                screenPoint = Input.mousePosition;
                return true;
            }

            screenPoint = default;
            return false;
        }
    }
}
