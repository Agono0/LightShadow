using UnityEngine;
using UnityEngine.InputSystem;

namespace LightShadow.Platform
{
    // Gamepad rumble (the mobile Handheld.Vibrate path never reached a pad).
    // HapticsService.Light/Heavy and PlayerHealth hits call Pulse; a hidden
    // driver object fades the motors out on unscaled time and always zeroes them
    // when it stops, so a pause or a scene change cannot leave a pad buzzing.
    // The pure helpers carry the tuning and are covered by tests.
    public class GamepadRumble : MonoBehaviour
    {
        // Pulse presets: low = big motor, high = small motor, seconds.
        public static readonly Vector3 LightPulse = new Vector3(0.0f, 0.35f, 0.12f);
        public static readonly Vector3 HitPulse = new Vector3(0.55f, 0.35f, 0.30f);
        public static readonly Vector3 HeavyPulse = new Vector3(0.9f, 0.7f, 0.60f);

        static GamepadRumble instance;

        float low, high, duration, startTime = -100f;

        // Strength left after `elapsed` of a `duration` pulse: linear fade to 0.
        public static float Fade(float elapsed, float duration)
        {
            if (duration <= 0f || elapsed < 0f) return 0f;
            if (elapsed >= duration) return 0f;
            return 1f - elapsed / duration;
        }

        // A weaker pulse never cuts a stronger one that is still playing.
        public static bool ShouldReplace(float currentStrength, float newStrength)
        {
            return newStrength >= currentStrength;
        }

        public static float Clamp01(float v)
        {
            if (float.IsNaN(v)) return 0f;
            return Mathf.Clamp01(v);
        }

        public static void Pulse(Vector3 preset)
        {
            Pulse(preset.x, preset.y, preset.z);
        }

        public static void Pulse(float lowMotor, float highMotor, float seconds)
        {
            if (!HapticsService.Enabled) return;
            if (Gamepad.current == null) return;
            if (instance == null)
            {
                var go = new GameObject("GamepadRumble");
                go.hideFlags = HideFlags.HideAndDontSave;
                if (Application.isPlaying) DontDestroyOnLoad(go);
                instance = go.AddComponent<GamepadRumble>();
            }
            instance.Begin(Clamp01(lowMotor), Clamp01(highMotor), Mathf.Max(0f, seconds));
        }

        void Begin(float l, float h, float seconds)
        {
            float current = Mathf.Max(low, high) * Fade(Time.unscaledTime - startTime, duration);
            if (!ShouldReplace(current, Mathf.Max(l, h))) return;
            low = l; high = h; duration = seconds; startTime = Time.unscaledTime;
        }

        void Update()
        {
            Gamepad pad = Gamepad.current;
            if (pad == null) return;
            float k = Fade(Time.unscaledTime - startTime, duration);
            pad.SetMotorSpeeds(low * k, high * k);
        }

        void OnDisable() { Stop(); }
        void OnDestroy() { Stop(); if (instance == this) instance = null; }
        void OnApplicationQuit() { Stop(); }

        static void Stop()
        {
            if (Gamepad.current != null) Gamepad.current.SetMotorSpeeds(0f, 0f);
        }
    }
}
