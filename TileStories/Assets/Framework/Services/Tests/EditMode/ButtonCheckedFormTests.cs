using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;
using UnityEngine.UIElements;

namespace TileStories.Editor.Tests
{
    // The Checked form of Selected (MD-607, 629, 594; U-MD9b): an icon button = accent ring + its check badge; a word button = the check
    // before the words + the ring on the light fill. The form is chosen by use; the app default stays Strong (AT-25); still 4 states.
    [Category("Services")]
    public class ButtonCheckedFormTests
    {
        private const string ButtonsUss = "Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss";

        [Test]
        public void TheDefault_IsStrong_TheStatesStayFour()
        {
            Assert.AreEqual(ButtonStateRule.FormStrong, new TsIconButton("play").Form, "AT-25: the app default");
            Assert.AreEqual(ButtonStateRule.FormStrong, new TsButton("CC").Form);
            Assert.AreEqual(4, System.Enum.GetValues(typeof(ButtonStateRule.State)).Length, "MD-607: no 5th state");
        }

        [Test]
        public void AnIconButton_Checked_WearsTheRingAndTheBadge_NeverTheStrongFace()
        {
            var b = new TsIconButton("full") { Form = ButtonStateRule.FormChecked };
            Assert.IsFalse(b.ClassListContains("ts-ibtn--checked"), "precondition: not selected");
            Assert.AreEqual("", b.Status);
            b.Strong = true;
            Assert.IsTrue(b.ClassListContains("ts-ibtn--checked"), "md-23: Selected in the Checked form");
            Assert.IsFalse(b.ClassListContains("ts-ibtn--strong"), "never the strong face as well");
            Assert.AreEqual(("chosen", "check"), (b.Dot.Status, b.Dot.Q<TsIcon>("mark").Key), "the check badge on the disc's corner");
            Assert.AreEqual(DisplayStyle.Flex, b.Dot.style.display.value);
            b.Strong = false;
            Assert.IsFalse(b.ClassListContains("ts-ibtn--checked"));
            Assert.AreEqual("", b.Dot.Status, "the badge goes with it");
        }

        [Test]
        public void AClientsOwnStatus_ComesBack_AfterTheCheck()
        {
            var b = new TsIconButton("ar") { Form = ButtonStateRule.FormChecked, Status = "ok" };
            b.Strong = true;
            Assert.AreEqual("chosen", b.Dot.Status);
            b.Strong = false;
            Assert.AreEqual("ok", b.Dot.Status, "the AR dot is the client's again");
        }

        [Test]
        public void TheStrongForm_KeepsItsFace_AndNoBadge()
        {
            var b = new TsIconButton("play") { Strong = true };
            Assert.IsTrue(b.ClassListContains("ts-ibtn--strong"));
            Assert.IsFalse(b.ClassListContains("ts-ibtn--checked"));
            Assert.AreEqual("", b.Dot.Status);
        }

        [Test]
        public void AWordButton_Checked_PutsTheCheckBeforeItsWords_AndHidesItsOwnIcon()
        {
            var b = new TsButton("Parts - 4", "outline", "s") { Icon = "grid", Form = ButtonStateRule.FormChecked };
            b.Strong = true;
            Assert.IsTrue(b.ClassListContains("ts-btn--checked"), "MD-594: the chosen look");
            Assert.IsFalse(b.ClassListContains("ts-btn--strong"));
            var check = b.Q<TsIcon>("check");
            Assert.IsNotNull(check, "the check");
            Assert.AreEqual(DisplayStyle.Flex, check.style.display.value);
            Assert.Less(b.IndexOf(check), b.IndexOf(b.Q<Label>("words")), "before the words");
            Assert.AreEqual(DisplayStyle.None, b.Q<TsIcon>(className: "ts-btn__icon").style.display.value, "one leading glyph");
            b.Strong = false;
            Assert.AreEqual(DisplayStyle.None, check.style.display.value);
            Assert.AreEqual(DisplayStyle.Flex, b.Q<TsIcon>(className: "ts-btn__icon").style.display.value);
        }

        [Test]
        public void TheRing_IsTheChosenMark_OnBothForms_AndTheSheetDrawsNone()
        {
            string uss = File.ReadAllText(ButtonsUss);
            string Rule(string selector) => uss.Split('\n').FirstOrDefault(l => l.TrimStart().StartsWith(selector + " {")) ?? "";
            StringAssert.DoesNotContain("border-color", Rule(".ts-ibtn--checked > .ts-ibtn__disc"), "the icon form's ring is the pick's");
            StringAssert.DoesNotContain("border-color", Rule(".ts-btn.ts-btn--checked"), "the word form's ring is the pick's");
            foreach (string mode in new[] { "light", "dark" })
            foreach (string style in new[] { "glass", "balloons" })
            {
                var root = new VisualElement();
                foreach (string c in new[] { ThemeController.AppClass, "ts-theme-default", "ts-mode-" + mode, "ts-style-" + style }) root.AddToClassList(c);
                var icon = new TsIconButton("full") { Form = ButtonStateRule.FormChecked };
                var word = new TsButton("Parts - 4", "glass", "s") { Form = ButtonStateRule.FormChecked };
                root.Add(icon); root.Add(word);
                icon.Strong = true;
                word.Strong = true;
                Assert.AreEqual(LineMark.Chosen, TsSurface.MarkOf(icon.Q(className: "ts-ibtn__disc")) & LineMark.Chosen, $"{style} {mode}: the icon form's ring");
                Assert.AreEqual(LineMark.Chosen, TsSurface.MarkOf(word) & LineMark.Chosen, $"{style} {mode}: the word form's ring");
            }
        }
    }
}
