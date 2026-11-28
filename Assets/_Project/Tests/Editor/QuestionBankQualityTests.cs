using System.Collections.Generic;
using System.Linq;
using LightShadow.UI;
using NUnit.Framework;
using UnityEditor;

namespace LightShadow.Tests.Editor
{
    // Bank-level quality over the shipped Q_*.asset files: no repeated
    // question text, every subject has questions for each act (the quiz ramps
    // Act I recall -> Act II apply -> Act III mixed), the correct answer is not
    // always in the same slot, and the explanation is not blank.
    public class QuestionBankQualityTests
    {
        static List<QuestionData> Load()
        {
            var list = new List<QuestionData>();
            foreach (string guid in AssetDatabase.FindAssets("t:QuestionData", new[] { "Assets/_Project/Data/Questions" }))
            {
                QuestionData q = AssetDatabase.LoadAssetAtPath<QuestionData>(AssetDatabase.GUIDToAssetPath(guid));
                if (q != null) list.Add(q);
            }
            return list;
        }

        [Test]
        public void BankIsNotEmpty()
        {
            Assert.Greater(Load().Count, 60);
        }

        [Test]
        public void NoQuestionTextIsRepeated()
        {
            var seen = new Dictionary<string, string>();
            foreach (QuestionData q in Load())
            {
                string key = (q.question ?? "").Trim().ToLowerInvariant();
                if (seen.TryGetValue(key, out string other))
                    Assert.Fail(q.name + " repeats the question text of " + other);
                seen[key] = q.name;
            }
        }

        [Test]
        public void NoArabicQuestionTextIsRepeated()
        {
            var seen = new Dictionary<string, string>();
            foreach (QuestionData q in Load())
            {
                if (string.IsNullOrWhiteSpace(q.questionAr)) continue;
                string key = q.questionAr.Trim();
                if (seen.TryGetValue(key, out string other))
                    Assert.Fail(q.name + " repeats the Arabic question text of " + other);
                seen[key] = q.name;
            }
        }

        [Test]
        public void EverySubjectHasQuestionsForEveryAct()
        {
            List<QuestionData> all = Load();
            foreach (QuestionCategory category in System.Enum.GetValues(typeof(QuestionCategory)))
            {
                foreach (QuestionDifficulty difficulty in System.Enum.GetValues(typeof(QuestionDifficulty)))
                {
                    int count = all.Count(q => q.category == category && q.difficulty == difficulty);
                    Assert.GreaterOrEqual(count, 1, category + " has no " + difficulty + " question");
                }
            }
        }

        [Test]
        public void CorrectAnswerSlotIsSpreadAcrossTheBank()
        {
            List<QuestionData> all = Load();
            int[] slots = new int[4];
            foreach (QuestionData q in all) slots[q.correctIndex]++;
            for (int i = 0; i < 4; i++)
                Assert.Greater(slots[i], 0, "no question has its correct answer in slot " + i);
            // No slot may hold more than 60% of the bank, or players learn to guess it.
            Assert.LessOrEqual(slots.Max(), all.Count * 0.6f, "correct slots: " + string.Join("/", slots));
        }

        [Test]
        public void EveryQuestionHasAnExplanation()
        {
            foreach (QuestionData q in Load())
                Assert.IsFalse(string.IsNullOrWhiteSpace(q.explanation), q.name + " has no explanation");
        }

        [Test]
        public void ArabicOptionsAreDistinctWithinEachQuestion()
        {
            foreach (QuestionData q in Load())
            {
                if (!q.HasArabic) continue;
                Assert.AreEqual(4, q.optionsAr.Select(o => o.Trim()).Distinct().Count(), q.name + " has duplicate Arabic options");
            }
        }
    }
}
