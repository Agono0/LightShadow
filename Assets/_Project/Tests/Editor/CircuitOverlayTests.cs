using LightShadow.Contrib.Abdelraouf.Overlay;
using LightShadow.Core;
using LightShadow.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace LightShadow.Tests.Editor
{
    // GAP COVERED: CircuitUIController runs the gate circuit puzzle, the last
    // step before the exit gate, and had only its static seams reachable from
    // tests. These tests build a bare panel (Text + Button components, no
    // Canvas) and click the real feed and terminal buttons.
    //
    // UNVERIFIED LIMITS: Q/W/E and 1-3 keys are legacy Input and the success beat
    // is a coroutine; EditMode runs neither, so the solved callback is not
    // covered (the busy state it sets up is). Not run in an editor by the
    // author; CI test-editmode is the first run.
    public class CircuitOverlayTests
    {
        static readonly string[] FeedsEn = { "Library feed", "Science feed", "Main hall feed" };
        static readonly string[] FeedsAr = { "تغذية المكتبة", "تغذية المختبر", "تغذية القاعة" };
        static readonly string[] TermsEn = { "Gate motor", "Dawn lights", "Gate crank" };
        static readonly string[] TermsAr = { "محرك البوابة", "أضواء الفجر", "ذراع البوابة" };
        // Same as GateCircuitPuzzle's defaults: feed 0 -> terminal 1, 1 -> 2, 2 -> 0.
        static readonly int[] Mapping = { 1, 2, 0 };

        GameObject host;
        CircuitUIController ui;
        GameLanguage originalLanguage;

        [SetUp]
        public void SetUp()
        {
            originalLanguage = Localization.Current;
            Localization.SetLanguage(GameLanguage.English);
            OverlayStack.ResetAll(false);

            host = new GameObject("CircuitOverlayTests", typeof(CircuitUIController));
            ui = host.GetComponent<CircuitUIController>();
            ui.panel = Child("Panel");
            ui.titleText = MakeText("Title");
            ui.progressText = MakeText("Progress");
            ui.feedbackText = MakeText("Feedback");
            ui.hintText = MakeText("Hint");
            ui.hintButton = MakeButton("HintButton");
            ui.closeButton = MakeButton("Close");
            for (int i = 0; i < 3; i++)
            {
                ui.feedButtons[i] = MakeButton("Feed" + i);
                ui.feedLabels[i] = MakeText("FeedLabel" + i);
                ui.terminalButtons[i] = MakeButton("Terminal" + i);
                ui.terminalLabels[i] = MakeText("TerminalLabel" + i);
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
            ui.Show("Breaker panel", "لوحة القواطع", FeedsEn, FeedsAr, TermsEn, TermsAr, Mapping, hint, solved, wrong);
        }

        void Feed(int i) { ui.feedButtons[i].onClick.Invoke(); }
        void Terminal(int i) { ui.terminalButtons[i].onClick.Invoke(); }

        void Pair(int feed) { Feed(feed); Terminal(Mapping[feed]); }

        [Test]
        public void Show_RefusesBadBoards()
        {
            ui.Show("t", "t", null, FeedsAr, TermsEn, TermsAr, Mapping, null, null, null);
            Assert.IsFalse(ui.IsOpen);
            ui.Show("t", "t", FeedsEn, FeedsAr, TermsEn, TermsAr, new[] { 1, 2 }, null, null, null);      // length
            Assert.IsFalse(ui.IsOpen);
            ui.Show("t", "t", FeedsEn, FeedsAr, TermsEn, TermsAr, new[] { 1, 1, 0 }, null, null, null);   // shared terminal
            Assert.IsFalse(ui.IsOpen);
            ui.Show("t", "t", FeedsEn, FeedsAr, TermsEn, TermsAr, new[] { 1, 2, 3 }, null, null, null);   // out of range
            Assert.IsFalse(ui.IsOpen);
            ui.Show("t", "t", new[] { "a", "b" }, FeedsAr, TermsEn, TermsAr, Mapping, null, null, null);   // two feeds
            Assert.IsFalse(ui.IsOpen);
            Assert.IsFalse(OverlayStack.Holds("CircuitUI"));
        }

        [Test]
        public void Show_OpensPanel_LabelsCarryKeyHints()
        {
            Open();
            Assert.IsTrue(ui.IsOpen);
            Assert.IsTrue(OverlayStack.Holds("CircuitUI"));
            Assert.AreEqual("Breaker panel", ui.titleText.text);
            Assert.AreEqual("Connections 0 of 3", ui.progressText.text);
            Assert.AreEqual("Pick a feed, then its terminal.", ui.feedbackText.text);
            Assert.AreEqual("1. Library feed", ui.feedLabels[0].text);
            Assert.AreEqual("Q. Gate motor", ui.terminalLabels[0].text);
            Assert.AreEqual("E. Gate crank", ui.terminalLabels[2].text);
        }

        [Test]
        public void TerminalBeforeFeed_AsksForAFeed_NotAMistake()
        {
            int wrong = 0;
            Open(null, null, () => wrong++);
            Terminal(0);
            Assert.AreEqual("Pick a feed first.", ui.feedbackText.text);
            Assert.AreEqual(0, wrong);
        }

        [Test]
        public void PickingAFeed_NamesIt()
        {
            Open();
            Feed(1);
            Assert.AreEqual("Science feed held. Now its terminal.", ui.feedbackText.text);
        }

        [Test]
        public void RightPair_LocksBothButtons_AndCountsConnection()
        {
            int wrong = 0;
            Open(null, null, () => wrong++);
            Pair(0);
            Assert.IsFalse(ui.feedButtons[0].interactable);
            Assert.IsFalse(ui.terminalButtons[Mapping[0]].interactable);
            Assert.AreEqual("Connections 1 of 3", ui.progressText.text);
            StringAssert.Contains("Library feed -> Dawn lights", ui.feedbackText.text);
            Assert.AreEqual(0, wrong);
            Assert.IsTrue(ui.feedButtons[1].interactable, "other feeds stay live");
        }

        [Test]
        public void WrongPair_CallsWrong_DropsTheHeldFeed_KeepsProgress()
        {
            int wrong = 0;
            Open(null, null, () => wrong++);
            Pair(0);
            Feed(1);
            Terminal(0); // feed 1 belongs on terminal 2
            Assert.AreEqual(1, wrong);
            Assert.AreEqual("Connections 1 of 3", ui.progressText.text, "a wrong pair costs no progress");
            Terminal(2); // the held feed was dropped, so this is "pick a feed first"
            Assert.AreEqual("Pick a feed first.", ui.feedbackText.text);
            Assert.AreEqual(1, wrong);
        }

        [Test]
        public void LockedFeedOrTerminal_IsIgnored()
        {
            int wrong = 0;
            Open(null, null, () => wrong++);
            Pair(0);
            Feed(0);                // locked feed: no selection
            Terminal(0);            // nothing selected, terminal 0 is not locked: asks for a feed
            Assert.AreEqual("Pick a feed first.", ui.feedbackText.text);
            Feed(1);
            Terminal(Mapping[0]);   // locked terminal: ignored, the held feed stays held
            Assert.AreEqual(0, wrong);
            Terminal(Mapping[1]);
            Assert.AreEqual("Connections 2 of 3", ui.progressText.text);
        }

        [Test]
        public void AllThreePairs_EnterBusyBeat_FreezeBoardAndClose()
        {
            int wrong = 0;
            Open(null, null, () => wrong++);
            Pair(0); Pair(1); Pair(2);
            Assert.AreEqual(0, wrong);
            Assert.AreEqual("Connections 3 of 3", ui.progressText.text);
            StringAssert.Contains("board is live", ui.feedbackText.text);
            Assert.IsFalse(ui.closeButton.interactable, "closing mid-success would drop the reward");
            ui.closeButton.onClick.Invoke();
            Assert.IsTrue(ui.IsOpen, "a busy board refuses an unsolved dismiss");
        }

        [Test]
        public void Reopening_ResetsLocksProgressAndSelection()
        {
            Open();
            Pair(0);
            Feed(1);
            Open();
            Assert.AreEqual("Connections 0 of 3", ui.progressText.text);
            Assert.IsTrue(ui.feedButtons[0].interactable);
            Assert.IsTrue(ui.terminalButtons[Mapping[0]].interactable);
            Terminal(0);
            Assert.AreEqual("Pick a feed first.", ui.feedbackText.text, "a feed held before reopening must not carry over");
        }

        [Test]
        public void CloseButton_Closes_ReleasesLock_NeverReportsSolved()
        {
            int solved = 0;
            Open(null, () => solved++);
            ui.closeButton.onClick.Invoke();
            Assert.IsFalse(ui.IsOpen);
            Assert.IsFalse(OverlayStack.Holds("CircuitUI"));
            Assert.AreEqual(0, solved);
        }

        [Test]
        public void Hint_ShowsProviderText_NullProviderIsQuiet()
        {
            Open(() => "Follow the cable colours");
            ui.hintButton.onClick.Invoke();
            Assert.AreEqual("Follow the cable colours", ui.hintText.text);
            Open(null);
            Assert.DoesNotThrow(() => ui.hintButton.onClick.Invoke());
        }

        [Test]
        public void LanguageSwitchWhileOpen_RetranslatesTitleLabelsAndProgress()
        {
            Open();
            Localization.SetLanguage(GameLanguage.Arabic);
            Assert.AreEqual(Localization.Present("لوحة القواطع"), ui.titleText.text);
            Assert.AreEqual(Localization.Present("وصلات 0 من 3"), ui.progressText.text);
            Assert.AreEqual(Localization.Present("1. " + FeedsAr[0]), ui.feedLabels[0].text);
            Assert.AreEqual(Localization.Present("Q. " + TermsAr[0]), ui.terminalLabels[0].text, "key hints stay in Arabic labels");
        }

        [Test]
        public void ArabicNamesInFeedback_FallBackToEnglishWhenMissing()
        {
            ui.Show("Breaker panel", "", FeedsEn, new string[0], TermsEn, new string[0], Mapping, null, null, null);
            Localization.SetLanguage(GameLanguage.Arabic);
            Feed(0);
            Assert.IsFalse(string.IsNullOrEmpty(ui.feedbackText.text), "a missing Arabic name must not blank the feedback");
            Assert.AreEqual(Localization.Present("Library feed بيدك. الآن طرفه."), ui.feedbackText.text);
        }

        [Test]
        public void StaticSeams_ValidMappingAndDiscardPolicy()
        {
            Assert.IsTrue(CircuitUIController.ValidMapping(new[] { 1, 2, 0 }, 3, 3));
            Assert.IsTrue(CircuitUIController.ValidMapping(new[] { 0, 1, 2 }, 3, 3));
            Assert.IsFalse(CircuitUIController.ValidMapping(new[] { 1, 1, 0 }, 3, 3));
            Assert.IsFalse(CircuitUIController.ValidMapping(new[] { 1, 2, 3 }, 3, 3));
            Assert.IsFalse(CircuitUIController.ValidMapping(new[] { 1, 2 }, 3, 3));
            Assert.IsFalse(CircuitUIController.ValidMapping(null, 3, 3));
            Assert.IsTrue(CircuitUIController.CanDiscard(false));
            Assert.IsFalse(CircuitUIController.CanDiscard(true));
        }

        [Test]
        public void Destroy_WhileOpen_ReleasesTheLock_AndClearsInstance()
        {
            Open();
            UnityMessages.Call(ui, "OnDestroy"); // EditMode does not run OnDestroy for script-added components
            Object.DestroyImmediate(host);
            host = null;
            Assert.IsFalse(OverlayStack.Holds("CircuitUI"));
            Assert.IsNull(CircuitUIController.Instance);
        }
    }
}
