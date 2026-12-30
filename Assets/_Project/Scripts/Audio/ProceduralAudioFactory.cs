using UnityEngine;

namespace Kornaaa.Audio
{
    /// <summary>
    /// %100 özgün, telifsiz ve sıfır dış dosya bağımlı prosedürel SFX üreticisi.
    /// AudioManager'da ses klibi boş bırakılan yuvaları çalışma anında temiz arcade sesleriyle doldurur;
    /// gerçek/kayıtlı AudioClip atandığında otomatik olarak yerini ona bırakır.
    /// </summary>
    public static class ProceduralAudioFactory
    {
        private const int SampleRate = 22050;

        public static AudioClip CreateSimitPickup()
        {
            return BuildClip("Proc_Simit", 0.14f, (t, dur) =>
            {
                float env = Mathf.Exp(-t * 22f);
                float freq = Mathf.Lerp(880f, 1320f, t / dur);
                return Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.45f;
            });
        }

        public static AudioClip CreatePowerUpPickup()
        {
            return BuildClip("Proc_PowerUp", 0.34f, (t, dur) =>
            {
                float env = Mathf.Sin(Mathf.PI * (t / dur));
                float step = t < 0.11f ? 523.25f : (t < 0.22f ? 659.25f : 783.99f);
                return (Mathf.Sin(2f * Mathf.PI * step * t) + 0.35f * Mathf.Sin(4f * Mathf.PI * step * t)) * env * 0.35f;
            });
        }

        public static AudioClip CreateNazarBreak()
        {
            return BuildClip("Proc_NazarBreak", 0.28f, (t, dur) =>
            {
                float env = Mathf.Exp(-t * 14f);
                float shimmer = Mathf.Sin(2f * Mathf.PI * 1650f * t) * 0.4f +
                                Mathf.Sin(2f * Mathf.PI * 2420f * t) * 0.3f;
                float sparkle = (Mathf.PerlinNoise(t * 400f, 0.5f) * 2f - 1f) * 0.35f;
                return (shimmer + sparkle) * env * 0.45f;
            });
        }

        public static AudioClip CreateNearMiss()
        {
            return BuildClip("Proc_NearMiss", 0.20f, (t, dur) =>
            {
                float p = t / dur;
                float env = Mathf.Sin(Mathf.PI * p);
                float freq = Mathf.Lerp(360f, 920f, p);
                return Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.4f;
            });
        }

        public static AudioClip CreateDolmusHorn()
        {
            // İki kısa komik "düt-düt!" korna tonu
            return BuildClip("Proc_DolmusHorn", 0.34f, (t, dur) =>
            {
                bool firstBeep = t >= 0.0f && t <= 0.12f;
                bool secondBeep = t >= 0.18f && t <= 0.32f;
                if (!firstBeep && !secondBeep) return 0f;

                float wave = Mathf.Sin(2f * Mathf.PI * 415f * t) * 0.55f +
                             Mathf.Sin(2f * Mathf.PI * 523f * t) * 0.35f +
                             Mathf.Sin(2f * Mathf.PI * 830f * t) * 0.15f;
                return Mathf.Clamp(wave * 1.4f, -1f, 1f) * 0.35f;
            });
        }

        public static AudioClip CreateCrash()
        {
            return BuildClip("Proc_Crash", 0.32f, (t, dur) =>
            {
                float env = Mathf.Exp(-t * 11f);
                float thud = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(150f, 45f, t / dur) * t) * 0.7f;
                float noise = (Mathf.PerlinNoise(t * 900f, 1.3f) * 2f - 1f) * 0.5f;
                return (thud + noise) * env * 0.55f;
            });
        }

        public static AudioClip CreateUiClick()
        {
            return BuildClip("Proc_UiClick", 0.06f, (t, dur) =>
            {
                float env = Mathf.Exp(-t * 55f);
                return Mathf.Sin(2f * Mathf.PI * 740f * t) * env * 0.35f;
            });
        }

        private static AudioClip BuildClip(string name, float durationSeconds, System.Func<float, float, float> sampleFunc)
        {
            int sampleCount = Mathf.Max(1, Mathf.RoundToInt(SampleRate * durationSeconds));
            float[] data = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / SampleRate;
                data[i] = Mathf.Clamp(sampleFunc(t, durationSeconds), -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, sampleCount, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
