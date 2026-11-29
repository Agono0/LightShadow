using LightShadow.Core;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // Pure tuning seams of the menace-reactive lamps. The Update loop and
    // visuals were never seen in an editor; CI is the first run.
    public class MenaceReactiveLampTests
    {
        [Test]
        public void MenaceLevel_IsNormalisedAndClamped()
        {
            Assert.AreEqual(0f, LightFlicker.MenaceLevel(0f, 100f), 1e-5f);
            Assert.AreEqual(0.5f, LightFlicker.MenaceLevel(50f, 100f), 1e-5f);
            Assert.AreEqual(1f, LightFlicker.MenaceLevel(100f, 100f), 1e-5f);
            Assert.AreEqual(1f, LightFlicker.MenaceLevel(250f, 100f), 1e-5f);
            Assert.AreEqual(0f, LightFlicker.MenaceLevel(-5f, 100f), 1e-5f);
        }

        [Test]
        public void MenaceLevel_BadInputsReadAsCalm()
        {
            Assert.AreEqual(0f, LightFlicker.MenaceLevel(float.NaN, 100f));
            Assert.AreEqual(0f, LightFlicker.MenaceLevel(10f, 0f));
            Assert.AreEqual(0f, LightFlicker.MenaceLevel(10f, -3f));
            Assert.AreEqual(0f, LightFlicker.MenaceLevel(10f, float.NaN));
        }

        [Test]
        public void ScaledAmplitude_CalmIsUnchanged_FullMenaceIsBoosted()
        {
            Assert.AreEqual(0.14f, LightFlicker.ScaledAmplitude(0.14f, 0f), 1e-5f);
            Assert.AreEqual(0.14f * (1f + LightFlicker.MenaceAmplitudeBoost),
                LightFlicker.ScaledAmplitude(0.14f, 1f), 1e-5f);
        }

        [Test]
        public void ScaledAmplitude_RisesWithMenace_AndClampsTheLevel()
        {
            float a = LightFlicker.ScaledAmplitude(0.2f, 0.25f);
            float b = LightFlicker.ScaledAmplitude(0.2f, 0.75f);
            Assert.Less(a, b);
            Assert.AreEqual(LightFlicker.ScaledAmplitude(0.2f, 1f), LightFlicker.ScaledAmplitude(0.2f, 9f), 1e-5f);
            Assert.AreEqual(LightFlicker.ScaledAmplitude(0.2f, 0f), LightFlicker.ScaledAmplitude(0.2f, -1f), 1e-5f);
        }

        [Test]
        public void BlinkingLamp_CalmKeepsItsRate_MenaceMultipliesIt()
        {
            Assert.AreEqual(0.06f, LightFlicker.ScaledBlinkChance(0.06f, true, 0f), 1e-6f);
            Assert.AreEqual(0.06f * (1f + LightFlicker.MenaceBlinkBoost),
                LightFlicker.ScaledBlinkChance(0.06f, true, 1f), 1e-6f);
        }

        [Test]
        public void SteadyLamp_NeverBlinksBelowThreshold()
        {
            Assert.AreEqual(0f, LightFlicker.ScaledBlinkChance(0.06f, false, 0f));
            Assert.AreEqual(0f, LightFlicker.ScaledBlinkChance(0.06f, false, 0.3f));
            Assert.AreEqual(0f, LightFlicker.ScaledBlinkChance(0.06f, false, LightFlicker.MenaceBlinkThreshold));
        }

        [Test]
        public void SteadyLamp_RampsToTheStartChanceAtFullMenace()
        {
            Assert.AreEqual(LightFlicker.MenaceStartBlinkChance,
                LightFlicker.ScaledBlinkChance(0.06f, false, 1f), 1e-6f);
            float mid = LightFlicker.ScaledBlinkChance(0.06f, false, 0.8f);
            Assert.Greater(mid, 0f);
            Assert.Less(mid, LightFlicker.MenaceStartBlinkChance);
        }

        [Test]
        public void SteadyLamp_IgnoresTheBaseChanceField()
        {
            Assert.AreEqual(LightFlicker.ScaledBlinkChance(0f, false, 1f),
                LightFlicker.ScaledBlinkChance(0.9f, false, 1f), 1e-6f);
        }

        [Test]
        public void Components_DefaultToNotReactive_SoCandlesAreUntouched()
        {
            var go = new GameObject("lamp");
            try
            {
                var f = go.AddComponent<LightFlicker>();
                Assert.IsFalse(f.menaceReactive);
                Assert.IsFalse(f.blinks);
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void TuningConstants_AreSane()
        {
            Assert.Greater(LightFlicker.MenaceAmplitudeBoost, 0f);
            Assert.Greater(LightFlicker.MenaceBlinkBoost, 0f);
            Assert.Greater(LightFlicker.MenaceBlinkThreshold, 0f);
            Assert.Less(LightFlicker.MenaceBlinkThreshold, 1f);
            Assert.Less(LightFlicker.MenaceStartBlinkChance, 0.5f);
        }
    }
}
