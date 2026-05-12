using ARPlitka.Infrastructure.XR.ARFoundation;
using ARPlitka.Infrastructure.XR.OpenXRMeta;
using ARPlitka.Shared.XR.Application;
using ARPlitka.Shared.XR.Domain;
using UnityEngine;

namespace ARPlitka.App.Runtime
{
    public sealed class XRSessionController : MonoBehaviour
    {
        [SerializeField]
        private XRProviderKind providerKind = XRProviderKind.ARFoundationMobile;

        public IXRSessionService SessionService { get; private set; }

        public IXRPlaneService PlaneService { get; private set; }

        public IXRRaycastService RaycastService { get; private set; }

        public IXRAnchorService AnchorService { get; private set; }

        public XRSessionState State => SessionService == null ? XRSessionState.None : SessionService.State;

        private void Awake()
        {
            ConfigureProvider(providerKind);
        }

        private void OnEnable()
        {
            SessionService?.StartSession();
        }

        private void OnDisable()
        {
            SessionService?.PauseSession();
        }

        public void ConfigureProvider(XRProviderKind nextProviderKind)
        {
            providerKind = nextProviderKind;
            object provider = providerKind == XRProviderKind.OpenXRMeta
                ? new OpenXRMetaProvider()
                : new ARFoundationXRProvider();

            SessionService = (IXRSessionService)provider;
            PlaneService = (IXRPlaneService)provider;
            RaycastService = (IXRRaycastService)provider;
            AnchorService = (IXRAnchorService)provider;
        }
    }
}
