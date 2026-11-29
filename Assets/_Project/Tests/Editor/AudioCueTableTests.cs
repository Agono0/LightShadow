using LightShadow.Audio;
using NUnit.Framework;

namespace LightShadow.Tests.Editor
{
    // The data table behind the audio cue router: parsing, matching, gating and
    // the menace hysteresis. The router itself (events, playback) needs a scene;
    // CI is the first run of any of this.
    public class AudioCueTableTests
    {
        static CueRule Rule(string trigger, string kind = "sfx", string id = "SFX_X", float cooldown = 10f, float chance = 1f, int count = 1)
        {
            return new CueRule { trigger = trigger, kind = kind, id = id, cooldown = cooldown, chance = chance, count = count, volume = 1f };
        }

        // ---- default table -------------------------------------------------
        [Test]
        public void DefaultTable_ParsesAndEveryRuleIsValid()
        {
            CueRule[] rules = AudioCueTable.Parse(AudioCueTable.DefaultJson);
            Assert.GreaterOrEqual(rules.Length, 12);
            foreach (CueRule r in rules)
            {
                Assert.IsTrue(AudioCueTable.IsValid(r), r.trigger);
                Assert.Greater(r.chance, 0f, r.trigger + " would never fire");
                Assert.Greater(r.volume, 0f);
                Assert.GreaterOrEqual(r.count, 1);
            }
        }

        [Test]
        public void DefaultTable_VoiceIdsUseTheCuePrefix_AndAreUnique()
        {
            var seen = new System.Collections.Generic.HashSet<string>();
            foreach (CueRule r in AudioCueTable.Parse(AudioCueTable.DefaultJson))
            {
                if (r.kind != AudioCueTable.KindVoice) continue;
                StringAssert.StartsWith("VO_Cue_", r.id);
                Assert.IsTrue(seen.Add(r.id), "duplicate voice id " + r.id);
            }
            Assert.Greater(seen.Count, 8);
        }

        [Test]
        public void DefaultTable_CoversTheCoreEvents()
        {
            CueRule[] rules = AudioCueTable.Parse(AudioCueTable.DefaultJson);
            foreach (string t in new[] { "puzzle_solved:any", "puzzle_failed:any", "hint_used:any", "enemy_state:Chase",
                                          "menace_high", "menace_calm", "caught", "fuse_restored", "gate_powered", "dawn" })
            {
                Assert.Greater(AudioCueTable.Match(rules, t).Count, 0, t);
            }
        }

        [Test]
        public void DefaultTable_EnemyStateNamesExistInTheEnum()
        {
            foreach (CueRule r in AudioCueTable.Parse(AudioCueTable.DefaultJson))
            {
                if (!r.trigger.StartsWith("enemy_state:")) continue;
                string name = r.trigger.Substring("enemy_state:".Length);
                Assert.IsTrue(System.Enum.IsDefined(typeof(LightShadow.Enemy.EnemyBehaviour.State), name), name);
            }
        }

        [Test]
        public void DefaultTable_HasTheHideItemAndAssistCues()
        {
            CueRule[] rules = AudioCueTable.Parse(AudioCueTable.DefaultJson);
            Assert.AreEqual(1, AudioCueTable.Match(rules, "hide_survived").Count);
            Assert.AreEqual(1, AudioCueTable.Match(rules, "item_added:medkit").Count);
            Assert.AreEqual(1, AudioCueTable.Match(rules, "item_added:master_key").Count);
            Assert.AreEqual(1, AudioCueTable.Match(rules, "assist_given:2").Count);
            Assert.AreEqual(0, AudioCueTable.Match(rules, "item_added:battery").Count, "only listed items speak");
            Assert.AreEqual(0, AudioCueTable.Match(rules, "assist_given:1").Count);
        }

        // ---- parse ----------------------------------------------------------
        [Test]
        public void Parse_BadInput_GivesAnEmptyTable()
        {
            Assert.AreEqual(0, AudioCueTable.Parse(null).Length);
            Assert.AreEqual(0, AudioCueTable.Parse("").Length);
            Assert.AreEqual(0, AudioCueTable.Parse("not json").Length);
            Assert.AreEqual(0, AudioCueTable.Parse("{}").Length);
        }

