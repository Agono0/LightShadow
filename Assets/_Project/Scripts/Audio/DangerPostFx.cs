using LightShadow.Core;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace LightShadow.Audio
{
    // Pure tuning of the danger post-processing (horror lighting pass): how the
    // smoothed 0-1 Danger value (AudioDirector.Danger, the same signal that
    // drives the music and scares) maps to one blend weight. The effect volume
    // carries a heavy look (film grain, chromatic fringe, drained colour) and its
    // WEIGHT is this value, so the scene's own post volume stays the base and the
    // look fades in over it. Calm play shows nothing.
    public static class DangerPostModel
    {
        public const float StartDanger = 0.35f;  // below this the effect is off
        public const float FullDanger = 1f;
        public const float MaxWeight = 0.85f;    // never a full takeover

        public const float GrainIntensity = 0.45f;
        public const float ChromaticIntensity = 0.28f;
        public const float SaturationShift = -28f;

        public static float Weight(float danger)
        {
            if (float.IsNaN(danger) || danger <= StartDanger) return 0f;
            float t = Mathf.Clamp01((danger - StartDanger) / (FullDanger - StartDanger));
            // Ease-in so the first part of a stalk is barely visible.
            return MaxWeight * t * t;
        }

        // Frame-rate independent smoothing toward the target weight; falls
        // faster than it rises so a calm moment clears the screen quickly.
        public static float Smooth(float current, float target, float dt, float riseSpeed = 1.5f, float fallSpeed = 3f)
        {
            if (dt <= 0f || float.IsNaN(target)) return current;
            float speed = target > current ? riseSpeed : fallSpeed;
            float k = 1f - Mathf.Exp(-speed * dt);
            float next = current + (target - current) * k;
            return next < 0.002f && target <= 0f ? 0f : next;
        }

        // Pref gate: on by default; the pure check keeps the runtime object testable.
        public static bool ShouldRun(bool prefEnabled, bool isMobile, bool dawnStarted)
        {
            return prefEnabled && !isMobile && !dawnStarted;
        }
    }

    // Runtime object (School scene, no scene edit). Desktop only by default:
    // three extra post passes are a mobile cost nobody has measured yet.
    public class DangerPostFx : MonoBehaviour
    {
        public const string PrefKey = "ls_danger_fx";

        static DangerPostFx instance;
        Volume volume;
        VolumeProfile profile;
        float weight;
        bool dawn;

        public static bool Enabled
        {
            get { return PlayerPrefs.GetInt(PrefKey, 1) != 0; }
            set { PlayerPrefs.SetInt(PrefKey, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Hook()
        {
            SceneManager.sceneLoaded += (scene, mode) => EnsureFor(scene);
            EnsureFor(SceneManager.GetActiveScene());
        }

        static void EnsureFor(Scene scene)
        {
            if (scene.name != SceneNames.School || instance != null) return;
            if (Application.isMobilePlatform) return;
            var go = new GameObject("DangerPostFx");
            instance = go.AddComponent<DangerPostFx>();
        }

        void Awake()
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();

            FilmGrain grain = ScriptableObject.CreateInstance<FilmGrain>();
            grain.active = true;
            grain.type.overrideState = true;
            grain.type.value = FilmGrainLookup.Thin1;
            grain.intensity.overrideState = true;
            grain.intensity.value = DangerPostModel.GrainIntensity;
            profile.components.Add(grain);

            ChromaticAberration chroma = ScriptableObject.CreateInstance<ChromaticAberration>();
            chroma.active = true;
            chroma.intensity.overrideState = true;
            chroma.intensity.value = DangerPostModel.ChromaticIntensity;
            profile.components.Add(chroma);

            ColorAdjustments color = ScriptableObject.CreateInstance<ColorAdjustments>();
            color.active = true;
            color.saturation.overrideState = true;
            color.saturation.value = DangerPostModel.SaturationShift;
            profile.components.Add(color);

            volume = gameObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 3f;     // above the scene post (1) and the calm vignette (2)
            volume.weight = 0f;
            volume.sharedProfile = profile;
        }

        void OnEnable() { GameEvents.DawnStarted += OnDawn; }
        void OnDisable() { GameEvents.DawnStarted -= OnDawn; }

        void OnDestroy()
        {
            if (instance == this) instance = null;
            if (volume != null) volume.sharedProfile = null;
            if (profile != null) Destroy(profile);
            profile = null;
        }

        void OnDawn() { dawn = true; }

        void Update()
        {
            bool run = DangerPostModel.ShouldRun(Enabled, Application.isMobilePlatform, dawn);
            float target = run ? DangerPostModel.Weight(AudioDirector.Danger) : 0f;
            weight = DangerPostModel.Smooth(weight, target, Time.unscaledDeltaTime);
            if (volume != null) volume.weight = weight;
        }
    }
}
