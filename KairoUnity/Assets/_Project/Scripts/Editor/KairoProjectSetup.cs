using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Kairo.EditorTools
{
    /// <summary>Cria e atribui o URP Asset caso o projeto ainda não tenha um.</summary>
    public static class KairoProjectSetup
    {
        private const string SettingsFolder = "Assets/_Project/Settings";
        private const string PipelineAssetPath = SettingsFolder + "/KAIRO_URP_Main.asset";

        public static UniversalRenderPipelineAsset EnsureUrpPipeline()
        {
            EnsureProjectFolders();

            UniversalRenderPipelineAsset pipeline =
                AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelineAssetPath);

            if (pipeline == null)
            {
                pipeline = UniversalRenderPipelineAsset.Create();
                if (pipeline == null)
                    throw new System.InvalidOperationException("A Unity não conseguiu criar o URP Asset.");

                ScriptableRendererData rendererData = pipeline.LoadBuiltinRendererData();
                if (rendererData == null)
                    throw new System.InvalidOperationException("O URP não conseguiu inicializar o Universal Renderer.");

                AssetDatabase.CreateAsset(pipeline, PipelineAssetPath);
                EditorUtility.SetDirty(pipeline);
                AssetDatabase.SaveAssets();
            }

            GraphicsSettings.defaultRenderPipeline = pipeline;
            QualitySettings.renderPipeline = pipeline;
            EditorUtility.SetDirty(pipeline);
            AssetDatabase.SaveAssets();

            Debug.Log("KAIRO: URP configurado em Graphics e Quality: " + PipelineAssetPath);
            return pipeline;
        }

        private static void EnsureProjectFolders()
        {
            if (!AssetDatabase.IsValidFolder("Assets/_Project"))
                AssetDatabase.CreateFolder("Assets", "_Project");

            if (!AssetDatabase.IsValidFolder(SettingsFolder))
                AssetDatabase.CreateFolder("Assets/_Project", "Settings");
        }
    }
}
