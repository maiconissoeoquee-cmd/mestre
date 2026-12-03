using UnityEngine;

namespace Kairo.Settings
{
    /// <summary>Preset base: PC prioriza apresentação; Android usa qualidade alta ajustável.</summary>
    public sealed class KairoQualityBootstrap : MonoBehaviour
    {
        [SerializeField] private bool applyOnAwake = true;
        [SerializeField, Range(30, 240)] private int desktopFrameRate = 120;
        [SerializeField, Range(30, 120)] private int androidFrameRate = 60;
        [SerializeField, Min(20f)] private float desktopShadowDistance = 180f;
        [SerializeField, Min(10f)] private float androidShadowDistance = 70f;

        private void Awake()
        {
            if (applyOnAwake)
                ApplyPlatformDefaults();
        }

        public void ApplyPlatformDefaults()
        {
            bool mobile = Application.isMobilePlatform;
            QualitySettings.vSyncCount = mobile ? 0 : 1;
            Application.targetFrameRate = mobile ? androidFrameRate : desktopFrameRate;
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowResolution = mobile ? ShadowResolution.High : ShadowResolution.VeryHigh;
            QualitySettings.shadowCascades = mobile ? 2 : 4;
            QualitySettings.shadowDistance = mobile ? androidShadowDistance : desktopShadowDistance;
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
            QualitySettings.lodBias = mobile ? 1.5f : 2.5f;
            QualitySettings.maximumLODLevel = 0;
            QualitySettings.realtimeReflectionProbes = !mobile;
        }
    }
}
