using System.Reflection;
using LightShadow.Systems;
using NUnit.Framework;

namespace LightShadow.Tests.Editor
{
    // CinematicDirector shots are accents inside fades, not cutscenes: each hold
    // is short, the dawn beat is the longest, and an unknown id gets a safe
    // default instead of zero (a zero hold would snap the camera back at once).
    public class CinematicHoldTests
    {
        static readonly MethodInfo HoldSecondsFor = typeof(CinematicDirector)
            .GetMethod("HoldSecondsFor", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);

        static float Hold(string id) => (float)HoldSecondsFor.Invoke(null, new object[] { id });

        [Test]
        public void EveryShot_HasAShortPositiveHold()
        {
            foreach (string id in new[] { CinematicDirector.ShotCatch, CinematicDirector.ShotDawn, CinematicDirector.ShotGate })
            {
                Assert.Greater(Hold(id), 0.5f, id);
                Assert.LessOrEqual(Hold(id), 3f, id);
            }
        }

        [Test]
        public void DawnIsTheLongestBeat_CatchTheShortest()
        {
            Assert.Greater(Hold(CinematicDirector.ShotDawn), Hold(CinematicDirector.ShotGate));
            Assert.Greater(Hold(CinematicDirector.ShotGate), Hold(CinematicDirector.ShotCatch));
        }

        [Test]
        public void UnknownOrEmptyShot_GetsTheDefaultHold()
        {
            Assert.AreEqual(1.5f, Hold("nonsense"), 0.0001f);
            Assert.AreEqual(1.5f, Hold(""), 0.0001f);
        }

        [Test]
        public void ShotIdsAreDistinct_AndNothingIsPlayingAtStart()
        {
            Assert.AreNotEqual(CinematicDirector.ShotCatch, CinematicDirector.ShotDawn);
            Assert.AreNotEqual(CinematicDirector.ShotDawn, CinematicDirector.ShotGate);
            Assert.AreNotEqual(CinematicDirector.ShotCatch, CinematicDirector.ShotGate);
            Assert.IsFalse(CinematicDirector.IsPlaying);
        }
    }
}
