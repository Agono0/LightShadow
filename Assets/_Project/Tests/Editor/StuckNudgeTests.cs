using LightShadow.Gameplay;
using NUnit.Framework;

namespace LightShadow.Tests.Editor
{
    // The stuck-player nudge schedule and the "next open step" choice. The
    // runner's Update needs play mode; these cover the pure rules.
    public class StuckNudgeTests
    {
        [Test]
        public void NothingHappensBeforeTheFirstThreshold()
        {
            Assert.AreEqual(StuckNudge.Action.None, StuckNudge.Decide(0f, 0));
            Assert.AreEqual(StuckNudge.Action.None, StuckNudge.Decide(StuckNudge.FirstNudgeSeconds - 0.1f, 0));
        }

        [Test]
        public void FirstNudgePeeksTheObjectives()
        {
            Assert.AreEqual(StuckNudge.Action.PeekObjectives, StuckNudge.Decide(StuckNudge.FirstNudgeSeconds, 0));
            Assert.AreEqual(StuckNudge.Action.PeekObjectives, StuckNudge.Decide(10000f, 0));
        }

        [Test]
        public void LaterNudgesSpeakTheNextStep_OnTheRepeatSchedule()
        {
            float second = StuckNudge.FirstNudgeSeconds + StuckNudge.RepeatSeconds;
            Assert.AreEqual(StuckNudge.Action.None, StuckNudge.Decide(second - 1f, 1));
            Assert.AreEqual(StuckNudge.Action.SpeakNextStep, StuckNudge.Decide(second, 1));
            float third = second + StuckNudge.RepeatSeconds;
            Assert.AreEqual(StuckNudge.Action.None, StuckNudge.Decide(third - 1f, 2));
            Assert.AreEqual(StuckNudge.Action.SpeakNextStep, StuckNudge.Decide(third, 2));
        }

        [Test]
        public void ItStopsAfterTheMaximum_SoItCannotNag()
        {
            Assert.AreEqual(StuckNudge.Action.None, StuckNudge.Decide(1000000f, StuckNudge.MaxNudges));
            Assert.AreEqual(StuckNudge.Action.None, StuckNudge.Decide(1000000f, StuckNudge.MaxNudges + 3));
        }

        [Test]
        public void DueTimesGrowStrictly()
        {
            for (int i = 0; i < StuckNudge.MaxNudges; i++)
                Assert.Greater(StuckNudge.DueAt(i + 1), StuckNudge.DueAt(i));
            Assert.AreEqual(StuckNudge.FirstNudgeSeconds, StuckNudge.DueAt(0), 0.0001f);
            Assert.AreEqual(StuckNudge.FirstNudgeSeconds, StuckNudge.DueAt(-5), 0.0001f);
        }

        [Test]
        public void FirstNudgeIsNotTooEager()
        {
            Assert.GreaterOrEqual(StuckNudge.FirstNudgeSeconds, 90f, "a first nudge under 90 s would feel like hand-holding");
            Assert.GreaterOrEqual(StuckNudge.RepeatSeconds, 120f);
        }

        [Test]
        public void NextStep_IsTheFuseLineUntilAllFusesAreBack()
        {
            string line = StuckNudge.NextStepTemplate(1, 3, 0, 6, false, false, false);
            StringAssert.StartsWith("Restore fuse boxes", line);
        }

        [Test]
        public void NextStep_AfterFuses_IsTheGateStepThatIsActuallyNext()
        {
            StringAssert.Contains("master key", StuckNudge.NextStepTemplate(3, 3, 0, 6, false, false, false));
            StringAssert.Contains("Wire the gate console", StuckNudge.NextStepTemplate(3, 3, 0, 6, true, false, false));
            StringAssert.Contains("crank is live", StuckNudge.NextStepTemplate(3, 3, 0, 6, true, true, false));
        }

        [Test]
        public void NextStep_WhenTheGateIsPowered_SaysGoNow()
        {
            StringAssert.Contains("go now", StuckNudge.NextStepTemplate(3, 3, 6, 6, true, true, true));
        }
    }
}
