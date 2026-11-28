using System.Collections.Generic;
using LightShadow.Core;
using LightShadow.Gameplay;
using LightShadow.Player;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // The noise bus (wrong answers and failed puzzle moves ring the buzzer, a
    // right answer is silent) and LitZone.ClampPoint (the enemy's target is
    // pushed out of lit rooms). Not run in an editor by the author; CI
    // test-editmode is the first run.
    public class NoiseAndLitZoneTests
    {
        readonly List<GameObject> spawned = new List<GameObject>();
        GameConfig config;
        List<float> heard;

        [SetUp]
        public void SetUp()
        {
            config = ScriptableObject.CreateInstance<GameConfig>();
            heard = new List<float>();
            GameEvents.NoiseEmitted += OnNoise;
        }

        [TearDown]
        public void TearDown()
        {
            GameEvents.NoiseEmitted -= OnNoise;
            foreach (GameObject go in spawned)
            {
                if (go == null) continue;
                // LitZone keeps a static registry; unregister before destroying.
                LitZone zone = go.GetComponent<LitZone>();
                if (zone != null) UnityMessages.Call(zone, "OnDisable");
                NoiseEmitter emitter = go.GetComponent<NoiseEmitter>();
                if (emitter != null) UnityMessages.Call(emitter, "OnDisable");
                Object.DestroyImmediate(go);
            }
            spawned.Clear();
            if (config != null) Object.DestroyImmediate(config);
        }

        void OnNoise(float radius) { heard.Add(radius); }

        NoiseEmitter MakeEmitter()
        {
            GameObject go = new GameObject("NoiseTest");
            NoiseEmitter emitter = go.AddComponent<NoiseEmitter>();
            emitter.config = config;
            UnityMessages.Call(emitter, "OnEnable");
            spawned.Add(go);
            return emitter;
        }

        [Test]
        public void Emit_PublishesTheRadius()
        {
            NoiseEmitter emitter = MakeEmitter();
            emitter.Emit(7.5f);
            Assert.AreEqual(1, heard.Count);
            Assert.AreEqual(7.5f, heard[0], 0.0001f);
        }

        [Test]
        public void WrongAnswer_RingsTheBuzzer_RightAnswerIsSilent()
        {
            MakeEmitter();
            GameEvents.RaiseQuestionAnswered(true);
            Assert.AreEqual(0, heard.Count);
            GameEvents.RaiseQuestionAnswered(false);
            Assert.AreEqual(1, heard.Count);
            Assert.AreEqual(config.wrongAnswerNoiseRange, heard[0], 0.0001f);
        }

        [Test]
        public void FailedPuzzleMove_RingsTheSameBuzzer()
        {
            MakeEmitter();
            GameEvents.RaisePuzzleFailed("Puzzle_Test");
            Assert.AreEqual(1, heard.Count);
            Assert.AreEqual(config.wrongAnswerNoiseRange, heard[0], 0.0001f);
        }

        [Test]
        public void DisabledEmitter_StopsListening()
        {
            NoiseEmitter emitter = MakeEmitter();
            UnityMessages.Call(emitter, "OnDisable");
            GameEvents.RaiseQuestionAnswered(false);
            Assert.AreEqual(0, heard.Count, "OnDisable must unsubscribe or the bus leaks listeners");
        }

        LitZone MakeZone(Vector3 center, Vector3 size)
        {
            GameObject go = new GameObject("LitZoneTest");
            go.transform.position = center;
            BoxCollider box = go.AddComponent<BoxCollider>();
            box.size = size;
            box.isTrigger = true;
            LitZone zone = go.AddComponent<LitZone>();
            UnityMessages.Call(zone, "Awake");               // grabs the box
            UnityMessages.Call(zone, "OnEnable");            // registers the zone
            spawned.Add(go);
            return zone;
        }

        [Test]
        public void ClampPoint_OutsideEveryZone_IsUnchanged()
        {
            MakeZone(Vector3.zero, new Vector3(4f, 4f, 4f));
            Vector3 far = new Vector3(20f, 0f, 20f);
            Assert.AreEqual(far, LitZone.ClampPoint(far));
        }

        [Test]
        public void ClampPoint_InsideAZone_IsPushedOutPastTheNearestFace()
        {
            MakeZone(Vector3.zero, new Vector3(4f, 4f, 4f));
            Vector3 pushed = LitZone.ClampPoint(new Vector3(1.9f, 0f, 0f), 0.6f);
            Assert.Greater(pushed.x, 2.0f, "left through the +x face");
            Assert.AreEqual(0f, pushed.z, 0.0001f);
            Assert.AreEqual(0f, pushed.y, 0.0001f, "height is never changed");
        }

        [Test]
        public void ClampPoint_ResultIsNotInsideTheZone()
        {
            LitZone zone = MakeZone(new Vector3(10f, 0f, 0f), new Vector3(6f, 4f, 6f));
            Vector3 pushed = LitZone.ClampPoint(new Vector3(10f, 0f, 1f));
            Assert.IsFalse(zone.Bounds.Contains(pushed), "the pushed point must clear the zone bounds");
        }

        [Test]
        public void ClampPoint_NoZones_IsUnchanged()
        {
            Vector3 point = new Vector3(3f, 1f, -2f);
            Assert.AreEqual(point, LitZone.ClampPoint(point));
        }
    }
}