        [Test]
        public void Parse_DropsInvalidRules_KeepsGoodOnes()
        {
            string json = "{\"rules\":[{\"trigger\":\"caught\",\"kind\":\"voice\",\"id\":\"VO_Cue_Caught\",\"chance\":1}," +
                          "{\"trigger\":\"\",\"kind\":\"sfx\",\"id\":\"A\"}," +
                          "{\"trigger\":\"dawn\",\"kind\":\"music\",\"id\":\"B\"}," +
                          "{\"trigger\":\"dawn\",\"kind\":\"sfx\",\"id\":\"\"}]}";
            CueRule[] rules = AudioCueTable.Parse(json);
            Assert.AreEqual(1, rules.Length);
            Assert.AreEqual("VO_Cue_Caught", rules[0].id);
        }

        [Test]
        public void Normalise_ClampsAuthoringMistakes()
        {
            CueRule r = AudioCueTable.Normalise(new CueRule
            {
                trigger = "caught", kind = "sfx", id = "A", count = -4, volume = 9f, cooldown = -3f, chance = 7f
            });
            Assert.AreEqual(1, r.count);
            Assert.AreEqual(2f, r.volume, 1e-5f);
            Assert.AreEqual(0f, r.cooldown);
            Assert.AreEqual(1f, r.chance, 1e-5f);
        }

        [Test]
        public void Normalise_ZeroVolumeReadsAsOne()
        {
            Assert.AreEqual(1f, AudioCueTable.Normalise(Rule("caught")).volume, 1e-5f);
            CueRule r = Rule("caught"); r.volume = 0f;
            Assert.AreEqual(1f, AudioCueTable.Normalise(r).volume, 1e-5f);
            r.volume = float.NaN;
            Assert.AreEqual(1f, AudioCueTable.Normalise(r).volume, 1e-5f);
        }

        [Test]
        public void IsValid_RejectsNullAndUnknownKinds()
        {
            Assert.IsFalse(AudioCueTable.IsValid(null));
            Assert.IsFalse(AudioCueTable.IsValid(Rule("a", "music")));
            Assert.IsTrue(AudioCueTable.IsValid(Rule("a", "sfx")));
            Assert.IsTrue(AudioCueTable.IsValid(Rule("a", "voice")));
        }

        // ---- matching ---------------------------------------------------------
        [Test]
        public void WildcardOf_BuildsThePrefixWildcard()
        {
            Assert.AreEqual("puzzle_solved:*", AudioCueTable.WildcardOf("puzzle_solved:lab_optics"));
            Assert.IsNull(AudioCueTable.WildcardOf("caught"));
            Assert.IsNull(AudioCueTable.WildcardOf(""));
            Assert.IsNull(AudioCueTable.WildcardOf(null));
            Assert.IsNull(AudioCueTable.WildcardOf(":x"));
        }

        [Test]
        public void Match_ExactAndWildcardBothHit_OthersDoNot()
        {
            var rules = new[]
            {
                Rule("puzzle_solved:lab_optics", "voice", "VO_A"),
                Rule("puzzle_solved:*", "voice", "VO_B"),
                Rule("puzzle_solved:library_cards", "voice", "VO_C"),
                Rule("puzzle_failed:*", "sfx", "SFX_D"),
            };
            var hits = AudioCueTable.Match(rules, "puzzle_solved:lab_optics");
            Assert.AreEqual(2, hits.Count);
            Assert.AreEqual("VO_A", hits[0].id);
            Assert.AreEqual("VO_B", hits[1].id);
        }

        [Test]
        public void Match_NullsAndEmptyAreSafe()
        {
            Assert.AreEqual(0, AudioCueTable.Match(null, "caught").Count);
            Assert.AreEqual(0, AudioCueTable.Match(new[] { Rule("caught") }, null).Count);
            Assert.AreEqual(0, AudioCueTable.Match(new[] { Rule("caught") }, "").Count);
            Assert.AreEqual(0, AudioCueTable.Match(new CueRule[] { null }, "caught").Count);
        }

        [Test]
        public void Match_PlainTriggerHasNoWildcardLeak()
        {
            var rules = new[] { Rule("puzzle_solved:*") };
            Assert.AreEqual(0, AudioCueTable.Match(rules, "caught").Count);
            Assert.AreEqual(0, AudioCueTable.Match(rules, "puzzle_failed:x").Count);
        }

        // ---- ids ----------------------------------------------------------------
        [Test]
        public void ResolveId_PlainFamilyAndEdges()
        {
            Assert.AreEqual("SFX_A", AudioCueTable.ResolveId(Rule("t", id: "SFX_A"), 0.9f));
            CueRule fam = Rule("t", id: "SFX_A", count: 3);
            Assert.AreEqual("SFX_A_0", AudioCueTable.ResolveId(fam, 0f));
            Assert.AreEqual("SFX_A_1", AudioCueTable.ResolveId(fam, 0.5f));
            Assert.AreEqual("SFX_A_2", AudioCueTable.ResolveId(fam, 0.99f));
            Assert.AreEqual("SFX_A_2", AudioCueTable.ResolveId(fam, 1f));
            Assert.AreEqual("SFX_A_2", AudioCueTable.ResolveId(fam, 5f));
            Assert.AreEqual("SFX_A_0", AudioCueTable.ResolveId(fam, -1f));
        }

