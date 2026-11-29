using System;
using System.Collections.Generic;
using LightShadow.Core;
using LightShadow.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LightShadow.Gameplay
{
    // Data-driven side chapters: short optional goals built from things that
    // already happen in the school (puzzle solved, item picked up, a hide-and-
    // seek search survived, fuses restored). No new geometry and no scene edit.
    // A chapter is a list of steps (a trigger name plus a count) that may be
    // done in any order; finishing every step pays a Bright Idea Meter reward
    // and shows a message. Trigger names are the audio cue router's
    // (Docs/AUDIO_CUE_ROUTER.md), delivered through GameTriggerBus; a trailing
    // ":*" matches any id ("puzzle_solved:*").
    // The default chapters ship in code; Resources/Chapters/side_chapters.json
    // (same shape) replaces them without a code change.
    [Serializable]
    public class ChapterStep
    {
        public string trigger = "";
        public int count = 1;
        public string textEn = "";
        public string textAr = "";
    }

    [Serializable]
    public class ChapterDef
    {
        public string id = "";
        public string titleEn = "";
        public string titleAr = "";
        public ChapterStep[] steps = new ChapterStep[0];
        public float meterReward = 0f;
        public string doneEn = "";
        public string doneAr = "";
    }

    [Serializable]
    public class ChapterTable
    {
        public ChapterDef[] chapters = new ChapterDef[0];
    }

    // Save blob: step counts per chapter id. Matched by id and step index on
    // load, so editing the JSON between saves cannot shift progress onto the
    // wrong chapter; unknown ids and out-of-range steps are dropped.
    [Serializable]
    public class ChapterSaveEntry
    {
        public string id = "";
        public int[] steps = new int[0];
    }

    [Serializable]
    public class ChapterSaveState
    {
        public ChapterSaveEntry[] chapters = new ChapterSaveEntry[0];
    }

    public static class SideChapterData
    {
        public const string ResourcePath = "Chapters/side_chapters";

        public const string DefaultJson = @"{""chapters"":[
 {""id"":""quiet_hour"",""titleEn"":""The Quiet Hour"",""titleAr"":""الساعة الهادئة"",""meterReward"":20,
  ""doneEn"":""The Quiet Hour: done. The school feels a little less hostile."",
  ""doneAr"":""الساعة الهادئة: اكتملت. المدرسة أقل عدائية قليلًا."",
  ""steps"":[
   {""trigger"":""hide_survived"",""count"":1,""textEn"":""Stay hidden while the Shadow searches"",""textAr"":""ابقي مختبئة بينما يبحث الظل""},
   {""trigger"":""item_added:medkit"",""count"":1,""textEn"":""Find a medkit"",""textAr"":""اعثري على حقيبة إسعاف""},
   {""trigger"":""puzzle_solved:*"",""count"":2,""textEn"":""Solve two puzzles"",""textAr"":""حلّي لغزين""}]},
 {""id"":""steady_hands"",""titleEn"":""Steady Hands"",""titleAr"":""يدان ثابتتان"",""meterReward"":25,
  ""doneEn"":""Steady Hands: done. Your light holds."",
  ""doneAr"":""يدان ثابتتان: اكتملت. ضوؤك ثابت."",
  ""steps"":[
   {""trigger"":""puzzle_solved:*"",""count"":4,""textEn"":""Solve four puzzles"",""textAr"":""حلّي أربعة ألغاز""},
   {""trigger"":""fuse_restored"",""count"":2,""textEn"":""Restore two fuse boxes"",""textAr"":""أعيدي صندوقَي مصاهر""}]},
 {""id"":""close_calls"",""titleEn"":""Close Calls"",""titleAr"":""نجاة بصعوبة"",""meterReward"":30,
  ""doneEn"":""Close Calls: done. You know how to disappear."",
  ""doneAr"":""نجاة بصعوبة: اكتملت. تعرفين كيف تختفين."",
  ""steps"":[
   {""trigger"":""hide_survived"",""count"":2,""textEn"":""Survive two searches in hiding"",""textAr"":""انجي من عمليتَي بحث وأنتِ مختبئة""},
   {""trigger"":""item_added:*"",""count"":3,""textEn"":""Pick up three items"",""textAr"":""التقطي ثلاثة أشياء""}]}
]}";

        public static ChapterDef[] Parse(string json)
        {
            if (string.IsNullOrEmpty(json)) return new ChapterDef[0];
            ChapterTable table;
            try { table = JsonUtility.FromJson<ChapterTable>(json); }
            catch (Exception) { return new ChapterDef[0]; }
            if (table == null || table.chapters == null) return new ChapterDef[0];
            var good = new List<ChapterDef>();
            var seen = new HashSet<string>();
            foreach (ChapterDef c in table.chapters)
            {
                if (!IsValid(c) || !seen.Add(c.id)) continue;
                good.Add(Normalise(c));
            }
            return good.ToArray();
        }

        public static bool IsValid(ChapterDef c)
        {
            if (c == null || string.IsNullOrEmpty(c.id) || c.steps == null || c.steps.Length == 0) return false;
            foreach (ChapterStep s in c.steps)
            {
                if (s == null || string.IsNullOrEmpty(s.trigger)) return false;
            }
            return true;
        }

        public static ChapterDef Normalise(ChapterDef c)
        {
            var steps = new ChapterStep[c.steps.Length];
            for (int i = 0; i < steps.Length; i++)
            {
                ChapterStep s = c.steps[i];
                steps[i] = new ChapterStep { trigger = s.trigger, count = Mathf.Max(1, s.count), textEn = s.textEn, textAr = s.textAr };
            }
            return new ChapterDef
            {
                id = c.id, titleEn = c.titleEn, titleAr = c.titleAr, steps = steps,
                meterReward = (float.IsNaN(c.meterReward) || c.meterReward < 0f) ? 0f : c.meterReward,
                doneEn = c.doneEn, doneAr = c.doneAr
            };
        }

        // Exact match, or "prefix:*" covering "prefix:anything".
        public static bool Matches(string stepTrigger, string fired)
        {
            if (string.IsNullOrEmpty(stepTrigger) || string.IsNullOrEmpty(fired)) return false;
            if (stepTrigger == fired) return true;
            if (!stepTrigger.EndsWith(":*")) return false;
            string prefix = stepTrigger.Substring(0, stepTrigger.Length - 1); // keeps the colon
            return fired.StartsWith(prefix, StringComparison.Ordinal) && fired.Length > prefix.Length;
        }
    }

    // Pure progress tracker for a set of chapters, in table order. Only the
    // first unfinished chapter is "active" and counts triggers, so chapters play
    // one after another and the HUD shows one at a time.
    public class ChapterTracker
    {
        public enum Result { None, StepProgress, StepDone, ChapterDone }

        readonly ChapterDef[] defs;
        readonly int[][] progress;
        readonly bool[] done;

        public ChapterTracker(ChapterDef[] chapters)
        {
            defs = chapters ?? new ChapterDef[0];
            progress = new int[defs.Length][];
            done = new bool[defs.Length];
            for (int i = 0; i < defs.Length; i++) progress[i] = new int[defs[i].steps.Length];
        }

        public int ChapterCount { get { return defs.Length; } }

        // Index of the active chapter, or -1 when all are done (or none exist).
        public int ActiveIndex
        {
            get
            {
                for (int i = 0; i < defs.Length; i++) if (!done[i]) return i;
                return -1;
            }
        }

        public bool IsDone(int chapter) { return chapter >= 0 && chapter < done.Length && done[chapter]; }

        public int StepProgress(int chapter, int step)
        {
            if (chapter < 0 || chapter >= defs.Length) return 0;
            if (step < 0 || step >= progress[chapter].Length) return 0;
            return progress[chapter][step];
        }

        public bool StepDone(int chapter, int step)
        {
            if (chapter < 0 || chapter >= defs.Length) return false;
            if (step < 0 || step >= defs[chapter].steps.Length) return false;
            return progress[chapter][step] >= defs[chapter].steps[step].count;
        }

        // Feeds one fired trigger to the active chapter. Returns the strongest
        // thing that happened; chapterIndex is the chapter it happened in.
        public Result OnTrigger(string fired, out int chapterIndex)
        {
            chapterIndex = ActiveIndex;
            if (chapterIndex < 0) return Result.None;
            ChapterDef def = defs[chapterIndex];
            Result best = Result.None;
            for (int s = 0; s < def.steps.Length; s++)
            {
                if (StepDone(chapterIndex, s)) continue;
                if (!SideChapterData.Matches(def.steps[s].trigger, fired)) continue;
                progress[chapterIndex][s]++;
                Result r = StepDone(chapterIndex, s) ? Result.StepDone : Result.StepProgress;
                if (r > best) best = r;
                break; // one trigger advances one step
            }
            if (best == Result.None) return Result.None;
            bool all = true;
            for (int s = 0; s < def.steps.Length; s++) if (!StepDone(chapterIndex, s)) { all = false; break; }
            if (all) { done[chapterIndex] = true; return Result.ChapterDone; }
            return best;
        }

        public const string SaveKey = "side_chapters";

        public string ExportJson()
        {
            var state = new ChapterSaveState { chapters = new ChapterSaveEntry[defs.Length] };
            for (int i = 0; i < defs.Length; i++)
                state.chapters[i] = new ChapterSaveEntry { id = defs[i].id, steps = (int[])progress[i].Clone() };
            return JsonUtility.ToJson(state);
        }

        // Replaces all progress with the saved one. Empty or bad JSON just
        // resets. Counts are clamped to each step's target.
        public void ImportJson(string json)
        {
            Reset();
            if (string.IsNullOrEmpty(json)) return;
            ChapterSaveState state;
            try { state = JsonUtility.FromJson<ChapterSaveState>(json); }
            catch (Exception) { return; }
            if (state == null || state.chapters == null) return;
            foreach (ChapterSaveEntry e in state.chapters)
            {
                if (e == null || string.IsNullOrEmpty(e.id) || e.steps == null) continue;
                int c = IndexOf(e.id);
                if (c < 0) continue;
                for (int s = 0; s < e.steps.Length && s < progress[c].Length; s++)
                    progress[c][s] = Mathf.Clamp(e.steps[s], 0, defs[c].steps[s].count);
            }
            for (int i = 0; i < defs.Length; i++)
            {
                bool all = true;
                for (int s = 0; s < defs[i].steps.Length; s++) if (!StepDone(i, s)) { all = false; break; }
                done[i] = all;
            }
        }

        public int IndexOf(string chapterId)
        {
            for (int i = 0; i < defs.Length; i++) if (defs[i].id == chapterId) return i;
            return -1;
        }

        public void Reset()
        {
            for (int i = 0; i < defs.Length; i++)
            {
                done[i] = false;
                for (int s = 0; s < progress[i].Length; s++) progress[i][s] = 0;
            }
        }

        // The first unfinished step of the active chapter, or -1.
        public int NextStep()
        {
            int c = ActiveIndex;
            if (c < 0) return -1;
            for (int s = 0; s < defs[c].steps.Length; s++) if (!StepDone(c, s)) return s;
            return -1;
        }
    }

    // Runtime: School scene only, no scene edit. Progress is per run and is not
    // saved (a reload starts the chapters over; flagged for the owner).
    public class SideChapterDirector : MonoBehaviour
    {
        static SideChapterDirector instance;
        ChapterDef[] defs = new ChapterDef[0];
        ChapterTracker tracker;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Hook()
        {
            SceneManager.sceneLoaded += (scene, mode) => EnsureFor(scene);
            EnsureFor(SceneManager.GetActiveScene());
        }

        static void EnsureFor(Scene scene)
        {
            if (scene.name != SceneNames.School || instance != null) return;
            var go = new GameObject("SideChapterDirector");
            instance = go.AddComponent<SideChapterDirector>();
        }

        void Awake()
        {
            TextAsset asset = Resources.Load<TextAsset>(SideChapterData.ResourcePath);
            defs = SideChapterData.Parse(asset != null ? asset.text : SideChapterData.DefaultJson);
            if (defs.Length == 0) defs = SideChapterData.Parse(SideChapterData.DefaultJson);
            tracker = new ChapterTracker(defs);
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

        void OnSaveCaptured(SaveSystem.SaveData data)
        {
            if (tracker != null) SaveSystem.SetContrib(data, ChapterTracker.SaveKey, tracker.ExportJson());
        }

        void OnSaveApplied(SaveSystem.SaveData data)
        {
            if (tracker == null) return;
            tracker.ImportJson(SaveSystem.GetContrib(data, ChapterTracker.SaveKey));
            HUDRefresh();
        }

        static void HUDRefresh()
        {
            LightShadow.UI.HUDController hud = LightShadow.UI.HUDController.Instance;
            if (hud != null) hud.RefreshObjectives();
        }
        void OnDestroy() { if (instance == this) instance = null; }

        // The line the HUD objective list appends: "Side chapter: The Quiet
        // Hour - Find a medkit (0/1)"; empty when there is nothing active.
        public static string HudLine()
        {
            return instance != null ? instance.BuildLine() : "";
        }

        string BuildLine()
        {
            if (tracker == null) return "";
            int c = tracker.ActiveIndex;
            if (c < 0) return "";
            int s = tracker.NextStep();
            if (s < 0) return "";
            bool ar = Localization.Current == GameLanguage.Arabic;
            ChapterDef def = defs[c];
            ChapterStep step = def.steps[s];
            string title = ar && !string.IsNullOrEmpty(def.titleAr) ? def.titleAr : def.titleEn;
            string text = ar && !string.IsNullOrEmpty(step.textAr) ? step.textAr : step.textEn;
            return FormatLine(ar, title, text, tracker.StepProgress(c, s), step.count);
        }

        public static string FormatLine(bool arabic, string title, string stepText, int have, int need)
        {
            string head = arabic ? "فصل جانبي" : "Side chapter";
            string count = need > 1 ? " (" + Mathf.Min(have, need) + "/" + need + ")" : "";
            return head + ": " + title + " - " + stepText + count;
        }

        void OnTrigger(string fired)
        {
            if (tracker == null) return;
            int chapter;
            ChapterTracker.Result r = tracker.OnTrigger(fired, out chapter);
            if (r == ChapterTracker.Result.None) return;

            GameEvents.RaiseChapterProgressed(defs[chapter].id);
            if (r != ChapterTracker.Result.ChapterDone) return;

            ChapterDef def = defs[chapter];
            GameManager gm = GameManager.Instance;
            if (gm != null)
            {
                BrightIdeaMeter meter = gm.GetMeter();
                if (meter != null && def.meterReward > 0f) meter.SetMeter(meter.Meter + def.meterReward);
                bool ar = Localization.Current == GameLanguage.Arabic;
                string msg = ar && !string.IsNullOrEmpty(def.doneAr) ? def.doneAr : def.doneEn;
                if (!string.IsNullOrEmpty(msg)) gm.ShowMessage(msg, 5f);
            }
            GameEvents.RaiseChapterCompleted(def.id);
        }
    }
}
