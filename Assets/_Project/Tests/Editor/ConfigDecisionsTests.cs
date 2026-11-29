using LightShadow.Core;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // Pins the tuning that Docs/DESIGN_DECISIONS.md says is deliberately kept.
    // Change a value on purpose: update the doc and this test together.
    public class ConfigDecisionsTests
    {
        [Test]
        public void DefaultConfig_KeepsDocumentedTuning()
        {
            var c = ScriptableObject.CreateInstance<GameConfig>();
            try
            {
                Assert.AreEqual(6, GameManager.FragmentTarget);
                Assert.AreEqual(100f, c.meterMax);
                Assert.AreEqual(60f, c.meterStart);
                Assert.AreEqual(0.5f, c.meterDrainPerSecond);
                Assert.AreEqual(8f, c.lightRadiusMin);
                Assert.AreEqual(22f, c.lightRadiusMax);
                Assert.AreEqual(8f, c.lightIntensityMin);
                Assert.AreEqual(20f, c.lightIntensityMax);
                Assert.AreEqual(0.5f, c.batteryPickupFraction);
            }
            finally { Object.DestroyImmediate(c); }
        }
    }
}
