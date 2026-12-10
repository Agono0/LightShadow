using UnityEngine;

namespace LightShadow.Core
{
    // Thin, null-safe wrapper around three AudioSources: music, ambience and SFX.
    // Every gameplay system talks to sound through here so missing clips can
    // never crash a scene that is still being built.
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Wiring")]
        public AudioSource musicSource;
        public AudioSource ambienceSource;
        public AudioSource sfxSource;
        public AudioSource voiceSource;

        [Header("Lifetime")]
        [Tooltip("Set by the bootstrap scene's AudioRoot: this manager and its four sources survive every scene load, so the menu, the ending and the school all have audio. Without it the menu and the ending have no AudioManager at all and every Sfx.Play there is a no-op.")]
        public bool persistAcrossScenes;
        [Tooltip("Log one audio-state line at startup (clips registered, listeners, mixer, master level) so a silent build is visible in the player log.")]
        public bool logAudioHealth = true;

        void Awake()
        {
            // One manager for the process. The persistent AudioRoot owns the
            // mix; a scene-local manager (the school Systems object) must not
            // steal Instance, or two managers end up driving the same buses
            // and the one that dies with its scene takes the music with it.
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
            if (persistAcrossScenes) DontDestroyOnLoad(gameObject);
            // Reverb zone mix policy (Docs/REVERB_ZONES.md): voice stays dry
            // so narration reads as inner voice in every room. Music and SFX
            // keep the default mix (1) and take the room's reverb; UI clicks
            // share sfxSource until a dedicated UI source exists.
            if (voiceSource != null)
            {
                voiceSource.reverbZoneMix = 0f;
                // Voiceover gets its own category (audit 4.2); it used to fall
                // through the name scan onto the SFX bus.
                LightShadow.Audio.VolumeCategories.Register(voiceSource, LightShadow.Audio.VolumeCategories.Category.Voice,
                    voiceSource.volume);
            }
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Start()
        {
            if (logAudioHealth) LogAudioHealth();
        }

        // One line per run in the player log. The sound bugs this project keeps
        // hitting (an empty clip registry, no listener in a scene, a mixer that
        // never resolved its groups, a master slider saved at 0) are invisible
        // from inside the game; this makes the next report diagnosable.
        void LogAudioHealth()
        {
            AudioListener[] listeners = FindObjectsByType<AudioListener>(FindObjectsSortMode.None);
            Debug.Log("[LightShadow] Audio: clips=" + LightShadow.Audio.SfxRegistry.Count
                + " listeners=" + listeners.Length
                + " mixer=" + (LightShadow.Audio.VolumeCategories.MixerActive ? "on" : "off")
                + " master=" + LightShadow.Audio.VolumeCategories.GetLevel(LightShadow.Audio.VolumeCategories.Category.Master) + "/10"
                + " listenerVolume=" + AudioListener.volume);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || musicSource == null) return;
            if (musicSource.clip == clip && musicSource.isPlaying) return;
            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }

        // One-shot music (the memory-flash piano): plays without looping and
        // without the already-playing guard, so a flash always restarts the
        // theme. AdaptiveMusic.UpdateBed re-asserts the looped bed afterwards.
        public void PlayMusicOnce(AudioClip clip)
        {
            if (clip == null || musicSource == null) return;
            musicSource.Stop();
            musicSource.clip = clip;
            musicSource.loop = false;
            musicSource.Play();
        }

        public void StopMusic()
        {
            if (musicSource != null) musicSource.Stop();
        }

        public void PlayAmbience(AudioClip clip)
        {
            if (clip == null || ambienceSource == null) return;
            if (ambienceSource.clip == clip && ambienceSource.isPlaying) return;
            ambienceSource.clip = clip;
            ambienceSource.loop = true;
            ambienceSource.Play();
        }

        // Story voiceover: one line at a time, interrupting itself, never
        // looping. Generated clips play through here (VoiceoverPlayer) so a
        // new node line always cuts the previous one off.
        Coroutine pendingVoice;

        public void PlayVoice(AudioClip clip)
        {
            if (clip == null || voiceSource == null) return;
            StopVoice();
            voiceSource.clip = clip;
            voiceSource.loop = false;
            // VO clips import with preload off. AudioSource.Play on a clip whose
            // data is still loading did nothing (seen in the editor 2026-11-28:
            // chapter-1 line assigned, isPlaying false, time 0), so wait for the
            // data first, bounded by the config timeout.
            if (clip.loadState == AudioDataLoadState.Loaded) voiceSource.Play();
            else pendingVoice = StartCoroutine(PlayWhenLoaded(clip));
        }

