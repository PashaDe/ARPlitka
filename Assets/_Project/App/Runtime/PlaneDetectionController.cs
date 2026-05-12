using ARPlitka.App.Domain;
using ARPlitka.Shared.XR.Application;
using ARPlitka.Shared.XR.Domain;
using UnityEngine;

namespace ARPlitka.App.Runtime
{
    public sealed class PlaneDetectionController : MonoBehaviour
    {
        [SerializeField]
        private AppBootstrapper appBootstrapper;

        [SerializeField]
        private XRSessionController xrSessionController;

        private IXRPlaneService PlaneService => xrSessionController == null ? null : xrSessionController.PlaneService;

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

        private void OnEnable()
        {
            if (appBootstrapper != null && appBootstrapper.StateMachine != null)
            {
                appBootstrapper.StateMachine.ModeChanged += OnModeChanged;
                OnModeChanged(appBootstrapper.StateMachine.CurrentMode);
            }
        }

        private void OnDisable()
        {
            if (appBootstrapper != null && appBootstrapper.StateMachine != null)
            {
                appBootstrapper.StateMachine.ModeChanged -= OnModeChanged;
            }
        }

        private void OnModeChanged(AppMode mode)
        {
            var service = PlaneService;
            if (service == null)
            {
                return;
            }

            service.SetPlaneDetectionEnabled(XRSurfaceKind.Horizontal, mode == AppMode.Scan || mode == AppMode.Paving);
            service.SetPlaneDetectionEnabled(XRSurfaceKind.Vertical, mode == AppMode.Scan || mode == AppMode.Fence);
        }
    }
}