        [Test]
        public void Key_IsStablePerRule()
        {
            Assert.AreEqual(AudioCueTable.Key(Rule("a", "voice", "X")), AudioCueTable.Key(Rule("a", "voice", "X")));
            Assert.AreNotEqual(AudioCueTable.Key(Rule("a", "voice", "X")), AudioCueTable.Key(Rule("a", "sfx", "X")));
        }

        // ---- gate ---------------------------------------------------------------
        [Test]
        public void Gate_FirstFireThenCooldownThenAgain()
        {
            var gate = new CueGate();
            CueRule r = Rule("caught", cooldown: 30f);
            Assert.IsTrue(gate.TryFire(r, 100f, 0f));
            Assert.IsFalse(gate.TryFire(r, 110f, 0f));
            Assert.IsFalse(gate.TryFire(r, 129.9f, 0f));
            Assert.IsTrue(gate.TryFire(r, 130f, 0f));
        }

        [Test]
        public void Gate_FailedRollDoesNotStartTheCooldown()
        {
            var gate = new CueGate();
            CueRule r = Rule("caught", cooldown: 30f, chance: 0.5f);
            Assert.IsFalse(gate.TryFire(r, 10f, 0.9f));
            Assert.IsTrue(gate.TryFire(r, 11f, 0.1f));
        }

        [Test]
        public void Gate_ZeroChanceNeverFires_FullChanceAlwaysDoes()
        {
            var gate = new CueGate();
            Assert.IsFalse(gate.TryFire(Rule("a", chance: 0f, cooldown: 0f), 1f, 0f));
            Assert.IsTrue(gate.TryFire(Rule("b", chance: 1f, cooldown: 0f), 1f, 0.9999f));
        }

        [Test]
        public void Gate_RulesAreIndependent_AndResetClears()
        {
            var gate = new CueGate();
            CueRule a = Rule("a", cooldown: 60f), b = Rule("b", cooldown: 60f);
            Assert.IsTrue(gate.TryFire(a, 0f, 0f));
            Assert.IsTrue(gate.TryFire(b, 1f, 0f));
            Assert.IsFalse(gate.TryFire(a, 2f, 0f));
            gate.Reset();
            Assert.IsTrue(gate.TryFire(a, 3f, 0f));
            Assert.IsFalse(gate.TryFire(null, 3f, 0f));
        }

        // ---- menace hysteresis ----------------------------------------------------
        [Test]
        public void Menace_FiresHighOnceThenCalmOnceWithHysteresis()
        {
            var t = new MenaceCueTracker();
            Assert.IsNull(t.Update(0.2f));
            Assert.IsNull(t.Update(0.69f));
            Assert.AreEqual("menace_high", t.Update(0.7f));
            Assert.IsTrue(t.IsHigh);
            Assert.IsNull(t.Update(0.95f));
            Assert.IsNull(t.Update(0.5f));   // between the marks: stays high, no flap
            Assert.IsNull(t.Update(0.69f));
            Assert.AreEqual("menace_calm", t.Update(0.4f));
            Assert.IsFalse(t.IsHigh);
            Assert.IsNull(t.Update(0.1f));
        }

        [Test]
        public void Menace_CalmNeverFiresWithoutHighFirst_AndNaNIsIgnored()
        {
            var t = new MenaceCueTracker();
            Assert.IsNull(t.Update(0f));
            Assert.IsNull(t.Update(float.NaN));
            Assert.IsFalse(t.IsHigh);
        }

        [Test]
        public void Menace_ResetAllowsANewHigh()
        {
            var t = new MenaceCueTracker();
            Assert.AreEqual("menace_high", t.Update(1f));
            t.Reset();
            Assert.AreEqual("menace_high", t.Update(1f));
        }

        [Test]
        public void Menace_MarksAreOrdered()
        {
            Assert.Less(MenaceCueTracker.LowMark, MenaceCueTracker.HighMark);
            Assert.Greater(MenaceCueTracker.LowMark, 0f);
            Assert.Less(MenaceCueTracker.HighMark, 1f);
        }
    }
}
