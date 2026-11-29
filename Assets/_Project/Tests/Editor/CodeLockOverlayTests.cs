using System.Reflection;
using LightShadow.Contrib.Abdelraouf.Overlay;
using LightShadow.Core;
using LightShadow.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace LightShadow.Tests.Editor
{
    // GAP COVERED: CodeLockUIController drives two of the wing puzzles (chalkboard
    // cipher, map locker) and had only its static seams (ValidCode, CanDiscard)
    // reachable from tests. These tests build a bare panel (Text + Button
    // components, no Canvas) and click the real buttons through onClick.
    //
    // UNVERIFIED LIMITS: Update() reads the legacy keyboard Input and the success
    // beat is a coroutine; EditMode runs neither, so key entry and the solved
    // callback are not covered (the busy state it sets up is). Not run in an
    // editor by the author; CI test-editmode is the first run.
    public class CodeLockOverlayTests
    {
        GameObject host;
        CodeLockUIController ui;
        GameLanguage originalLanguage;

        [SetUp]
        public void SetUp()
        {
            originalLanguage = Localization.Current;
            Localization.SetLanguage(GameLanguage.English);
            OverlayStack.ResetAll(false);

            host = new GameObject("CodeLockOverlayTests", typeof(CodeLockUIController));
            ui = host.GetComponent<CodeLockUIController>();
            ui.panel = Child("Panel");
            ui.titleText = MakeText("Title");
            ui.sequenceText = MakeText("Sequence");
            ui.feedbackText = MakeText("Feedback");
            ui.hintText = MakeText("Hint");
            ui.confirmButton = MakeButton("Confirm");
            ui.hintButton = MakeButton("HintButton");
            ui.closeButton = MakeButton("Close");
            for (int i = 0; i < 4; i++)
            {
                ui.digitTexts[i] = MakeText("Digit" + i);
                ui.plusButtons[i] = MakeButton("Plus" + i);
                ui.minusButtons[i] = MakeButton("Minus" + i);
            }
            Call("Awake");
        }

        [TearDown]
        public void TearDown()
        {
            if (ui != null) UnityMessages.Call(ui, "OnDestroy"); // unsubscribes + releases the lock
            if (host != null) Object.DestroyImmediate(host);
            OverlayStack.ResetAll(false);
            Localization.SetLanguage(originalLanguage);
        }

        void Call(string message)
        {
            typeof(CodeLockUIController)
                .GetMethod(message, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Invoke(ui, null);
        }

        GameObject Child(string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(host.transform, false);
            return go;
        }

        Text MakeText(string name) { return Child(name).AddComponent<Text>(); }
        Button MakeButton(string name) { return Child(name).AddComponent<Button>(); }

        void Open(string code, System.Func<string> hint = null, System.Action solved = null, System.Action wrong = null)
        {
            ui.Show("Cipher", "الشفرة", "7 × 8 = 5_", "7 × 8 = 5_", code, hint, solved, wrong);
        }

        void Click(Button b) { b.onClick.Invoke(); }

        [Test]
        public void Show_InvalidCodes_AreRefused()
        {
            Open("123");   // wrong length
            Assert.IsFalse(ui.IsOpen);
            Open("12a4");  // not digits (logs a warning)
            Assert.IsFalse(ui.IsOpen);
            Open("");
            Assert.IsFalse(ui.IsOpen);
            Assert.IsFalse(OverlayStack.Holds("CodeLockUI"));
        }

        [Test]
        public void Show_OpensPanel_TakesTheInputLock_ResetsDigits()
        {
            Open("1234");
            Assert.IsTrue(ui.IsOpen);
            Assert.IsTrue(OverlayStack.Holds("CodeLockUI"));
            foreach (Text t in ui.digitTexts) Assert.AreEqual("0", t.text);
            Assert.AreEqual("Cipher", ui.titleText.text);
            Assert.AreEqual("7 × 8 = 5_", ui.sequenceText.text);
            Assert.AreEqual("", ui.feedbackText.text);
        }

        [Test]
        public void PlusAndMinus_WrapAroundTheWheel()
        {
            Open("1234");
            Click(ui.minusButtons[0]);
            Assert.AreEqual("9", ui.digitTexts[0].text, "0 minus one wraps to 9");
            Click(ui.plusButtons[0]);
            Assert.AreEqual("0", ui.digitTexts[0].text, "9 plus one wraps to 0");
            for (int i = 0; i < 3; i++) Click(ui.plusButtons[2]);
            Assert.AreEqual("3", ui.digitTexts[2].text);
            Assert.AreEqual("0", ui.digitTexts[1].text, "other wheels are untouched");
        }

        [Test]
        public void WrongCode_CallsWrongOnce_PerConfirm_AndStaysOpen()
        {
            int wrong = 0, solved = 0;
            Open("1234", null, () => solved++, () => wrong++);
            Click(ui.confirmButton);
            Click(ui.confirmButton);
            Assert.AreEqual(2, wrong);
            Assert.AreEqual(0, solved);
            Assert.IsTrue(ui.IsOpen);
            Assert.IsFalse(string.IsNullOrEmpty(ui.feedbackText.text));
            Assert.IsTrue(ui.closeButton.interactable);
        }

        [Test]
        public void RightCode_EntersTheBusyBeat_CloseIsDisabled_NoWrongCall()
        {
            int wrong = 0;
            Open("0201", null, null, () => wrong++);
            Click(ui.plusButtons[1]);
            Click(ui.plusButtons[1]);
            Click(ui.plusButtons[3]);
            Click(ui.confirmButton);
            Assert.AreEqual(0, wrong, "a correct code is never a wrong attempt");
            Assert.AreEqual("The lock clicks open.", ui.feedbackText.text);
            Assert.IsFalse(ui.closeButton.interactable, "closing mid-success would drop the reward");
            Click(ui.closeButton); // busy overlay refuses an unsolved dismiss
            Assert.IsTrue(ui.IsOpen);
            Click(ui.plusButtons[0]); // wheels are frozen while busy
            Assert.AreEqual("0", ui.digitTexts[0].text);
        }

        [Test]
        public void CloseButton_Closes_ReleasesLock_NeverReportsSolved()
        {
            int solved = 0;
            Open("1234", null, () => solved++);
            Click(ui.closeButton);
            Assert.IsFalse(ui.IsOpen);
            Assert.IsFalse(OverlayStack.Holds("CodeLockUI"));
            Assert.AreEqual(0, solved);
        }

        [Test]
        public void Hint_ShowsProviderText_NullOrEmptyProviderIsQuiet()
        {
            Open("1234", () => "Look at the second line");
            Click(ui.hintButton);
            Assert.AreEqual("Look at the second line", ui.hintText.text);

            Open("1234", () => "");
            Click(ui.hintButton);
            Assert.AreEqual("", ui.hintText.text, "an empty hint must not blank-overwrite or throw");

            Open("1234", null);
            Assert.DoesNotThrow(() => Click(ui.hintButton));
        }

        [Test]
        public void ReopeningResetsDigitsFeedbackAndHint()
        {
            Open("1234", () => "hint");
            Click(ui.plusButtons[0]);
            Click(ui.hintButton);
            Click(ui.confirmButton);
            Open("5678");
            Assert.AreEqual("0", ui.digitTexts[0].text);
            Assert.AreEqual("", ui.feedbackText.text);
            Assert.AreEqual("", ui.hintText.text);
        }

        [Test]
        public void LanguageSwitchWhileOpen_RetranslatesTitle_AndEmptyArabicFallsBack()
        {
            Open("1234");
            Localization.SetLanguage(GameLanguage.Arabic);
            Assert.AreEqual(Localization.Present("الشفرة"), ui.titleText.text);
            // The chalk sums are language-neutral: Arabic sequence equals the English one here.
            Assert.AreEqual(Localization.Present("7 × 8 = 5_"), ui.sequenceText.text);

            ui.Show("Cipher", "", "sums", "", "1234", null, null, null);
            Assert.AreEqual("Cipher", ui.titleText.text, "empty Arabic title falls back to English");
        }

        [Test]
        public void StaticSeams_ValidCodeAndDiscardPolicy()
        {
            Assert.IsTrue(CodeLockUIController.ValidCode("0000", 4));
            Assert.IsTrue(CodeLockUIController.ValidCode("9876", 4));
            Assert.IsFalse(CodeLockUIController.ValidCode("987", 4));
            Assert.IsFalse(CodeLockUIController.ValidCode("98765", 4));
            Assert.IsFalse(CodeLockUIController.ValidCode("98a6", 4));
            Assert.IsFalse(CodeLockUIController.ValidCode(null, 4));
            Assert.IsTrue(CodeLockUIController.CanDiscard(false));
            Assert.IsFalse(CodeLockUIController.CanDiscard(true));
        }

        [Test]
        public void Destroy_WhileOpen_ReleasesTheLock_AndClearsInstance()
        {
            Open("1234");
            UnityMessages.Call(ui, "OnDestroy"); // EditMode does not run OnDestroy for script-added components
            Object.DestroyImmediate(host);
            host = null;
            Assert.IsFalse(OverlayStack.Holds("CodeLockUI"));
            Assert.IsNull(CodeLockUIController.Instance);
        }
    }
}
