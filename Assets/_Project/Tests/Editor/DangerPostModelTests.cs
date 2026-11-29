using LightShadow.Audio;
using NUnit.Framework;

namespace LightShadow.Tests.Editor
{
    // Pure mapping of Danger to the post-effect blend weight. How the grain,
    // fringe and colour drain actually look was never seen in an editor.
    public class DangerPostModelTests
    {
        [Test]
        public void Weight_IsZeroBelowTheStart_AndForBadValues()
        {
            Assert.AreEqual(0f, DangerPostModel.Weight(0f));
            Assert.AreEqual(0f, DangerPostModel.Weight(DangerPostModel.StartDanger));
            Assert.AreEqual(0f, DangerPostModel.Weight(-1f));
            Assert.AreEqual(0f, DangerPostModel.Weight(float.NaN));
        }

        [Test]
        public void Weight_ReachesTheCapAtFullDanger_AndNeverExceedsIt()
        {
            Assert.AreEqual(DangerPostModel.MaxWeight, DangerPostModel.Weight(1f), 1e-5f);
            Assert.AreEqual(DangerPostModel.MaxWeight, DangerPostModel.Weight(7f), 1e-5f);
            Assert.Less(DangerPostModel.MaxWeight, 1f, "never a full takeover of the scene look");
        }

        [Test]
        public void Weight_RisesMonotonically_WithAnEaseIn()
        {
            float prev = -1f;
            for (float d = 0f; d <= 1.0001f; d += 0.05f)
            {
                float w = DangerPostModel.Weight(d);
                Assert.GreaterOrEqual(w, prev);
                prev = w;
            }
            float mid = (DangerPostModel.StartDanger + DangerPostModel.FullDanger) * 0.5f;
            Assert.Less(DangerPostModel.Weight(mid), DangerPostModel.MaxWeight * 0.5f, "ease-in: halfway is under half");
        }

        [Test]
        public void Smooth_MovesTowardTheTarget_WithoutOvershoot()
        {
            float up = DangerPostModel.Smooth(0f, 0.8f, 0.1f);
            Assert.Greater(up, 0f);
            Assert.Less(up, 0.8f);
            float down = DangerPostModel.Smooth(0.8f, 0f, 0.1f);
            Assert.Less(down, 0.8f);
            Assert.GreaterOrEqual(down, 0f);
        }

        [Test]
        public void Smooth_FallsFasterThanItRises()
        {
            float rise = DangerPostModel.Smooth(0f, 1f, 0.2f) - 0f;
            float fall = 1f - DangerPostModel.Smooth(1f, 0f, 0.2f);
            Assert.Greater(fall, rise);
        }

        [Test]
        public void Smooth_SnapsTheTailToZero_AndIgnoresBadSteps()
        {
            Assert.AreEqual(0f, DangerPostModel.Smooth(0.001f, 0f, 0.5f));
            Assert.AreEqual(0.4f, DangerPostModel.Smooth(0.4f, 0.9f, 0f), 1e-6f);
            Assert.AreEqual(0.4f, DangerPostModel.Smooth(0.4f, 0.9f, -1f), 1e-6f);
            Assert.AreEqual(0.4f, DangerPostModel.Smooth(0.4f, float.NaN, 0.1f), 1e-6f);
        }

        [Test]
        public void Smooth_ConvergesOverTime()
        {
            float w = 0f;
            for (int i = 0; i < 200; i++) w = DangerPostModel.Smooth(w, 0.7f, 0.05f);
            Assert.AreEqual(0.7f, w, 0.01f);
        }

        [Test]
        public void ShouldRun_NeedsThePref_DesktopAndNoDawn()
        {
            Assert.IsTrue(DangerPostModel.ShouldRun(true, false, false));
            Assert.IsFalse(DangerPostModel.ShouldRun(false, false, false));
            Assert.IsFalse(DangerPostModel.ShouldRun(true, true, false));
            Assert.IsFalse(DangerPostModel.ShouldRun(true, false, true));
        }

        [Test]
        public void LookConstants_AreSubtle()
        {
            Assert.That(DangerPostModel.GrainIntensity, Is.InRange(0.05f, 0.6f));
            Assert.That(DangerPostModel.ChromaticIntensity, Is.InRange(0.05f, 0.4f));
            Assert.That(DangerPostModel.SaturationShift, Is.InRange(-40f, -5f));
            Assert.Less(DangerPostModel.StartDanger, DangerPostModel.FullDanger);
        }

        [Test]
        public void PrefKey_IsStable()
        {
            Assert.AreEqual("ls_danger_fx", DangerPostFx.PrefKey);
        }
    }
}
