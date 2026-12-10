using System.Collections;
using LightShadow.Audio;
using LightShadow.Core;
using LightShadow.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LightShadow.Gameplay
{
    // Runs the chapter flow of one night (Docs/CHAPTERS.md).
    //
    // The school is one continuous level, so a chapter boundary is a beat, not
    // a load: the card for the new chapter, the school bell, the objectives
    // peek and an autosave. Nothing is torn down between chapters, which is
    // exactly why the player's state survives them - health, inventory (cards,
    // keys, medkits, fuses), torch charge and Bright Idea Meter, language,
    // answers and the save slot all live on objects that never unload.
    //
    // Chapter 3's exit is the main gate: ExitGate -> GameManager.Escape() ->
    // 03_Ending, untouched. The director only marks the chapters on the way
    // there; it never takes the ending's place.
    //
    // Created on scene load (no scene edit - same pattern as AssistDirector),
    // so the generated school scene picks it up without a rebuild.
    public class ChapterDirector : MonoBehaviour
    {
        public static ChapterDirector Instance { get; private set; }

        public const string SaveKey = ChapterProgress.SaveKey;

        readonly ChapterProgress progress = new ChapterProgress();

        // True once a save has applied its chapter: a load must not replay the
        // card for a chapter the player has already been in.
        bool restored;

        // The chapter the night is in right now. Falls back to the fuse count
        // when the director does not exist yet (menu, save slots, tests), so
        // every caller gets one answer.
        public static int ChapterNow()
        {
            if (Instance != null) return Instance.progress.Chapter;
            GameManager gm = GameManager.Instance;
            return ChapterFlow.ChapterForFuses(gm != null ? gm.FusesRestored : 0);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Hook()
        {
            SceneManager.sceneLoaded += (scene, mode) => EnsureFor(scene);
            EnsureFor(SceneManager.GetActiveScene());
        }

        static void EnsureFor(Scene scene)
        {
            if (scene.name != SceneNames.School || Instance != null) return;
            var go = new GameObject("ChapterDirector");
            Instance = go.AddComponent<ChapterDirector>();
        }

        void OnEnable()
        {
            GameEvents.FuseRestored += OnFuseRestored;
            SaveSystem.SaveCaptured += OnSaveCaptured;
            SaveSystem.SaveApplied += OnSaveApplied;
        }

        void OnDisable()
        {
            GameEvents.FuseRestored -= OnFuseRestored;
            SaveSystem.SaveCaptured -= OnSaveCaptured;
            SaveSystem.SaveApplied -= OnSaveApplied;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Start()
        {
            StartCoroutine(OpeningBeat());
        }

        GameConfig Config
        {
            get
            {
                GameManager gm = GameManager.Instance;
                return gm != null ? gm.config : null;
            }
        }

        float CardSeconds
        {
            get { GameConfig cfg = Config; return cfg != null ? cfg.chapterCardSeconds : 6f; }
        }

        // A new night opens on chapter 1's card, after the opening line has had
        // its beat. A run that starts with fuse boxes already restored came from
        // a save (or a dev skip): the chapter is lined up silently and no card is
        // replayed.
        IEnumerator OpeningBeat()
        {
            yield return null;
            if (restored || GameManager.Instance == null) yield break;

            GameManager gm = GameManager.Instance;
            SyncFromFuses();
            if (gm.FusesRestored > 0) yield break;

            GameConfig cfg = Config;
            float delay = cfg != null ? cfg.chapterOpeningDelaySeconds : 7f;
            yield return new WaitForSecondsRealtime(Mathf.Max(0f, delay));
            if (restored) yield break;
            Announce(progress.Chapter, false);
        }

        void OnFuseRestored(int restoredCount, int total)
        {
            GameManager gm = GameManager.Instance;
            int fuses = gm != null ? gm.FusesRestored : restoredCount;
            int previous;
            if (!progress.Advance(ChapterFlow.ChapterForFuses(fuses), out previous)) return;
            Announce(progress.Chapter, true);
        }

        // Brings the chapter up to what the fuse count already says, without a
        // card: used on scene entry and after a restore.
        void SyncFromFuses()
        {
            GameManager gm = GameManager.Instance;
            int fuses = gm != null ? gm.FusesRestored : 0;
            int previous;
            progress.Advance(ChapterFlow.ChapterForFuses(fuses), out previous);
        }

        void Announce(int chapter, bool autosave)
        {
            HUDController hud = HUDController.Instance;
            if (hud != null)
            {
                hud.ShowChapterCard(chapter, CardSeconds);
                hud.PeekObjectives(CardSeconds);
            }

            // The school bell marks the change of chapter in the game's own
            // voice; the library keeps a synthesised fallback, so this is
            // silent only when the audio pass has not run.
            Sfx.Play("SFX_SchoolBell", ProceduralSfx.Click);

            GameEvents.RaiseChapterStarted(chapter);

            // A chapter boundary is a milestone worth surviving (D12). The
            // opening card is not: the night has not started yet.
            if (autosave) SaveSystem.Autosave();
        }

        void OnSaveCaptured(SaveSystem.SaveData data)
        {
            SaveSystem.SetContrib(data, SaveKey, progress.ToJson());
        }

        void OnSaveApplied(SaveSystem.SaveData data)
        {
            restored = true;
            ChapterProgress.Blob blob;
            if (!ChapterProgress.TryParse(SaveSystem.GetContrib(data, SaveKey), out blob))
            {
                // Older save with no chapter blob: the fuse count decides, and
                // the player is simply in that chapter from now on.
                SyncFromFuses();
                return;
            }
            GameManager gm = GameManager.Instance;
            progress.Restore(blob.chapter, blob.highest, gm != null ? gm.FusesRestored : 0);
        }
    }
}
