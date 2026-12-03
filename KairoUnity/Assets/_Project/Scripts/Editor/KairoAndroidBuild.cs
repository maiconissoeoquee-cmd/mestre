using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace Kairo.EditorTools
{
    /// <summary>Prepara e gera um APK ARM64. Requer Android Build Support instalado no Unity Hub.</summary>
    public static class KairoAndroidBuild
    {
        private const string PackageId = "com.kairo.ecosdoki";
        private const string OutputPath = "Builds/Android/KAIRO-Ecos-do-Ki.apk";

        [MenuItem("KAIRO/Android/1 - Configurar projeto para APK")]
        public static void ConfigureAndroid()
        {
            PlayerSettings.productName = "KAIRO: Ecos do Ki";
            PlayerSettings.companyName = "MESTRE Studio";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageId);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.gcIncremental = true;

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,
                new GraphicsDeviceType[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });

            EditorUserBuildSettings.buildAppBundle = false;
            AssetDatabase.SaveAssets();

            Debug.Log("Configuração Android aplicada: APK, IL2CPP, ARM64, orientação horizontal. " +
                      "No Player Settings, confirme Active Input Handling = Both para os botões touch da UI.");
        }

        [MenuItem("KAIRO/Android/2 - Gerar APK")]
        public static void BuildApk()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                Debug.LogError("Android Build Support não está instalado. No Unity Hub, adicione Android Build Support, Android SDK & NDK Tools e OpenJDK.");
                return;
            }

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
                if (!switched)
                {
                    Debug.LogError("Não foi possível trocar para Android. Confira os módulos instalados no Unity Hub.");
                    return;
                }
            }

            string[] scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();

            if (scenes.Length == 0)
            {
                Debug.LogError("Nenhuma cena habilitada. Use KAIRO > World > Gerar cena inicial Hoshimura primeiro.");
                return;
            }

            ConfigureAndroid();
            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = OutputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log("APK criado com sucesso em: " + Path.GetFullPath(OutputPath) +
                          " | Tamanho: " + (report.summary.totalSize / (1024f * 1024f)).ToString("F1") + " MB");
            }
            else
            {
                Debug.LogError("Build Android não concluído. Resultado: " + report.summary.result +
                               ". Abra Window > General > Console para ver o erro completo.");
            }
        }
    }
}
