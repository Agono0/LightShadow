using System;
using System.Collections.Generic;
using UnityEngine;

namespace LightShadow.Contrib.Abdelraouf.Achievements
{
    // Lecture game elements (Multimedia course, "Game Elements"): Points,
    // Badges (collected after a number of points), Trophies (awarded for a
    // behavioural goal), Level / Rank, Status and Feedback. Pure rules, no
    // scene or UnityEngine state beyond JsonUtility, so EditMode tests cover
    // everything. The runtime host (AchievementHost) feeds it the trigger
    // strings the game already raises on GameTriggerBus.
    public enum AwardKind { Badge = 0, Trophy = 1 }

    public struct Award
    {
        public string id;
        public AwardKind kind;
        public string en;
        public string ar;
    }

    [Serializable]
    public class AchievementState
    {
        public int points;
        public int hints;
        public int caught;
        public int fuses;
        public int hides;
        public int gate;
        public List<string> puzzles = new List<string>();
        public List<string> earned = new List<string>();
    }

    public class AchievementTracker
    {
        public const string SaveKey = "abdelraouf.achievements";

        // Points per moment. "caught" and "hint_used" are worth nothing: they
        // are counted only for the behavioural trophies.
        public const int PuzzlePoints = 100;
        public const int FusePoints = 150;
        public const int HidePoints = 75;
        public const int GatePoints = 200;
        public const int DawnPoints = 300;

        // Level N starts at LevelFloors[N-1] points.
        public static readonly int[] LevelFloors = { 0, 200, 500, 900, 1400 };
        public static readonly string[] LevelEn = { "Newcomer", "Night Student", "Night Scholar", "Night Keeper", "Light Bearer" };
        public static readonly string[] LevelAr = { "وافد جديد", "طالب الليل", "عالِم الليل", "حارس الليل", "حامل النور" };

        public const int PuzzleCount = 7;
        public const int FuseCount = 3;

        struct BadgeDef { public string id; public int points; public string en; public string ar; }

        static readonly BadgeDef[] Badges =
        {
            new BadgeDef { id = "badge_bronze", points = 300, en = "Bronze badge: 300 points", ar = "شارة برونزية: ٣٠٠ نقطة" },
            new BadgeDef { id = "badge_silver", points = 700, en = "Silver badge: 700 points", ar = "شارة فضية: ٧٠٠ نقطة" },
            new BadgeDef { id = "badge_gold", points = 1200, en = "Gold badge: 1200 points", ar = "شارة ذهبية: ١٢٠٠ نقطة" },
        };

        readonly AchievementState state = new AchievementState();

        public int Points { get { return state.points; } }
        public int PuzzlesSolved { get { return state.puzzles.Count; } }
        public int EarnedCount { get { return state.earned.Count; } }
        public bool Has(string id) { return state.earned.Contains(id); }

        public int Level { get { return LevelFor(state.points); } }
        public string LevelName(bool arabic) { return NameFor(Level, arabic); }

        public static int LevelFor(int points)
        {
            int level = 1;
            for (int i = 1; i < LevelFloors.Length; i++)
                if (points >= LevelFloors[i]) level = i + 1;
            return level;
        }

        public static string NameFor(int level, bool arabic)
        {
            int i = Mathf.Clamp(level, 1, LevelFloors.Length) - 1;
            return arabic ? LevelAr[i] : LevelEn[i];
        }

        // Points still needed for the next level, or 0 at the top level.
        public int PointsToNextLevel
        {
            get
            {
                int level = Level;
                return level >= LevelFloors.Length ? 0 : LevelFloors[level] - state.points;
            }
        }

