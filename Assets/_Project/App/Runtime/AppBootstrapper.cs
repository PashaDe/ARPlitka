using ARPlitka.App.Application;
using UnityEngine;

namespace ARPlitka.App.Runtime
{
    public sealed class AppBootstrapper : MonoBehaviour
    {
        [SerializeField]
        private XRSessionController xrSessionController;

        public AppStateMachine StateMachine { get; private set; }

        public XRSessionController XRSessionController => xrSessionController;

        private void Awake()
        {
            if (xrSessionController == null)
            {
                xrSessionController = GetComponent<XRSessionController>();
            }

            StateMachine = new AppStateMachine();
            EnsureComponent<ARGuidanceOverlay>();
            EnsureComponent<ARCameraZoomController>();
            EnsureComponent<PavingContourDrawingController>();
            EnsureComponent<ARPlaneVisualStyleController>();
        }

        private void EnsureComponent<T>() where T : Component
        {
            if (GetComponent<T>() == null)
            {
                gameObject.AddComponent<T>();
            }
        }
    }
}
