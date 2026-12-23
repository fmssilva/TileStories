using System.Linq;
using NUnit.Framework;
using TileStories.LookKit;
using TileStories.Services;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Editor.Tests
{
    // The Field button: one target, its states, whole parts dropping.
    // MD-168, 184, 264, 480; ButtonStateRule's states; the 22 Dec kit rule: last part first, down to the first, never a cut word.
    [Category("Services")]
    public class FieldButtonStateTests
    {
        private static float Width(string markup) => System.Text.RegularExpressions.Regex.Replace(markup, "<[^>]*>", "").Length * 10f;

        [Test]
        public void WordsThatDoNotFit_DropWholeParts_LastFirst_DownToTheFirst()
        {
            const string lead = "All \u00b7 12", rest = " \u00b7 all time \u00b7 story";
            Assert.AreEqual("<b>All \u00b7 12</b> \u00b7 all time \u00b7 story", TsField.PartsMarkup(lead, rest, Width, 400f), "room for all: all");
            Assert.AreEqual("<b>All \u00b7 12</b> \u00b7 all time", TsField.PartsMarkup(lead, rest, Width, 200f), "the last part drops whole");
            Assert.AreEqual("<b>All \u00b7 12</b>", TsField.PartsMarkup(lead, rest, Width, 100f), "then the next");
            Assert.AreEqual("<b>All</b>", TsField.PartsMarkup(lead, rest, Width, 50f), "down to the first part (22 Dec: All \u00b7 N \u00b7 1755 > All \u00b7 N > All)");
            Assert.AreEqual("<b>All</b>", TsField.PartsMarkup(lead, rest, Width, 10f), "the first part always shows; never a cut word");
        }

        [Test]
        public void WordsThatFit_ShowWhole()
        {
            Assert.AreEqual("<b>Any time</b>", TsField.PartsMarkup("Any time", "", Width, 200f));
        }

        [Test]
        public void TheDotInTheWords_WearsTheGoldDotToken()
        {
            string whole = TsField.PartsMarkup("All time", " \u00b7 \u25cf 6", Width, 400f, "D6A23A");
            StringAssert.IsMatch(@"<color=#D6A23A><size=[\d.]+px><voffset=-0\.12em>\u25cf</voffset></size></color> 6", whole, "the dot gold at the wall-dot size, the number the words' own");
            Assert.AreEqual("<b>All time</b>", TsField.PartsMarkup("All time", " \u00b7 \u25cf 6 on the wall", Width, 150f, "D6A23A"), "no room: the dot's part drops whole");
            StringAssert.DoesNotContain("<color", TsField.PartsMarkup("All time", " \u00b7 \u25cf 6", Width, 400f), "no token: the words' own colour");
            Assert.AreEqual("--ts-wall-mark", TsField.DotToken, "the tiles' gold dot");
        }

        [Test]
        public void States_NormalChosenOpen_ThroughButtonStateRule_TheIconLosesItsDisc()
        {
            var f = new TsField("button") { Lead = "All \u00b7 12", Size = "compact" };
            Assert.AreEqual(ButtonStateRule.State.Normal, f.ButtonState);
            Assert.IsTrue(f.Box.ClassListContains("ts-field--compact"), "compact: 40 pt");
            Assert.IsTrue(f.ClassListContains("ts-field-group--button"), "sized to its words");
            Assert.IsInstanceOf<TsIcon>(f.FilterIcon, "a plain icon, no disc of its own");
            Assert.AreEqual(TsIcons.Filter, f.FilterIcon.Function, "the filter function (U-ICONS-1: asked by function)");
            Assert.AreEqual(DisplayStyle.None, f.Input.style.display.value, "no text input in button mode");

            f.Chosen = true;
            Assert.AreEqual(ButtonStateRule.State.Selected, f.ButtonState);
            Assert.IsTrue(f.Box.ClassListContains("ts-field--chosen"), "the chosen state");

            f.Open = true;
            Assert.AreEqual(ButtonStateRule.State.CtaSelected, f.ButtonState);
            Assert.AreEqual(TsIcons.Up, f.FilterIcon.Function, "open: the up");
            Assert.AreEqual(0, f.Box.Query<TsHalo>().ToList().Count, "no halo of its own (KIT-U3 E11: the chosen ring is the open state)");
            Assert.AreEqual(0, f.Box.Children().OfType<TsRing>().Count(), "no ring element round the open field (AT-96)");
            Assert.IsNull(f.Box.Q(className: "ts-field__notch"), "no notch (MD-481)");

            f.Open = false;
            f.Chosen = false;
            Assert.AreEqual(ButtonStateRule.State.Normal, f.ButtonState);
        }

        [Test]
        public void TheBox_WearsItsPick_OpenAddsTheChosenRing()
        {
            foreach (string mode in new[] { "light", "dark" })
            foreach (string style in new[] { "glass", "balloons" })
            {
                var root = new VisualElement();
                foreach (string c in new[] { ThemeController.AppClass, "ts-theme-default", "ts-mode-" + mode, "ts-style-" + style }) root.AddToClassList(c);
                TsField button = new(), search = new(), content = new();
                root.Add(button); root.Add(search); root.Add(content);
                button.Kind = "button";
                search.Kind = "search";
                search.Context = "chrome";
                content.Kind = "text";
                Assert.IsTrue(ThemeController.TryResolverFor(button.Box, out var theme), "precondition: the look resolves");
                Assert.AreEqual("--ts-el-field-button", button.PickToken);
                Assert.AreEqual(ComponentPicks.Search, search.PickToken);
                Assert.AreEqual("--ts-el-field-content", content.PickToken);
                Assert.AreEqual(SurfaceDepth.Raised, TsSurface.DepthOf(button.Box), $"{style} {mode}: the field button raised");
                Assert.AreEqual(SurfaceDepth.Raised, TsSurface.DepthOf(search.Box), $"{style} {mode}: the search over the camera raised");
                Assert.AreEqual(SurfaceDepth.Sunk, TsSurface.DepthOf(content.Box), $"{style} {mode}: the content field sunk");
                Assert.AreEqual(LineMark.None, TsSurface.MarkOf(button.Box) & LineMark.Chosen, "closed: no ring");
                button.Open = true;
                Assert.AreEqual(LineMark.Chosen, TsSurface.MarkOf(button.Box) & LineMark.Chosen, $"{style} {mode}: open wears the chosen ring");
            }
        }

        [Test]
        public void TheWholeBox_IsOneTarget()
        {
            int clicks = 0;
            var f = new TsField("button") { Lead = "All" };
            f.Clicked += () => clicks++;
            Assert.AreEqual(0, f.Box.Children().OfType<Button>().Count(b => b.style.display != DisplayStyle.None), "no inner button shown in the box");
            Assert.AreEqual(0, clicks, "precondition: nothing clicked");
            f.Kind = "text";
            Assert.AreEqual(DisplayStyle.Flex, f.Input.style.display.value, "back to a text field");
        }
    }
}
