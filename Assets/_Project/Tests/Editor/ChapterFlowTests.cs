using LightShadow.Core;
using LightShadow.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // Chapter flow (Docs/CHAPTERS.md): the pure table that decides which of the
    // night's three chapters a fuse count belongs to, the card each chapter
    // opens with, and the saved progress that never rewinds.
    //
    // The runtime director (bell, HUD card, autosave) needs the school scene;
    // CI is the first run for that half, so everything decidable is decided
    // here instead.
    public class ChapterFlowTests
    {
        [TearDown]
        public void TearDown() { Localization.SetLanguage(GameLanguage.English); }

        // ---- the table ---------------------------------------------------------

        [Test]
        public void FuseCount_MapsToTheChapterItBelongsTo()
        {
            Assert.AreEqual(1, ChapterFlow.ChapterForFuses(0));
            Assert.AreEqual(2, ChapterFlow.ChapterForFuses(1));
            Assert.AreEqual(3, ChapterFlow.ChapterForFuses(2));
            Assert.AreEqual(3, ChapterFlow.ChapterForFuses(3));
        }

        [Test]
        public void NegativeOrOverflowingFuseCount_StaysInsideTheNight()
        {
            Assert.AreEqual(1, ChapterFlow.ChapterForFuses(-3));
            Assert.AreEqual(3, ChapterFlow.ChapterForFuses(4));
            Assert.AreEqual(3, ChapterFlow.ChapterForFuses(99));
        }

        [Test]
        public void FuseTarget_EndsTheNightInTheLastChapter()
        {
            // The game's own fuse target must land in the final chapter, or the
            // gate could open while the night still believes it is in chapter 2.
            Assert.AreEqual(ChapterFlow.LastChapter, ChapterFlow.ChapterForFuses(GameManager.FuseTarget));
        }

        [Test]
        public void Clamp_KeepsChapterNumbersReal()
        {
            Assert.AreEqual(1, ChapterFlow.Clamp(-5));
            Assert.AreEqual(1, ChapterFlow.Clamp(0));
            Assert.AreEqual(2, ChapterFlow.Clamp(2));
            Assert.AreEqual(3, ChapterFlow.Clamp(3));
            Assert.AreEqual(3, ChapterFlow.Clamp(17));
        }

        [Test]
        public void EveryChapter_HasItsOwnTitleAndExit()
        {
            for (int chapter = ChapterFlow.FirstChapter; chapter <= ChapterFlow.LastChapter; chapter++)
            {
                // StringAssert.IsNotEmpty is not in this project's NUnit;
                // the empty check is spelled out so the gate stays green.
                Assert.IsFalse(string.IsNullOrEmpty(ChapterFlow.TitleKey(chapter)), "title " + chapter);
                Assert.IsFalse(string.IsNullOrEmpty(ChapterFlow.BeginKey(chapter)), "purpose " + chapter);
                Assert.IsFalse(string.IsNullOrEmpty(ChapterFlow.ExitKey(chapter)), "exit " + chapter);
                Assert.IsFalse(ChapterFlow.IsFinal(chapter) && chapter < ChapterFlow.LastChapter);
            }
            Assert.AreNotEqual(ChapterFlow.TitleKey(1), ChapterFlow.TitleKey(2));
            Assert.AreNotEqual(ChapterFlow.TitleKey(2), ChapterFlow.TitleKey(3));
            Assert.AreNotEqual(ChapterFlow.ExitKey(1), ChapterFlow.ExitKey(2));
            Assert.AreNotEqual(ChapterFlow.ExitKey(2), ChapterFlow.ExitKey(3));
            Assert.IsTrue(ChapterFlow.IsFinal(ChapterFlow.LastChapter));
            Assert.IsFalse(ChapterFlow.IsFinal(ChapterFlow.FirstChapter));
        }

        [Test]
        public void Titles_AreClampedLikeEveryOtherChapterNumber()
        {
            Assert.AreEqual(ChapterFlow.TitleKey(1), ChapterFlow.TitleKey(0));
            Assert.AreEqual(ChapterFlow.TitleKey(3), ChapterFlow.TitleKey(42));
        }

        [Test]
        public void ChapterThree_ExitsAtTheGate_NotSomewhereElse()
        {
            StringAssert.Contains("gate", ChapterFlow.ExitKey(3).ToLowerInvariant());
        }

        [Test]
        public void Card_IsTitleThenPurpose()
        {
            string card = ChapterFlow.CardText(2);
            string[] lines = card.Split('\n');
            Assert.AreEqual(2, lines.Length, "the card is two lines: title, then what the chapter is for");
            Assert.AreEqual(ChapterFlow.TitleKey(2), lines[0]);
            Assert.AreEqual(ChapterFlow.BeginKey(2), lines[1]);
        }

        [Test]
        public void Card_IsLocalizedLineByLine()
        {
            Localization.SetLanguage(GameLanguage.Arabic);
            string card = ChapterFlow.CardTextLocalized(2);
            string[] lines = card.Split('\n');
            Assert.AreEqual(2, lines.Length);
            Assert.AreNotEqual(ChapterFlow.TitleKey(2), lines[0], "the title is missing from the Arabic table");
            Assert.AreNotEqual(ChapterFlow.BeginKey(2), lines[1], "the purpose line is missing from the Arabic table");
        }

        [Test]
        public void EveryChapterTitleAndPurpose_HasArabic()
        {
            Localization.SetLanguage(GameLanguage.Arabic);
            for (int chapter = ChapterFlow.FirstChapter; chapter <= ChapterFlow.LastChapter; chapter++)
            {
                Assert.AreNotEqual(ChapterFlow.TitleKey(chapter), Localization.Get(ChapterFlow.TitleKey(chapter)),
                    ChapterFlow.TitleKey(chapter) + " is missing from the Arabic table");
                Assert.AreNotEqual(ChapterFlow.BeginKey(chapter), Localization.Get(ChapterFlow.BeginKey(chapter)),
                    ChapterFlow.BeginKey(chapter) + " is missing from the Arabic table");
            }
        }

        // ---- progress ----------------------------------------------------------

        [Test]
        public void Advance_MovesForwardOnly()
        {
            var progress = new ChapterProgress();
            int previous;

            Assert.IsTrue(progress.Advance(2, out previous));
            Assert.AreEqual(1, previous);
            Assert.AreEqual(2, progress.Chapter);

            Assert.IsFalse(progress.Advance(2, out previous), "the same chapter is not a new boundary");
            Assert.IsFalse(progress.Advance(1, out previous), "a chapter never steps backwards");
            Assert.AreEqual(2, progress.Chapter);
            Assert.AreEqual(2, progress.Highest);

            Assert.IsTrue(progress.Advance(3, out previous));
            Assert.AreEqual(2, previous);
            Assert.AreEqual(3, progress.Chapter);
            Assert.AreEqual(3, progress.Highest);

            Assert.IsFalse(progress.Advance(3, out previous));
            Assert.IsFalse(progress.Advance(9, out previous), "past the last chapter is still the last chapter");
        }

        [Test]
        public void Restore_IsHeldUpByTheFuseCount()
        {
            var progress = new ChapterProgress();
            // A save written before the chapter blob existed: chapter 1 on the
            // label, two fuse boxes already restored.
            progress.Restore(1, 1, 2);
            Assert.AreEqual(3, progress.Chapter);
            Assert.AreEqual(3, progress.Highest);
        }

        [Test]
        public void Restore_ClampsAndNeverReportsHighestBelowChapter()
        {
            var progress = new ChapterProgress();
            progress.Restore(99, -4, 0);
            Assert.AreEqual(3, progress.Chapter);
            Assert.AreEqual(3, progress.Highest);

            progress.Restore(2, 1, 0);
            Assert.AreEqual(2, progress.Chapter);
            Assert.AreEqual(2, progress.Highest);
        }

        [Test]
        public void Save_RoundTrips()
        {
            var progress = new ChapterProgress();
            int previous;
            progress.Advance(3, out previous);

            ChapterProgress.Blob blob;
            Assert.IsTrue(ChapterProgress.TryParse(progress.ToJson(), out blob));
            Assert.AreEqual(3, blob.chapter);
            Assert.AreEqual(3, blob.highest);
        }

        [Test]
        public void TryParse_SurvivesMissingAndDamagedBlobs()
        {
            ChapterProgress.Blob blob;
            Assert.IsFalse(ChapterProgress.TryParse(null, out blob));
            Assert.IsFalse(ChapterProgress.TryParse("", out blob));
            Assert.IsFalse(ChapterProgress.TryParse("{not json", out blob));
            Assert.IsFalse(ChapterProgress.TryParse("null", out blob));

            Assert.IsTrue(ChapterProgress.TryParse("{}", out blob));
            Assert.AreEqual(ChapterFlow.FirstChapter, blob.chapter, "an empty blob means the night never left chapter 1");
            Assert.IsTrue(ChapterProgress.TryParse("{\"chapter\":42,\"highest\":-7}", out blob));
            Assert.AreEqual(ChapterFlow.LastChapter, blob.chapter);
            Assert.AreEqual(ChapterFlow.FirstChapter, blob.highest);
        }

        [Test]
        public void ChapterNow_FallsBackToTheFuseCountWithoutAScene()
        {
            // No director and no GameManager in an EditMode test: the night is
            // at its first chapter, and nothing throws.
            Assert.AreEqual(ChapterFlow.FirstChapter, ChapterDirector.ChapterNow());
        }

        // ---- tuning ------------------------------------------------------------

        [Test]
        public void Config_CarriesTheChapterTimings()
        {
            GameConfig config = ScriptableObject.CreateInstance<GameConfig>();
            try
            {
                Assert.Greater(config.chapterCardSeconds, 0f, "the card must stay up long enough to read");
                Assert.GreaterOrEqual(config.chapterOpeningDelaySeconds, 0f);
            }
            finally
            {
                Object.DestroyImmediate(config);
            }
        }
    }
}
