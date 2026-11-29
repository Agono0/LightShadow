using LightShadow.Core;
using LightShadow.Player;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // UseMedkitWithMessage is the one entry point behind the M key and the gamepad
    // D-pad up. Not run in an editor by the author; CI test-editmode is the first
    // run. The messages need a GameManager and are not asserted here.
    public class MedkitUseTests
    {
        GameObject go;
        PlayerHealth health;

        [SetUp]
        public void SetUp()
        {
            Inventory.ResetForNewRun();
            go = new GameObject("MedkitUseTests");
            health = go.AddComponent<PlayerHealth>();
        }

        [TearDown]
        public void TearDown()
        {
            if (go != null) Object.DestroyImmediate(go);
            Inventory.ResetForNewRun();
        }

        [Test]
        public void FullHealth_KeepsTheMedkit_AndReturnsFalse()
        {
            Inventory.Add("medkit");
            Assert.IsFalse(health.UseMedkitWithMessage());
            Assert.IsTrue(Inventory.Has("medkit"), "using one at full health must not waste it");
            Assert.AreEqual(PlayerHealth.MaxHits, health.HitsRemaining);
        }

        [Test]
        public void Hurt_WithoutMedkit_ReturnsFalse_AndStaysHurt()
        {
            health.ApplyHit();
            Assert.AreEqual(PlayerHealth.MaxHits - 1, health.HitsRemaining);
            Assert.IsFalse(health.UseMedkitWithMessage());
            Assert.AreEqual(PlayerHealth.MaxHits - 1, health.HitsRemaining);
        }

        [Test]
        public void Hurt_WithMedkit_HealsToFull_AndConsumesIt()
        {
            health.ApplyHit();
            Inventory.Add("medkit");
            Assert.IsTrue(health.UseMedkitWithMessage());
            Assert.AreEqual(PlayerHealth.MaxHits, health.HitsRemaining);
            Assert.IsFalse(Inventory.Has("medkit"));
        }

        [Test]
        public void Healing_RaisesChangedWithFullBar()
        {
            health.ApplyHit();
            Inventory.Add("medkit");
            float last = -1f;
            health.Changed += n => last = n;
            health.UseMedkitWithMessage();
            Assert.AreEqual(1f, last, 0.0001f);
        }

        [Test]
        public void SecondUse_HasNothingLeft()
        {
            health.ApplyHit();
            Inventory.Add("medkit");
            Assert.IsTrue(health.UseMedkitWithMessage());
            health.ApplyHit();
            Assert.IsFalse(health.UseMedkitWithMessage(), "one kit heals once");
            Assert.AreEqual(PlayerHealth.MaxHits - 1, health.HitsRemaining);
        }
    }
}
