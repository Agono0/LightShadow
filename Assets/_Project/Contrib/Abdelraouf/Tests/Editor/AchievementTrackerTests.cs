using LightShadow.Contrib.Abdelraouf.Achievements;
using NUnit.Framework;

namespace LightShadow.Contrib.Abdelraouf.Tests.Editor
{
    // Pure rules of the badges, trophies and levels (lecture game elements).
    public class AchievementTrackerTests
    {
        static void Solve(AchievementTracker t, int n)
        {
            for (int i = 0; i < n; i++) t.Record("puzzle_solved:p" + i);
        }

        [Test]
        public void Puzzle_AddsPoints_AndGrantsFirstLightOnce()
        {
            var t = new AchievementTracker();
            var won = t.Record("puzzle_solved:a");
            Assert.AreEqual(AchievementTracker.PuzzlePoints, t.Points);
            Assert.AreEqual(1, won.Count);
            Assert.AreEqual("trophy_first_light", won[0].id);
            Assert.AreEqual(AwardKind.Trophy, won[0].kind);
            Assert.AreEqual(0, t.Record("puzzle_solved:a").Count);
            Assert.AreEqual(AchievementTracker.PuzzlePoints, t.Points);
        }

        [Test]
        public void UnknownAndEmptyTriggers_DoNothing()
        {
            var t = new AchievementTracker();
            Assert.AreEqual(0, t.Record(null).Count);
            Assert.AreEqual(0, t.Record("").Count);
            Assert.AreEqual(0, t.Record("menace_high").Count);
            Assert.AreEqual(0, t.Record("puzzle_solved:").Count);
            Assert.AreEqual(0, t.Points);
        }

        [Test]
        public void Badges_AreGrantedAtPointThresholds()
        {
            var t = new AchievementTracker();
            Solve(t, 3);
            Assert.IsTrue(t.Has("badge_bronze"));
            Assert.IsFalse(t.Has("badge_silver"));
            Solve(t, 7);
            Assert.IsTrue(t.Has("badge_silver"));
            Assert.IsFalse(t.Has("badge_gold"));
            for (int i = 0; i < 4; i++) t.Record("fuse_restored");
            Assert.IsTrue(t.Has("badge_gold"));
        }

        [Test]
        public void Level_FollowsPointFloors()
        {
            Assert.AreEqual(1, AchievementTracker.LevelFor(0));
            Assert.AreEqual(1, AchievementTracker.LevelFor(199));
            Assert.AreEqual(2, AchievementTracker.LevelFor(200));
            Assert.AreEqual(5, AchievementTracker.LevelFor(1400));
            Assert.AreEqual(5, AchievementTracker.LevelFor(99999));
            Assert.AreEqual(1, AchievementTracker.LevelFor(-5));
        }

        [Test]
        public void PointsToNextLevel_CountsDown_AndIsZeroAtTop()
        {
            var t = new AchievementTracker();
            Assert.AreEqual(200, t.PointsToNextLevel);
            t.Record("puzzle_solved:a");
            Assert.AreEqual(100, t.PointsToNextLevel);
            t.Record("dawn");
            t.Record("dawn");
            t.Record("dawn");
            t.Record("dawn");
            t.Record("dawn");
            Assert.AreEqual(0, t.PointsToNextLevel);
        }

        [Test]
        public void LevelNames_ExistInBothLanguages_ForEveryLevel()
        {
            Assert.AreEqual(AchievementTracker.LevelFloors.Length, AchievementTracker.LevelEn.Length);
            Assert.AreEqual(AchievementTracker.LevelFloors.Length, AchievementTracker.LevelAr.Length);
            for (int i = 1; i <= AchievementTracker.LevelFloors.Length; i++)
            {
                Assert.IsNotEmpty(AchievementTracker.NameFor(i, false));
                Assert.IsNotEmpty(AchievementTracker.NameFor(i, true));
            }
        }

        [Test]
        public void SelfTaught_NeedsNoHints_WhenGateIsPowered()
        {
            var clean = new AchievementTracker();
            clean.Record("gate_powered");
            Assert.IsTrue(clean.Has("trophy_self_taught"));

            var hinted = new AchievementTracker();
            hinted.Record("hint_used:p1");
            hinted.Record("gate_powered");
            Assert.IsFalse(hinted.Has("trophy_self_taught"));
        }

