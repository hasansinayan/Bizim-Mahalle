using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Kornaaa.Core
{
    /// <summary>
    /// Düşük-orta seviye Android telefonlarda sabit 60 FPS sağlamak için RAM ve donanım
    /// profiline göre URP Render Scale, MSAA ve uyku modu ayarlarını açılışta otomatik uygular.
    /// </summary>
    public sealed class PerformanceBootstrap : MonoBehaviour
    {
        [SerializeField] private int targetFps = 60;
        [SerializeField] private int lowRamThresholdMb = 3500;
        [SerializeField] [Range(0.7f, 1.0f)] private float lowEndRenderScale = 0.85f;
        [SerializeField] [Range(0.85f, 1.0f)] private float midHighRenderScale = 1.0f;

        private void Awake()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = targetFps;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            ApplyUrpTier();
        }

        private void ApplyUrpTier()
        {
            if (GraphicsSettings.currentRenderPipeline is not UniversalRenderPipelineAsset urp)
            {
                return;
            }

            bool isLowEndDevice = SystemInfo.systemMemorySize > 0 && SystemInfo.systemMemorySize <= lowRamThresholdMb;

            urp.renderScale = isLowEndDevice ? lowEndRenderScale : midHighRenderScale;
            urp.msaaSampleCount = isLowEndDevice ? 1 : 2;
            urp.shadowDistance = isLowEndDevice ? 0f : 28f;
        }
    }
}
