using System.Collections.Generic;
using LightShadow.Core;
using LightShadow.Story;
using NUnit.Framework;
using UnityEditor;

namespace LightShadow.Tests.Editor
{
    // Static validation of the shipped story graph (SO_StoryConfig + SN_*).
    // The graph is built by SceneBuilderStory from Docs/Story/SCRIPT.md, so a
    // typo in a node id or link would only show up as a conversation that
    // silently ends. These tests make that a CI failure instead.
    // Not run in an editor by the author; CI test-editmode is the first run.
    public class StoryGraphValidationTests
    {
        const string ConfigPath = "Assets/_Project/Data/Story/SO_StoryConfig.asset";

        StoryConfig config;
        Dictionary<string, StoryNode> byId;

        [SetUp]
        public void SetUp()
        {
            config = AssetDatabase.LoadAssetAtPath<StoryConfig>(ConfigPath);
            Assert.NotNull(config, ConfigPath + " must load as StoryConfig");
            byId = new Dictionary<string, StoryNode>();
            foreach (StoryNode node in config.nodes)
            {
                if (node != null && !string.IsNullOrEmpty(node.nodeId)) byId[node.nodeId] = node;
            }
        }

        [TearDown]
        public void TearDown()
        {
            Localization.SetLanguage(GameLanguage.English);
        }

        // Every id a node can send the player to.
        static IEnumerable<string> Links(StoryNode node)
        {
            if (!string.IsNullOrEmpty(node.nextNodeId)) yield return node.nextNodeId;
            if (node.choices == null) yield break;
            foreach (StoryNode.StoryChoice choice in node.choices)
            {
                if (choice == null) continue;
                if (!string.IsNullOrEmpty(choice.nextNodeId)) yield return choice.nextNodeId;
                if (!string.IsNullOrEmpty(choice.nextIfCalmNegative)) yield return choice.nextIfCalmNegative;
                if (!string.IsNullOrEmpty(choice.timeoutNextId)) yield return choice.timeoutNextId;
            }
        }

        [Test]
        public void Config_HasNoNullNodes_AndIdsAreUnique()
        {
            HashSet<string> seen = new HashSet<string>();
            for (int i = 0; i < config.nodes.Length; i++)
            {
                Assert.NotNull(config.nodes[i], "nodes[" + i + "] is null");
                Assert.IsNotEmpty(config.nodes[i].nodeId, "nodes[" + i + "] has no nodeId");
                Assert.IsTrue(seen.Add(config.nodes[i].nodeId), "duplicate nodeId " + config.nodes[i].nodeId);
            }
        }

        [Test]
        public void NodeIds_MatchTheirAssetNames()
        {
            foreach (StoryNode node in config.nodes)
            {
                Assert.AreEqual(node.name, node.nodeId, "asset name and nodeId differ");
            }
        }

        [Test]
        public void EveryLink_ResolvesToANode()
        {
            foreach (StoryNode node in config.nodes)
            {
                foreach (string link in Links(node))
                {
                    Assert.IsTrue(byId.ContainsKey(link), node.nodeId + " links to missing node " + link);
                }
            }
        }

        [Test]
        public void ActStartNode_Exists_AndIsTriggeredByActStart()
        {
            Assert.IsTrue(byId.ContainsKey(config.actStartNodeId), "actStartNodeId " + config.actStartNodeId);
            Assert.AreEqual(StoryTrigger.ActStart, byId[config.actStartNodeId].trigger);
        }

        [Test]
        public void EveryNode_IsReachable_ByTriggerOrByALink()
        {
            HashSet<string> linked = new HashSet<string>();
            foreach (StoryNode node in config.nodes)
            {
                foreach (string link in Links(node)) linked.Add(link);
            }
            foreach (StoryNode node in config.nodes)
            {
                // Ending nodes are shown by the ending scene, not reached by a link.
                bool reachable = node.isEndingNode || node.trigger != StoryTrigger.None || linked.Contains(node.nodeId);
                Assert.IsTrue(reachable, node.nodeId + " has no trigger and nothing links to it");
            }
        }

        [Test]
        public void EveryNode_HasEnglishText_AndTimedChoicesHaveATimeout()
        {
            foreach (StoryNode node in config.nodes)
            {
                Assert.IsNotEmpty(node.text, node.nodeId + " has no text");
                foreach (StoryNode.StoryChoice choice in node.choices)
                {
                    Assert.IsNotEmpty(choice.text, node.nodeId + " has a choice with no text");
                    if (!choice.isTimed) continue;
                    Assert.Greater(choice.timeSeconds, 0f, node.nodeId + " timed choice needs seconds");
                    Assert.IsNotEmpty(choice.timeoutNextId, node.nodeId + " timed choice needs timeoutNextId");
                }
            }
        }

        [Test]
        public void TriggerOrdinals_AreInRange()
        {
            foreach (StoryNode node in config.nodes)
            {
                Assert.GreaterOrEqual(node.triggerOrdinal, 0, node.nodeId);
                if (node.trigger == StoryTrigger.FuseRestored) Assert.LessOrEqual(node.triggerOrdinal, 3, node.nodeId);
                if (node.trigger == StoryTrigger.FragmentCollected) Assert.LessOrEqual(node.triggerOrdinal, 6, node.nodeId);
            }
        }

        [Test]
        public void EndingNodes_NameAKnownEnding()
        {
            HashSet<string> known = new HashSet<string>
            {
                config.endingDawnlessId, config.endingFullRecoveryId,
                config.endingPartialMemoryId, config.endingHollowEscapeId,
            };
            foreach (StoryNode node in config.nodes)
            {
                if (!node.isEndingNode) continue;
                Assert.IsTrue(known.Contains(node.endingId), node.nodeId + " endingId '" + node.endingId + "' is not a known ending");
            }
        }

        [Test]
        public void RequiredFlags_AreSetBySomeNodeOrChoice()
        {
            HashSet<string> settable = new HashSet<string>();
            foreach (StoryNode node in config.nodes)
            {
                foreach (string f in node.enterSetFlags) settable.Add(f);
                foreach (StoryNode.StoryChoice c in node.choices) foreach (string f in c.setFlags) settable.Add(f);
            }
            foreach (StoryNode node in config.nodes)
            {
                foreach (string f in node.requiredFlags)
                {
                    Assert.IsTrue(settable.Contains(f), node.nodeId + " requires flag '" + f + "' that nothing sets");
                }
                foreach (StoryNode.StoryChoice c in node.choices)
                {
                    foreach (string f in c.requiredFlags)
                    {
                        Assert.IsTrue(settable.Contains(f), node.nodeId + " choice requires flag '" + f + "' that nothing sets");
                    }
                }
            }
            Assert.IsTrue(settable.Contains(config.confrontedFlag), "nothing sets the confrontation flag " + config.confrontedFlag);
        }

        static bool HasArabic(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            for (int i = 0; i < s.Length; i++) if (s[i] >= 0x0600 && s[i] <= 0x06FF) return true;
            return false;
        }

        [Test]
        public void EveryLineAndChoice_HasAnArabicTranslation()
        {
            Localization.SetLanguage(GameLanguage.Arabic);
            foreach (StoryNode node in config.nodes)
            {
                Assert.IsTrue(HasArabic(StoryStrings.Get(node.text)), node.nodeId + " has no Arabic text");
                foreach (StoryNode.StoryChoice choice in node.choices)
                {
                    Assert.IsTrue(HasArabic(StoryStrings.Get(choice.text)), node.nodeId + " choice '" + choice.text + "' has no Arabic");
                }
            }
        }
    }
}
