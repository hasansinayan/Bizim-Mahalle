using System;
using UnityEngine;
using Kornaaa.Core;
using Kornaaa.Player;

namespace Kornaaa.Gameplay
{
    public enum OnboardingPromptType
    {
        None = 0,
        SwipeHorizontal = 1,
        SwipeUp = 2,
        SwipeDown = 3
    }

    /// <summary>
    /// İlk 30 saniyelik yazısız (sadece görsel ok/el ikonu + yumuşak yavaşlatma) etkileşimli eğitim.
    /// 4 adım sonunda kesintisiz olarak normal sonsuz koşuya geçer.
    /// </summary>
    public sealed class OnboardingController : MonoBehaviour
    {
        private const string CompletedPrefKey = "Kornaaa_OnboardingDone";

        [Header("Referanslar")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private ChaserController chaserController;

        [Header("Test ve Zamanlama")]
        [Tooltip("Editörde eğitimi her koşuda tekrar test etmek için açık bırak.")]
        [SerializeField] private bool forceTutorialEveryRunInEditor = true;
        [SerializeField] private float slowMoScale = 0.22f;

        [Header("Eğitim Mesafe Tetikleri (TrackGenerator 30m parçalarıyla hizalı)")]
        [SerializeField] private float horizontalTriggerDistance = 44f;
        [SerializeField] private float jumpTriggerDistance = 74f;
        [SerializeField] private float slideTriggerDistance = 104f;
        [SerializeField] private float tutorialFinishDistance = 145f;

        public event Action<OnboardingPromptType> OnPromptChanged;

        public bool IsOnboardingActive { get; private set; }
        public OnboardingPromptType CurrentPrompt { get; private set; } = OnboardingPromptType.None;

        private int _stepIndex;
        private bool _waitingForCorrectSwipe;
        private bool _evaluated;

        private void Awake()
        {
            EnsureEvaluated();
        }

        private void OnEnable()
        {
            if (gameManager != null)
            {
                gameManager.OnRunReset += EvaluateOnboardingState;
                gameManager.OnGameStateChanged += HandleGameStateChanged;
            }
        }

        private void OnDisable()
        {
            Time.timeScale = 1f;

            if (gameManager != null)
            {
                gameManager.OnRunReset -= EvaluateOnboardingState;
                gameManager.OnGameStateChanged -= HandleGameStateChanged;
            }
        }

        public void EnsureEvaluated()
        {
            if (!_evaluated)
            {
                EvaluateOnboardingState();
            }
        }

        private void Update()
        {
            if (!IsOnboardingActive || gameManager == null || gameManager.CurrentState != GameState.Playing)
            {
                return;
            }

            float dist = gameManager.TotalDistanceMeters;

            if (!_waitingForCorrectSwipe)
            {
                if (_stepIndex == 0 && dist >= horizontalTriggerDistance)
                {
                    BeginPrompt(OnboardingPromptType.SwipeHorizontal);
                }
                else if (_stepIndex == 1 && dist >= jumpTriggerDistance)
                {
                    BeginPrompt(OnboardingPromptType.SwipeUp);
                }
                else if (_stepIndex == 2 && dist >= slideTriggerDistance)
                {
                    BeginPrompt(OnboardingPromptType.SwipeDown);
                }
                else if (_stepIndex == 3 && dist >= tutorialFinishDistance)
                {
                    CompleteOnboarding();
                }
            }
        }

        public void EvaluateOnboardingState()
        {
            _evaluated = true;
            Time.timeScale = 1f;
            _stepIndex = 0;
            _waitingForCorrectSwipe = false;

            bool alreadyDone = PlayerPrefs.GetInt(CompletedPrefKey, 0) == 1;
#if UNITY_EDITOR
            if (forceTutorialEveryRunInEditor)
            {
                alreadyDone = false;
            }
#endif

            IsOnboardingActive = !alreadyDone;
            SetPrompt(OnboardingPromptType.None);
        }

        public void NotifyPlayerSwipe(SwipeDirection direction)
        {
            if (!IsOnboardingActive || !_waitingForCorrectSwipe)
            {
                return;
            }

            bool matched = CurrentPrompt switch
            {
                OnboardingPromptType.SwipeHorizontal => direction == SwipeDirection.Left || direction == SwipeDirection.Right,
                OnboardingPromptType.SwipeUp => direction == SwipeDirection.Up,
                OnboardingPromptType.SwipeDown => direction == SwipeDirection.Down,
                _ => false
            };

            if (!matched)
            {
                return;
            }

            _waitingForCorrectSwipe = false;
            Time.timeScale = 1f;
            _stepIndex++;
            SetPrompt(OnboardingPromptType.None);

            // 3 temel hareket öğrenildikten sonra kovalayan kısa bir görünüm verir
            if (_stepIndex == 3 && chaserController != null)
            {
                chaserController.PlayBriefCameo(3.0f);
            }
        }

        private void BeginPrompt(OnboardingPromptType promptType)
        {
            _waitingForCorrectSwipe = true;
            Time.timeScale = slowMoScale;
            SetPrompt(promptType);
        }

        private void CompleteOnboarding()
        {
            IsOnboardingActive = false;
            _waitingForCorrectSwipe = false;
            Time.timeScale = 1f;
            SetPrompt(OnboardingPromptType.None);

            PlayerPrefs.SetInt(CompletedPrefKey, 1);
            PlayerPrefs.Save();
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (state != GameState.Playing)
            {
                Time.timeScale = 1f;
                SetPrompt(OnboardingPromptType.None);
            }
        }

        private void SetPrompt(OnboardingPromptType promptType)
        {
            CurrentPrompt = promptType;
            OnPromptChanged?.Invoke(promptType);
        }
    }
}
