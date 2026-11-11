using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RunnerGame.EditorTools
{
    // Single source of truth for the Play Store build settings.
    // Batch mode: Unity.exe -batchmode -quit -projectPath . -executeMethod RunnerGame.EditorTools.AndroidRelease.BuildReleaseBundle
    public static class AndroidRelease
    {
        public const string ApplicationId = "com.tuncgames.tiltmaze";
        public const string ProductName = "Tilt Maze";
        public const string CompanyName = "TuncGames";
        public const string VersionName = "1.0.0";
        public const int VersionCode = 1;
        private const string IconFolder = "Assets/Art/Icons/";
        private const string GameConfigPath = "Assets/Levels/GameConfig.asset";
        private const int ExpectedLevels = 20;
        private static readonly Color Navy = new Color(14f / 255f, 24f / 255f, 42f / 255f);

        [MenuItem("Tools/Android/Apply Play Store Settings")]
        public static void Configure()
        {
            var android = NamedBuildTarget.Android;
            PlayerSettings.companyName = CompanyName;
            PlayerSettings.productName = ProductName;
            PlayerSettings.SetApplicationIdentifier(android, ApplicationId);
            PlayerSettings.bundleVersion = VersionName;
            PlayerSettings.Android.bundleVersionCode = VersionCode;

            // API 25 (Android 7.1) is the lowest level Unity 6.3 supports; it still covers nearly all active devices.
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            // Google Play requires API 36 for new apps and updates since 31 Aug 2026.
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;

            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures =
                AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64 | AndroidArchitecture.X86_64;
            PlayerSettings.SetManagedStrippingLevel(android, ManagedStrippingLevel.Low);
            PlayerSettings.stripEngineCode = true;
            PlayerSettings.Android.minifyRelease = true;
            PlayerSettings.Android.minifyDebug = false;

            // Tilt controls are calibrated for one fixed landscape orientation.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            PlayerSettings.runInBackground = false;
            PlayerSettings.Android.forceInternetPermission = false;
            PlayerSettings.Android.forceSDCardPermission = false;
            PlayerSettings.Android.renderOutsideSafeArea = true; // UI is kept inside Screen.safeArea by SafeArea.cs
            PlayerSettings.Android.resizeableActivity = false;
            PlayerSettings.Android.preferredInstallLocation = AndroidPreferredInstallLocation.Auto;

            ConfigureIcons();
            ConfigureSplash();
            EditorUserBuildSettings.buildAppBundle = true;
            AssetDatabase.SaveAssets();
            Debug.Log("Play Store settings applied: " + ApplicationId + " " + VersionName + " (" + VersionCode + ")");
        }

        private static Texture2D Icon(string name)
        {
            string path = IconFolder + name + ".png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer == null) throw new FileNotFoundException("Missing icon. Run Tools/Make-StoreArt.py first.", path);
            bool sprite = name == "icon_legacy";
            if (importer.textureCompression != TextureImporterCompression.Uncompressed ||
                importer.textureType != (sprite ? TextureImporterType.Sprite : TextureImporterType.Default))
            {
                importer.textureType = sprite ? TextureImporterType.Sprite : TextureImporterType.Default;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.maxTextureSize = 1024;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static void ConfigureIcons()
        {
            var android = NamedBuildTarget.Android;
            // Unity 6.3 deprecated the Round/Legacy icon kinds; adaptive layers are the only input.
            Texture2D background = Icon("icon_background"), foreground = Icon("icon_foreground");
            Icon("icon_legacy"); // imported as the splash logo sprite
            PlatformIcon[] adaptive = PlayerSettings.GetPlatformIcons(android, AndroidPlatformIconKind.Adaptive);
            foreach (PlatformIcon icon in adaptive) icon.SetTextures(background, foreground);
            PlayerSettings.SetPlatformIcons(android, AndroidPlatformIconKind.Adaptive, adaptive);
        }

        private static void ConfigureSplash()
        {
            Sprite logo = AssetDatabase.LoadAssetAtPath<Sprite>(IconFolder + "icon_legacy.png");
            PlayerSettings.SplashScreen.show = true;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.SplashScreen.backgroundColor = Navy;
            PlayerSettings.SplashScreen.drawMode = PlayerSettings.SplashScreen.DrawMode.AllSequential;
            PlayerSettings.SplashScreen.logos = logo == null ? new PlayerSettings.SplashScreenLogo[0] :
                new[] { PlayerSettings.SplashScreenLogo.Create(1.5f, logo) };
            PlayerSettings.SplashScreen.animationMode = PlayerSettings.SplashScreen.AnimationMode.Dolly;
        }

        private static string[] Scenes() => EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();

        private static string Argument(string name, string fallback)
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, name);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }

        private static void Build(string path, bool bundle, BuildOptions options)
        {
            Configure();
            // Guard: the shipped campaign must contain every level and pass the runtime validation.
            AssetDatabase.ImportAsset(GameConfigPath, ImportAssetOptions.ForceUpdate);
            var config = AssetDatabase.LoadAssetAtPath<GameConfig>(GameConfigPath);
            if (config == null || config.levels == null || config.levels.Length != ExpectedLevels)
                throw new BuildFailedException("GameConfig has " + (config?.levels?.Length ?? 0) + " levels, expected " + ExpectedLevels);
            config.Validate();
            Debug.Log("Campaign check passed: " + config.levels.Length + " levels.");
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
            EditorUserBuildSettings.buildAppBundle = bundle;
            EditorUserBuildSettings.development = (options & BuildOptions.Development) != 0;
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = Scenes(),
                locationPathName = path,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = options
            });
            Debug.Log("Build " + report.summary.result + ": " + path + " (" + report.summary.totalSize / (1024 * 1024f) + " MB)");
            EditorUserBuildSettings.development = false;
            EditorUserBuildSettings.buildAppBundle = true;
            if (Application.isBatchMode && report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
        }

        [MenuItem("Tools/Android/Build Debug APK")]
        public static void BuildDebugApk() =>
            Build(Argument("-output", "Builds/Android/TiltMaze-debug.apk"), false, BuildOptions.Development);

        [MenuItem("Tools/Android/Build Release AAB")]
        public static void BuildReleaseBundle() =>
            Build(Argument("-output", "Builds/Android/TiltMaze-" + VersionName + ".aab"), true, BuildOptions.None);
    }
}
