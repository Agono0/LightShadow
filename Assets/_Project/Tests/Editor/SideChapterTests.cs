using LightShadow.Core;
using LightShadow.Gameplay;
using NUnit.Framework;

namespace LightShadow.Tests.Editor
{
    // Pure rules of the side chapters: JSON parsing, trigger matching, tracker.
    public class SideChapterTests
    {
        static ChapterDef Chapter(string id, params ChapterStep[] steps)
        {
            return new ChapterDef { id = id, steps = steps };
        }

        static ChapterStep Step(string trigger, int count = 1)
        {
            return new ChapterStep { trigger = trigger, count = count };
        }

        [Test]
        public void DefaultJson_ParsesTwoValidChapters()
        {
            ChapterDef[] defs = SideChapterData.Parse(SideChapterData.DefaultJson);
            Assert.AreEqual(3, defs.Length);
            Assert.AreEqual("quiet_hour", defs[0].id);
            Assert.AreEqual(3, defs[0].steps.Length);
            Assert.Greater(defs[0].meterReward, 0f);
        }

        [Test]
        public void Parse_BadJsonOrEmpty_GivesNoChapters()
        {
            Assert.AreEqual(0, SideChapterData.Parse(null).Length);
            Assert.AreEqual(0, SideChapterData.Parse("").Length);
            Assert.AreEqual(0, SideChapterData.Parse("{not json").Length);
        }

        [Test]
        public void Parse_DropsInvalidAndDuplicateChapters()
        {
            string json = "{\"chapters\":[{\"id\":\"\",\"steps\":[{\"trigger\":\"a\"}]},"
                + "{\"id\":\"x\",\"steps\":[]},{\"id\":\"y\",\"steps\":[{\"trigger\":\"\"}]},"
                + "{\"id\":\"ok\",\"steps\":[{\"trigger\":\"hide_survived\"}]},"
                + "{\"id\":\"ok\",\"steps\":[{\"trigger\":\"fuse_restored\"}]}]}";
            ChapterDef[] defs = SideChapterData.Parse(json);
            Assert.AreEqual(1, defs.Length);
            Assert.AreEqual("hide_survived", defs[0].steps[0].trigger);
        }

        [Test]
        public void Normalise_ClampsCountAndReward()
        {
            var c = Chapter("c", new ChapterStep { trigger = "t", count = 0 });
            c.meterReward = -5f;
            ChapterDef n = SideChapterData.Normalise(c);
            Assert.AreEqual(1, n.steps[0].count);
            Assert.AreEqual(0f, n.meterReward);
        }

        [Test]
        public void Matches_ExactAndWildcard()
        {
            Assert.IsTrue(SideChapterData.Matches("hide_survived", "hide_survived"));
            Assert.IsTrue(SideChapterData.Matches("puzzle_solved:*", "puzzle_solved:lab"));
            Assert.IsFalse(SideChapterData.Matches("puzzle_solved:*", "puzzle_solved"));
            Assert.IsFalse(SideChapterData.Matches("puzzle_solved:*", "item_added:lab"));
            Assert.IsFalse(SideChapterData.Matches("item_added:medkit", "item_added:key"));
            Assert.IsFalse(SideChapterData.Matches("", "x"));
            Assert.IsFalse(SideChapterData.Matches("x", null));
        }

        [Test]
        public void Tracker_MultiCountStep_ReportsProgressThenDone()
        {
            var t = new ChapterTracker(new[] { Chapter("a", Step("two", 2)) });
            int ch;
            Assert.AreEqual(ChapterTracker.Result.StepProgress, t.OnTrigger("two", out ch));
            Assert.AreEqual(1, t.StepProgress(0, 0));
            Assert.AreEqual(ChapterTracker.Result.ChapterDone, t.OnTrigger("two", out ch));
            Assert.IsTrue(t.IsDone(0));
        }

