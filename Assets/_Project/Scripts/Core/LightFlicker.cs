using LightShadow.Enemy;
using UnityEngine;

namespace LightShadow.Core
{
    // Subtle power flicker for the emergency lamps. Perlin noise instead of a
    // random jitter, so the light breathes like a tired fluorescent tube rather
    // than strobing. Amplitude is low on purpose: atmosphere, not a disco.
    public class LightFlicker : MonoBehaviour
    {
        [Header("Flicker")]
        public float amplitude = 0.14f;
        public float speed = 9f;

        [Header("Dropouts (faulty lamps)")]
        // User brief 2026-11-27: lamps that flicker or switch. Candles keep
        // this off; a faulty corridor lamp blinks out for a beat now and then.
        public bool blinks;
        public float blinkChancePerSecond = 0.06f;
        public float blinkMinSeconds = 0.05f;
        public float blinkMaxSeconds = 0.22f;

        [Header("Menace reaction (horror lighting)")]
        // When on, the lamp gets twitchier as the hidden menace gauge rises:
        // flicker amplitude and blink rate scale up, and above the threshold
        // even a steady lamp starts to drop out. Off for candles and flames.
        public bool menaceReactive;

        // Tuning, pinned by tests. Design call for the owner to override.
        public const float MenaceAmplitudeBoost = 1.6f;   // amplitude x (1 + 1.6 * m)
        public const float MenaceBlinkBoost = 4f;         // blink chance x (1 + 4 * m)
        public const float MenaceBlinkThreshold = 0.6f;   // m where steady lamps may blink
        public const float MenaceStartBlinkChance = 0.04f; // per second at m = 1 for steady lamps

        float blinkTimer;

        // 0-1 menace level from the gauge; bad numbers read as calm.
        public static float MenaceLevel(float gauge, float max)
        {
            if (float.IsNaN(gauge) || float.IsNaN(max) || max <= 0f) return 0f;
            return Mathf.Clamp01(gauge / max);
        }

        public static float ScaledAmplitude(float baseAmplitude, float level)
        {
            return baseAmplitude * (1f + MenaceAmplitudeBoost * Mathf.Clamp01(level));
        }

        // Blink chance per second. Lamps that already blink get a multiplier;
        // steady lamps only start to drop out above the threshold, ramping up
        // to MenaceStartBlinkChance at full menace.
        public static float ScaledBlinkChance(float baseChance, bool alreadyBlinks, float level)
        {
            level = Mathf.Clamp01(level);
            if (alreadyBlinks) return baseChance * (1f + MenaceBlinkBoost * level);
            if (level <= MenaceBlinkThreshold) return 0f;
            return MenaceStartBlinkChance * (level - MenaceBlinkThreshold) / (1f - MenaceBlinkThreshold);
        }

        Light target;
        float baseIntensity;
        float seed;

        void Awake()
        {
            target = GetComponent<Light>();
            if (target != null) baseIntensity = target.intensity;
            seed = Random.value * 50f;
        }

        void Update()
        {
            if (target == null) return;

            if (blinkTimer > 0f)
            {
                blinkTimer -= Time.deltaTime;
                target.intensity = 0f;
                return;
            }
            float level = 0f;
            if (menaceReactive && MenaceDirector.Instance != null)
            {
                float max = MenaceDirector.Instance.config != null ? MenaceDirector.Instance.config.menaceMax : 100f;
                level = MenaceLevel(MenaceDirector.Instance.Gauge, max);
            }
            float chance = menaceReactive ? ScaledBlinkChance(blinkChancePerSecond, blinks, level) : (blinks ? blinkChancePerSecond : 0f);
            if (Random.value < chance * Time.deltaTime)
            {
                blinkTimer = Random.Range(blinkMinSeconds, Mathf.Max(blinkMinSeconds, blinkMaxSeconds));
                target.intensity = 0f;
                return;
            }

            float noise = Mathf.PerlinNoise(seed, Time.time * speed) - 0.5f;
            float amp = menaceReactive ? ScaledAmplitude(amplitude, level) : amplitude;
            target.intensity = baseIntensity * (1f + noise * amp);
        }
    }
}
