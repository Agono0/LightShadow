using LightShadow.Core;
using LightShadow.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // Pure rules of the adaptive assist (AssistRules) and its config defaults.
    // The runtime director (coroutine, messages) needs a scene; CI is the first run.
    public class AssistRulesTests
    {
        [Test]
        public void Offer_AtTheThirdStrike_Help_AtTheFifth()
        {
            var r = new AssistRules();
            Assert.AreEqual(AssistRules.Step.None, r.OnStrike(3, 5));
            Assert.AreEqual(AssistRules.Step.None, r.OnStrike(3, 5));
            Assert.AreEqual(AssistRules.Step.Offer, r.OnStrike(3, 5));
            Assert.AreEqual(AssistRules.Step.None, r.OnStrike(3, 5));
            Assert.AreEqual(AssistRules.Step.Help, r.OnStrike(3, 5));
            Assert.AreEqual(5, r.Strikes);
        }

        [Test]
        public void EachStep_FiresOnlyOncePerStretch()
        {
            var r = new AssistRules();
            for (int i = 0; i < 5; i++) r.OnStrike(3, 5);
            for (int i = 0; i < 6; i++) Assert.AreEqual(AssistRules.Step.None, r.OnStrike(3, 5));
        }

        [Test]
        public void Checkpoint_ResetsTheStretch()
        {
            var r = new AssistRules();
            for (int i = 0; i < 5; i++) r.OnStrike(3, 5);
            r.OnCheckpoint();
            Assert.AreEqual(0, r.Strikes);
            r.OnStrike(3, 5); r.OnStrike(3, 5);
            Assert.AreEqual(AssistRules.Step.Offer, r.OnStrike(3, 5));
        }

        [Test]
        public void ZeroOrNegativeOffer_TurnsTheAssistOff()
        {
            var r = new AssistRules();
            for (int i = 0; i < 10; i++) Assert.AreEqual(AssistRules.Step.None, r.OnStrike(0, 5));
            for (int i = 0; i < 10; i++) Assert.AreEqual(AssistRules.Step.None, r.OnStrike(-2, 5));
            Assert.AreEqual(20, r.Strikes);
        }

        [Test]
        public void HelpAtOrBelowOffer_IsForcedAboveIt()
        {
            var r = new AssistRules();
            Assert.AreEqual(AssistRules.Step.None, r.OnStrike(2, 1));
            Assert.AreEqual(AssistRules.Step.Offer, r.OnStrike(2, 1));
            Assert.AreEqual(AssistRules.Step.Help, r.OnStrike(2, 1));
        }

        [Test]
        public void ApplyFloor_RaisesButNeverLowers_AndRespectsMax()
        {
            Assert.AreEqual(50f, AssistRules.ApplyFloor(10f, 100f, 0.5f), 1e-4f);
            Assert.AreEqual(80f, AssistRules.ApplyFloor(80f, 100f, 0.5f), 1e-4f);
            Assert.AreEqual(100f, AssistRules.ApplyFloor(10f, 100f, 5f), 1e-4f);
            Assert.AreEqual(10f, AssistRules.ApplyFloor(10f, 100f, -1f), 1e-4f);
        }

        [Test]
        public void ApplyFloor_BadInputsLeaveTheMeterAlone()
        {
            Assert.AreEqual(10f, AssistRules.ApplyFloor(10f, 0f, 0.5f));
            Assert.AreEqual(10f, AssistRules.ApplyFloor(10f, -3f, 0.5f));
            Assert.AreEqual(10f, AssistRules.ApplyFloor(10f, 100f, float.NaN));
            Assert.IsTrue(float.IsNaN(AssistRules.ApplyFloor(float.NaN, 100f, 0.5f)));
        }

        [Test]
        public void ConfigDefaults_AreOrderedAndSane()
        {
            var cfg = ScriptableObject.CreateInstance<GameConfig>();
            try
            {
                Assert.AreEqual(3, cfg.assistOfferStrikes);
                Assert.AreEqual(5, cfg.assistHelpStrikes);
                Assert.Greater(cfg.assistHelpStrikes, cfg.assistOfferStrikes);
                Assert.AreEqual(0.5f, cfg.assistMeterFloor, 1e-5f);
            }
            finally { Object.DestroyImmediate(cfg); }
        }

        [Test]
        public void GameEvents_AssistGivenReachesSubscribers()
        {
            int got = -1;
            System.Action<int> h = n => got = n;
            GameEvents.AssistGiven += h;
            try { GameEvents.RaiseAssistGiven(2); }
            finally { GameEvents.AssistGiven -= h; }
            Assert.AreEqual(2, got);
        }
    }
}
