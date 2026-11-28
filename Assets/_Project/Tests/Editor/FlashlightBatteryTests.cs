using LightShadow.Player;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // The torch battery's state rules: start, toggle, pickups, restore from a
    // save, the empty-battery lock-out and the published light level. Update is
    // not driven here (it needs input and time), only the public state API.
    // Not run in an editor by the author; CI test-editmode is the first run.
    public class FlashlightBatteryTests
    {
        GameObject host;
        FlashlightBattery torch;

        [SetUp]
        public void SetUp()
        {
            host = new GameObject("TorchTest");
            torch = host.AddComponent<FlashlightBattery>();
            UnityMessages.Call(torch, "Awake");                // battery = 1, config falls back
            torch.toggleClip = null;
        }

        [TearDown]
        public void TearDown()
        {
            if (host != null) Object.DestroyImmediate(host);
            FlashlightBattery.PlayerLightLevel = 0f;
        }

        [Test]
        public void StartsFullAndSwitchedOff()
        {
            Assert.AreEqual(1f, torch.Battery01, 0.0001f);
            Assert.IsFalse(torch.IsOn, "the torch starts off until the player toggles it");
        }

        [Test]
        public void Toggle_SwitchesOnAndOff()
        {
            torch.Toggle();
            Assert.IsTrue(torch.IsOn);
            torch.Toggle();
            Assert.IsFalse(torch.IsOn);
        }

        [Test]
        public void EmptyBattery_CannotBeSwitchedOn_AndIsNeverOn()
        {
            torch.RestoreBattery(0f, true);
            Assert.IsFalse(torch.IsOn);
            torch.Toggle();
            Assert.IsFalse(torch.IsOn, "toggle does nothing at zero battery");
        }

        [Test]
        public void AddBattery_AddsAndClampsAtFull()
        {
            torch.RestoreBattery(0.2f, false);
            torch.AddBattery(0.5f);
            Assert.AreEqual(0.7f, torch.Battery01, 0.0001f);
            torch.AddBattery(0.9f);
            Assert.AreEqual(1f, torch.Battery01, 0.0001f);
        }

        [Test]
        public void AddBattery_ReportsTheNewFraction()
        {
            float reported = -1f;
            torch.OnBatteryChanged.AddListener(value => reported = value);
            torch.RestoreBattery(0.1f, false);
            torch.AddBattery(0.25f);
            Assert.AreEqual(0.35f, reported, 0.0001f);
        }

        [Test]
        public void RestoreBattery_SetsFractionAndSwitchState()
        {
            torch.RestoreBattery(0.4f, true);
            Assert.AreEqual(0.4f, torch.Battery01, 0.0001f);
            Assert.IsTrue(torch.IsOn);

            torch.RestoreBattery(0.4f, false);
            Assert.IsFalse(torch.IsOn);
        }

        [Test]
        public void RestoreBattery_ClampsBadFractions()
        {
            torch.RestoreBattery(7f, false);
            Assert.AreEqual(1f, torch.Battery01, 0.0001f);
            torch.RestoreBattery(-3f, true);
            Assert.AreEqual(0f, torch.Battery01, 0.0001f);
            Assert.IsFalse(torch.IsOn);
        }
    }
}
