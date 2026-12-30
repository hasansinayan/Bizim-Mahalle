#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Kornaaa.EditorTools
{
    /// <summary>
    /// Bilgisayarsız bulut derleme (GitHub Actions + GameCI ve Unity Build Automation) giriş noktası.
    /// Derlemeden önce sahneyi, URP ayarlarını, prefabları ve Android 64-bit / New Input System
    /// yapılandırmasını otomatik oluşturur ve .apk veya .aab üretir.
    /// </summary>
    public static class CloudBuild
    {
        /// <summary>
        /// Unity Build Automation (cloud.unity.com) Pre-Export Method olarak da doğrudan kullanılabilir.
        /// </summary>
        public static void PrepareProjectForCloudBuild()
        {
            ConfigureAndroidPlayerSettings();
            BizimMahalleSetupWizard.BuildEntireProjectAndScene(silent: true);
        }

        /// <summary>
        /// GameCI (game-ci/unity-builder@v4) custom buildMethod giriş noktası.
        /// </summary>
        public static void PerformBuild()
        {
            PrepareProjectForCloudBuild();

            string[] args = Environment.GetCommandLineArgs();
            string customBuildPath = GetArgValue(args, "-customBuildPath");
            bool buildAppBundle = HasArg(args, "-androidAppBundle") ||
                                  string.Equals(GetArgValue(args, "-buildAppBundle"), "true", StringComparison.OrdinalIgnoreCase) ||
                                  (!string.IsNullOrEmpty(customBuildPath) && customBuildPath.EndsWith(".aab", StringComparison.OrdinalIgnoreCase));

            EditorUserBuildSettings.buildAppBundle = buildAppBundle;

            string extension = buildAppBundle ? ".aab" : ".apk";
            string outputPath = string.IsNullOrEmpty(customBuildPath)
                ? $"build/Android/BizimMahalle{extension}"
                : customBuildPath;

            if (!outputPath.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
            {
                if (Directory.Exists(outputPath) || !Path.HasExtension(outputPath))
                {
                    outputPath = Path.Combine(outputPath, $"BizimMahalle{extension}");
                }
            }

            string dir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { BizimMahalleSetupWizard.ScenePath },
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            Debug.Log($"[Bizim Mahalle CloudBuild] Derleme başlıyor → {outputPath} (AAB: {buildAppBundle})");
            BuildReport report = BuildPipeline.BuildPlayer(options);

            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new Exception($"[Bizim Mahalle CloudBuild] Derleme başarısız: {report.summary.result} ({report.summary.totalErrors} hata)");
            }

            Debug.Log($"[Bizim Mahalle CloudBuild] Derleme başarılı! Çıktı: {outputPath} ({report.summary.totalSize / (1024f * 1024f):F2} MB)");
        }

        private static void ConfigureAndroidPlayerSettings()
        {
            PlayerSettings.productName = "Bizim Mahalle";
            PlayerSettings.companyName = "BizimMahalleStudio";
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.Android.bundleVersionCode = 1;

            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.bizimmahalle.game");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

            // Unity 6 New Input System'in mobil dokunmatikte kesin aktif olması için Both (2) ayarla
            var settingsAssets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (settingsAssets != null && settingsAssets.Length > 0)
            {
                SerializedObject so = new SerializedObject(settingsAssets[0]);
                SerializedProperty inputProp = so.FindProperty("activeInputHandler");
                if (inputProp != null && inputProp.intValue != 2)
                {
                    inputProp.intValue = 2; // 0 = Old, 1 = New, 2 = Both
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }
        }

        private static bool HasArg(string[] args, string flag)
        {
            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], flag, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static string GetArgValue(string[] args, string key)
        {
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], key, StringComparison.OrdinalIgnoreCase))
                {
                    return args[i + 1];
                }
            }

            return string.Empty;
        }
    }
}
#endif
