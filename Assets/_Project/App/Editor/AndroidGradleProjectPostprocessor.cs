using System.IO;
using UnityEditor.Android;

namespace ARPlitka.App.Editor
{
    public sealed class AndroidGradleProjectPostprocessor : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 0;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            var gradlePath = Path.Combine(path, "build.gradle");
            if (!File.Exists(gradlePath))
            {
                return;
            }

            var lines = File.ReadAllLines(gradlePath);
            lines = System.Array.FindAll(
                lines,
                line => !line.Contains("unityandroidpermissions") ||
                        line.Contains("unityandroidpermissions_fixed"));
            File.WriteAllLines(gradlePath, lines);

            var permissionsAarPath = Path.Combine(path, "libs", "unityandroidpermissions.aar");
            if (File.Exists(permissionsAarPath))
            {
                File.Delete(permissionsAarPath);
            }
        }
    }
}
