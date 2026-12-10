using System.Collections.Generic;
using UnityEngine;

namespace LightShadow.Core
{
    // Plays the generated voice clips (finish-the-game plan, phase 8). Clips
    // live under Resources/VO/<locale>/<lineId> where lineId is the line
    // sheet's canonical VO_<nodeId>[_Cn] id and locale follows the current
    // language. A missing clip (a line with no recording, or clips not
    // shipped) returns false. Story nodes then fall back to StoryTeller's
    // SAPI narration; the ending cinematic only shows its subtitle (no
    // speech). The narrator toggle gates the voice and the SAPI path.
    public static class VoiceoverPlayer
    {
        static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        static readonly HashSet<string> missing = new HashSet<string>();
        static string loadedLocale = "";
        static readonly HashSet<string> loggedPlays = new HashSet<string>();
        static bool loggedMissingLocale;

        // What the last Play() did, for the dev console and bug reports.
        public static string LastStatus { get; private set; } = "";

        // Egyptian-story pass: the 2026-11 rewrite made every clip under
        // Resources/VO obsolete (the old recordings voice the old text). The
        // new recordings land in Resources/VOEG/<AR|EN>/VO_<id>.ogg. Until a
        // line is recorded it shows as a subtitle only (no TTS).
        public const string VoRoot = "VOEG";

        static string Locale => Localization.Current == GameLanguage.Arabic ? "AR" : "EN";

        static void EnsureLocale()
        {
            if (loadedLocale == Locale) return;
            loadedLocale = Locale;
            clips.Clear();
            missing.Clear();
            loggedMissingLocale = false;
            // Clips load one at a time on first use (audit 4.4): no bulk load
            // spike, and the old locale's clips are dropped here and unloaded.
            Resources.UnloadUnusedAssets();
        }

        // Length in seconds of the clip the last Play() started; 0 when no clip
        // played (missing clip, narrator off, empty id). Lets timed sequences
        // wait for the voice instead of cutting it (audit: ending VO overruns).
        public static float LastPlayedSeconds { get; private set; }

        public static bool Play(string lineId)
        {
            LastPlayedSeconds = 0f;
            if (string.IsNullOrEmpty(lineId)) return false;
            if (!GameSettings.NarratorEnabled) { Stop(); return true; } // narrator off: no VO, no fallback; cut any clip still playing
            EnsureLocale();

            AudioClip clip;
            if (missing.Contains(lineId)) { Stop(); return false; }
            if (!clips.TryGetValue(lineId, out clip))
            {
                clip = Resources.Load<AudioClip>(VoRoot + "/" + loadedLocale + "/" + lineId);
                if (clip != null) clips[lineId] = clip;
            }
            if (clip == null)
            {
                // Cache misses too: a line without a clip should not rescan
                // the dictionary every time it shows.
                missing.Add(lineId);
                Stop(); // a new line must not talk over the previous clip
                // One line per locale, not one per story node: the shipped
                // clips are Arabic only (Resources/VOEG/AR), so an English run
                // misses every line and used to bury the log in warnings while
                // the game played with no narration at all.
                if (!loggedMissingLocale)
                {
                    loggedMissingLocale = true;
                    Debug.LogWarning("[LightShadow] No voice clips for locale " + loadedLocale + " under Resources/" + VoRoot + "/"
                        + loadedLocale + ": narration is silent for this run (subtitles only). First missing line: " + lineId + ".");
                }
                return false;
            }

            if (AudioManager.Instance == null)
            {
                Debug.LogWarning("[LightShadow] Voice clip " + lineId + " loaded but there is no AudioManager to play it.");
                return false;
            }
            // Clips import with preloadAudioData off: ask for the data now so
            // the first line of a scene does not start late or silent.
            if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
            AudioManager.Instance.PlayVoice(clip);
            LastPlayedSeconds = clip.length;
            LastStatus = lineId + " " + loadedLocale + " " + clip.length.ToString("0.0") + "s load=" + clip.loadState;
            if (loggedPlays.Add(lineId)) Debug.Log("[LightShadow] VO play " + LastStatus);
            return true;
        }

        // True when a clip for this line exists in the current locale (loads and
        // caches it, never plays, never cuts the current voice). Lets event
        // cues skip lines that have no recording yet without the Stop() side
        // effect of a failed Play().
        public static bool Has(string lineId)
        {
            if (string.IsNullOrEmpty(lineId)) return false;
            EnsureLocale();
            if (clips.ContainsKey(lineId)) return true;
            if (missing.Contains(lineId)) return false;
            AudioClip clip = Resources.Load<AudioClip>(VoRoot + "/" + loadedLocale + "/" + lineId);
            if (clip == null) { missing.Add(lineId); return false; }
            clips[lineId] = clip;
            return true;
        }

        // True while a voice clip is still talking (story line, cue or ending).
        public static bool IsSpeaking
        {
            get
            {
                AudioManager m = AudioManager.Instance;
                return m != null && m.voiceSource != null && m.voiceSource.isPlaying;
            }
        }

        public static void Stop()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.StopVoice();
        }
    }
}
