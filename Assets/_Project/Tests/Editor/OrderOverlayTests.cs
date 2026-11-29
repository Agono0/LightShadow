using System.Reflection;
using LightShadow.Contrib.Abdelraouf.Overlay;
using LightShadow.Core;
using LightShadow.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace LightShadow.Tests.Editor
{
    // GAP COVERED: OrderUIController runs the first-aid puzzle (the medkit) and
    // only its static seams were reachable from tests. These tests build a bare
    // board (Text + Button components, no Canvas) and tap the real buttons.
    //
    // UNVERIFIED LIMITS: number-key entry is legacy Input and the success beat is
    // a coroutine; EditMode runs neither, so the solved callback is not covered
    // (the busy state it sets up is). Not run in an editor by the author; CI
    // test-editmode is the first run.
    public class OrderOverlayTests
    {
        // Same shape as FirstAidOrderPuzzle's defaults: the board shows steps
        // 2,0,4,1,3, so the correct taps are buttons 1,3,0,4,2 in that order.
        static readonly string[] StepsEn = { "Wash", "Press", "Clean", "Dress", "Raise" };
        static readonly string[] StepsAr = { "اغسل", "اضغط", "نظف", "ضمد", "ارفع" };
        static readonly int[] Order = { 2, 0, 4, 1, 3 };
        static readonly int[] CorrectTaps = { 1, 3, 0, 4, 2 };

        GameObject host;
        OrderUIController ui;
        GameLanguage originalLanguage;

        [SetUp]
        public void SetUp()
        {
            originalLanguage = Localization.Current;
            Localization.SetLanguage(GameLanguage.English);
            OverlayStack.ResetAll(false);

            host = new GameObject("OrderOverlayTests", typeof(OrderUIController));
            ui = host.GetComponent<OrderUIController>();
            ui.panel = Child("Panel");
            ui.titleText = MakeText("Title");
            ui.progressText = MakeText("Progress");
            ui.feedbackText = MakeText("Feedback");
            ui.hintText = MakeText("Hint");
            ui.hintButton = MakeButton("HintButton");
            ui.closeButton = MakeButton("Close");
            for (int i = 0; i < 5; i++)
            {
                ui.stepButtons[i] = MakeButton("Step" + i);
                ui.stepLabels[i] = MakeText("Label" + i);
            }
            typeof(OrderUIController)
                .GetMethod("Awake", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Invoke(ui, null);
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
            ui.Show("First aid", "الإسعاف", StepsEn, StepsAr, Order, hint, solved, wrong);
        }

        void Tap(int button) { ui.stepButtons[button].onClick.Invoke(); }

        [Test]
        public void Show_RefusesBadBoards()
        {
            ui.Show("t", "t", StepsEn, StepsAr, new[] { 0, 1, 2, 3 }, null, null, null);       // length mismatch
            Assert.IsFalse(ui.IsOpen);
            ui.Show("t", "t", StepsEn, StepsAr, new[] { 0, 1, 2, 3, 3 }, null, null, null);    // duplicate
            Assert.IsFalse(ui.IsOpen);
            ui.Show("t", "t", StepsEn, StepsAr, new[] { 0, 1, 2, 3, 9 }, null, null, null);    // out of range
            Assert.IsFalse(ui.IsOpen);
            ui.Show("t", "t", null, StepsAr, Order, null, null, null);
            Assert.IsFalse(ui.IsOpen);
            ui.Show("t", "t", new string[0], new string[0], new int[0], null, null, null);
            Assert.IsFalse(ui.IsOpen);
            Assert.IsFalse(OverlayStack.Holds("OrderUI"));
        }

        [Test]
        public void Show_OpensBoard_LabelsFollowDisplayOrder()
        {
            Open();
            Assert.IsTrue(ui.IsOpen);
            Assert.IsTrue(OverlayStack.Holds("OrderUI"));
            Assert.AreEqual("First aid", ui.titleText.text);
            Assert.AreEqual("Step 1 of 5", ui.progressText.text);
            for (int i = 0; i < 5; i++)
                Assert.AreEqual((i + 1) + ". " + StepsEn[Order[i]], ui.stepLabels[i].text, "label " + i);
            foreach (Button b in ui.stepButtons) Assert.IsTrue(b.interactable);
        }

        [Test]
        public void CorrectTap_LocksButton_NumbersLabel_AdvancesProgress()
        {
            int wrong = 0;
            Open(null, null, () => wrong++);
            Tap(CorrectTaps[0]);
            Assert.IsFalse(ui.stepButtons[CorrectTaps[0]].interactable);
            StringAssert.Contains("[1]", ui.stepLabels[CorrectTaps[0]].text);
            Assert.AreEqual("Step 2 of 5", ui.progressText.text);
            Assert.AreEqual("Step 1 done.", ui.feedbackText.text);
            Assert.AreEqual(0, wrong);
        }

        [Test]
        public void WrongTap_ResetsTheWholeBoard_AndCallsWrongOnce()
        {
            int wrong = 0;
            Open(null, null, () => wrong++);
            Tap(CorrectTaps[0]);
            Tap(CorrectTaps[1]);
            Tap(CorrectTaps[3]); // skips a step
            Assert.AreEqual(1, wrong);
            foreach (Button b in ui.stepButtons) Assert.IsTrue(b.interactable, "a wrong tap unlocks everything");
            Assert.AreEqual("Step 1 of 5", ui.progressText.text);
            StringAssert.DoesNotContain("[", ui.stepLabels[CorrectTaps[0]].text);
            Assert.IsTrue(ui.IsOpen);
        }

        [Test]
        public void TappingAnAlreadyLockedStep_IsIgnored_NotAMistake()
        {
            int wrong = 0;
            Open(null, null, () => wrong++);
            Tap(CorrectTaps[0]);
            Tap(CorrectTaps[0]);
            Assert.AreEqual(0, wrong);
            Assert.AreEqual("Step 2 of 5", ui.progressText.text);
        }

        [Test]
        public void FullCorrectSequence_EntersBusyBeat_FreezesBoardAndClose()
        {
            int wrong = 0;
            Open(null, null, () => wrong++);
            foreach (int b in CorrectTaps) Tap(b);
            Assert.AreEqual(0, wrong);
            StringAssert.Contains("Every step in place", ui.feedbackText.text);
            Assert.IsFalse(ui.closeButton.interactable, "closing mid-success would drop the reward");
            ui.closeButton.onClick.Invoke();
            Assert.IsTrue(ui.IsOpen, "a busy board refuses an unsolved dismiss");
            foreach (Button b in ui.stepButtons) Assert.IsFalse(b.interactable);
        }

        [Test]
        public void WrongFirstTap_OnEveryButtonButTheFirstStep_IsWrong()
        {
            for (int button = 0; button < 5; button++)
            {
                if (button == CorrectTaps[0]) continue;
                int wrong = 0;
                Open(null, null, () => wrong++);
                Tap(button);
                Assert.AreEqual(1, wrong, "button " + button + " is not step 1");
            }
        }

        [Test]
        public void CloseButton_Closes_ReleasesLock_NeverReportsSolved()
        {
            int solved = 0;
            Open(null, () => solved++);
            ui.closeButton.onClick.Invoke();
            Assert.IsFalse(ui.IsOpen);
            Assert.IsFalse(OverlayStack.Holds("OrderUI"));
            Assert.AreEqual(0, solved);
        }

        [Test]
        public void Hint_ShowsProviderText_NullProviderIsQuiet()
        {
            Open(() => "Start with clean hands");
            ui.hintButton.onClick.Invoke();
            Assert.AreEqual("Start with clean hands", ui.hintText.text);
            Open(null);
            Assert.DoesNotThrow(() => ui.hintButton.onClick.Invoke());
        }

        [Test]
        public void ReopeningStartsFromStepOne_WithAllButtonsLive()
        {
            Open();
            Tap(CorrectTaps[0]);
            Open();
            Assert.AreEqual("Step 1 of 5", ui.progressText.text);
            Assert.AreEqual("Tap the steps in the right order.", ui.feedbackText.text);
            foreach (Button b in ui.stepButtons)
                Assert.IsTrue(b.interactable, "a reopened board must not keep last run's locked steps");
            StringAssert.DoesNotContain("[", ui.stepLabels[CorrectTaps[0]].text);
        }

        [Test]
        public void LanguageSwitchWhileOpen_RelabelsTitleAndBoard()
        {
            Open();
            Localization.SetLanguage(GameLanguage.Arabic);
            Assert.AreEqual(Localization.Present("الإسعاف"), ui.titleText.text);
            Assert.AreEqual(Localization.Present(StepsAr[Order[0]]), ui.stepLabels[0].text);
            Assert.AreEqual(Localization.Present("خطوة 1 من 5"), ui.progressText.text);
        }

        [Test]
        public void StaticSeams_ValidDisplayOrderAndDiscardPolicy()
        {
            Assert.IsTrue(OrderUIController.ValidDisplayOrder(new[] { 2, 0, 1 }, 3));
            Assert.IsFalse(OrderUIController.ValidDisplayOrder(new[] { 0, 0, 1 }, 3));
            Assert.IsFalse(OrderUIController.ValidDisplayOrder(new[] { 0, 1 }, 3));
            Assert.IsFalse(OrderUIController.ValidDisplayOrder(new[] { 0, 1, 3 }, 3));
            Assert.IsFalse(OrderUIController.ValidDisplayOrder(new[] { -1, 0, 1 }, 3));
            Assert.IsFalse(OrderUIController.ValidDisplayOrder(null, 3));
            Assert.IsTrue(OrderUIController.CanDiscard(false));
            Assert.IsFalse(OrderUIController.CanDiscard(true));
        }

        [Test]
        public void Destroy_WhileOpen_ReleasesTheLock_AndClearsInstance()
        {
            Open();
            UnityMessages.Call(ui, "OnDestroy"); // EditMode does not run OnDestroy for script-added components
            Object.DestroyImmediate(host);
            host = null;
            Assert.IsFalse(OverlayStack.Holds("OrderUI"));
            Assert.IsNull(OrderUIController.Instance);
        }
    }
}
