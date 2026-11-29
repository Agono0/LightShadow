using LightShadow.Gameplay;
using NUnit.Framework;

namespace LightShadow.Tests.Editor
{
    public class TriggerToastTests
    {
        static ToastRule Rule(string trig, float cd = 10f, float chance = 1f)
        {
            return new ToastRule { trigger = trig, textEn = "en", textAr = "ar", cooldown = cd, chance = chance };
        }

        [Test]
        public void DefaultJson_ParsesThreeRules()
        {
            Assert.AreEqual(3, ToastRules.Parse(ToastRules.DefaultJson).Length);
        }

        [Test]
        public void Parse_BadInput_IsEmpty()
        {
            Assert.AreEqual(0, ToastRules.Parse(null).Length);
            Assert.AreEqual(0, ToastRules.Parse("{oops").Length);
        }

        [Test]
        public void Parse_DropsRulesWithoutTriggerOrText()
        {
            string json = "{\"rules\":[{\"trigger\":\"\",\"textEn\":\"a\"},{\"trigger\":\"x\"},{\"trigger\":\"y\",\"textAr\":\"b\"}]}";
            ToastRule[] r = ToastRules.Parse(json);
            Assert.AreEqual(1, r.Length);
            Assert.AreEqual("y", r[0].trigger);
        }

        [Test]
        public void Normalise_FillsDefaultsForMissingFields()
        {
            ToastRule n = ToastRules.Normalise(new ToastRule { trigger = "t", textEn = "e", seconds = 0f, chance = 0f, cooldown = -1f });
            Assert.AreEqual(3f, n.seconds);
            Assert.AreEqual(1f, n.chance);
            Assert.AreEqual(0f, n.cooldown);
        }

        [Test]
        public void Find_UsesWildcardAndFirstMatch()
        {
            ToastRule[] rules = { Rule("assist_given:*"), Rule("hide_survived") };
            Assert.AreEqual("assist_given:*", ToastRules.Find(rules, "assist_given:2").trigger);
            Assert.AreEqual("hide_survived", ToastRules.Find(rules, "hide_survived").trigger);
            Assert.IsNull(ToastRules.Find(rules, "nothing"));
            Assert.IsNull(ToastRules.Find(null, "x"));
        }

        [Test]
        public void TextFor_PicksLanguageWithFallback()
        {
            Assert.AreEqual("ar", ToastRules.TextFor(Rule("t"), true));
            Assert.AreEqual("en", ToastRules.TextFor(Rule("t"), false));
            Assert.AreEqual("en", ToastRules.TextFor(new ToastRule { trigger = "t", textEn = "en" }, true));
            Assert.AreEqual("ar", ToastRules.TextFor(new ToastRule { trigger = "t", textAr = "ar" }, false));
            Assert.AreEqual("", ToastRules.TextFor(null, false));
        }

        [Test]
        public void Gate_Cooldown_BlocksThenAllows()
        {
            var g = new ToastGate();
            ToastRule r = Rule("t", 10f);
            Assert.IsTrue(g.TryShow(r, 0f, 0f));
            Assert.IsFalse(g.TryShow(r, 5f, 0f));
            Assert.IsTrue(g.TryShow(r, 10f, 0f));
        }

        [Test]
        public void Gate_Chance_FailedRollDoesNotStartCooldown()
        {
            var g = new ToastGate();
            ToastRule r = Rule("t", 10f, 0.5f);
            Assert.IsFalse(g.TryShow(r, 0f, 0.9f));
            Assert.IsTrue(g.TryShow(r, 1f, 0.2f));
        }

        [Test]
        public void Gate_CooldownsAreIndependentPerRule()
        {
            var g = new ToastGate();
            Assert.IsTrue(g.TryShow(Rule("a"), 0f, 0f));
            Assert.IsTrue(g.TryShow(Rule("b"), 1f, 0f));
        }

        [Test]
        public void Gate_NullRule_AndClear()
        {
            var g = new ToastGate();
            Assert.IsFalse(g.TryShow(null, 0f, 0f));
            ToastRule r = Rule("t", 100f);
            g.TryShow(r, 0f, 0f);
            g.Clear();
            Assert.IsTrue(g.TryShow(r, 1f, 0f));
        }
    }
}
