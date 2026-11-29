using LightShadow.Contrib.Abdelraouf.Overlay;
using LightShadow.Core;
using LightShadow.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace LightShadow.Tests.Editor
{
    // GAP COVERED: CardSortUIController runs the library catalogue puzzle and had
    // only its static seams reachable from tests. These tests build a bare board
    // (Text + Button components, no Canvas) and click the real drawer buttons.
    //
    // UNVERIFIED LIMITS: number-key entry is legacy Input and the success beat is
    // a coroutine; EditMode runs neither, so the solved callback is not covered
    // (the busy state it sets up is). Not run in an editor by the author; CI
    // test-editmode is the first run.
    public class CardSortOverlayTests
    {
        static readonly string[] CluesEn = { "Mu'allaqa", "The Days", "History of al-Tabari", "Canon of Medicine" };
        static readonly string[] CluesAr = { "المعلقة", "الأيام", "تاريخ الطبري", "القانون في الطب" };
        static readonly string[] DrawersEn = { "Poetry", "Stories", "History", "Science" };
        static readonly string[] DrawersAr = { "الشعر", "القصص", "التاريخ", "العلوم" };
        static readonly int[] Answers = { 0, 1, 2, 3 };

        GameObject host;
        CardSortUIController ui;
        GameLanguage originalLanguage;

        [SetUp]
        public void SetUp()
        {
            originalLanguage = Localization.Current;
            Localization.SetLanguage(GameLanguage.English);
            OverlayStack.ResetAll(false);

            host = new GameObject("CardSortOverlayTests", typeof(CardSortUIController));
            ui = host.GetComponent<CardSortUIController>();
            ui.panel = Child("Panel");
            ui.titleText = MakeText("Title");
            ui.counterText = MakeText("Counter");
            ui.clueText = MakeText("Clue");
            ui.feedbackText = MakeText("Feedback");
            ui.hintText = MakeText("Hint");
            ui.hintButton = MakeButton("HintButton");
            ui.closeButton = MakeButton("Close");
            for (int i = 0; i < 4; i++)
            {
                ui.drawerButtons[i] = MakeButton("Drawer" + i);
                ui.drawerLabels[i] = MakeText("DrawerLabel" + i);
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
            ui.Show("Catalogue", "الفهرس", CluesEn, CluesAr, DrawersEn, DrawersAr, Answers, hint, solved, wrong);
        }

        void Choose(int drawer) { ui.drawerButtons[drawer].onClick.Invoke(); }

        [Test]
        public void Show_RefusesBadBoards()
        {
            ui.Show("t", "t", null, CluesAr, DrawersEn, DrawersAr, Answers, null, null, null);
            Assert.IsFalse(ui.IsOpen);
            ui.Show("t", "t", CluesEn, CluesAr, DrawersEn, DrawersAr, new[] { 0, 1, 2 }, null, null, null);       // length mismatch
            Assert.IsFalse(ui.IsOpen);
            ui.Show("t", "t", CluesEn, CluesAr, DrawersEn, DrawersAr, new[] { 0, 1, 2, 4 }, null, null, null);    // no such drawer
            Assert.IsFalse(ui.IsOpen);
            ui.Show("t", "t", CluesEn, CluesAr, DrawersEn, DrawersAr, new[] { 0, 1, 2, -1 }, null, null, null);
            Assert.IsFalse(ui.IsOpen);
            ui.Show("t", "t", new string[0], CluesAr, DrawersEn, DrawersAr, new int[0], null, null, null);
            Assert.IsFalse(ui.IsOpen);
            Assert.IsFalse(OverlayStack.Holds("CardSortUI"));
        }

        [Test]
        public void Show_OpensBoard_FirstCardAndDrawerLabels()
        {
            Open();
            Assert.IsTrue(ui.IsOpen);
            Assert.IsTrue(OverlayStack.Holds("CardSortUI"));
            Assert.AreEqual("Catalogue", ui.titleText.text);
            Assert.AreEqual("Mu'allaqa", ui.clueText.text);
            Assert.AreEqual("Card 1 of 4", ui.counterText.text);
            for (int i = 0; i < 4; i++) Assert.AreEqual((i + 1) + ". " + DrawersEn[i], ui.drawerLabels[i].text);
        }

        [Test]
        public void RightDrawer_FilesTheCard_AndShowsTheNext()
        {
            int wrong = 0;
            Open(null, null, () => wrong++);
            Choose(0);
            Assert.AreEqual("Filed.", ui.feedbackText.text);
            Assert.AreEqual("The Days", ui.clueText.text);
            Assert.AreEqual("Card 2 of 4", ui.counterText.text);
            Choose(1);
            Assert.AreEqual("Card 3 of 4", ui.counterText.text);
            Assert.AreEqual(0, wrong);
        }

        [Test]
        public void WrongDrawer_CallsWrong_KeepsTheSameCard()
        {
            int wrong = 0;
            Open(null, null, () => wrong++);
            Choose(3);
            Choose(2);
            Assert.AreEqual(2, wrong);
            Assert.AreEqual("Card 1 of 4", ui.counterText.text);
            Assert.AreEqual("Mu'allaqa", ui.clueText.text);
            Assert.IsTrue(ui.IsOpen);
            StringAssert.Contains("Not that one", ui.feedbackText.text);
        }

        [Test]
        public void FilingEveryCard_EntersBusyBeat_FreezesBoardAndClose()
        {
            int wrong = 0;
            Open(null, null, () => wrong++);
            for (int i = 0; i < 4; i++) Choose(Answers[i]);
            Assert.AreEqual(0, wrong);
            StringAssert.Contains("return tray", ui.feedbackText.text);
            Assert.IsFalse(ui.closeButton.interactable, "closing mid-success would drop the reward");
            ui.closeButton.onClick.Invoke();
            Assert.IsTrue(ui.IsOpen, "a busy board refuses an unsolved dismiss");
            Choose(0);
            Assert.AreEqual(0, wrong, "taps are ignored once the last card is filed");
        }

        [Test]
        public void ReopeningRestartsAtCardOne_WithClearFeedbackAndHint()
        {
            Open(() => "hint");
            Choose(0);
            ui.hintButton.onClick.Invoke();
            Open();
            Assert.AreEqual("Card 1 of 4", ui.counterText.text);
            Assert.AreEqual("Mu'allaqa", ui.clueText.text);
            Assert.AreEqual("", ui.feedbackText.text);
            Assert.AreEqual("", ui.hintText.text);
            Assert.IsTrue(ui.closeButton.interactable);
        }

        [Test]
        public void CloseButton_Closes_ReleasesLock_NeverReportsSolved()
        {
            int solved = 0;
            Open(null, () => solved++);
            ui.closeButton.onClick.Invoke();
            Assert.IsFalse(ui.IsOpen);
            Assert.IsFalse(OverlayStack.Holds("CardSortUI"));
            Assert.AreEqual(0, solved);
        }

        [Test]
        public void Hint_ShowsProviderText_EmptyOrNullProviderIsQuiet()
        {
            Open(() => "Think of the genre");
            ui.hintButton.onClick.Invoke();
            Assert.AreEqual("Think of the genre", ui.hintText.text);
            Open(() => "");
            ui.hintButton.onClick.Invoke();
            Assert.AreEqual("", ui.hintText.text);
            Open(null);
            Assert.DoesNotThrow(() => ui.hintButton.onClick.Invoke());
        }

        [Test]
        public void LanguageSwitchWhileOpen_RetranslatesTitleClueCounterAndDrawers()
        {
            Open();
            Localization.SetLanguage(GameLanguage.Arabic);
            Assert.AreEqual(Localization.Present("الفهرس"), ui.titleText.text);
            Assert.AreEqual(Localization.Present(CluesAr[0]), ui.clueText.text);
            Assert.AreEqual(Localization.Present("بطاقة 1 من 4"), ui.counterText.text);
            Assert.AreEqual(Localization.Present("1. " + DrawersAr[0]), ui.drawerLabels[0].text);
        }

        [Test]
        public void MissingArabicEntries_FallBackToEnglish()
        {
            ui.Show("Catalogue", "", CluesEn, new string[0], DrawersEn, new string[0], Answers, null, null, null);
            Localization.SetLanguage(GameLanguage.Arabic);
            Assert.AreEqual("Catalogue", ui.titleText.text);
            Assert.AreEqual("Mu'allaqa", ui.clueText.text);
            Assert.AreEqual("1. Poetry", ui.drawerLabels[0].text);
        }

        [Test]
        public void StaticSeams_ValidDrawersAndDiscardPolicy()
        {
            Assert.IsTrue(CardSortUIController.ValidDrawers(new[] { 0, 3, 1 }, 4));
            Assert.IsFalse(CardSortUIController.ValidDrawers(new[] { 0, 4 }, 4));
            Assert.IsFalse(CardSortUIController.ValidDrawers(new[] { -1 }, 4));
            Assert.IsFalse(CardSortUIController.ValidDrawers(new int[0], 4));
            Assert.IsFalse(CardSortUIController.ValidDrawers(null, 4));
            Assert.IsTrue(CardSortUIController.CanDiscard(false));
            Assert.IsFalse(CardSortUIController.CanDiscard(true));
        }

        [Test]
        public void Destroy_WhileOpen_ReleasesTheLock_AndClearsInstance()
        {
            Open();
            UnityMessages.Call(ui, "OnDestroy"); // EditMode does not run OnDestroy for script-added components
            Object.DestroyImmediate(host);
            host = null;
            Assert.IsFalse(OverlayStack.Holds("CardSortUI"));
            Assert.IsNull(CardSortUIController.Instance);
        }
    }
}
