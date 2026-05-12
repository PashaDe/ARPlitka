using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ARPlitka.App.Editor
{
    [InitializeOnLoad]
    public static class BootstrapSceneSaver
    {
        private const string ScenePath = "Assets/_Project/App/Scenes/Bootstrap.unity";

        static BootstrapSceneSaver()
        {
            EditorApplication.delayCall += SaveCurrentBootstrapSceneIfNeeded;
        }

        [MenuItem("AR Plitka/Save Bootstrap Scene")]
        public static void SaveCurrentBootstrapScene()
        {
            EnsureSceneFolderExists();
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
            AssetDatabase.Refresh();
            Debug.Log($"Saved bootstrap scene to {ScenePath}");
        }

        private static void SaveCurrentBootstrapSceneIfNeeded()
        {
            var activeScene = EditorSceneManager.GetActiveScene();
            if (!string.IsNullOrEmpty(activeScene.path) || GameObject.Find("App") == null)
            {
                return;
            }

            SaveCurrentBootstrapScene();
        }

        private static void EnsureSceneFolderExists()
        {
            const string root = "Assets/_Project";
            const string app = "Assets/_Project/App";
            const string scenes = "Assets/_Project/App/Scenes";

            if (!AssetDatabase.IsValidFolder(root))
            {
                AssetDatabase.CreateFolder("Assets", "_Project");
            }

            if (!AssetDatabase.IsValidFolder(app))
            {
                AssetDatabase.CreateFolder(root, "App");
            }

            if (!AssetDatabase.IsValidFolder(scenes))
            {
                AssetDatabase.CreateFolder(app, "Scenes");
            }

            Directory.CreateDirectory(scenes);
        }
    }
}
