using LightShadow.Platform;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // Pure helpers and presets of the pad rumble. The motors themselves need a
    // real pad; Pulse with no pad connected must be a safe no-op (CI has none).
    public class GamepadRumbleTests
    {
        [Test]
        public void Fade_StartsFull_EndsAtZero_AndIsLinear()
        {
            Assert.AreEqual(1f, GamepadRumble.Fade(0f, 0.4f), 1e-5f);
            Assert.AreEqual(0.5f, GamepadRumble.Fade(0.2f, 0.4f), 1e-5f);
            Assert.AreEqual(0f, GamepadRumble.Fade(0.4f, 0.4f), 1e-5f);
            Assert.AreEqual(0f, GamepadRumble.Fade(5f, 0.4f), 1e-5f);
        }

        [Test]
        public void Fade_BadInputsAreSilent()
        {
            Assert.AreEqual(0f, GamepadRumble.Fade(0.1f, 0f));
            Assert.AreEqual(0f, GamepadRumble.Fade(0.1f, -1f));
            Assert.AreEqual(0f, GamepadRumble.Fade(-0.1f, 0.4f));
        }

        [Test]
        public void ShouldReplace_WeakerPulseNeverCutsAStrongerOne()
        {
            Assert.IsFalse(GamepadRumble.ShouldReplace(0.9f, 0.35f));
            Assert.IsTrue(GamepadRumble.ShouldReplace(0.2f, 0.35f));
            Assert.IsTrue(GamepadRumble.ShouldReplace(0.5f, 0.5f));
            Assert.IsTrue(GamepadRumble.ShouldReplace(0f, 0.1f));
        }

        [Test]
        public void Clamp01_HandlesRangeAndNaN()
        {
            Assert.AreEqual(0f, GamepadRumble.Clamp01(-1f));
            Assert.AreEqual(1f, GamepadRumble.Clamp01(7f));
            Assert.AreEqual(0.4f, GamepadRumble.Clamp01(0.4f), 1e-6f);
            Assert.AreEqual(0f, GamepadRumble.Clamp01(float.NaN));
        }

        [Test]
        public void Presets_AreOrdered_Light_Hit_Heavy()
        {
            float light = Mathf.Max(GamepadRumble.LightPulse.x, GamepadRumble.LightPulse.y);
            float hit = Mathf.Max(GamepadRumble.HitPulse.x, GamepadRumble.HitPulse.y);
            float heavy = Mathf.Max(GamepadRumble.HeavyPulse.x, GamepadRumble.HeavyPulse.y);
            Assert.Less(light, hit);
            Assert.Less(hit, heavy);
            Assert.Less(GamepadRumble.LightPulse.z, GamepadRumble.HitPulse.z);
            Assert.Less(GamepadRumble.HitPulse.z, GamepadRumble.HeavyPulse.z);
        }

        [Test]
        public void Presets_StayInMotorRange_AndLightKeepsTheBigMotorOff()
        {
            foreach (Vector3 p in new[] { GamepadRumble.LightPulse, GamepadRumble.HitPulse, GamepadRumble.HeavyPulse })
            {
                Assert.GreaterOrEqual(p.x, 0f); Assert.LessOrEqual(p.x, 1f);
                Assert.GreaterOrEqual(p.y, 0f); Assert.LessOrEqual(p.y, 1f);
                Assert.Greater(p.z, 0f); Assert.LessOrEqual(p.z, 1f);
            }
            Assert.AreEqual(0f, GamepadRumble.LightPulse.x);
        }

        [Test]
        public void Pulse_WithNoPadConnected_IsASafeNoOp()
        {
            Assert.DoesNotThrow(() => GamepadRumble.Pulse(GamepadRumble.HeavyPulse));
            Assert.DoesNotThrow(() => GamepadRumble.Pulse(5f, -2f, -1f));
            Assert.DoesNotThrow(() => HapticsService.Hit());
            Assert.DoesNotThrow(() => HapticsService.Light());
            Assert.DoesNotThrow(() => HapticsService.Heavy());
        }
    }
}
