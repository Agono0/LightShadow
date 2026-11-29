using LightShadow.Audio;
using LightShadow.Gameplay;
using NUnit.Framework;

namespace LightShadow.Tests.Editor
{
    // Every trigger named in a data table must be one the game can raise.
    public class TriggerCatalogTests
    {
        [Test]
        public void IsKnown_ExactAndInstances()
        {
            Assert.IsTrue(TriggerCatalog.IsKnown("hide_survived"));
            Assert.IsTrue(TriggerCatalog.IsKnown("item_added:medkit"));
            Assert.IsTrue(TriggerCatalog.IsKnown("item_added:*"));
            Assert.IsTrue(TriggerCatalog.IsKnown("puzzle_solved:Puzzle_MapLocker"));
            Assert.IsTrue(TriggerCatalog.IsKnown("chapter_done:quiet_hour"));
            Assert.IsTrue(TriggerCatalog.IsKnown("enemy_state:Chase"));
        }

        [Test]
        public void IsKnown_RejectsTyposAndEmpties()
        {
            Assert.IsFalse(TriggerCatalog.IsKnown(null));
            Assert.IsFalse(TriggerCatalog.IsKnown(""));
            Assert.IsFalse(TriggerCatalog.IsKnown("hide_survive"));
            Assert.IsFalse(TriggerCatalog.IsKnown("item_added:"));
            Assert.IsFalse(TriggerCatalog.IsKnown("item_added"));
            Assert.IsFalse(TriggerCatalog.IsKnown("enemy_state:Chasing"));
            Assert.IsFalse(TriggerCatalog.IsKnown("escape"));
        }

        [Test]
        public void Wildcard_DoesNotMatchTheBareName()
        {
            Assert.IsFalse(TriggerCatalog.IsKnown("puzzle_solved"));
            Assert.IsFalse(TriggerCatalog.IsKnown("puzzle_solved:"));
        }

        [Test]
        public void CueTable_Defaults_UseOnlyKnownTriggers()
        {
            foreach (CueRule r in LightShadow.Audio.AudioCueTable.Parse(LightShadow.Audio.AudioCueTable.DefaultJson))
            {
                if (r.trigger == "menace_high" || r.trigger == "menace_calm") continue;
                Assert.IsTrue(TriggerCatalog.IsKnown(r.trigger), r.trigger);
            }
        }

        [Test]
        public void Toast_Defaults_UseOnlyKnownTriggers()
        {
            foreach (ToastRule r in ToastRules.Parse(ToastRules.DefaultJson))
                Assert.IsTrue(TriggerCatalog.IsKnown(r.trigger), r.trigger);
        }

        [Test]
        public void SideChapter_Defaults_UseOnlyKnownTriggers()
        {
            foreach (ChapterDef c in SideChapterData.Parse(SideChapterData.DefaultJson))
                foreach (ChapterStep s in c.steps)
                    Assert.IsTrue(TriggerCatalog.IsKnown(s.trigger), c.id + ": " + s.trigger);
        }

        [Test]
        public void Chapters_HaveBothLanguagesAndPositiveCounts()
        {
            foreach (ChapterDef c in SideChapterData.Parse(SideChapterData.DefaultJson))
            {
                Assert.IsNotEmpty(c.titleEn, c.id); Assert.IsNotEmpty(c.titleAr, c.id);
                Assert.IsNotEmpty(c.doneEn, c.id); Assert.IsNotEmpty(c.doneAr, c.id);
                foreach (ChapterStep s in c.steps)
                {
                    Assert.IsNotEmpty(s.textEn, c.id); Assert.IsNotEmpty(s.textAr, c.id);
                    Assert.GreaterOrEqual(s.count, 1);
                }
            }
        }

        [Test]
        public void Toasts_HaveBothLanguages()
        {
            foreach (ToastRule r in ToastRules.Parse(ToastRules.DefaultJson))
            {
                Assert.IsNotEmpty(r.textEn, r.trigger); Assert.IsNotEmpty(r.textAr, r.trigger);
            }
        }

        [Test]
        public void ChapterDone_CuePlaysAVoiceLine_ForAnyChapter()
        {
            var rules = LightShadow.Audio.AudioCueTable.Parse(LightShadow.Audio.AudioCueTable.DefaultJson);
            Assert.AreEqual(1, LightShadow.Audio.AudioCueTable.Match(rules, "chapter_done:quiet_hour").Count);
            Assert.AreEqual(1, LightShadow.Audio.AudioCueTable.Match(rules, "chapter_done:close_calls").Count);
        }

        [Test]
        public void ChaptersCanChain_OnChapterDone()
        {
            var next = new ChapterDef { id = "n", steps = new[] { new ChapterStep { trigger = "chapter_done:*" } } };
            var t = new ChapterTracker(new[] { next });
            int ch;
            Assert.AreEqual(ChapterTracker.Result.ChapterDone, t.OnTrigger("chapter_done:quiet_hour", out ch));
        }
    }
}