        [Test]
        public void Tracker_ChapterDone_OnlyWhenEveryStepDone()
        {
            var t = new ChapterTracker(new[] { Chapter("a", Step("x"), Step("y")) });
            int ch;
            Assert.AreEqual(ChapterTracker.Result.StepDone, t.OnTrigger("x", out ch));
            Assert.IsFalse(t.IsDone(0));
            Assert.AreEqual(ChapterTracker.Result.ChapterDone, t.OnTrigger("y", out ch));
            Assert.AreEqual(0, ch);
        }

        [Test]
        public void Tracker_UnrelatedTrigger_DoesNothing()
        {
            var t = new ChapterTracker(new[] { Chapter("a", Step("x")) });
            int ch;
            Assert.AreEqual(ChapterTracker.Result.None, t.OnTrigger("nope", out ch));
            Assert.AreEqual(0, t.StepProgress(0, 0));
        }

        [Test]
        public void Tracker_ExtraTriggersAfterStepDone_AreIgnored()
        {
            var t = new ChapterTracker(new[] { Chapter("a", Step("x"), Step("y")) });
            int ch;
            t.OnTrigger("x", out ch);
            Assert.AreEqual(ChapterTracker.Result.None, t.OnTrigger("x", out ch));
            Assert.AreEqual(1, t.StepProgress(0, 0));
        }

        [Test]
        public void Tracker_ChaptersPlayOneAfterAnother()
        {
            var t = new ChapterTracker(new[] { Chapter("a", Step("x")), Chapter("b", Step("y")) });
            int ch;
            Assert.AreEqual(0, t.ActiveIndex);
            Assert.AreEqual(ChapterTracker.Result.None, t.OnTrigger("y", out ch));
            t.OnTrigger("x", out ch);
            Assert.AreEqual(1, t.ActiveIndex);
            Assert.AreEqual(ChapterTracker.Result.ChapterDone, t.OnTrigger("y", out ch));
            Assert.AreEqual(-1, t.ActiveIndex);
            Assert.AreEqual(-1, t.NextStep());
        }

        [Test]
        public void Tracker_WildcardStep_CountsDifferentIds()
        {
            var t = new ChapterTracker(new[] { Chapter("a", Step("puzzle_solved:*", 2)) });
            int ch;
            t.OnTrigger("puzzle_solved:p1", out ch);
            Assert.AreEqual(ChapterTracker.Result.ChapterDone, t.OnTrigger("puzzle_solved:p2", out ch));
        }

        [Test]
        public void Tracker_Reset_StartsOver()
        {
            var t = new ChapterTracker(new[] { Chapter("a", Step("x")) });
            int ch;
            t.OnTrigger("x", out ch);
            t.Reset();
            Assert.AreEqual(0, t.ActiveIndex);
            Assert.AreEqual(0, t.StepProgress(0, 0));
        }

        [Test]
        public void Tracker_EmptyOrNull_IsSafe()
        {
            var t = new ChapterTracker(null);
            int ch;
            Assert.AreEqual(-1, t.ActiveIndex);
            Assert.AreEqual(ChapterTracker.Result.None, t.OnTrigger("x", out ch));
            Assert.IsFalse(t.StepDone(3, 3));
        }

        [Test]
        public void FormatLine_ShowsCountOnlyWhenNeeded()
        {
            Assert.AreEqual("Side chapter: T - Do it", SideChapterDirector.FormatLine(false, "T", "Do it", 0, 1));
            Assert.AreEqual("Side chapter: T - Do it (1/2)", SideChapterDirector.FormatLine(false, "T", "Do it", 1, 2));
            Assert.AreEqual("Side chapter: T - Do it (2/2)", SideChapterDirector.FormatLine(false, "T", "Do it", 5, 2));
        }

        [Test]
        public void TriggerBus_DeliversAndIgnoresEmpty()
        {
            string got = null; int n = 0;
            System.Action<string> h = s => { got = s; n++; };
            GameTriggerBus.Raised += h;
            try
            {
                GameTriggerBus.Raise("");
                GameTriggerBus.Raise(null);
                GameTriggerBus.Raise("hide_survived");
            }
            finally { GameTriggerBus.Raised -= h; }
            Assert.AreEqual("hide_survived", got);
            Assert.AreEqual(1, n);
        }

