using UnityEngine;

namespace ARPlitka.App.Runtime
{
    public sealed class ARCameraZoomController : MonoBehaviour
    {
        [SerializeField]
        [Range(0.5f, 1f)]
        private float requestedZoomFactor = 0.5f;

        public float RequestedZoomFactor => requestedZoomFactor;

        private void Start()
        {
            if (requestedZoomFactor < 1f)
            {
                Debug.LogWarning(
                    "AR camera 0.5x zoom-out was requested, but ARCore/AR Foundation does not expose a safe " +
                    "runtime zoom-out control. Keeping the native AR camera projection to preserve tracking accuracy.");
            }
        }
    }
}
