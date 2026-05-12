using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Unity.XR.CoreUtils;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARPlitka.App.Editor
{
    public static class ARFoundationSceneSetup
    {
        private const string MaterialPath = "Assets/_Project/Shared/XR/Materials/DetectedPlane.mat";
        private const string PrefabPath = "Assets/_Project/Shared/XR/Prefabs/ARPlaneVisualizer.prefab";
        private const string ScenePath = "Assets/_Project/App/Scenes/Bootstrap.unity";

        [MenuItem("AR Plitka/Configure AR Foundation Scene")]
        public static void ConfigureBootstrapScene()
        {
            var planeManager = Object.FindFirstObjectByType<ARPlaneManager>();
            if (planeManager == null)
            {
                EditorUtility.DisplayDialog(
                    "AR Plitka",
                    "ARPlaneManager was not found in the open scene. Open Bootstrap.unity and try again.",
                    "OK");
                return;
            }

            var material = EnsurePlaneMaterial();
            var prefab = EnsurePlaneVisualizerPrefab(material);
            EnsureSceneRuntimeComponents(planeManager);
            EnsureArCameraComponents(planeManager);

            planeManager.requestedDetectionMode = PlaneDetectionMode.Horizontal | PlaneDetectionMode.Vertical;
            var serializedPlaneManager = new SerializedObject(planeManager);
            var planePrefabProperty = serializedPlaneManager.FindProperty("m_PlanePrefab");
            if (planePrefabProperty != null)
            {
                planePrefabProperty.objectReferenceValue = prefab;
                serializedPlaneManager.ApplyModifiedPropertiesWithoutUndo();
            }

            EditorUtility.SetDirty(planeManager);

            var activeScene = EditorSceneManager.GetActiveScene();
            if (activeScene.IsValid())
            {
                EnsureFolder("Assets/_Project/App/Scenes");
                EditorSceneManager.SaveScene(activeScene, string.IsNullOrEmpty(activeScene.path) ? ScenePath : activeScene.path);
            }

            Debug.Log("Configured AR Foundation plane detection and plane visualizer prefab.");
            EditorUtility.DisplayDialog(
                "AR Plitka",
                "AR Foundation scene configured. Plane visualizer prefab was created and assigned to ARPlaneManager.",
                "OK");
        }

        private static Material EnsurePlaneMaterial()
        {
            EnsureFolder("Assets/_Project/Shared/XR/Materials");

            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material != null)
            {
                ConfigurePlaneMaterial(material);
                EditorUtility.SetDirty(material);
                return material;
            }

            material = new Material(Shader.Find("Sprites/Default"));
            material.name = "DetectedPlane";
            ConfigurePlaneMaterial(material);

            AssetDatabase.CreateAsset(material, MaterialPath);
            return material;
        }

        private static void ConfigurePlaneMaterial(Material material)
        {
            material.shader = Shader.Find("Sprites/Default") ?? material.shader;
            material.color = new Color(0.1f, 0.75f, 1f, 0.08f);
            material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }

        private static GameObject EnsurePlaneVisualizerPrefab(Material material)
        {
            EnsureFolder("Assets/_Project/Shared/XR/Prefabs");

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (prefab != null)
            {
                return prefab;
            }

            var template = new GameObject("ARPlaneVisualizer");
            template.AddComponent<ARPlane>();
            template.AddComponent<MeshFilter>();
            var renderer = template.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            template.AddComponent<ARPlaneMeshVisualizer>();

            var lineRenderer = template.AddComponent<LineRenderer>();
            lineRenderer.sharedMaterial = material;
            lineRenderer.widthMultiplier = 0.006f;
            lineRenderer.loop = true;
            lineRenderer.useWorldSpace = false;

            template.AddComponent<MeshCollider>();

            prefab = PrefabUtility.SaveAsPrefabAsset(template, PrefabPath);
            Object.DestroyImmediate(template);
            return prefab;
        }

        private static void EnsureSceneRuntimeComponents(ARPlaneManager planeManager)
        {
            if (Object.FindFirstObjectByType<ARSession>() == null)
            {
                new GameObject("AR Session").AddComponent<ARSession>();
            }

            if (planeManager.GetComponent<ARRaycastManager>() == null)
            {
                planeManager.gameObject.AddComponent<ARRaycastManager>();
            }

            var appBootstrapper = Object.FindFirstObjectByType<global::ARPlitka.App.Runtime.AppBootstrapper>();
            if (appBootstrapper == null)
            {
                return;
            }

            var appGameObject = appBootstrapper.gameObject;
            if (appGameObject.GetComponent<global::ARPlitka.App.Runtime.XRSessionController>() == null)
            {
                appGameObject.AddComponent<global::ARPlitka.App.Runtime.XRSessionController>();
            }

            if (appGameObject.GetComponent<global::ARPlitka.App.Runtime.PlaneDetectionController>() == null)
            {
                appGameObject.AddComponent<global::ARPlitka.App.Runtime.PlaneDetectionController>();
            }

            if (appGameObject.GetComponent<global::ARPlitka.App.Runtime.SurfaceSelectionController>() == null)
            {
                appGameObject.AddComponent<global::ARPlitka.App.Runtime.SurfaceSelectionController>();
            }

            if (appGameObject.GetComponent<global::ARPlitka.App.Runtime.ARDiagnosticsOverlay>() == null)
            {
                appGameObject.AddComponent<global::ARPlitka.App.Runtime.ARDiagnosticsOverlay>();
            }

            if (appGameObject.GetComponent<global::ARPlitka.App.Runtime.ARGuidanceOverlay>() == null)
            {
                appGameObject.AddComponent<global::ARPlitka.App.Runtime.ARGuidanceOverlay>();
            }

            if (appGameObject.GetComponent<global::ARPlitka.App.Runtime.ARCameraZoomController>() == null)
            {
                appGameObject.AddComponent<global::ARPlitka.App.Runtime.ARCameraZoomController>();
            }

            if (appGameObject.GetComponent<global::ARPlitka.App.Runtime.PavingContourDrawingController>() == null)
            {
                appGameObject.AddComponent<global::ARPlitka.App.Runtime.PavingContourDrawingController>();
            }

            if (appGameObject.GetComponent<global::ARPlitka.App.Runtime.ARPlaneVisualStyleController>() == null)
            {
                appGameObject.AddComponent<global::ARPlitka.App.Runtime.ARPlaneVisualStyleController>();
            }

            EditorUtility.SetDirty(appGameObject);
        }

        private static void EnsureArCameraComponents(ARPlaneManager planeManager)
        {
            var origin = planeManager.GetComponentInParent<XROrigin>() ?? Object.FindFirstObjectByType<XROrigin>();
            var arCamera = origin != null && origin.Camera != null ? origin.Camera : Camera.main;
            if (arCamera == null)
            {
                arCamera = Object.FindFirstObjectByType<Camera>();
            }

            if (arCamera == null)
            {
                return;
            }

            if (origin != null && origin.Camera == null)
            {
                origin.Camera = arCamera;
                EditorUtility.SetDirty(origin);
            }

            if (arCamera.GetComponent<ARCameraManager>() == null)
            {
                arCamera.gameObject.AddComponent<ARCameraManager>();
            }

            if (arCamera.GetComponent<ARCameraBackground>() == null)
            {
                arCamera.gameObject.AddComponent<ARCameraBackground>();
            }

            var trackedPoseDriver = arCamera.GetComponent<TrackedPoseDriver>();
            if (trackedPoseDriver == null)
            {
                trackedPoseDriver = arCamera.gameObject.AddComponent<TrackedPoseDriver>();
            }

            trackedPoseDriver.trackingType = TrackedPoseDriver.TrackingType.RotationAndPosition;
            trackedPoseDriver.updateType = TrackedPoseDriver.UpdateType.UpdateAndBeforeRender;
            trackedPoseDriver.positionInput = new InputActionProperty(new InputAction(
                "Center Eye Position",
                expectedControlType: "Vector3",
                binding: "<XRHMD>/centerEyePosition"));
            trackedPoseDriver.rotationInput = new InputActionProperty(new InputAction(
                "Center Eye Rotation",
                expectedControlType: "Quaternion",
                binding: "<XRHMD>/centerEyeRotation"));
            trackedPoseDriver.trackingStateInput = new InputActionProperty(new InputAction(
                "Center Eye Tracking State",
                expectedControlType: "Integer",
                binding: "<XRHMD>/trackingState"));

            EditorUtility.SetDirty(arCamera);
        }

        private static void EnsureFolder(string folder)
        {
            var parts = folder.Split('/');
            var current = parts[0];
            for (var i = 1; i < parts.Length; i++)
            {
                var next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }
    }
}
