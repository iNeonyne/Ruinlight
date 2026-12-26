using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Eclipsia.Editor
{
    /// <summary>
    /// Permanent Android APK build entry point (integrator ticket).
    /// Menu: Eclipsia/Build/Android APK. Batchmode:
    ///   Unity -batchmode -quit -projectPath . \
    ///     -executeMethod Eclipsia.Editor.AndroidBuild.BuildAndroidApk \
    ///     -apkPath /abs/path/Eclipsia.apk
    /// Default output: Builds/Eclipsia-&lt;bundleVersion&gt;.apk (gitignored).
    /// Exit code 0 only on a succeeded build; 1 on failure. This script
    /// never publishes, uploads or sends the APK anywhere - publishing
    /// or sending a build needs Neonyne's explicit go for that build.
    ///
    /// GRADLE_USER_HOME note (learned from the first APK proof): Unity's
    /// bundled Gradle must use a writable, persistent GRADLE_USER_HOME
    /// or dependency resolution re-downloads (and can fail outright in
    /// sandboxed/CI homes where ~/.gradle is not writable). If the
    /// variable is unset, this script points it at
    /// ~/.gradle-eclipsia for the build process and logs that it did.
    /// In restricted-network environments the proxy/mirror config also
    /// lives in $GRADLE_USER_HOME/gradle.properties - that file is
    /// machine-local toolchain state, never committed to this repo.
    /// Set GRADLE_USER_HOME explicitly in CI to control the cache.
    /// </summary>
    public static class AndroidBuild
    {
        [MenuItem("Eclipsia/Build/Android APK")]
        public static void BuildAndroidApkMenu()
        {
            BuildResult result = Build(DefaultApkPath());
            if (result != BuildResult.Succeeded)
                EditorUtility.DisplayDialog("Eclipsia Android build",
                    "Build " + result + ". See Console for the report.",
                    "OK");
        }

        /// <summary>Batchmode entry point; exits with the build verdict.</summary>
        public static void BuildAndroidApk()
        {
            string apkPath = ArgValue("-apkPath");
            if (string.IsNullOrEmpty(apkPath)) apkPath = DefaultApkPath();
            apkPath = Path.GetFullPath(apkPath);
            BuildResult result;
            try
            {
                result = Build(apkPath);
            }
            catch (Exception e)
            {
                Debug.LogError("[EclipsiaBuild] Android build threw: " + e);
                result = BuildResult.Failed;
            }
            Debug.Log("[EclipsiaBuild] Android APK build " + result
                + ": " + apkPath);
            EditorApplication.Exit(result == BuildResult.Succeeded ? 0 : 1);
        }

        private static BuildResult Build(string apkPath)
        {
            EnsureGradleUserHome();
            Directory.CreateDirectory(Path.GetDirectoryName(apkPath));

            // Deterministic Android config, set on every build so a
            // drifted ProjectSettings cannot silently change the proof:
            // IL2CPP + ARM64 (POCO X6 Pro), no AAB (APK proof builds).
            PlayerSettings.SetScriptingBackend(
                NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures =
                AndroidArchitecture.ARM64;
            EditorUserBuildSettings.buildAppBundle = false;

            string[] scenes = EnabledScenes();
            if (scenes.Length == 0)
            {
                Debug.LogError("[EclipsiaBuild] No enabled scenes in "
                    + "EditorBuildSettings; refusing to build an empty APK.");
                return BuildResult.Failed;
            }

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = apkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None,
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            Debug.Log("[EclipsiaBuild] result=" + summary.result
                + " size=" + summary.totalSize + " bytes"
                + " errors=" + summary.totalErrors
                + " warnings=" + summary.totalWarnings
                + " time=" + summary.totalTime);
            return summary.result;
        }

        private static string[] EnabledScenes()
        {
            var scenes = new System.Collections.Generic.List<string>();
            foreach (EditorBuildSettingsScene scene
                     in EditorBuildSettings.scenes)
                if (scene.enabled) scenes.Add(scene.path);
            return scenes.ToArray();
        }

        private static string DefaultApkPath()
        {
            string projectRoot = Path.GetFullPath(
                Path.Combine(Application.dataPath, ".."));
            return Path.Combine(projectRoot, "Builds",
                "Eclipsia-" + PlayerSettings.bundleVersion + ".apk");
        }

        private static void EnsureGradleUserHome()
        {
            string current = Environment.GetEnvironmentVariable(
                "GRADLE_USER_HOME");
            if (!string.IsNullOrEmpty(current))
            {
                Debug.Log("[EclipsiaBuild] GRADLE_USER_HOME=" + current);
                return;
            }
            string home = Environment.GetFolderPath(
                Environment.SpecialFolder.UserProfile);
            string fallback = Path.Combine(home, ".gradle-eclipsia");
            Directory.CreateDirectory(fallback);
            Environment.SetEnvironmentVariable("GRADLE_USER_HOME", fallback);
            Debug.LogWarning("[EclipsiaBuild] GRADLE_USER_HOME was unset; "
                + "using " + fallback + " for this build. Set it "
                + "explicitly to control the Gradle cache (see "
                + "AndroidBuild.cs header).");
        }

        private static string ArgValue(string flag)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < args.Length; i++)
                if (args[i] == flag) return args[i + 1];
            return null;
        }
    }
}
