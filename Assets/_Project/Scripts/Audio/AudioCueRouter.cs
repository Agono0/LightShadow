using LightShadow.Core;
using LightShadow.Enemy;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LightShadow.Audio
{
    // Turns game events into audio cues from the data table (AudioCueTable).
    // Created at runtime when the School scene loads, like AmbientHorrorEvents,
    // so no scene edit is needed. Voice cues never talk over a story line or the
    // ending (VoiceoverPlayer.IsSpeaking), and a line with no recording is
    // skipped silently. SFX ids that are not in the registry stay silent too.
    public class AudioCueRouter : MonoBehaviour
    {
        static AudioCueRouter instance;

        CueRule[] rules = new CueRule[0];
        readonly CueGate gate = new CueGate();
        readonly MenaceCueTracker menace = new MenaceCueTracker();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Hook()
        {
            SceneManager.sceneLoaded += (scene, mode) => EnsureFor(scene);
            EnsureFor(SceneManager.GetActiveScene());
        }

        static void EnsureFor(Scene scene)
        {
            if (scene.name != SceneNames.School || instance != null) return;
            var go = new GameObject("AudioCueRouter");
            instance = go.AddComponent<AudioCueRouter>();
        }

        void Awake()
        {
            TextAsset asset = Resources.Load<TextAsset>(AudioCueTable.ResourcePath);
            rules = AudioCueTable.Parse(asset != null ? asset.text : AudioCueTable.DefaultJson);
            if (rules.Length == 0) rules = AudioCueTable.Parse(AudioCueTable.DefaultJson);
        }

        void OnEnable()
        {
            GameEvents.PuzzleSolved += OnPuzzleSolved;
            GameEvents.PuzzleFailed += OnPuzzleFailed;
            GameEvents.PuzzleHintUsed += OnHint;
            GameEvents.EnemyStateChanged += OnEnemyState;
            GameEvents.PlayerCaught += OnCaught;
            GameEvents.FuseRestored += OnFuse;
            GameEvents.GatePowered += OnGate;
            GameEvents.DawnStarted += OnDawn;
            GameEvents.HideSurvived += OnHideSurvived;
            Inventory.ItemAdded += OnItemAdded;
            GameEvents.AssistGiven += OnAssist;
            GameEvents.ChapterCompleted += OnChapterCompleted;
        }

        void OnDisable()
        {
            GameEvents.PuzzleSolved -= OnPuzzleSolved;
            GameEvents.PuzzleFailed -= OnPuzzleFailed;
            GameEvents.PuzzleHintUsed -= OnHint;
            GameEvents.EnemyStateChanged -= OnEnemyState;
            GameEvents.PlayerCaught -= OnCaught;
            GameEvents.FuseRestored -= OnFuse;
            GameEvents.GatePowered -= OnGate;
            GameEvents.DawnStarted -= OnDawn;
            GameEvents.HideSurvived -= OnHideSurvived;
            Inventory.ItemAdded -= OnItemAdded;
            GameEvents.AssistGiven -= OnAssist;
            GameEvents.ChapterCompleted -= OnChapterCompleted;
        }

        void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        void OnPuzzleSolved(string id) { Fire("puzzle_solved:" + id); }
        void OnPuzzleFailed(string id) { Fire("puzzle_failed:" + id); }
        void OnHint(string id) { Fire("hint_used:" + id); }
        void OnEnemyState(int state) { Fire("enemy_state:" + ((EnemyBehaviour.State)state)); }
        void OnCaught() { Fire("caught"); menace.Reset(); }
        void OnFuse(int a, int b) { Fire("fuse_restored"); }
        void OnGate() { Fire("gate_powered"); }
        void OnDawn() { Fire("dawn"); }
        void OnAssist(int level) { Fire("assist_given:" + level); }
        void OnChapterCompleted(string id) { Fire("chapter_done:" + id); }
        void OnHideSurvived(int count) { Fire("hide_survived"); }
        void OnItemAdded(string itemId) { Fire("item_added:" + itemId); }

        void Update()
        {
            MenaceDirector m = MenaceDirector.Instance;
            if (m == null) return;
            float max = m.config != null ? m.config.menaceMax : 100f;
            string trigger = menace.Update(LightShadow.Core.LightFlicker.MenaceLevel(m.Gauge, max));
            if (trigger != null) Fire(trigger);
        }

        void Fire(string trigger)
        {
            GameTriggerBus.Raise(trigger);
            bool voicePlayed = false;
            foreach (CueRule rule in AudioCueTable.Match(rules, trigger))
            {
                bool isVoice = rule.kind == AudioCueTable.KindVoice;
                // One spoken line per event, and never over another voice.
                if (isVoice && (voicePlayed || VoiceoverPlayer.IsSpeaking)) continue;
                string id = AudioCueTable.ResolveId(rule, Random.value);
                if (isVoice && !VoiceoverPlayer.Has(id)) continue;
                if (!gate.TryFire(rule, Time.unscaledTime, Random.value)) continue;
                if (isVoice) { voicePlayed = VoiceoverPlayer.Play(id); }
                else Sfx.Play(id, null, rule.volume);
            }
        }
    }
}
