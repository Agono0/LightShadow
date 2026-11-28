using LightShadow.Core;
using LightShadow.Enemy;
using LightShadow.Player;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // BrightIdeaMeter arithmetic (start, gain, penalty, clamp, beam mapping)
    // and the MenaceDirector pressure rule. Values come from a fresh GameConfig
    // instance, so the tests follow the tuning instead of hard-coding it.
    // Not run in an editor by the author; CI test-editmode is the first run.
    public class MeterAndMenaceTests
    {
        GameObject host;
        GameConfig config;
        BrightIdeaMeter meter;

        [SetUp]
        public void SetUp()
        {
            config = ScriptableObject.CreateInstance<GameConfig>();
            host = new GameObject("MeterTest");
            host.SetActive(false);              // wire config before Awake reads it
            meter = host.AddComponent<BrightIdeaMeter>();
            meter.config = config;
            host.SetActive(true);
        }

        [TearDown]
        public void TearDown()
        {
            if (host != null) Object.DestroyImmediate(host);
            if (config != null) Object.DestroyImmediate(config);
        }

        [Test]
        public void Meter_StartsAtTheConfiguredValue()
        {
            Assert.AreEqual(config.meterStart, meter.Meter, 0.0001f);
        }

        [Test]
        public void AddCorrect_GainsTheConfiguredAmount_AndClampsAtMax()
        {
            meter.SetMeter(10f);
            meter.AddCorrect();
            Assert.AreEqual(10f + config.meterGainCorrect, meter.Meter, 0.0001f);

            meter.SetMeter(config.meterMax - 1f);
            meter.AddCorrect();
            Assert.AreEqual(config.meterMax, meter.Meter, 0.0001f);
        }

        [Test]
        public void AddWrong_LosesThePenalty_AndNeverGoesBelowZero()
        {
            meter.SetMeter(50f);
            meter.AddWrong();
            Assert.AreEqual(50f - config.meterPenaltyWrong, meter.Meter, 0.0001f);

            meter.SetMeter(1f);
            meter.AddWrong();
            Assert.AreEqual(0f, meter.Meter, 0.0001f);
        }

        [Test]
        public void RemoveMeter_Subtracts_AndClamps()
        {
            meter.SetMeter(30f);
            meter.RemoveMeter(12f);
            Assert.AreEqual(18f, meter.Meter, 0.0001f);
            meter.RemoveMeter(500f);
            Assert.AreEqual(0f, meter.Meter, 0.0001f);
        }

        [Test]
        public void SetMeter_ClampsBothEnds()
        {
            meter.SetMeter(-40f);
            Assert.AreEqual(0f, meter.Meter, 0.0001f);
            meter.SetMeter(config.meterMax * 3f);
            Assert.AreEqual(config.meterMax, meter.Meter, 0.0001f);
        }

        [Test]
        public void Normalized_IsMeterOverMax()
        {
            meter.SetMeter(config.meterMax * 0.25f);
            Assert.AreEqual(0.25f, meter.Normalized, 0.0001f);
        }

        [Test]
        public void Beam_MapsMeterOntoRangeAndIntensity()
        {
            GameObject lightHost = new GameObject("MeterTestLight");
            try
            {
                Light light = lightHost.AddComponent<Light>();
                meter.spotLight = light;

                meter.SetMeter(0f);
                Assert.AreEqual(config.lightRadiusMin, light.range, 0.001f);
                Assert.AreEqual(config.lightIntensityMin, light.intensity, 0.001f);

                meter.SetMeter(config.meterMax);
                Assert.AreEqual(config.lightRadiusMax, light.range, 0.001f);
                Assert.AreEqual(config.lightIntensityMax, light.intensity, 0.001f);

                meter.SetMeter(config.meterMax * 0.5f);
                Assert.AreEqual((config.lightRadiusMin + config.lightRadiusMax) * 0.5f, light.range, 0.001f);
            }
            finally
            {
                Object.DestroyImmediate(lightHost);
            }
        }

        [Test]
        public void MenaceRise_ChaseBeatsSeenBeatsNear_ThenDecays()
        {
            Assert.AreEqual(10f, MenaceDirector.RiseFor(true, true, true, false, 10f, 5f, 2f, 1.5f, 1.3f), 0.0001f);
            Assert.AreEqual(5f, MenaceDirector.RiseFor(false, true, true, false, 10f, 5f, 2f, 1.5f, 1.3f), 0.0001f);
            Assert.AreEqual(2f, MenaceDirector.RiseFor(false, false, true, false, 10f, 5f, 2f, 1.5f, 1.3f), 0.0001f);
            Assert.AreEqual(-1.5f, MenaceDirector.RiseFor(false, false, false, false, 10f, 5f, 2f, 1.5f, 1.3f), 0.0001f);
        }

        [Test]
        public void MenaceRise_DawnMultiplierScalesEveryCase()
        {
            Assert.AreEqual(13f, MenaceDirector.RiseFor(true, false, false, true, 10f, 5f, 2f, 1.5f, 1.3f), 0.0001f);
            Assert.AreEqual(-1.95f, MenaceDirector.RiseFor(false, false, false, true, 10f, 5f, 2f, 1.5f, 1.3f), 0.0001f);
        }

        [Test]
        public void MenaceGauge_RestoreIsClampedBelowTheForcedCooldown_AndIgnoresBadValues()
        {
            GameObject menaceHost = new GameObject("MenaceTest");
            menaceHost.SetActive(false);
            try
            {
                MenaceDirector menace = menaceHost.AddComponent<MenaceDirector>();
                menace.RestoreGauge(1000f);
                Assert.Less(menace.Gauge, 100f, "a load must never park the wraith at once");
                menace.RestoreGauge(-5f);
                Assert.AreEqual(0f, menace.Gauge, 0.0001f);
                menace.RestoreGauge(40f);
                menace.RestoreGauge(float.NaN);
                Assert.AreEqual(40f, menace.Gauge, 0.0001f, "NaN is ignored");
            }
            finally
            {
                Object.DestroyImmediate(menaceHost);
            }
        }
    }
}
