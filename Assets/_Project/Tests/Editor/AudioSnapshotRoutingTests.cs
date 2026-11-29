using System.Reflection;
using LightShadow.Audio;
using LightShadow.Enemy;
using LightShadow.Story;
using LightShadow.UI;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // The audio mix is driven by pure routing rules: which snapshot each Shadow
    // state maps to, how long the blend takes (leaving a chase always uses the
    // slow release tail), and the persistent priority Hide > Dawn > FSM state.
    // Also pins the ending-id to music-cue mapping against the story config
    // so renaming an ending id cannot silently drop its music.
    public class AudioSnapshotRoutingTests
    {
        const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;

        static readonly MethodInfo StateSnapshot = typeof(AudioSnapshotController).GetMethod("StateSnapshot", Any);
        static readonly MethodInfo SecondsFor = typeof(AudioSnapshotController).GetMethod("SecondsFor", Any);
        static readonly MethodInfo StateSeconds = typeof(AudioSnapshotController).GetMethod("StateSeconds", Any);
        static readonly MethodInfo ResolvePersistent = typeof(AudioSnapshotController).GetMethod("ResolvePersistent", Any);
        static readonly MethodInfo RegistryCueFor = typeof(EndingController).GetMethod("RegistryCueFor", Any);

        GameObject host;

        [TearDown]
        public void TearDown()
        {
            if (host != null) Object.DestroyImmediate(host);
        }

        static string Snapshot(EnemyBehaviour.State s) => (string)StateSnapshot.Invoke(null, new object[] { s });
        static float Seconds(EnemyBehaviour.State next, EnemyBehaviour.State before) =>
            (float)SecondsFor.Invoke(null, new object[] { next, before });

        [Test]
        public void ReflectionTargetsExist()
        {
            Assert.IsNotNull(StateSnapshot);
            Assert.IsNotNull(SecondsFor);
            Assert.IsNotNull(StateSeconds);
            Assert.IsNotNull(ResolvePersistent);
            Assert.IsNotNull(RegistryCueFor);
        }

        [Test]
        public void EveryShadowState_MapsToAKnownSnapshot()
        {
            foreach (EnemyBehaviour.State s in System.Enum.GetValues(typeof(EnemyBehaviour.State)))
                CollectionAssert.Contains(AudioSnapshotController.SnapshotNames, Snapshot(s), s.ToString());
        }

        [Test]
        public void ChaseIsChase_SearchingStatesAreStalk_RestIsExplore()
        {
            Assert.AreEqual(AudioSnapshotController.SnapshotChase, Snapshot(EnemyBehaviour.State.Chase));
            foreach (EnemyBehaviour.State s in new[] {
                EnemyBehaviour.State.Stalk, EnemyBehaviour.State.Repelled,
                EnemyBehaviour.State.Investigate, EnemyBehaviour.State.Search })
                Assert.AreEqual(AudioSnapshotController.SnapshotStalk, Snapshot(s), s.ToString());
            foreach (EnemyBehaviour.State s in new[] {
                EnemyBehaviour.State.Patrol, EnemyBehaviour.State.ForcedCooldown, EnemyBehaviour.State.Ambush })
                Assert.AreEqual(AudioSnapshotController.SnapshotExplore, Snapshot(s), s.ToString());
        }

        [Test]
        public void EnteringChase_IsTheFastestBlend()
        {
            float chase = Seconds(EnemyBehaviour.State.Chase, EnemyBehaviour.State.Patrol);
            Assert.Less(chase, Seconds(EnemyBehaviour.State.Stalk, EnemyBehaviour.State.Patrol));
            Assert.Less(chase, Seconds(EnemyBehaviour.State.Patrol, EnemyBehaviour.State.Stalk));
        }

        [Test]
        public void LeavingChase_AlwaysUsesTheSameReleaseTail()
        {
            float toPatrol = Seconds(EnemyBehaviour.State.Patrol, EnemyBehaviour.State.Chase);
            float toSearch = Seconds(EnemyBehaviour.State.Search, EnemyBehaviour.State.Chase);
            float toCooldown = Seconds(EnemyBehaviour.State.ForcedCooldown, EnemyBehaviour.State.Chase);
            Assert.AreEqual(toPatrol, toSearch, 0.0001f);
            Assert.AreEqual(toPatrol, toCooldown, 0.0001f);
            Assert.Greater(toPatrol, Seconds(EnemyBehaviour.State.Chase, EnemyBehaviour.State.Patrol),
                "the release tail must be slower than the chase attack");
        }

        [Test]
        public void ChaseToChase_IsNotTreatedAsARelease()
        {
            Assert.AreEqual(Seconds(EnemyBehaviour.State.Chase, EnemyBehaviour.State.Patrol),
                Seconds(EnemyBehaviour.State.Chase, EnemyBehaviour.State.Chase), 0.0001f);
        }

        [Test]
        public void AllBlendTimes_ArePositive()
        {
            foreach (EnemyBehaviour.State a in System.Enum.GetValues(typeof(EnemyBehaviour.State)))
                foreach (EnemyBehaviour.State b in System.Enum.GetValues(typeof(EnemyBehaviour.State)))
                    Assert.Greater(Seconds(a, b), 0f, b + " -> " + a);
        }

        AudioSnapshotController MakeController(bool lit, bool dawn, EnemyBehaviour.State state)
        {
            host = new GameObject("SnapshotRoutingTest");
            AudioSnapshotController c = host.AddComponent<AudioSnapshotController>();
            typeof(AudioSnapshotController).GetField("playerInLitZone", Any).SetValue(c, lit);
            typeof(AudioSnapshotController).GetField("dawnActive", Any).SetValue(c, dawn);
            typeof(AudioSnapshotController).GetField("state", Any).SetValue(c, state);
            return c;
        }

        string Resolve(AudioSnapshotController c) => (string)ResolvePersistent.Invoke(c, null);

        [Test]
        public void Persistent_HideBeatsDawnBeatsState()
        {
            Assert.AreEqual(AudioSnapshotController.SnapshotHide,
                Resolve(MakeController(true, true, EnemyBehaviour.State.Chase)));
            Object.DestroyImmediate(host);
            Assert.AreEqual(AudioSnapshotController.SnapshotDawn,
                Resolve(MakeController(false, true, EnemyBehaviour.State.Chase)));
            Object.DestroyImmediate(host);
            Assert.AreEqual(AudioSnapshotController.SnapshotChase,
                Resolve(MakeController(false, false, EnemyBehaviour.State.Chase)));
        }

        [Test]
        public void SnapshotOwnedParams_AreAllDistinct()
        {
            var seen = new System.Collections.Generic.HashSet<string>(AudioSnapshotController.SnapshotOwnedParams);
            Assert.AreEqual(AudioSnapshotController.SnapshotOwnedParams.Length, seen.Count);
        }

        [Test]
        public void EveryConfiguredEndingId_MapsToItsMusicCue()
        {
            StoryConfig config = ScriptableObject.CreateInstance<StoryConfig>();
            try
            {
                Assert.AreEqual("MUS_Ending_HopeGold", RegistryCueFor.Invoke(null, new object[] { config.endingFullRecoveryId }));
                Assert.AreEqual("MUS_Ending_DawnlessGrey", RegistryCueFor.Invoke(null, new object[] { config.endingDawnlessId }));
                Assert.AreEqual("MUS_Ending_HopeAlt", RegistryCueFor.Invoke(null, new object[] { config.endingPartialMemoryId }));
                Assert.AreEqual("MUS_Ending_HopeAlt", RegistryCueFor.Invoke(null, new object[] { config.endingHollowEscapeId }));
            }
            finally { Object.DestroyImmediate(config); }
        }

        [Test]
        public void UnknownEndingId_HasNoRegistryCue()
        {
            Assert.IsNull(RegistryCueFor.Invoke(null, new object[] { "NotAnEnding" }));
            Assert.IsNull(RegistryCueFor.Invoke(null, new object[] { "" }));
        }
    }
}
