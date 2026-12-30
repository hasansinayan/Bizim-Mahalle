using System;
using UnityEngine;
using Kornaaa.Gameplay;
using Kornaaa.Player;

namespace Kornaaa.Core
{
    /// <summary>
    /// Koşu döngüsü, RunBalanceConfig tabanlı kademeli hız eğrisi, güçlendirici/yetenek çarpanları,
    /// duraklatma, ödüllü devam (Revive), skor, simit ve yetenek barını yöneten merkez sınıf.
    /// </summary>
    public sealed class GameManager : MonoBehaviour
    {
        [Header("Performans")]
        [SerializeField] private int targetFrameRate = 60;

        [Header("Denge ve Bağlantılar")]
        [SerializeField] private RunBalanceConfig balanceConfig;
        [SerializeField] private PowerUpManager powerUpManager;
        [SerializeField] private CharacterAbilityController abilityController;

        [Header("Yedek Hız Ayarları (BalanceConfig atanmazsa)")]
        [SerializeField] private float fallbackStartSpeed = 14f;
        [SerializeField] private float fallbackMaxSpeed = 30f;
        [SerializeField] private float fallbackSpeedRampDistance = 2400f;

        public RunBalanceConfig BalanceConfig => balanceConfig;
        public GameState CurrentState { get; private set; } = GameState.Ready;
        public float CurrentSpeed { get; private set; }
        public float BaseSpeed { get; private set; }
        public float TotalDistanceMeters { get; private set; }
        public int RunSimitCount { get; private set; }
        public int CurrentScore => Mathf.FloorToInt(_distanceScore) + _bonusScore;
        public float AbilityCharge01 { get; private set; }

        public event Action<GameState> OnGameStateChanged;
        public event Action OnRunReset;
        public event Action<int> OnSimitCountChanged;

        private float _distanceScore;
        private int _bonusScore;

        private void Awake()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = targetFrameRate;
            BaseSpeed = EvaluateBaseSpeed(0f);
            CurrentSpeed = BaseSpeed;
        }

        private void Start()
        {
            SetState(GameState.Ready);
        }

        private void Update()
        {
            if (CurrentState != GameState.Playing)
            {
                return;
            }

            float dt = Time.deltaTime;
            BaseSpeed = EvaluateBaseSpeed(TotalDistanceMeters);

            float powerUpSpeedMult = powerUpManager != null ? powerUpManager.ActiveSpeedMultiplier : 1f;
            float abilitySpeedMult = abilityController != null ? abilityController.SpeedMultiplier : 1f;
            int scoreMult = powerUpManager != null ? powerUpManager.ActiveScoreMultiplier : 1;

            CurrentSpeed = BaseSpeed * Mathf.Max(powerUpSpeedMult, abilitySpeedMult);
            float deltaMeters = CurrentSpeed * dt;
            TotalDistanceMeters += deltaMeters;
            _distanceScore += deltaMeters * 2f * scoreMult;
        }

        public void StartRun()
        {
            if (CurrentState == GameState.Playing) return;
            if (CurrentState == GameState.GameOver) ResetRunState();

            Time.timeScale = 1f;
            BaseSpeed = EvaluateBaseSpeed(TotalDistanceMeters);
            CurrentSpeed = BaseSpeed;
            SetState(GameState.Playing);
        }

        public void TriggerGameOver()
        {
            if (CurrentState != GameState.Playing) return;
            Time.timeScale = 1f;
            CurrentSpeed = 0f;
            SetState(GameState.GameOver);
        }

        public void RestartRun()
        {
            ResetRunState();
            BaseSpeed = EvaluateBaseSpeed(0f);
            CurrentSpeed = BaseSpeed;
            SetState(GameState.Playing);
        }

        public void ReviveRun()
        {
            if (CurrentState != GameState.GameOver) return;
            Time.timeScale = 1f;
            BaseSpeed = EvaluateBaseSpeed(TotalDistanceMeters);
            CurrentSpeed = BaseSpeed;
            SetState(GameState.Playing);
        }

        public void SetPaused(bool paused)
        {
            if (paused && CurrentState == GameState.Playing)
            {
                Time.timeScale = 0f;
                SetState(GameState.Paused);
            }
            else if (!paused && CurrentState == GameState.Paused)
            {
                Time.timeScale = 1f;
                SetState(GameState.Playing);
            }
        }

        public void ReturnToMenu()
        {
            ResetRunState();
            SetState(GameState.Ready);
        }

        public void AddSimit(int amount = 1)
        {
            if (amount <= 0) return;
            RunSimitCount += amount;
            float abilityGain = balanceConfig != null ? balanceConfig.abilityChargePerSimit : 0.02f;
            AddAbilityCharge(abilityGain * amount);
            OnSimitCountChanged?.Invoke(RunSimitCount);
        }

        public void AddBonusScore(int points)
        {
            if (points <= 0) return;
            int scoreMult = powerUpManager != null ? powerUpManager.ActiveScoreMultiplier : 1;
            _bonusScore += points * scoreMult;
        }

        public void AddAbilityCharge(float delta)
        {
            if (delta <= 0f) return;
            AbilityCharge01 = Mathf.Clamp01(AbilityCharge01 + delta);
        }

        public bool TryConsumeFullAbilityCharge()
        {
            if (AbilityCharge01 < 0.999f) return false;
            AbilityCharge01 = 0f;
            return true;
        }

        private float EvaluateBaseSpeed(float distanceMeters)
        {
            if (balanceConfig != null)
            {
                return balanceConfig.EvaluateBaseSpeed(distanceMeters);
            }

            float t = Mathf.Clamp01(distanceMeters / Mathf.Max(1f, fallbackSpeedRampDistance));
            return Mathf.Lerp(fallbackStartSpeed, fallbackMaxSpeed, t);
        }

        private void ResetRunState()
        {
            Time.timeScale = 1f;
            TotalDistanceMeters = 0f;
            RunSimitCount = 0;
            _distanceScore = 0f;
            _bonusScore = 0;
            AbilityCharge01 = 0f;
            BaseSpeed = EvaluateBaseSpeed(0f);
            CurrentSpeed = BaseSpeed;
            OnRunReset?.Invoke();
            OnSimitCountChanged?.Invoke(0);
        }

        private void SetState(GameState newState)
        {
            CurrentState = newState;
            OnGameStateChanged?.Invoke(newState);
        }
    }
}