        System.Collections.IEnumerator PlayWhenLoaded(AudioClip clip)
        {
            if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
            GameConfig config = GameManager.Instance != null ? GameManager.Instance.config : null;
            float deadline = Time.unscaledTime + (config != null ? config.voiceLoadTimeoutSeconds : 3f);
            while (clip.loadState == AudioDataLoadState.Loading && Time.unscaledTime < deadline) yield return null;
            pendingVoice = null;
            if (clip.loadState != AudioDataLoadState.Loaded)
            {
                Debug.LogWarning("[LightShadow] Voice clip " + clip.name + " did not load (" + clip.loadState + ").");
                yield break;
            }
            if (voiceSource != null && voiceSource.clip == clip) voiceSource.Play();
        }

        public void StopVoice()
        {
            if (pendingVoice != null) StopCoroutine(pendingVoice);
            pendingVoice = null;
            if (voiceSource != null) voiceSource.Stop();
        }

        public void PlaySfx(AudioClip clip)
        {
            if (clip == null || sfxSource == null) return;
            sfxSource.PlayOneShot(clip);
        }

        // Volume-scaled one-shot (P3 calm FX heartbeat fades with intensity).
        public void PlaySfx(AudioClip clip, float volume)
        {
            if (clip == null || sfxSource == null) return;
            sfxSource.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        // Positional one-shot through a pooled child source instead of
        // AudioSource.PlayClipAtPoint: PlayClipAtPoint creates a temp
        // "OneShot Audio" source that bypasses VolumeCategories and any mixer
        // routing (D15 follow-up §4.5). Named "SfxOneShot" so the scan maps it
        // to Sfx; explicitly registered/routed at creation too.
        AudioSource oneShotSource;

        public void PlaySfxAt(AudioClip clip, Vector3 position)
        {
            PlaySfxAt(clip, position, 1f);
        }

        public void PlaySfxAt(AudioClip clip, Vector3 position, float volume)
        {
            if (clip == null) return;
            AudioSource source = GetPositionalSource();
            if (source == null) return;
            source.transform.position = position;
            source.spatialBlend = 1f;
            // Positional sounds fade out with distance instead of carrying
            // across the whole school (default max distance is 500 m).
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 1.5f;
            source.maxDistance = LightShadow.Audio.DangerModel.AudibleRadius(volume);
            source.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        // A small bounded pool for positional one-shots: an overlapping call
        // takes a free source (or steals the oldest) instead of moving the
        // position and rolloff of a clip that is still playing.
        public const int PositionalPoolSize = 6;
        readonly AudioSource[] positionalPool = new AudioSource[PositionalPoolSize];
        int positionalCursor;

        // Pure seam: the first source that is not busy, else the next in
        // round-robin order (oldest stolen). busy.Length is the pool size.
        public static int PickPoolIndex(bool[] busy, int cursor)
        {
            if (busy == null || busy.Length == 0) return 0;
            for (int i = 0; i < busy.Length; i++)
            {
                if (!busy[i]) return i;
            }
            return ((cursor % busy.Length) + busy.Length) % busy.Length;
        }

        AudioSource GetPositionalSource()
        {
            bool[] busy = new bool[PositionalPoolSize];
            for (int i = 0; i < PositionalPoolSize; i++)
            {
                busy[i] = positionalPool[i] != null && positionalPool[i].isPlaying;
            }
            int index = PickPoolIndex(busy, positionalCursor);
            positionalCursor = index + 1;

            if (positionalPool[index] == null)
            {
                var go = new GameObject("SfxPositional_" + index);
                go.transform.SetParent(transform, false);
                AudioSource created = go.AddComponent<AudioSource>();
                created.playOnAwake = false;
                LightShadow.Audio.VolumeCategories.Register(
                    created, LightShadow.Audio.VolumeCategories.Category.Sfx, 1f);
                positionalPool[index] = created;
            }
            return positionalPool[index];
        }

        AudioSource GetOneShotSource()
        {
            if (oneShotSource != null) return oneShotSource;

            var go = new GameObject("SfxOneShot");
            go.transform.SetParent(transform, false);
            oneShotSource = go.AddComponent<AudioSource>();
            oneShotSource.playOnAwake = false;
            LightShadow.Audio.VolumeCategories.Register(
                oneShotSource, LightShadow.Audio.VolumeCategories.Category.Sfx, 1f);
            return oneShotSource;
        }
    }
}
