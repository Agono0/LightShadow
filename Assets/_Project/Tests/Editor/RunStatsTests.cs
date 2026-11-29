using LightShadow.Gameplay;
using NUnit.Framework;

namespace LightShadow.Tests.Editor
{
    public class RunStatsTests
    {
        [Test]
        public void EachTrigger_BumpsItsCounter()
        {
            var s = new RunStats();
            Assert.IsTrue(s.OnTrigger("puzzle_solved:p1"));
            Assert.IsTrue(s.OnTrigger("hint_used:p1"));
            Assert.IsTrue(s.OnTrigger("item_added:medkit"));
            Assert.IsTrue(s.OnTrigger("assist_given:2"));
            Assert.IsTrue(s.OnTrigger("chapter_done:quiet_hour"));
            Assert.IsTrue(s.OnTrigger("fuse_restored"));
            Assert.IsTrue(s.OnTrigger("hide_survived"));
            Assert.IsTrue(s.OnTrigger("caught"));
            Assert.AreEqual(1, s.Data.puzzles); Assert.AreEqual(1, s.Data.hints);
            Assert.AreEqual(1, s.Data.items); Assert.AreEqual(1, s.Data.assists);
            Assert.AreEqual(1, s.Data.chapters); Assert.AreEqual(1, s.Data.fuses);
            Assert.AreEqual(1, s.Data.hides); Assert.AreEqual(1, s.Data.caught);
            Assert.AreEqual(8, s.Total);
        }

        [Test]
        public void UnknownOrEmpty_ChangesNothing()
        {
            var s = new RunStats();
            Assert.IsFalse(s.OnTrigger(null));
            Assert.IsFalse(s.OnTrigger(""));
            Assert.IsFalse(s.OnTrigger("menace_high"));
            Assert.IsFalse(s.OnTrigger("puzzle_solved"));
            Assert.AreEqual(0, s.Total);
        }

        [Test]
        public void SummaryLine_SkipsZeroCounts()
        {
            var s = new RunStats();
            Assert.AreEqual("", s.SummaryLine(false));
            s.OnTrigger("puzzle_solved:a"); s.OnTrigger("puzzle_solved:b"); s.OnTrigger("caught");
            Assert.AreEqual("Puzzles 2   Caught 1", s.SummaryLine(false));
        }

        [Test]
        public void SummaryLine_ArabicLabels()
        {
            var s = new RunStats();
            s.OnTrigger("hide_survived");
            StringAssert.Contains("1", s.SummaryLine(true));
            StringAssert.DoesNotContain("Hidden", s.SummaryLine(true));
        }

        [Test]
        public void SaveRoundTrip_KeepsCounts()
        {
            var s = new RunStats();
            s.OnTrigger("caught"); s.OnTrigger("fuse_restored"); s.OnTrigger("fuse_restored");
            var u = new RunStats();
            u.ImportJson(s.ExportJson());
            Assert.AreEqual(1, u.Data.caught);
            Assert.AreEqual(2, u.Data.fuses);
        }

        [Test]
        public void Import_EmptyBadOrNegative_IsSafe()
        {
            var s = new RunStats();
            s.OnTrigger("caught");
            s.ImportJson("");
            Assert.AreEqual(0, s.Total);
            s.OnTrigger("caught");
            s.ImportJson("{nope");
            Assert.AreEqual(0, s.Total);
            s.ImportJson("{\"puzzles\":-5,\"hides\":3}");
            Assert.AreEqual(0, s.Data.puzzles);
            Assert.AreEqual(3, s.Data.hides);
        }

        [Test]
        public void Reset_ClearsEverything()
        {
            var s = new RunStats();
            s.OnTrigger("dawn"); s.OnTrigger("caught");
            s.Reset();
            Assert.AreEqual(0, s.Total);
        }
    }
}