        [Test]
        public void Untouchable_NeedsNoCatches_WhenGateIsPowered()
        {
            var t = new AchievementTracker();
            t.Record("caught");
            t.Record("gate_powered");
            Assert.IsFalse(t.Has("trophy_untouchable"));
            Assert.IsTrue(t.Has("trophy_self_taught"));
        }

        [Test]
        public void SelfTaught_IsNotGrantedBeforeTheGate()
        {
            var t = new AchievementTracker();
            Solve(t, 2);
            Assert.IsFalse(t.Has("trophy_self_taught"));
            Assert.IsFalse(t.Has("trophy_untouchable"));
        }

        [Test]
        public void CountTrophies_Hider_FuseKeeper_AllWings()
        {
            var t = new AchievementTracker();
            t.Record("hide_survived");
            Assert.IsFalse(t.Has("trophy_hider"));
            t.Record("hide_survived");
            Assert.IsTrue(t.Has("trophy_hider"));
            t.Record("fuse_restored");
            t.Record("fuse_restored");
            Assert.IsFalse(t.Has("trophy_fuse_keeper"));
            t.Record("fuse_restored");
            Assert.IsTrue(t.Has("trophy_fuse_keeper"));
            Solve(t, AchievementTracker.PuzzleCount - 1);
            Assert.IsFalse(t.Has("trophy_all_wings"));
            t.Record("puzzle_solved:last");
            Assert.IsTrue(t.Has("trophy_all_wings"));
        }

        [Test]
        public void AllAwards_HaveEnglishAndArabicText()
        {
            var t = new AchievementTracker();
            Solve(t, AchievementTracker.PuzzleCount);
            t.Record("hide_survived");
            t.Record("hide_survived");
            for (int i = 0; i < 3; i++) t.Record("fuse_restored");
            var won = t.Record("gate_powered");
            Assert.IsNotEmpty(won);
            foreach (Award a in won)
            {
                Assert.IsNotEmpty(AchievementTracker.Text(a, false), a.id);
                Assert.IsNotEmpty(AchievementTracker.Text(a, true), a.id);
            }
        }

        [Test]
        public void Json_RoundTrips_AndKeepsEarnedAwards()
        {
            var t = new AchievementTracker();
            Solve(t, 4);
            t.Record("hide_survived");
            t.Record("caught");
            var copy = new AchievementTracker();
            copy.ImportJson(t.ExportJson());
            Assert.AreEqual(t.Points, copy.Points);
            Assert.AreEqual(t.PuzzlesSolved, copy.PuzzlesSolved);
            Assert.AreEqual(t.EarnedCount, copy.EarnedCount);
            Assert.IsTrue(copy.Has("badge_bronze"));
            Assert.AreEqual(0, copy.Record("puzzle_solved:p0").Count);
        }

        [Test]
        public void Import_BadOrEmptyJson_ResetsToFresh()
        {
            var t = new AchievementTracker();
            Solve(t, 2);
            t.ImportJson("{not json");
            Assert.AreEqual(0, t.Points);
            Solve(t, 2);
            t.ImportJson("");
            Assert.AreEqual(0, t.Points);
            Assert.AreEqual(0, t.EarnedCount);
        }

        [Test]
        public void Import_ClampsNegativesAndDropsDuplicateIds()
        {
            var t = new AchievementTracker();
            t.ImportJson("{\"points\":-40,\"hints\":-1,\"puzzles\":[\"a\",\"a\",\"\"],\"earned\":[\"badge_bronze\",\"badge_bronze\"]}");
            Assert.AreEqual(0, t.Points);
            Assert.AreEqual(1, t.PuzzlesSolved);
            Assert.AreEqual(1, t.EarnedCount);
        }

        [Test]
        public void Reset_ClearsEverything()
        {
            var t = new AchievementTracker();
            Solve(t, 3);
            t.Reset();
            Assert.AreEqual(0, t.Points);
            Assert.AreEqual(0, t.EarnedCount);
            Assert.AreEqual(1, t.Level);
        }

        [Test]
        public void TriggersUsed_AreKnownToTheGame()
        {
            // The tracker reads these names; the game must be able to raise them.
            foreach (string name in new[] { "puzzle_solved:x", "hint_used:x", "fuse_restored", "hide_survived", "gate_powered", "dawn", "caught" })
                Assert.IsTrue(LightShadow.Audio.TriggerCatalog.IsKnown(name), name);
        }
    }
}
