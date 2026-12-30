using System;
using UnityEngine;
using Kornaaa.Core;

namespace Kornaaa.World
{
    /// <summary>
    /// 5 bölüm (Mahalle Arası, Pazar Yeri, Sahil Yolu, Köprü Trafiği, Gece Sanayisi)
    /// arasında mesafeye göre akıcı URP ışık/sis/renk geçişi yapar.
    /// </summary>
    public sealed class BiomeManager : MonoBehaviour
    {
        [Header("Referanslar")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private Light directionalLight;
        [SerializeField] private Camera mainCamera;
        [SerializeField] private Material sharedRoadMaterial;

        [Header("Biyom Ayarları")]
        [SerializeField] private BiomeProfile[] biomes;
        [SerializeField] private float metersPerBiome = 550f;
        [SerializeField] private float transitionSpeed = 1.8f;

        public event Action<BiomeProfile> OnBiomeChanged;

        public BiomeProfile CurrentBiome { get; private set; }
        public BiomeProfile[] AllBiomes => biomes;

        private int _startBiomeIndex;
        private int _currentBiomeIndex = -1;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnRunReset += ResetToStartingBiome;
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
            {
                gameManager.OnRunReset -= ResetToStartingBiome;
            }
        }

        private void Start()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            ResetToStartingBiome();
        }

        private void Update()
        {
            if (biomes == null || biomes.Length == 0)
            {
                return;
            }

            if (gameManager != null && gameManager.CurrentState == GameState.Playing)
            {
                int steps = Mathf.FloorToInt(gameManager.TotalDistanceMeters / Mathf.Max(100f, metersPerBiome));
                int targetIndex = (_startBiomeIndex + steps) % biomes.Length;

                if (targetIndex != _currentBiomeIndex)
                {
                    SetActiveBiomeIndex(targetIndex, immediate: false);
                }
            }

            if (CurrentBiome != null)
            {
                BlendAtmosphere(CurrentBiome, Time.deltaTime * transitionSpeed);
            }
        }

        public void SetStartingBiome(BiomeId biomeId)
        {
            if (biomes == null) return;
            for (int i = 0; i < biomes.Length; i++)
            {
                if (biomes[i] != null && biomes[i].biomeId == biomeId)
                {
                    _startBiomeIndex = i;
                    SetActiveBiomeIndex(i, immediate: true);
                    return;
                }
            }
        }

        public void ResetToStartingBiome()
        {
            if (biomes == null || biomes.Length == 0) return;
            int idx = Mathf.Clamp(_startBiomeIndex, 0, biomes.Length - 1);
            SetActiveBiomeIndex(idx, immediate: true);
        }

        private void SetActiveBiomeIndex(int index, bool immediate)
        {
            if (biomes == null || index < 0 || index >= biomes.Length || biomes[index] == null)
            {
                return;
            }

            _currentBiomeIndex = index;
            CurrentBiome = biomes[index];

            if (immediate)
            {
                BlendAtmosphere(CurrentBiome, 1f);
            }

            OnBiomeChanged?.Invoke(CurrentBiome);
        }

        private void BlendAtmosphere(BiomeProfile target, float t)
        {
            t = Mathf.Clamp01(t);

            RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, target.fogColor, t);
            RenderSettings.fogDensity = Mathf.Lerp(RenderSettings.fogDensity, target.fogDensity, t);
            RenderSettings.ambientLight = Color.Lerp(RenderSettings.ambientLight, target.ambientLightColor, t);

            if (directionalLight != null)
            {
                directionalLight.color = Color.Lerp(directionalLight.color, target.sunLightColor, t);
                directionalLight.intensity = Mathf.Lerp(directionalLight.intensity, target.sunLightIntensity, t);
            }

            if (mainCamera != null)
            {
                mainCamera.backgroundColor = Color.Lerp(mainCamera.backgroundColor, target.cameraBackgroundColor, t);
            }

            if (sharedRoadMaterial != null && sharedRoadMaterial.HasProperty(BaseColorId))
            {
                Color currentRoad = sharedRoadMaterial.GetColor(BaseColorId);
                sharedRoadMaterial.SetColor(BaseColorId, Color.Lerp(currentRoad, target.roadColor, t));
            }
        }
    }
}
