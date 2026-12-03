using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace Kairo.EditorTools
{
    /// <summary>Prepara e gera APK ARM64. Requer os módulos Android instalados pelo Unity Hub.</summary>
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

            Debug.Log("Configuração Android aplicada: APK, IL2CPP, ARM64 e orientação horizontal. " +
                      "Confirme Active Input Handling = Both em Edit > Project Settings > Player.");
        }

        [MenuItem("KAIRO/Android/2 - Gerar APK")]
        public static void BuildApk()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                Debug.LogError("Android Build Support não está instalado. No Unity Hub, adicione Android Build Support, Android SDK & NDK Tools e OpenJDK.");
                return;
            }

            // A troca de plataforma pode recarregar o domínio do Editor.
            // Por segurança, não iniciamos BuildPlayer no mesmo clique da troca.
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(
                    BuildTargetGroup.Android, BuildTarget.Android);

                if (!switched)
                {
                    Debug.LogError("Não foi possível trocar para Android. Confira os módulos instalados no Unity Hub.");
                    return;
                }

                Debug.Log("Plataforma alterada para Android. Aguarde o Editor terminar a importação e execute KAIRO > Android > 2 - Gerar APK novamente.");
                return;
            }

            string[] scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();

            if (scenes.Length == 0)
            {
                Debug.LogError("Nenhuma cena habilitada. Execute KAIRO > World > Gerar cena inicial Hoshimura primeiro.");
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
                Debug.Log("APK criado: " + Path.GetFullPath(OutputPath) +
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
