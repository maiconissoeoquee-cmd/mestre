using UnityEngine;

namespace Kairo.Core
{
    /// <summary>Serviço persistente. Uma instância na primeira cena; não duplique nas regiões.</summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class GameBootstrap : MonoBehaviour
    {
        private static GameBootstrap instance;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = Application.isMobilePlatform ? 60 : 120;
        }

        private void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }
    }
}
