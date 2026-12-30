using UnityEngine;

namespace Kornaaa.Core
{
    /// <summary>
    /// Hız eğrisi, zorluk ölçeklemesi, güçlendirici süreleri ve kıl payı / tökezleme
    /// denge değerlerini tek yerden yöneten ScriptableObject.
    /// </summary>
    [CreateAssetMenu(fileName = "RunBalanceConfig", menuName = "Kornaaa/Run Balance Config")]
    public sealed class RunBalanceConfig : ScriptableObject
    {
        [Header("Hız Dengesi")]
        public float startSpeed = 14f;
        public float maxSpeed = 32f;
        public float speedRampDistance = 2400f;
        public AnimationCurve speedCurve = new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 1.8f),
            new Keyframe(0.35f, 0.55f, 0.9f, 0.9f),
            new Keyframe(1f, 1f, 0.25f, 0f));

        [Header("Zorluk ve Trafik Yoğunluğu")]
        public float maxDifficultyDistance = 1800f;
        [Range(0.2f, 0.9f)] public float minObstacleChance = 0.45f;
        [Range(0.4f, 0.95f)] public float maxObstacleChance = 0.78f;
        [Range(0f, 0.5f)] public float maxDolmusChance = 0.28f;
        [Range(0f, 0.5f)] public float maxOpeningDoorChance = 0.24f;
        [Range(0f, 0.5f)] public float rampCarChance = 0.22f;

        [Header("Güçlendirici Süreleri ve Çarpanları")]
        public float teaDuration = 4.0f;
        public float teaSpeedMultiplier = 1.65f;
        public int teaScoreMultiplier = 2;
        public float teaEndGraceSeconds = 1.0f;

        public float nazarShockwaveRadius = 18f;
        public float nazarBreakGraceSeconds = 1.25f;

        public float magnetDuration = 8.0f;
        public float magnetRadius = 11.5f;
        public float magnetPullSpeed = 34f;

        public float carpetDuration = 6.0f;
        public float carpetFlightHeight = 4.2f;
        public float carpetSpeedMultiplier = 1.35f;
        public float carpetLandingGraceSeconds = 1.5f;

        [Header("Kıl Payı (Near-Miss) ve Tökezleme")]
        public int nearMissBaseScore = 75;
        public int maxNearMissCombo = 5;
        public float nearMissComboWindow = 3.5f;
        [Range(0.01f, 0.5f)] public float abilityChargePerNearMiss = 0.14f;
        [Range(0.005f, 0.2f)] public float abilityChargePerSimit = 0.02f;
        public float stumbleRecoverySeconds = 5.0f;

        public float EvaluateBaseSpeed(float distanceMeters)
        {
            float t = Mathf.Clamp01(distanceMeters / Mathf.Max(1f, speedRampDistance));
            return Mathf.Lerp(startSpeed, maxSpeed, Mathf.Clamp01(speedCurve.Evaluate(t)));
        }

        public float EvaluateDifficulty01(float distanceMeters)
        {
            return Mathf.Clamp01(distanceMeters / Mathf.Max(1f, maxDifficultyDistance));
        }

        public float EvaluateObstacleChance(float distanceMeters)
        {
            return Mathf.Lerp(minObstacleChance, maxObstacleChance, EvaluateDifficulty01(distanceMeters));
        }
    }
}
