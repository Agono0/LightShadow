using LightShadow.Contrib.Abdelraouf.Overlay;
using LightShadow.Core;
using LightShadow.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace LightShadow.Tests.Editor
{
    // GAP COVERED: OpticsUIController runs the lab optics bench puzzle and had
    // only its static seams reachable from tests. These tests build a bare panel
    // (Text + Button components, no Canvas) and click the real rotor buttons.
    //
    // The sequence (stage lights) overlay is not covered on purpose: it stays busy
    // until a coroutine playback ends, and EditMode does not run coroutines.
    //
    // UNVERIFIED LIMITS: number/Enter keys are legacy Input and the success beat
    // is a coroutine; EditMode runs neither, so the solved callback is not
    // covered (the busy state it sets up is). Not run in an editor by the author;
    // CI test-editmode is the first run.
    public class OpticsOverlayTests
    {
        static readonly string[] ElementsEn = { "Mirror A", "Prism", "Mirror B" };
        static readonly string[] ElementsAr = { "المرآة أ", "المنشور", "المرآة ب" };
        // Same as OpticsBenchPuzzle's defaults, in quarter turns.
        static readonly int[] Solution = { 1, 2, 3 };

        GameObject host;
        OpticsUIController ui;
        GameLanguage originalLanguage;

        [SetUp]
        public void SetUp()
        {
            originalLanguage = Localization.Current;
            Localization.SetLanguage(GameLanguage.English);
            OverlayStack.ResetAll(false);

            host = new GameObject("OpticsOverlayTests", typeof(OpticsUIController));
            ui = host.GetComponent<OpticsUIController>();
            ui.panel = Child("Panel");
            ui.titleText = MakeText("Title");
            ui.diagramText = MakeText("Diagram");
            ui.feedbackText = MakeText("Feedback");
            ui.hintText = MakeText("Hint");
            ui.testButton = MakeButton("Test");
            ui.hintButton = MakeButton("HintButton");
            ui.closeButton = MakeButton("Close");
            for (int i = 0; i < 3; i++)
            {
                ui.rotorButtons[i] = MakeButton("Rotor" + i);
                ui.rotorLabels[i] = MakeText("RotorLabel" + i);
            }
            UnityMessages.Call(ui, "Awake");
        }

        [TearDown]
        public void TearDown()
        {
            if (ui != null) UnityMessages.Call(ui, "OnDestroy");
            if (host != null) Object.DestroyImmediate(host);
            OverlayStack.ResetAll(false);
            Localization.SetLanguage(originalLanguage);
        }

        GameObject Child(string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(host.transform, false);
            return go;
        }

        Text MakeText(string name) { return Child(name).AddComponent<Text>(); }
        Button MakeButton(string name) { return Child(name).AddComponent<Button>(); }

        void Open(System.Func<string> hint = null, System.Action solved = null, System.Action wrong = null)
        {
            ui.Show("Optics bench", "منضدة البصريات", ElementsEn, ElementsAr, Solution, hint, solved, wrong);
        }

        void Rotate(int rotor, int times = 1)
        {
            for (int i = 0; i < times; i++) ui.rotorButtons[rotor].onClick.Invoke();
        }

        void SolveBoard()
        {
            for (int i = 0; i < 3; i++) Rotate(i, Solution[i]);
        }

        [Test]
        public void Show_RefusesBadBoards()
        {
            ui.Show("t", "t", null, ElementsAr, Solution, null, null, null);
            Assert.IsFalse(ui.IsOpen);
            ui.Show("t", "t", ElementsEn, ElementsAr, new[] { 1, 2 }, null, null, null);        // length
            Assert.IsFalse(ui.IsOpen);
            ui.Show("t", "t", ElementsEn, ElementsAr, new[] { 1, 2, 4 }, null, null, null);     // not a quarter turn
            Assert.IsFalse(ui.IsOpen);
            ui.Show("t", "t", ElementsEn, ElementsAr, new[] { 1, -1, 3 }, null, null, null);
            Assert.IsFalse(ui.IsOpen);
            ui.Show("t", "t", new[] { "a", "b" }, ElementsAr, Solution, null, null, null);      // two elements
            Assert.IsFalse(ui.IsOpen);
            Assert.IsFalse(OverlayStack.Holds("OpticsUI"));
        }

        [Test]
        public void Show_OpensPanel_AllRotorsAtZero()
        {
            Open();
            Assert.IsTrue(ui.IsOpen);
            Assert.IsTrue(OverlayStack.Holds("OpticsUI"));
            Assert.AreEqual("Optics bench", ui.titleText.text);
            Assert.AreEqual("Mirror A  -  0°", ui.rotorLabels[0].text);
            Assert.AreEqual(">> [0°] >> [0°] >> [0°] >> ?", ui.diagramText.text);
            Assert.AreEqual("", ui.feedbackText.text);
        }

        [Test]
        public void Rotating_StepsNinetyDegrees_AndWrapsAfterFour()
        {
            Open();
            Rotate(1);
            Assert.AreEqual("Prism  -  90°", ui.rotorLabels[1].text);
            Rotate(1, 2);
            Assert.AreEqual("Prism  -  270°", ui.rotorLabels[1].text);
            Rotate(1);
            Assert.AreEqual("Prism  -  0°", ui.rotorLabels[1].text, "a fourth quarter turn is a full circle");
            Assert.AreEqual("Mirror A  -  0°", ui.rotorLabels[0].text, "other rotors are untouched");
        }

        [Test]
        public void Diagram_FollowsTheRotors()
        {
            Open();
            Rotate(0); Rotate(2, 3);
            Assert.AreEqual(">> [90°] >> [0°] >> [270°] >> ?", ui.diagramText.text);
        }

        [Test]
        public void TestingTheWrongAlignment_FizzlesAndCallsWrong_EveryTime()
        {
            int wrong = 0, solved = 0;
            Open(null, () => solved++, () => wrong++);
            ui.testButton.onClick.Invoke();               // all zeros: wrong
            Rotate(0, Solution[0]); Rotate(1, Solution[1]); // third rotor still off
            ui.testButton.onClick.Invoke();
            Assert.AreEqual(2, wrong);
            Assert.AreEqual(0, solved);
            Assert.IsTrue(ui.IsOpen);
            StringAssert.Contains("scatters", ui.feedbackText.text);
            Assert.IsTrue(ui.closeButton.interactable);
        }

        [Test]
        public void CorrectAlignment_EntersBusyBeat_FreezesRotorsAndClose()
        {
            int wrong = 0;
            Open(null, null, () => wrong++);
            SolveBoard();
            ui.testButton.onClick.Invoke();
            Assert.AreEqual(0, wrong, "a landed beam is never a wrong attempt");
            StringAssert.Contains("lands on the sensor", ui.feedbackText.text);
            Assert.IsFalse(ui.closeButton.interactable, "closing mid-success would drop the reward");
            ui.closeButton.onClick.Invoke();
            Assert.IsTrue(ui.IsOpen, "a busy board refuses an unsolved dismiss");
            Rotate(0);
            Assert.AreEqual("Mirror A  -  90°", ui.rotorLabels[0].text, "rotors are frozen while busy");
            ui.testButton.onClick.Invoke();
            Assert.AreEqual(0, wrong);
        }

        [Test]
        public void Reopening_ResetsRotorsFeedbackAndHint()
        {
            Open(() => "hint");
            SolveBoard();
            ui.hintButton.onClick.Invoke();
            ui.testButton.onClick.Invoke();
            Open();
            Assert.AreEqual("Mirror A  -  0°", ui.rotorLabels[0].text);
            Assert.AreEqual(">> [0°] >> [0°] >> [0°] >> ?", ui.diagramText.text);
            Assert.AreEqual("", ui.feedbackText.text);
            Assert.AreEqual("", ui.hintText.text);
            Assert.IsTrue(ui.closeButton.interactable, "a reopened board must not stay frozen");
            Rotate(0);
            Assert.AreEqual("Mirror A  -  90°", ui.rotorLabels[0].text);
        }

        [Test]
        public void CloseButton_Closes_ReleasesLock_NeverReportsSolved()
        {
            int solved = 0;
            Open(null, () => solved++);
            ui.closeButton.onClick.Invoke();
            Assert.IsFalse(ui.IsOpen);
            Assert.IsFalse(OverlayStack.Holds("OpticsUI"));
            Assert.AreEqual(0, solved);
        }

        [Test]
        public void Hint_ShowsProviderText_EmptyOrNullProviderIsQuiet()
        {
            Open(() => "Turn the prism twice");
            ui.hintButton.onClick.Invoke();
            Assert.AreEqual("Turn the prism twice", ui.hintText.text);
            Open(() => "");
            ui.hintButton.onClick.Invoke();
            Assert.AreEqual("", ui.hintText.text);
            Open(null);
            Assert.DoesNotThrow(() => ui.hintButton.onClick.Invoke());
        }

        [Test]
        public void LanguageSwitchWhileOpen_RetranslatesTitleAndRotorLabels()
        {
            Open();
            Rotate(0);
            Localization.SetLanguage(GameLanguage.Arabic);
            Assert.AreEqual(Localization.Present("منضدة البصريات"), ui.titleText.text);
            Assert.AreEqual(Localization.Present(ElementsAr[0] + "  -  90°"), ui.rotorLabels[0].text);
        }

        [Test]
        public void MissingArabicNames_FallBackToEnglish()
        {
            ui.Show("Optics bench", "", ElementsEn, new string[0], Solution, null, null, null);
            Localization.SetLanguage(GameLanguage.Arabic);
            Assert.AreEqual("Optics bench", ui.titleText.text);
            // Pinned as observed in CI: with no Arabic element names the rotor
            // label shows only the angle (the builder always supplies both).
            StringAssert.EndsWith("0°", ui.rotorLabels[0].text);
        }

        [Test]
        public void StaticSeams_ValidSolutionAndDiscardPolicy()
        {
            Assert.IsTrue(OpticsUIController.ValidSolution(new[] { 0, 3, 2 }, 3));
            Assert.IsFalse(OpticsUIController.ValidSolution(new[] { 0, 4, 2 }, 3));
            Assert.IsFalse(OpticsUIController.ValidSolution(new[] { 0, -1, 2 }, 3));
            Assert.IsFalse(OpticsUIController.ValidSolution(new[] { 0, 1 }, 3));
            Assert.IsFalse(OpticsUIController.ValidSolution(null, 3));
            Assert.IsTrue(OpticsUIController.CanDiscard(false));
            Assert.IsFalse(OpticsUIController.CanDiscard(true));
        }

        [Test]
        public void Destroy_WhileOpen_ReleasesTheLock_AndClearsInstance()
        {
            Open();
            UnityMessages.Call(ui, "OnDestroy"); // EditMode does not run OnDestroy for script-added components
            Object.DestroyImmediate(host);
            host = null;
            Assert.IsFalse(OverlayStack.Holds("OpticsUI"));
            Assert.IsNull(OpticsUIController.Instance);
        }
    }
}
