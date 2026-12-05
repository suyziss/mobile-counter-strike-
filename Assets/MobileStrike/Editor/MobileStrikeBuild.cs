#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;\nusing UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace MobileStrike.Editor
{
    public static class MobileStrikeBuild
    {
        public static void PerformAndroidBuild()
        {
            Debug.Log("[Mobile Strike CI] Generating the CoreTest scene...");
            CoreSceneBootstrap.GenerateForBuild();

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            EditorUserBuildSettings.buildAppBundle = false;
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.suyziss.mobilestrike");
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);

            var scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();

            if (scenes.Length == 0)
                throw new BuildFailedException("No enabled scenes were found after CoreTest generation.");

            const string outputDirectory = "build/Android";
            Directory.CreateDirectory(outputDirectory);
            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = Path.Combine(outputDirectory, "MobileStrike.apk"),
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            Debug.Log("[Mobile Strike CI] Starting Android ARM64 IL2CPP build...");
            BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log("[Mobile Strike CI] Build result: " + report.summary.result
                + "; errors: " + report.summary.totalErrors
                + "; warnings: " + report.summary.totalWarnings);

            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
#endif
