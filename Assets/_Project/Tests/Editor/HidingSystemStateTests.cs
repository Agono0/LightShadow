using System.Reflection;
using LightShadow.Core;
using LightShadow.Gameplay;
using LightShadow.Player;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // HidingSystem's static state and its no-scene behavior: the Shadow's sight
    // reads IsHidden, so a stale flag blinds it forever. Reset must be total and
    // idempotent, Enter/Exit must be safe with no player in the scene, and the
    // breath numbers must fall back to the spec defaults without a GameConfig.
    public class HidingSystemStateTests
    {
        const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        GameObject host;
        GameObject spotHost;

        [SetUp]
        public void SetUp() { HidingSystem.ResetState(); }

        [TearDown]
        public void TearDown()
        {
            HidingSystem.ResetState();
            if (host != null) Object.DestroyImmediate(host);
            if (spotHost != null) Object.DestroyImmediate(spotHost);
        }

        HidingSystem MakeSystem()
        {
            host = new GameObject("HidingTest");
            return host.AddComponent<HidingSystem>();
        }

        static float Fallback(HidingSystem system, string property) =>
            (float)typeof(HidingSystem).GetProperty(property, Any).GetValue(system);

        [Test]
        public void FreshState_IsNotHidden()
        {
            Assert.IsFalse(HidingSystem.IsHidden);
            Assert.IsNull(HidingSystem.CurrentSpot);
            Assert.IsFalse(HidingSystem.EnteredUnderWatch);
        }

        [Test]
        public void ResetState_IsSafeToCallRepeatedly()
        {
            Assert.DoesNotThrow(() => { HidingSystem.ResetState(); HidingSystem.ResetState(); });
            Assert.IsFalse(HidingSystem.IsHidden);
        }

        [Test]
        public void ResetState_RefillsBreathAndClearsHolds()
        {
            HidingSystem system = MakeSystem();
            FieldInfo breath = typeof(HidingSystem).GetField("breath", Any);
            FieldInfo gasping = typeof(HidingSystem).GetField("gasping", Any);
            FieldInfo holding = typeof(HidingSystem).GetField("holdingBreath", Any);
            UnityMessages.Call(system, "Awake");               // becomes the live instance
            breath.SetValue(system, 0.1f);
            gasping.SetValue(system, true);
            holding.SetValue(system, true);
            system.SetBreathHold(true);

            HidingSystem.ResetState();

            Assert.AreEqual(1f, (float)breath.GetValue(system), 0.0001f);
            Assert.IsFalse((bool)gasping.GetValue(system));
            Assert.IsFalse((bool)holding.GetValue(system));
            Assert.IsFalse((bool)typeof(HidingSystem).GetField("touchBreathHeld", Any).GetValue(system));
            UnityMessages.Call(system, "OnDestroy");
        }

        [Test]
        public void SavePose_IsUnavailableWhileNotHidden()
        {
            bool ok = HidingSystem.TryGetSavePose(out Vector3 position, out float yaw);
            Assert.IsFalse(ok);
            Assert.AreEqual(Vector3.zero, position);
            Assert.AreEqual(0f, yaw);
        }

        [Test]
        public void EnterAndExit_WithNoPlayerInTheScene_DoNothing()
        {
            if (GameManager.Instance != null) Assert.Ignore("a GameManager is live in this run");
            spotHost = new GameObject("Locker");
            HideSpot spot = spotHost.AddComponent<HideSpot>();
            Assert.DoesNotThrow(() => HidingSystem.Enter(spot));
            Assert.IsFalse(HidingSystem.IsHidden);
            Assert.DoesNotThrow(() => HidingSystem.ExitCurrent());
            Assert.DoesNotThrow(() => HidingSystem.Enter(null));
        }

        [Test]
        public void BreathNumbers_FallBackToTheSpecDefaultsWithoutAConfig()
        {
            HidingSystem system = MakeSystem();
            Assert.AreEqual(6f, Fallback(system, "BreathHoldSeconds"), 0.0001f);
            Assert.AreEqual(4f, Fallback(system, "BreathRecoverSeconds"), 0.0001f);
            Assert.AreEqual(0.5f, Fallback(system, "BreathReholdFraction"), 0.0001f);
            Assert.AreEqual(3f, Fallback(system, "BreathNoiseRange"), 0.0001f);
            Assert.AreEqual(6f, Fallback(system, "BreathReleaseNoiseRange"), 0.0001f);
            Assert.AreEqual(2f, Fallback(system, "HiddenBreathInterval"), 0.0001f);
            Assert.AreEqual(0.05f, Fallback(system, "BreathCalmPerSecond"), 0.0001f);
        }

        [Test]
        public void BreathFallbacks_MatchTheShippedConfigDefaults()
        {
            HidingSystem system = MakeSystem();
            GameConfig config = ScriptableObject.CreateInstance<GameConfig>();
            try
            {
                Assert.AreEqual(Fallback(system, "BreathHoldSeconds"), config.breathHoldSeconds, 0.0001f);
                Assert.AreEqual(Fallback(system, "BreathRecoverSeconds"), config.breathRecoverSeconds, 0.0001f);
                Assert.AreEqual(Fallback(system, "BreathReholdFraction"), config.breathReholdFraction, 0.0001f);
                Assert.AreEqual(Fallback(system, "BreathNoiseRange"), config.breathNoiseRange, 0.0001f);
                Assert.AreEqual(Fallback(system, "BreathReleaseNoiseRange"), config.breathReleaseNoiseRange, 0.0001f);
                Assert.AreEqual(Fallback(system, "HiddenBreathInterval"), config.hiddenBreathIntervalSeconds, 0.0001f);
                Assert.AreEqual(Fallback(system, "BreathCalmPerSecond"), config.breathCalmPerSecond, 0.0001f);
            }
            finally { Object.DestroyImmediate(config); }
        }
    }
}
