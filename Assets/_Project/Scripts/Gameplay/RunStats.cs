using System;
using LightShadow.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LightShadow.Gameplay
{
    // Counts of notable moments in one run, fed by GameTriggerBus: puzzles
    // solved, hints used, fuses restored, items picked up, searches survived,
    // times caught, assists received, chapters finished. Shown as one extra
    // line on the recap screen and saved with the game (contrib "run_stats").
    [Serializable]
    public class RunStatsData
    {
        public int puzzles;
        public int hints;
        public int fuses;
        public int items;
        public int hides;
        public int caught;
        public int assists;
        public int chapters;
    }

    public class RunStats
    {
        public const string SaveKey = "run_stats";

        public RunStatsData Data = new RunStatsData();

        // Returns true when the trigger changed a counter.
        public bool OnTrigger(string trigger)
        {
            if (string.IsNullOrEmpty(trigger)) return false;
            if (SideChapterData.Matches("puzzle_solved:*", trigger)) { Data.puzzles++; return true; }
            if (SideChapterData.Matches("hint_used:*", trigger)) { Data.hints++; return true; }
            if (SideChapterData.Matches("item_added:*", trigger)) { Data.items++; return true; }
            if (SideChapterData.Matches("assist_given:*", trigger)) { Data.assists++; return true; }
            if (SideChapterData.Matches("chapter_done:*", trigger)) { Data.chapters++; return true; }
            switch (trigger)
            {
                case "fuse_restored": Data.fuses++; return true;
                case "hide_survived": Data.hides++; return true;
                case "caught": Data.caught++; return true;
            }
            return false;
        }

        public void Reset() { Data = new RunStatsData(); }

        public string ExportJson() { return JsonUtility.ToJson(Data); }

        // Empty or bad JSON gives a fresh run; negative counts are clamped to 0.
        public void ImportJson(string json)
        {
            Reset();
            if (string.IsNullOrEmpty(json)) return;
            RunStatsData d;
            try { d = JsonUtility.FromJson<RunStatsData>(json); }
            catch (Exception) { return; }
            if (d == null) return;
            Data = new RunStatsData
            {
                puzzles = Mathf.Max(0, d.puzzles), hints = Mathf.Max(0, d.hints),
                fuses = Mathf.Max(0, d.fuses), items = Mathf.Max(0, d.items),
                hides = Mathf.Max(0, d.hides), caught = Mathf.Max(0, d.caught),
                assists = Mathf.Max(0, d.assists), chapters = Mathf.Max(0, d.chapters)
            };
        }

        public int Total
        {
            get
            {
                return Data.puzzles + Data.hints + Data.fuses + Data.items
                    + Data.hides + Data.caught + Data.assists + Data.chapters;
            }
        }

        // One recap line, e.g. "Puzzles 4  Hidden 2  Caught 1  Chapters 1". Zero
        // counts are left out; an empty run gives "".
        public string SummaryLine(bool arabic)
        {
            var parts = new System.Collections.Generic.List<string>();
            Add(parts, arabic ? "ألغاز" : "Puzzles", Data.puzzles);
            Add(parts, arabic ? "مصاهر" : "Fuses", Data.fuses);
            Add(parts, arabic ? "أشياء" : "Items", Data.items);
            Add(parts, arabic ? "اختباء" : "Hidden", Data.hides);
            Add(parts, arabic ? "تلميحات" : "Hints", Data.hints);
            Add(parts, arabic ? "إمساك" : "Caught", Data.caught);
            Add(parts, arabic ? "مساعدة" : "Assists", Data.assists);
            Add(parts, arabic ? "فصول" : "Chapters", Data.chapters);
            return string.Join("   ", parts.ToArray());
        }

        static void Add(System.Collections.Generic.List<string> parts, string label, int n)
        {
            if (n > 0) parts.Add(label + " " + n);
        }
    }

    // Holds the run's stats across scene changes (the recap is another scene).
    public class RunStatsDirector : MonoBehaviour
    {
        public static readonly RunStats Current = new RunStats();
        static RunStatsDirector instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Hook()
        {
            SceneManager.sceneLoaded += (scene, mode) => EnsureFor(scene);
            EnsureFor(SceneManager.GetActiveScene());
        }

        static void EnsureFor(Scene scene)
        {
            if (scene.name != SceneNames.School || instance != null) return;
            Current.Reset(); // a fresh School load is a new run; a restore imports over this
            instance = new GameObject("RunStatsDirector").AddComponent<RunStatsDirector>();
        }

        void OnEnable()
        {
            GameTriggerBus.Raised += OnTrigger;
            SaveSystem.SaveCaptured += OnSaveCaptured;
            SaveSystem.SaveApplied += OnSaveApplied;
        }

        void OnDisable()
        {
            GameTriggerBus.Raised -= OnTrigger;
            SaveSystem.SaveCaptured -= OnSaveCaptured;
            SaveSystem.SaveApplied -= OnSaveApplied;
        }

        void OnDestroy() { if (instance == this) instance = null; }

        void OnTrigger(string t) { Current.OnTrigger(t); }
        void OnSaveCaptured(SaveSystem.SaveData data) { SaveSystem.SetContrib(data, RunStats.SaveKey, Current.ExportJson()); }
        void OnSaveApplied(SaveSystem.SaveData data) { Current.ImportJson(SaveSystem.GetContrib(data, RunStats.SaveKey)); }
    }
}
