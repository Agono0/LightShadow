using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using LightShadow.Core;
using LightShadow.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // GAP COVERED: PuzzleBaseTests covers the shared state machine, but nothing
    // checked the seven wing puzzles' own data or what a solve / save restore does
    // to the world. A wrong default (a mapping that is not a permutation, an Arabic
    // list one entry short, an answer that cannot be reached) would ship silently:
    // the overlay would show a puzzle nobody can finish or one that throws.
    //
    // UNVERIFIED LIMITS: the overlays (CodeLock, CardSort, Optics, ...) are not
    // opened here; they need a Canvas. These tests cover the data the puzzles hand
    // to the overlays and the world state after Solve / RestoreSolved. Not run in an
    // editor by the author; CI test-editmode is the first run.
    public class WingPuzzleContractTests
    {
        readonly List<GameObject> created = new List<GameObject>();

        [SetUp]
        public void SetUp() { Localization.SetLanguage(GameLanguage.English); }

        [TearDown]
        public void TearDown()
        {
            Localization.SetLanguage(GameLanguage.English);
            foreach (GameObject go in created) if (go != null) UnityEngine.Object.DestroyImmediate(go);
            created.Clear();
        }

        T Make<T>(string id) where T : PuzzleBase
        {
            var go = new GameObject("WingPuzzleContract_" + id);
            created.Add(go);
            var puzzle = go.AddComponent<T>();
            puzzle.puzzleId = id;
            return puzzle;
        }

        // A child under the puzzle root, as the SceneBuilder lays them out.
        Transform Child(PuzzleBase puzzle, string name, bool active = true)
        {
            var go = new GameObject(name);
            go.transform.SetParent(puzzle.transform, false);
            go.SetActive(active);
            return go.transform;
        }

        static void CallSolve(PuzzleBase puzzle)
        {
            MethodInfo solve = typeof(PuzzleBase).GetMethod("Solve", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(solve);
            solve.Invoke(puzzle, null);
        }

        static void AssertPermutation(int[] values, int count, string what)
        {
            Assert.AreEqual(count, values.Length, what + " length");
            CollectionAssert.AreEquivalent(Enumerable.Range(0, count).ToArray(), values, what + " must be a permutation of 0.." + (count - 1));
        }

        static void AssertSameLength(Array english, Array arabic, string what)
        {
            Assert.Greater(english.Length, 0, what + " english empty");
            Assert.AreEqual(english.Length, arabic.Length, what + ": Arabic list must match English length");
            foreach (string s in arabic) Assert.IsFalse(string.IsNullOrWhiteSpace(s), what + ": blank Arabic entry");
        }

        // ---------------------------------------------------------------- data

        [Test]
        public void ChalkboardCipher_CodeCompletesEachChalkSum()
        {
            var p = Make<ChalkboardCipherPuzzle>("cipher");
            StringAssert.IsMatch("^[0-9]{4}$", p.code);
            string[] lines = p.sequenceEn.Split('\n');
            Assert.AreEqual(4, lines.Length, "one chalk line per code digit");
            var sum = new Regex(@"^\s*(\d+)\s*[×x*]\s*(\d+)\s*=\s*(\S+)\s*$");
            for (int i = 0; i < lines.Length; i++)
            {
                Match m = sum.Match(lines[i]);
                Assert.IsTrue(m.Success, "unparseable chalk line: " + lines[i]);
                string product = (int.Parse(m.Groups[1].Value) * int.Parse(m.Groups[2].Value)).ToString();
                string shown = m.Groups[3].Value;
                Assert.AreEqual(1, shown.Count(c => c == '_'), "exactly one rubbed-away digit in: " + lines[i]);
                Assert.AreEqual(product, shown.Replace('_', p.code[i]), "digit " + i + " does not complete: " + lines[i]);
            }
        }

        [Test]
        public void ChalkboardCipher_ArabicSumsMatchEnglishSums()
        {
            var p = Make<ChalkboardCipherPuzzle>("cipher_ar");
            Assert.AreEqual(p.sequenceEn, p.sequenceAr, "sums stay in western numerals in both languages");
        }

        [Test]
        public void MapLocker_CodeIsFourDigits_NoteHasBothLanguages()
        {
            var p = Make<MapLockerPuzzle>("locker");
            StringAssert.IsMatch("^[0-9]{4}$", p.code);
            Assert.IsFalse(string.IsNullOrWhiteSpace(p.noteEn));
            Assert.IsFalse(string.IsNullOrWhiteSpace(p.noteAr));
        }

        [Test]
        public void CatalogueSort_CluesDrawersAndAnswersLineUp()
        {
            var p = Make<CatalogueSortPuzzle>("catalogue");
            AssertSameLength(p.cluesEn, p.cluesAr, "clues");
            AssertSameLength(p.drawersEn, p.drawersAr, "drawers");
            Assert.AreEqual(p.cluesEn.Length, p.correctDrawers.Length, "one answer per clue");
            foreach (int d in p.correctDrawers)
                Assert.That(d, Is.InRange(0, p.drawersEn.Length - 1), "answer points at a missing drawer");
            Assert.Greater(p.correctDrawers.Distinct().Count(), 1, "all clues in one drawer would be a free solve");
        }

        [Test]
        public void FirstAidOrder_DisplayOrderIsPermutation_StepsMatch()
        {
            var p = Make<FirstAidOrderPuzzle>("firstaid");
            AssertSameLength(p.stepsEn, p.stepsAr, "steps");
            AssertPermutation(p.displayOrder, p.stepsEn.Length, "displayOrder");
            CollectionAssert.AreNotEqual(Enumerable.Range(0, p.stepsEn.Length).ToArray(), p.displayOrder,
                "the board must show the steps scrambled");
        }

        [Test]
        public void GateCircuit_MappingIsPermutation_LabelsMatch()
        {
            var p = Make<GateCircuitPuzzle>("circuit");
            AssertSameLength(p.feedsEn, p.feedsAr, "feeds");
            AssertSameLength(p.terminalsEn, p.terminalsAr, "terminals");
            Assert.AreEqual(p.feedsEn.Length, p.terminalsEn.Length, "one terminal per feed");
            AssertPermutation(p.mapping, p.feedsEn.Length, "mapping");
            CollectionAssert.AreNotEqual(Enumerable.Range(0, p.mapping.Length).ToArray(), p.mapping,
                "identity wiring would be solved on sight");
        }

        [Test]
        public void OpticsBench_SolutionIsQuarterTurnsPerElement()
        {
            var p = Make<OpticsBenchPuzzle>("optics");
            AssertSameLength(p.elementsEn, p.elementsAr, "elements");
            Assert.AreEqual(p.elementsEn.Length, p.solution.Length, "one orientation per element");
            foreach (int turns in p.solution) Assert.That(turns, Is.InRange(0, 3));
            Assert.IsTrue(p.solution.Any(t => t != 0), "all-zero would be solved before the first click");
        }

        [Test]
        public void StageLights_SequenceUsesRealSwitches_AndIsNotTrivial()
        {
            var p = Make<StageLightsPuzzle>("stage");
            AssertSameLength(p.colorsEn, p.colorsAr, "colors");
            Assert.GreaterOrEqual(p.sequence.Length, 4, "too short to be a puzzle");
            foreach (int s in p.sequence) Assert.That(s, Is.InRange(0, p.colorsEn.Length - 1));
            Assert.Greater(p.sequence.Distinct().Count(), 1, "one repeated switch is not a pattern");
        }

        [Test]
        public void EveryWingPuzzle_HasHintsInBothLanguages_OrNoneAtAll()
        {
            // Hints are filled by the SceneBuilder; the component defaults are empty.
            // What must hold is that a pool filled in one language is filled in both,
            // otherwise Arabic silently falls back to English mid-run.
            foreach (var p in new PuzzleBase[]
            {
                Make<ChalkboardCipherPuzzle>("h1"), Make<MapLockerPuzzle>("h2"), Make<CatalogueSortPuzzle>("h3"),
                Make<FirstAidOrderPuzzle>("h4"), Make<GateCircuitPuzzle>("h5"), Make<OpticsBenchPuzzle>("h6"),
                Make<StageLightsPuzzle>("h7"),
            })
            {
                bool en = p.hintsEn != null && p.hintsEn.Length > 0;
                bool ar = p.hintsAr != null && p.hintsAr.Length > 0;
                Assert.AreEqual(en, ar, p.GetType().Name + ": hints exist in only one language");
            }
        }

        // ------------------------------------------------------- world on solve

        [Test]
        public void ChalkboardCipher_SolveSlidesDrawerAndRewardTogether()
        {
            var p = Make<ChalkboardCipherPuzzle>("cipher_world");
            p.drawer = Child(p, "Drawer");
            p.rewardRoot = Child(p, "Reward", false).gameObject;
            var offset = new Vector3(0f, 0f, -0.34f);
            CallSolve(p);
            Assert.AreEqual(offset, p.drawer.localPosition);
            Assert.AreEqual(offset, p.rewardRoot.transform.localPosition);
            Assert.IsTrue(p.rewardRoot.activeSelf);
        }

        [Test]
        public void CatalogueSort_SolveSlidesTrayAndReward()
        {
            var p = Make<CatalogueSortPuzzle>("cat_world");
            p.tray = Child(p, "Tray");
            p.rewardRoot = Child(p, "Reward", false).gameObject;
            CallSolve(p);
            Assert.AreEqual(p.trayOpenOffset, p.tray.localPosition);
            Assert.AreEqual(p.trayOpenOffset, p.rewardRoot.transform.localPosition);
            Assert.IsTrue(p.rewardRoot.activeSelf);
        }

        [Test]
        public void FirstAidOrder_SolveSlidesDrawerAndReward()
        {
            var p = Make<FirstAidOrderPuzzle>("aid_world");
            p.drawer = Child(p, "Drawer");
            p.rewardRoot = Child(p, "Reward", false).gameObject;
            CallSolve(p);
            Assert.AreEqual(p.drawerOpenOffset, p.drawer.localPosition);
            Assert.AreEqual(p.drawerOpenOffset, p.rewardRoot.transform.localPosition);
            Assert.IsTrue(p.rewardRoot.activeSelf);
        }

        [Test]
        public void OpticsBench_SolveSlidesDrawerAndReward()
        {
            var p = Make<OpticsBenchPuzzle>("optics_world");
            p.drawer = Child(p, "Drawer");
            p.rewardRoot = Child(p, "Reward", false).gameObject;
            CallSolve(p);
            Assert.AreEqual(p.drawerOpenOffset, p.drawer.localPosition);
            Assert.AreEqual(p.drawerOpenOffset, p.rewardRoot.transform.localPosition);
            Assert.IsTrue(p.rewardRoot.activeSelf);
        }

        [Test]
        public void MapLocker_SolveSlidesDoorAndRevealsKeyInPlace()
        {
            var p = Make<MapLockerPuzzle>("locker_world");
            p.door = Child(p, "Door");
            p.rewardRoot = Child(p, "MasterKey", false).gameObject;
            CallSolve(p);
            Assert.AreEqual(p.doorOpenOffset, p.door.localPosition);
            Assert.AreEqual(Vector3.zero, p.rewardRoot.transform.localPosition, "the key sits inside the locker, it does not slide");
            Assert.IsTrue(p.rewardRoot.activeSelf);
        }

        [Test]
        public void StageLights_SolveSlidesHatchAndRevealsBatteryInPlace()
        {
            var p = Make<StageLightsPuzzle>("stage_world");
            p.hatch = Child(p, "Hatch");
            p.rewardRoot = Child(p, "Battery", false).gameObject;
            CallSolve(p);
            Assert.AreEqual(p.hatchOpenOffset, p.hatch.localPosition);
            Assert.AreEqual(Vector3.zero, p.rewardRoot.transform.localPosition);
            Assert.IsTrue(p.rewardRoot.activeSelf);
        }

        [Test]
        public void Solve_RaisesPuzzleSolvedOnce_ForEachPuzzleId()
        {
            var ids = new List<string>();
            void On(string id) { ids.Add(id); }
            GameEvents.PuzzleSolved += On;
            try
            {
                CallSolve(Make<StageLightsPuzzle>("evt_stage"));
                CallSolve(Make<OpticsBenchPuzzle>("evt_optics"));
                CallSolve(Make<OpticsBenchPuzzle>("evt_optics2"));
                var again = Make<MapLockerPuzzle>("evt_locker");
                CallSolve(again);
                CallSolve(again);
            }
            finally { GameEvents.PuzzleSolved -= On; }
            CollectionAssert.AreEqual(new[] { "evt_stage", "evt_optics", "evt_optics2", "evt_locker" }, ids);
        }

        // --------------------------------------------------------- save restore

        [Test]
        public void RestoreSolved_OpensWorld_WithoutEvents_ForEveryDrawerPuzzle()
        {
            int events = 0;
            void On(string id) { events++; }
            GameEvents.PuzzleSolved += On;
            try
            {
                var cipher = Make<ChalkboardCipherPuzzle>("r_cipher");
                cipher.drawer = Child(cipher, "Drawer");
                cipher.rewardRoot = Child(cipher, "Reward", false).gameObject;
                cipher.RestoreSolved();
                Assert.AreEqual(new Vector3(0f, 0f, -0.34f), cipher.drawer.localPosition);
                Assert.IsTrue(cipher.rewardRoot.activeSelf);

                var tray = Make<CatalogueSortPuzzle>("r_cat");
                tray.tray = Child(tray, "Tray");
                tray.rewardRoot = Child(tray, "Reward", false).gameObject;
                tray.RestoreSolved();
                Assert.AreEqual(tray.trayOpenOffset, tray.tray.localPosition);
                Assert.IsTrue(tray.rewardRoot.activeSelf);

                var aid = Make<FirstAidOrderPuzzle>("r_aid");
                aid.drawer = Child(aid, "Drawer");
                aid.rewardRoot = Child(aid, "Reward", false).gameObject;
                aid.RestoreSolved();
                Assert.AreEqual(aid.drawerOpenOffset, aid.drawer.localPosition);

                var optics = Make<OpticsBenchPuzzle>("r_optics");
                optics.drawer = Child(optics, "Drawer");
                optics.rewardRoot = Child(optics, "Reward", false).gameObject;
                optics.RestoreSolved();
                Assert.AreEqual(optics.drawerOpenOffset, optics.drawer.localPosition);

                var locker = Make<MapLockerPuzzle>("r_locker");
                locker.door = Child(locker, "Door");
                locker.rewardRoot = Child(locker, "Key", false).gameObject;
                locker.RestoreSolved();
                Assert.AreEqual(locker.doorOpenOffset, locker.door.localPosition);
                Assert.IsTrue(locker.rewardRoot.activeSelf);

                var stage = Make<StageLightsPuzzle>("r_stage");
                stage.hatch = Child(stage, "Hatch");
                stage.rewardRoot = Child(stage, "Battery", false).gameObject;
                stage.RestoreSolved();
                Assert.AreEqual(stage.hatchOpenOffset, stage.hatch.localPosition);
                Assert.IsTrue(stage.rewardRoot.activeSelf);
            }
            finally { GameEvents.PuzzleSolved -= On; }
            Assert.AreEqual(0, events, "restoring a save must not re-raise PuzzleSolved");
        }

        [Test]
        public void RestoreSolved_IsIdempotent_DoesNotSlideTwice()
        {
            var p = Make<FirstAidOrderPuzzle>("twice");
            p.drawer = Child(p, "Drawer");
            p.RestoreSolved();
            p.RestoreSolved();
            Assert.AreEqual(p.drawerOpenOffset, p.drawer.localPosition);
        }

        [Test]
        public void SolvedPuzzle_StopsPrompting_AndIgnoresLockCalls()
        {
            var p = Make<OpticsBenchPuzzle>("done");
            CallSolve(p);
            Assert.IsFalse(p.CanInteract);
            Assert.AreEqual("", p.Prompt);
            p.Lock();
            Assert.AreEqual(PuzzleBase.PuzzleState.Solved, p.State);
        }

        [Test]
        public void GateCircuit_SolvedFlag_FollowsState_AndRestoreIsQuiet()
        {
            var p = Make<GateCircuitPuzzle>("circuit_state");
            Assert.IsFalse(p.Solved);
            p.RestoreSolved();
            Assert.IsTrue(p.Solved);
            Assert.IsFalse(p.CanInteract);
        }
    }
}
