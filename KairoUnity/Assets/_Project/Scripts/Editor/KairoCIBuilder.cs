using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace Kairo.EditorTools
{
    /// <summary>
    /// Build determinístico chamado pelo GameCI no GitHub Actions.
    /// Gera URP e Hoshimura no runner, configura Android e falha com erro explícito.
    /// </summary>
    public static class KairoCIBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/Regions/Hoshimura_Blockout.unity";
        private const string PackageId = "com.kairo.ecosdoki";
        private const string ArtifactRelativePath = "build/Android/KAIRO-Ecos-do-Ki.apk";

        public static void BuildAndroid()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
                throw new BuildFailedException("Android Build Support não está disponível nesta imagem do runner.");

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                throw new BuildFailedException("GameCI precisa iniciar o Editor com targetPlatform=Android antes de chamar KairoCIBuilder.BuildAndroid.");

            KairoProjectSetup.EnsureUrpPipeline();
            KairoWorldGenerator.GenerateHoshimura();
            ApplyAndroidSettings();

            if (!File.Exists(ScenePath))
                throw new BuildFailedException("A cena Hoshimura não foi criada: " + ScenePath);

            string[] scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled && !string.IsNullOrEmpty(scene.path))
                .Select(scene => scene.path)
                .ToArray();

            if (!scenes.Contains(ScenePath))
                throw new BuildFailedException("Hoshimura_Blockout não está na lista de cenas habilitadas.");

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string workspaceRoot = Directory.GetParent(projectRoot).FullName;
            string outputPath = Path.GetFullPath(Path.Combine(workspaceRoot, ArtifactRelativePath));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new BuildFailedException(
                    "Build Android falhou: " + report.summary.result +
                    ". Erros registrados pelo Unity: " + report.summary.totalErrors +
                    ". Verifique o log do GameCI.");
            }

            Debug.Log(
                "KAIRO APK GERADO: " + outputPath +
                " | " + (report.summary.totalSize / (1024f * 1024f)).ToString("F1") + " MB");
        }

        private static void ApplyAndroidSettings()
        {
            PlayerSettings.productName = "KAIRO: Ecos do Ki";
            PlayerSettings.companyName = "MESTRE Studio";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageId);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.gcIncremental = true;

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(
                BuildTarget.Android,
                new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });

            EditorUserBuildSettings.buildAppBundle = false;
        }
    }
}
