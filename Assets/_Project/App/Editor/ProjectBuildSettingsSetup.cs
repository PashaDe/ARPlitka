using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine.XR.Management;

namespace ARPlitka.App.Editor
{
    public static class ProjectBuildSettingsSetup
    {
        private const string ScenePath = "Assets/_Project/App/Scenes/Bootstrap.unity";
        private const string BundleId = "com.vapee.arplitka";
        private const string ARCoreLoader = "UnityEngine.XR.ARCore.ARCoreLoader";
        private const string ARKitLoader = "UnityEngine.XR.ARKit.ARKitLoader";
        private const string OpenXRLoader = "UnityEngine.XR.OpenXR.OpenXRLoader";
        private const string UnityAndroidPermissionsAar =
            "Packages/com.unity.xr.arcore/Runtime/Android/unityandroidpermissions.aar";
        private const string FixedUnityAndroidPermissionsAar =
            "Assets/Plugins/Android/unityandroidpermissions_fixed.aar";

        [MenuItem("AR Plitka/Configure Project Build Settings")]
        public static void ConfigureProjectBuildSettings()
        {
            EnsureBootstrapSceneInBuild();
            ConfigureSharedPlayerSettings();
            ConfigureAndroidSettings();
            ConfigureIosSettings();

            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveOpenScenes();

            Debug.Log("Configured AR Plitka project build settings.");
            EditorUtility.DisplayDialog(
                "AR Plitka",
                "Project build settings configured. Next, enable XR loaders in Project Settings > XR Plug-in Management: ARCore for Android, ARKit for iOS, OpenXR + Meta Quest Support for Quest.",
                "OK");
        }

        [MenuItem("AR Plitka/Configure Mobile AR XR Loaders")]
        public static void ConfigureMobileArLoaders()
        {
            AssignLoader(BuildTargetGroup.Android, ARCoreLoader);
            AssignLoader(BuildTargetGroup.iOS, ARKitLoader);

            AssetDatabase.SaveAssets();
            Debug.Log("Configured mobile AR XR loaders for Android ARCore and iOS ARKit.");
            EditorUtility.DisplayDialog(
                "AR Plitka",
                "Mobile AR loaders configured: ARCore for Android and ARKit for iOS.",
                "OK");
        }

        [MenuItem("AR Plitka/Configure Quest OpenXR Loader")]
        public static void ConfigureQuestOpenXRLoader()
        {
            var androidSettings = EnsureManagerSettings(BuildTargetGroup.Android);
            XRPackageMetadataStore.RemoveLoader(androidSettings, ARCoreLoader, BuildTargetGroup.Android);
            XRPackageMetadataStore.AssignLoader(androidSettings, OpenXRLoader, BuildTargetGroup.Android);

            AssetDatabase.SaveAssets();
            Debug.Log("Configured Android OpenXR loader for Quest builds.");
            EditorUtility.DisplayDialog(
                "AR Plitka",
                "Android OpenXR loader configured for Quest. In Project Settings > XR Plug-in Management > OpenXR, enable the Meta Quest Support feature.",
                "OK");
        }

        private static void EnsureBootstrapSceneInBuild()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
        }

        private static void ConfigureSharedPlayerSettings()
        {
            PlayerSettings.companyName = "Vapee";
            PlayerSettings.productName = "AR Plitka";
            PlayerSettings.colorSpace = ColorSpace.Linear;
        }

        private static void ConfigureAndroidSettings()
        {
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, BundleId);
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
            DisableUnityAndroidPermissionsAar();
            WarnIfFixedUnityAndroidPermissionsAarIsMissing();
        }

        private static void ConfigureIosSettings()
        {
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, BundleId);
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);
            PlayerSettings.iOS.cameraUsageDescription = "Camera access is required for AR visualization of paving tiles and fences.";
            PlayerSettings.iOS.targetOSVersionString = "15.0";
        }

        private static void AssignLoader(BuildTargetGroup buildTargetGroup, string loaderTypeName)
        {
            var managerSettings = EnsureManagerSettings(buildTargetGroup);
            if (!XRPackageMetadataStore.IsLoaderAssigned(loaderTypeName, buildTargetGroup))
            {
                XRPackageMetadataStore.AssignLoader(managerSettings, loaderTypeName, buildTargetGroup);
            }
        }

        private static XRManagerSettings EnsureManagerSettings(BuildTargetGroup buildTargetGroup)
        {
            if (!EditorBuildSettings.TryGetConfigObject<XRGeneralSettingsPerBuildTarget>(
                    XRGeneralSettings.k_SettingsKey,
                    out var perBuildTargetSettings))
            {
                perBuildTargetSettings = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                perBuildTargetSettings.name = "XR General Settings Per Build Target";
                EnsureFolder("Assets/XR/Settings");
                AssetDatabase.CreateAsset(perBuildTargetSettings, "Assets/XR/Settings/XRGeneralSettingsPerBuildTarget.asset");
                EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, perBuildTargetSettings, true);
            }

            if (!perBuildTargetSettings.HasSettingsForBuildTarget(buildTargetGroup))
            {
                perBuildTargetSettings.CreateDefaultSettingsForBuildTarget(buildTargetGroup);
            }

            if (!perBuildTargetSettings.HasManagerSettingsForBuildTarget(buildTargetGroup))
            {
                perBuildTargetSettings.CreateDefaultManagerSettingsForBuildTarget(buildTargetGroup);
            }

            return perBuildTargetSettings.ManagerSettingsForBuildTarget(buildTargetGroup);
        }

        private static void DisableUnityAndroidPermissionsAar()
        {
            var importer = AssetImporter.GetAtPath(UnityAndroidPermissionsAar) as PluginImporter;
            if (importer == null)
            {
                Debug.LogWarning($"Could not find ARCore permissions plugin at {UnityAndroidPermissionsAar}.");
                return;
            }

            // Unity 6.4 + ARCore ships this AAR with a duplicate com.google.ar.core package.
            // The project includes a fixed copy under Assets/Plugins/Android with a unique manifest package.
            importer.SetCompatibleWithPlatform(BuildTarget.Android, false);
            importer.SaveAndReimport();
        }

        private static void WarnIfFixedUnityAndroidPermissionsAarIsMissing()
        {
            if (!File.Exists(FixedUnityAndroidPermissionsAar))
            {
                Debug.LogWarning(
                    $"Missing fixed Android permissions plugin at {FixedUnityAndroidPermissionsAar}. " +
                    "Android AR builds may fail at runtime with UnityAndroidPermissions ClassNotFoundException.");
            }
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