        // Feeds one trigger. Returns what this trigger newly earned: a level-up
        // is not an award, read Level before and after. Unknown triggers do nothing.
        public List<Award> Record(string trigger)
        {
            var won = new List<Award>();
            if (string.IsNullOrEmpty(trigger)) return won;

            if (trigger.StartsWith("puzzle_solved:", StringComparison.Ordinal) && trigger.Length > 14)
            {
                string id = trigger.Substring(14);
                if (state.puzzles.Contains(id)) return won;
                state.puzzles.Add(id);
                state.points += PuzzlePoints;
            }
            else if (trigger == "fuse_restored") { state.fuses++; state.points += FusePoints; }
            else if (trigger == "hide_survived") { state.hides++; state.points += HidePoints; }
            else if (trigger == "gate_powered") { state.gate++; state.points += GatePoints; }
            else if (trigger == "dawn") { state.points += DawnPoints; }
            else if (trigger == "caught") state.caught++;
            else if (trigger.StartsWith("hint_used:", StringComparison.Ordinal)) state.hints++;
            else return won;

            Check(won);
            return won;
        }

        void Check(List<Award> won)
        {
            foreach (BadgeDef b in Badges)
                if (state.points >= b.points)
                    Grant(won, new Award { id = b.id, kind = AwardKind.Badge, en = b.en, ar = b.ar });

            if (state.puzzles.Count >= 1)
                Grant(won, Trophy("trophy_first_light", "Trophy: First Light, first puzzle solved", "كأس: أول نور، حليت أول لغز"));
            if (state.puzzles.Count >= PuzzleCount)
                Grant(won, Trophy("trophy_all_wings", "Trophy: All Wings, all seven puzzles solved", "كأس: كل الأجنحة، حليت الألغاز السبعة"));
            if (state.hides >= 2)
                Grant(won, Trophy("trophy_hider", "Trophy: Hide and Seek, survived two searches", "كأس: استغمّيّة، نجيت من تفتيشتين"));
            if (state.fuses >= FuseCount)
                Grant(won, Trophy("trophy_fuse_keeper", "Trophy: Fuse Keeper, all three fuses restored", "كأس: حارس الفيوزات، رجّعت الفيوزات التلاتة"));
            // Behavioural goals, judged when the gate is powered.
            if (state.gate >= 1 && state.hints == 0)
                Grant(won, Trophy("trophy_self_taught", "Trophy: Self-Taught, gate powered with no hints", "كأس: معتمد على نفسك، فتحت البوابة من غير تلميحات"));
            if (state.gate >= 1 && state.caught == 0)
                Grant(won, Trophy("trophy_untouchable", "Trophy: Untouchable, gate powered without being caught", "كأس: ما حدّش لمسك، فتحت البوابة من غير ما تتمسك"));
        }

        static Award Trophy(string id, string en, string ar)
        {
            return new Award { id = id, kind = AwardKind.Trophy, en = en, ar = ar };
        }

        void Grant(List<Award> won, Award a)
        {
            if (state.earned.Contains(a.id)) return;
            state.earned.Add(a.id);
            won.Add(a);
        }

        public static string Text(Award a, bool arabic) { return arabic ? a.ar : a.en; }

        public string ExportJson() { return JsonUtility.ToJson(state); }

        // Replaces all progress. Empty or bad JSON leaves a fresh start; negative
        // numbers are clamped and duplicate ids dropped, so a hand-edited or old
        // save cannot break the rules.
        public void ImportJson(string json)
        {
            Reset();
            if (string.IsNullOrEmpty(json)) return;
            AchievementState s;
            try { s = JsonUtility.FromJson<AchievementState>(json); }
            catch (Exception) { return; }
            if (s == null) return;
            state.points = Mathf.Max(0, s.points);
            state.hints = Mathf.Max(0, s.hints);
            state.caught = Mathf.Max(0, s.caught);
            state.fuses = Mathf.Max(0, s.fuses);
            state.hides = Mathf.Max(0, s.hides);
            state.gate = Mathf.Max(0, s.gate);
            AddDistinct(state.puzzles, s.puzzles);
            AddDistinct(state.earned, s.earned);
        }

        public void Reset()
        {
            state.points = state.hints = state.caught = state.fuses = state.hides = state.gate = 0;
            state.puzzles.Clear();
            state.earned.Clear();
        }

        static void AddDistinct(List<string> into, List<string> from)
        {
            if (from == null) return;
            foreach (string s in from)
                if (!string.IsNullOrEmpty(s) && !into.Contains(s)) into.Add(s);
        }
    }
}
