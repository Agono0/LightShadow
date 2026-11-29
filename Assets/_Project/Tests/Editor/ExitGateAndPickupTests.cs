using System.Collections.Generic;
using LightShadow.Core;
using LightShadow.Gameplay;
using LightShadow.Player;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // The exit gate's restore path and scan seam, the battery pickup's
    // never-eat-the-pickup fallback, and the hide-spot registry and prompts.
    // Everything here runs with no GameManager in the scene (the gate and the
    // pickup must tolerate that). Not run in an editor by the author; CI
    // test-editmode is the first run.
    public class ExitGateAndPickupTests
    {
        readonly List<GameObject> spawned = new List<GameObject>();
        GameLanguage originalLanguage;

        [SetUp]
        public void SetUp()
        {
            originalLanguage = Localization.Current;
            Localization.SetLanguage(GameLanguage.English);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in spawned) if (go != null) Object.DestroyImmediate(go);
            spawned.Clear();
            HidingSystem.ResetState();
            Localization.SetLanguage(originalLanguage);
        }

        GameObject Spawn(string name)
        {
            GameObject go = new GameObject(name);
            spawned.Add(go);
            return go;
        }

        // ------------------------------------------------------------ gate

        ExitGate MakeGate(out Transform left, out Transform right, out BoxCollider zone, out GameObject dawn)
        {
            GameObject host = Spawn("GateTest");
            ExitGate gate = host.AddComponent<ExitGate>();
            left = Spawn("Left").transform;
            right = Spawn("Right").transform;
            GameObject zoneGo = Spawn("Zone");
            zone = zoneGo.AddComponent<BoxCollider>();
            zone.enabled = false;
            dawn = Spawn("DawnChase");
            dawn.SetActive(false);
            gate.gateLeaf = left;
            gate.gateLeafRight = right;
            gate.escapeZone = zone;
            gate.dawnChaseRoot = dawn;
            return gate;
        }

        [Test]
        public void Gate_StartsUnpowered_AndPromptSaysExamine()
        {
            ExitGate gate = MakeGate(out _, out _, out _, out _);
            Assert.IsFalse(gate.Powered);
            Assert.AreEqual("Examine the gate", gate.Prompt);
            Assert.IsTrue(gate.CanInteract);
        }

        [Test]
        public void PowerFromSave_OpensBothLeavesOppositeWays_WakesDawnAndZone()
        {
            ExitGate gate = MakeGate(out Transform left, out Transform right, out BoxCollider zone, out GameObject dawn);
            gate.PowerFromSave();

            Assert.IsTrue(gate.Powered);
            Assert.AreEqual("The gate is open.", gate.Prompt);
            Assert.IsTrue(zone.enabled, "escape zone must be live");
            Assert.IsTrue(dawn.activeSelf, "dawn chase lights wake through dawnChaseRoot");
            Assert.AreEqual(90f, Quaternion.Angle(Quaternion.identity, left.localRotation), 0.01f);
            Assert.AreEqual(90f, Quaternion.Angle(Quaternion.identity, right.localRotation), 0.01f);
            Assert.Greater(left.localRotation.y, 0f, "left leaf swings +90");
            Assert.Less(right.localRotation.y, 0f, "right leaf swings -90");
        }

        [Test]
        public void PowerFromSave_IsIdempotent()
        {
            ExitGate gate = MakeGate(out Transform left, out _, out _, out _);
            gate.PowerFromSave();
            Quaternion once = left.localRotation;
            gate.PowerFromSave();
            Assert.AreEqual(once, left.localRotation, "a second restore must not open the leaf further");
        }

        [Test]
        public void PowerFromSave_ToleratesMissingWiring()
        {
            ExitGate gate = Spawn("BareGate").AddComponent<ExitGate>();
            Assert.DoesNotThrow(() => gate.PowerFromSave());
            Assert.IsTrue(gate.Powered);
        }

        [Test]
        public void Interact_WithoutGameManager_DoesNothing()
        {
            if (GameManager.Instance != null) Assert.Ignore("a GameManager is live in this run");
            ExitGate gate = MakeGate(out _, out _, out _, out _);
            gate.Interact(null);
            Assert.IsFalse(gate.Powered);
        }

        [Test]
        public void PlayerInsideEscapeZone_FalseWithoutAZone()
        {
            ExitGate gate = Spawn("BareGate").AddComponent<ExitGate>();
            Assert.IsFalse(gate.PlayerInsideEscapeZone());
        }

        [Test]
        public void ContainsPlayer_HandlesNullEmptyAndBadCounts()
        {
            Assert.IsFalse(ExitGate.ContainsPlayer(null, 5));
            Assert.IsFalse(ExitGate.ContainsPlayer(new Collider[0], 0));
            Assert.IsFalse(ExitGate.ContainsPlayer(new Collider[] { null, null }, 2));
            Assert.IsFalse(ExitGate.ContainsPlayer(new Collider[] { null }, 99), "count past the buffer is clamped");
        }

        [Test]
        public void ContainsPlayer_FindsAPlayerThroughItsParent_AndIgnoresOthers()
        {
            GameObject player = Spawn("PlayerTest");
            player.AddComponent<PlayerController>();
            GameObject child = Spawn("PlayerChild");
            child.transform.SetParent(player.transform);
            BoxCollider playerHit = child.AddComponent<BoxCollider>();

            BoxCollider other = Spawn("Crate").AddComponent<BoxCollider>();

            Assert.IsFalse(ExitGate.ContainsPlayer(new Collider[] { other }, 1));
            Assert.IsTrue(ExitGate.ContainsPlayer(new Collider[] { other, playerHit }, 2));
            Assert.IsFalse(ExitGate.ContainsPlayer(new Collider[] { other, playerHit }, 1),
                "only the first count entries are scanned");
        }

        // ---------------------------------------------------------- battery

        [Test]
        public void BatteryPickup_ChargesAFlashlightItFindsAndDisappears()
        {
            if (GameManager.Instance != null) Assert.Ignore("a GameManager is live in this run");
            GameObject torchHost = Spawn("TorchHost");
            FlashlightBattery torch = torchHost.AddComponent<FlashlightBattery>();
            UnityMessages.Call(torch, "Awake");
            torch.toggleClip = null;
            torch.RestoreBattery(0.1f, false);

            BatteryPickup pickup = Spawn("Pickup").AddComponent<BatteryPickup>();
            Assert.AreEqual("Take the battery", pickup.Prompt);
            pickup.Interact(null);

            Assert.AreEqual(0.6f, torch.Battery01, 0.0001f, "default fraction is 50% with no config");
            Assert.IsFalse(pickup.gameObject.activeSelf);
            FlashlightBattery.PlayerLightLevel = 0f;
        }

        [Test]
        public void BatteryPickup_WithNoFlashlight_StillDisappearsWithoutThrowing()
        {
            if (GameManager.Instance != null) Assert.Ignore("a GameManager is live in this run");
            BatteryPickup pickup = Spawn("Pickup").AddComponent<BatteryPickup>();
            Assert.DoesNotThrow(() => pickup.Interact(null));
            Assert.IsFalse(pickup.gameObject.activeSelf);
        }

        // --------------------------------------------------------- hide spots

        [Test]
        public void HideSpot_RegistersOnEnable_AndLeavesOnDisable()
        {
            HideSpot spot = Spawn("Locker").AddComponent<HideSpot>();
            int before = HideSpot.All.Count;
            UnityMessages.Call(spot, "OnEnable");
            UnityMessages.Call(spot, "OnEnable");
            Assert.AreEqual(before + 1, HideSpot.All.Count, "double enable registers once");
            CollectionAssert.Contains(HideSpot.All, spot);
            UnityMessages.Call(spot, "OnDisable");
            Assert.AreEqual(before, HideSpot.All.Count);
        }

        [Test]
        public void HideSpot_PromptNamesTheSpot_WhenNobodyIsHidden()
        {
            HideSpot spot = Spawn("Locker").AddComponent<HideSpot>();
            spot.displayName = "the cupboard";
            Assert.IsTrue(spot.CanInteract);
            StringAssert.Contains("the cupboard", spot.Prompt);
        }
    }
}
