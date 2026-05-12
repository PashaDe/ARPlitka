using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace ARPlitka.App.Runtime
{
    public sealed class ARPlaneVisualStyleController : MonoBehaviour
    {
        private Material _horizontalMaterial;
        private Material _verticalMaterial;

        private void Awake()
        {
            _horizontalMaterial = CreatePlaneMaterial(new Color(1f, 1f, 1f, 0.16f));
            _verticalMaterial = CreatePlaneMaterial(new Color(0.55f, 0.55f, 0.55f, 0.18f));
        }

        private void LateUpdate()
        {
            var planeManager = FindFirstObjectByType<ARPlaneManager>();
            if (planeManager == null)
            {
                return;
            }

            foreach (var plane in planeManager.trackables)
            {
                ApplyStyle(plane);
            }
        }

        private void ApplyStyle(ARPlane plane)
        {
            var material = plane.alignment == UnityEngine.XR.ARSubsystems.PlaneAlignment.Vertical
                ? _verticalMaterial
                : _horizontalMaterial;
            var lineColor = plane.alignment == UnityEngine.XR.ARSubsystems.PlaneAlignment.Vertical
                ? new Color(0.65f, 0.65f, 0.65f, 0.65f)
                : new Color(1f, 1f, 1f, 0.65f);

            var meshRenderer = plane.GetComponent<MeshRenderer>();
            if (meshRenderer != null && meshRenderer.sharedMaterial != material)
            {
                meshRenderer.sharedMaterial = material;
            }

            var lineRenderer = plane.GetComponent<LineRenderer>();
            if (lineRenderer == null)
            {
                return;
            }

            if (lineRenderer.sharedMaterial != material)
            {
                lineRenderer.sharedMaterial = material;
            }

            lineRenderer.startColor = lineColor;
            lineRenderer.endColor = lineColor;
            lineRenderer.widthMultiplier = 0.006f;
        }

        private static Material CreatePlaneMaterial(Color color)
        {
            var shader = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Standard");
            return new Material(shader)
            {
                color = color,
                renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent
            };
        }
    }
}
