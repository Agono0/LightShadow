using LightShadow.Gameplay;
using NUnit.Framework;

namespace LightShadow.Tests.Editor
{
    public class RunTitlesTests
    {
        static RunStats Stats(params string[] triggers)
        {
            var s = new RunStats();
            foreach (string t in triggers) s.OnTrigger(t);
            return s;
        }

        static TitleRule[] Defaults() { return RunTitles.Parse(RunTitles.DefaultJson); }

        [Test]
        public void Defaults_ParseThreeRules()
        {
            Assert.AreEqual(3, Defaults().Length);
        }

        [Test]
        public void Parse_BadInput_IsEmpty_AndDropsEmptyRules()
        {
            Assert.AreEqual(0, RunTitles.Parse(null).Length);
            Assert.AreEqual(0, RunTitles.Parse("{bad").Length);
            Assert.AreEqual(1, RunTitles.Parse("{\"rules\":[{\"id\":\"\",\"textEn\":\"a\"},{\"id\":\"x\"},{\"id\":\"y\",\"textEn\":\"Y\"}]}").Length);
        }

        [Test]
        public void EmptyRun_GetsNoTitle()
        {
            Assert.IsNull(RunTitles.Pick(Defaults(), new RunStats()));
            Assert.IsNull(RunTitles.Pick(null, Stats("caught")));
            Assert.IsNull(RunTitles.Pick(Defaults(), null));
        }

        [Test]
        public void Ghost_NeedsTwoHides_NoCaught_NoAssist()
        {
            Assert.AreEqual("ghost", RunTitles.Pick(Defaults(), Stats("hide_survived", "hide_survived")).id);
            Assert.AreNotEqual("ghost", RunTitles.Pick(Defaults(), Stats("hide_survived", "hide_survived", "caught")).id);
            Assert.AreNotEqual("ghost", RunTitles.Pick(Defaults(), Stats("hide_survived", "hide_survived", "assist_given:2")).id);
            Assert.AreNotEqual("ghost", RunTitles.Pick(Defaults(), Stats("hide_survived")).id);
        }

        [Test]
        public void Scholar_FourPuzzlesNoHints()
        {
            var s = Stats("puzzle_solved:a", "puzzle_solved:b", "puzzle_solved:c", "puzzle_solved:d");
            Assert.AreEqual("scholar", RunTitles.Pick(Defaults(), s).id);
            s.OnTrigger("hint_used:a");
            Assert.AreEqual("survivor", RunTitles.Pick(Defaults(), s).id);
        }

        [Test]
        public void Survivor_IsTheCatchAll_ForANonEmptyRun()
        {
            Assert.AreEqual("survivor", RunTitles.Pick(Defaults(), Stats("caught")).id);
        }

        [Test]
        public void Order_FirstMatchingRuleWins()
        {
            var rules = new[]
            {
                new TitleRule { id = "a", textEn = "A", minPuzzles = 1 },
                new TitleRule { id = "b", textEn = "B", minPuzzles = 1 }
            };
            Assert.AreEqual("a", RunTitles.Pick(rules, Stats("puzzle_solved:x")).id);
        }

        [Test]
        public void Matches_EachLimit()
        {
            var d = new RunStatsData { puzzles = 2, hides = 2, items = 2, fuses = 2, chapters = 2, caught = 2, hints = 2, assists = 2 };
            Assert.IsTrue(RunTitles.Matches(new TitleRule { id = "r", minPuzzles = 2, minHides = 2, minItems = 2, minFuses = 2, minChapters = 2, maxCaught = 2, maxHints = 2, maxAssists = 2 }, d));
            Assert.IsFalse(RunTitles.Matches(new TitleRule { id = "r", minPuzzles = 3 }, d));
            Assert.IsFalse(RunTitles.Matches(new TitleRule { id = "r", minHides = 3 }, d));
            Assert.IsFalse(RunTitles.Matches(new TitleRule { id = "r", minItems = 3 }, d));
            Assert.IsFalse(RunTitles.Matches(new TitleRule { id = "r", minFuses = 3 }, d));
            Assert.IsFalse(RunTitles.Matches(new TitleRule { id = "r", minChapters = 3 }, d));
            Assert.IsFalse(RunTitles.Matches(new TitleRule { id = "r", maxCaught = 1 }, d));
            Assert.IsFalse(RunTitles.Matches(new TitleRule { id = "r", maxHints = 1 }, d));
            Assert.IsFalse(RunTitles.Matches(new TitleRule { id = "r", maxAssists = 1 }, d));
            Assert.IsFalse(RunTitles.Matches(null, d));
        }

        [Test]
        public void TextFor_LanguageAndFallback()
        {
            var r = new TitleRule { id = "r", textEn = "En", textAr = "Ar" };
            Assert.AreEqual("Ar", RunTitles.TextFor(r, true));
            Assert.AreEqual("En", RunTitles.TextFor(r, false));
            Assert.AreEqual("En", RunTitles.TextFor(new TitleRule { id = "r", textEn = "En" }, true));
            Assert.AreEqual("", RunTitles.TextFor(null, true));
        }

        [Test]
        public void Defaults_HaveBothLanguages()
        {
            foreach (TitleRule r in Defaults())
            {
                Assert.IsNotEmpty(r.textEn, r.id);
                Assert.IsNotEmpty(r.textAr, r.id);
            }
        }
    }
}
