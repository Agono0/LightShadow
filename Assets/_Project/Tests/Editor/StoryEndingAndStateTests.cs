using System.Reflection;
using LightShadow.Core;
using LightShadow.Story;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // The D13 ending formula and the story save blob. The formula is a pure
    // function (StoryDirector.ChooseEnding); the blob goes through
    // SerializeState/DeserializeState on an inactive host so Awake never runs.
    // Not run in an editor by the author; CI test-editmode is the first run.
    public class StoryEndingAndStateTests
    {
        StoryConfig config;
        GameObject host;
        StoryDirector director;

        [SetUp]
        public void SetUp()
        {
            config = ScriptableObject.CreateInstance<StoryConfig>();
            host = new GameObject("StoryStateTest");
            host.SetActive(false);
            director = host.AddComponent<StoryDirector>();
            director.config = config;
        }

        [TearDown]
        public void TearDown()
        {
            if (host != null) Object.DestroyImmediate(host);
            if (config != null) Object.DestroyImmediate(config);
        }

        int Target { get { return GameManager.FragmentTarget; } }

        [Test]
        public void AllFragments_GoodAccuracy_Confronted_IsFullRecovery()
        {
            Assert.AreEqual(config.endingFullRecoveryId,
                StoryDirector.ChooseEnding(config, Target, config.fullRecoveryAccuracy, true));
        }

        [Test]
        public void FullRecovery_NeedsTheConfrontation()
        {
            Assert.AreEqual(config.endingPartialMemoryId,
                StoryDirector.ChooseEnding(config, Target, 1f, false));
        }

        [Test]
        public void FullRecovery_NeedsEveryFragment()
        {
            Assert.AreEqual(config.endingPartialMemoryId,
                StoryDirector.ChooseEnding(config, Target - 1, 1f, true));
        }

        [Test]
        public void FullRecovery_NeedsTheAccuracy_ButPartialStillHolds()
        {
            float justBelow = config.fullRecoveryAccuracy - 0.01f;
            string result = StoryDirector.ChooseEnding(config, Target, justBelow, true);
            if (justBelow >= config.partialMemoryAccuracy) Assert.AreEqual(config.endingPartialMemoryId, result);
            else Assert.AreEqual(config.endingHollowEscapeId, result);
        }

        [Test]
        public void PartialMemory_ThresholdsAreInclusive()
        {
            Assert.AreEqual(config.endingPartialMemoryId,
                StoryDirector.ChooseEnding(config, config.partialMemoryFragments, config.partialMemoryAccuracy, false));
        }

        [Test]
        public void TooFewFragments_OrTooLowAccuracy_IsHollowEscape()
        {
            Assert.AreEqual(config.endingHollowEscapeId,
                StoryDirector.ChooseEnding(config, config.partialMemoryFragments - 1, 1f, true));
            Assert.AreEqual(config.endingHollowEscapeId,
                StoryDirector.ChooseEnding(config, Target, config.partialMemoryAccuracy - 0.01f, true));
        }

        [Test]
        public void NoProgress_IsHollowEscape()
        {
            Assert.AreEqual(config.endingHollowEscapeId, StoryDirector.ChooseEnding(config, 0, 0f, false));
        }

        [Test]
        public void ChooseEnding_NeverReturnsDawnless()
        {
            for (int fragments = 0; fragments <= Target; fragments++)
            {
                foreach (float accuracy in new[] { 0f, 0.5f, 0.75f, 1f })
                {
                    Assert.AreNotEqual(config.endingDawnlessId, StoryDirector.ChooseEnding(config, fragments, accuracy, true));
                    Assert.AreNotEqual(config.endingDawnlessId, StoryDirector.ChooseEnding(config, fragments, accuracy, false));
                }
            }
        }

        [Test]
        public void StateBlob_RoundTrips_FlagsStatsAndEnding()
        {
            director.SetFlag("confronted_shadow");
            director.SetFlag("knows_backstairs");
            director.AddCalm(-0.4f);
            string json = director.SerializeState();

            GameObject otherHost = new GameObject("StoryStateTest2");
            otherHost.SetActive(false);
            try
            {
                StoryDirector other = otherHost.AddComponent<StoryDirector>();
                other.config = config;
                other.DeserializeState(json);
                Assert.IsTrue(other.HasFlag("confronted_shadow"));
                Assert.IsTrue(other.HasFlag("knows_backstairs"));
                Assert.IsFalse(other.HasFlag("never_set"));
                Assert.AreEqual(director.Calm, other.Calm, 0.0001f);
            }
            finally
            {
                Object.DestroyImmediate(otherHost);
            }
        }

        [Test]
        public void Deserialize_EmptyOrGarbage_StartsAFreshRun()
        {
            director.SetFlag("stale");
            director.DeserializeState("");
            Assert.IsFalse(director.HasFlag("stale"));
            Assert.AreEqual(0f, director.Boldness, 0.0001f);
            Assert.AreEqual("", director.CurrentEndingId);
        }

        [Test]
        public void Deserialize_GarbageJson_DoesNotThrow_AndStartsFresh()
        {
            director.SetFlag("stale");
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            try
            {
                Assert.DoesNotThrow(() => director.DeserializeState("{not json at all"));
            }
            finally
            {
                UnityEngine.TestTools.LogAssert.ignoreFailingMessages = false;
            }
            Assert.IsFalse(director.HasFlag("stale"));
            Assert.AreEqual("", director.CurrentEndingId);
        }

        [Test]
        public void Deserialize_KeepsADecidedEnding()
        {
            director.DeserializeState("{\"version\":1,\"endingId\":\"Dawnless\"}");
            Assert.AreEqual("Dawnless", director.CurrentEndingId);
            Assert.AreEqual("Dawnless", director.EnsureEndingDecided(), "a restored ending is never re-decided");
        }

        [Test]
        public void Accuracy_IsCorrectOverAsked_AndZeroBeforeTheFirstQuestion()
        {
            Assert.AreEqual(0f, director.Accuracy, 0.0001f);
            director.DeserializeState("{\"version\":1,\"asked\":4,\"correct\":3}");
            Assert.AreEqual(0.75f, director.Accuracy, 0.0001f);
        }

        [Test]
        public void NormalizedCalm_MapsMinusOneToOneOntoZeroToOne()
        {
            director.DeserializeState("{\"version\":1,\"calm\":-1}");
            Assert.AreEqual(0f, director.NormalizedCalm, 0.0001f);
            director.DeserializeState("{\"version\":1,\"calm\":1}");
            Assert.AreEqual(1f, director.NormalizedCalm, 0.0001f);
            director.DeserializeState("{\"version\":1,\"calm\":0}");
            Assert.AreEqual(0.5f, director.NormalizedCalm, 0.0001f);
        }
    }
}