        static ChapterTracker TwoChapters()
        {
            return new ChapterTracker(new[]
            {
                Chapter("a", Step("x", 2), Step("y")),
                Chapter("b", Step("z"))
            });
        }

        [Test]
        public void Save_RoundTrip_KeepsProgress()
        {
            var t = TwoChapters();
            int ch;
            t.OnTrigger("x", out ch);
            string json = t.ExportJson();
            var u = TwoChapters();
            u.ImportJson(json);
            Assert.AreEqual(1, u.StepProgress(0, 0));
            Assert.AreEqual(0, u.ActiveIndex);
        }

        [Test]
        public void Save_RoundTrip_KeepsFinishedChapters()
        {
            var t = TwoChapters();
            int ch;
            t.OnTrigger("x", out ch); t.OnTrigger("x", out ch); t.OnTrigger("y", out ch);
            var u = TwoChapters();
            u.ImportJson(t.ExportJson());
            Assert.IsTrue(u.IsDone(0));
            Assert.AreEqual(1, u.ActiveIndex);
        }

        [Test]
        public void Import_EmptyOrBad_ResetsToFresh()
        {
            var t = TwoChapters();
            int ch;
            t.OnTrigger("x", out ch);
            t.ImportJson("");
            Assert.AreEqual(0, t.StepProgress(0, 0));
            t.OnTrigger("x", out ch);
            t.ImportJson("{broken");
            Assert.AreEqual(0, t.StepProgress(0, 0));
        }

        [Test]
        public void Import_UnknownIdsAndExtraSteps_AreIgnored()
        {
            var t = TwoChapters();
            t.ImportJson("{\"chapters\":[{\"id\":\"gone\",\"steps\":[1]},{\"id\":\"a\",\"steps\":[1,0,9,9]}]}");
            Assert.AreEqual(1, t.StepProgress(0, 0));
            Assert.AreEqual(0, t.StepProgress(1, 0));
        }

        [Test]
        public void Import_ClampsCountsToTargets()
        {
            var t = TwoChapters();
            t.ImportJson("{\"chapters\":[{\"id\":\"a\",\"steps\":[99,-4]}]}");
            Assert.AreEqual(2, t.StepProgress(0, 0));
            Assert.AreEqual(0, t.StepProgress(0, 1));
            Assert.IsFalse(t.IsDone(0));
        }

        [Test]
        public void Import_AfterReorderedChapters_FollowsIds()
        {
            var t = TwoChapters();
            int ch;
            t.OnTrigger("x", out ch); t.OnTrigger("x", out ch); t.OnTrigger("y", out ch);
            var reordered = new ChapterTracker(new[] { Chapter("b", Step("z")), Chapter("a", Step("x", 2), Step("y")) });
            reordered.ImportJson(t.ExportJson());
            Assert.IsFalse(reordered.IsDone(0));
            Assert.IsTrue(reordered.IsDone(1));
            Assert.AreEqual(0, reordered.ActiveIndex);
        }

        [Test]
        public void IndexOf_FindsByIdOrMinusOne()
        {
            var t = TwoChapters();
            Assert.AreEqual(1, t.IndexOf("b"));
            Assert.AreEqual(-1, t.IndexOf("nope"));
        }

        [Test]
        public void CloseCalls_WildcardItemStepCountsAnyItem()
        {
            ChapterDef[] defs = SideChapterData.Parse(SideChapterData.DefaultJson);
            var t = new ChapterTracker(new[] { defs[2] });
            int ch;
            t.OnTrigger("hide_survived", out ch); t.OnTrigger("hide_survived", out ch);
            t.OnTrigger("item_added:key", out ch); t.OnTrigger("item_added:medkit", out ch);
            Assert.AreEqual(ChapterTracker.Result.ChapterDone, t.OnTrigger("item_added:fuse", out ch));
        }
    }
}
