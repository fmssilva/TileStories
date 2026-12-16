using System.Linq;
using NUnit.Framework;
using TileStories.LookKit;
using TileStories.Services;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Editor.Tests
{
    // The Field button: one target, ButtonStateRule's states, the words fading by their own alpha.
    // MD-168, 184, 264, 480. The fade is the words' alpha (FadeEdgeRule Mask), never a band laid over them: whole inside, falling to nothing under the icon.
    [Category("Services")]
    public class FieldButtonStateTests
    {
        private static float Width(string markup) => System.Text.RegularExpressions.Regex.Replace(markup, "<[^>]*>", "").Length * 10f;

        [Test]
        public void TheWordsFade_ByTheirOwnAlpha_WholeInside_NothingPastTheRoom()
        {
            string markup = TsField.FadeMarkup("All \u00b7 12", " \u00b7 all time \u00b7 story", Width, 150f, FadeEdgeRule.Width(0f, KitTheme.Number(TsScroll.FadeStripToken)));
            var alphas = TsField.AlphasOf(markup);
            Assert.AreEqual(27, alphas.Length, "every letter carries its alpha");
            Assert.AreEqual(1f, alphas[0], 1e-3f, "the first letter whole");
            Assert.AreEqual(1f, alphas[9], 1e-3f, "inside the room, before the fade: whole");
            for (int i = 1; i < alphas.Length; i++) Assert.LessOrEqual(alphas[i], alphas[i - 1] + 1e-3f, "falling toward the icon, never rising (letter " + i + ")");
            Assert.Greater(alphas[13], 0f, "inside the fade: partly seen");
            Assert.Less(alphas[13], 1f, "inside the fade: partly gone");
            Assert.AreEqual(0f, alphas.Last(), 1e-3f, "past the room: nothing");
            StringAssert.StartsWith("<b>", markup, "the lead words bold");
        }

        [Test]
        public void WordsThatFit_ShowWhole_NoAlpha()
        {
            string markup = TsField.FadeMarkup("Any time", "", Width, 200f, FadeEdgeRule.Width(0f, KitTheme.Number(TsScroll.FadeStripToken)));
            Assert.AreEqual("<b>Any time</b>", markup);
            Assert.AreEqual(0, TsField.AlphasOf(markup).Length);
        }

        [Test]
        public void TheDotInTheWords_WearsTheGoldDotToken_WholeAndFading()
        {
            string whole = TsField.FadeMarkup("All time", " \u00b7 \u25cf 6", Width, 400f, FadeEdgeRule.Width(0f, KitTheme.Number(TsScroll.FadeStripToken)), "D6A23A");
            StringAssert.Contains("<color=#D6A23A>\u25cf</color> 6", whole, "the dot gold, the number the words' own");
            string faded = TsField.FadeMarkup("All time", " \u00b7 \u25cf 6 on the wall", Width, 150f, FadeEdgeRule.Width(0f, KitTheme.Number(TsScroll.FadeStripToken)), "D6A23A");
            StringAssert.Contains("<color=#D6A23A", faded, "fading: still gold, with the letter's alpha");
            Assert.AreEqual(Mathf.RoundToInt(Width(faded) / 10f), TsField.AlphasOf(faded).Length, "every letter still carries its alpha");
            StringAssert.DoesNotContain("<color", TsField.FadeMarkup("All time", " \u00b7 \u25cf 6", Width, 400f, FadeEdgeRule.Width(0f, KitTheme.Number(TsScroll.FadeStripToken))), "no token: the words' own colour");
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
            Assert.AreEqual("sliders", f.FilterIcon.Key);
            Assert.AreEqual(DisplayStyle.None, f.Input.style.display.value, "no text input in button mode");

            f.Chosen = true;
            Assert.AreEqual(ButtonStateRule.State.Selected, f.ButtonState);
            Assert.IsTrue(f.Box.ClassListContains("ts-field--chosen"), "the chosen ring");
            Assert.IsNull(f.OpenHalo.parent, "no halo outside while only chosen");

            f.Open = true;
            Assert.AreEqual(ButtonStateRule.State.CtaSelected, f.ButtonState);
            Assert.AreEqual("up", f.FilterIcon.Key, "open: the up");
            Assert.AreSame(f.Box, f.OpenHalo.parent, "open: the soft halo outside it (md-22)");
            Assert.IsTrue(f.OpenHalo.Soft && f.OpenHalo.Shape == TsHalo.Pill, "a pill halo, never a second line (AT-64/96)");
            Assert.AreEqual(0, f.Box.Children().OfType<TsRing>().Count(), "no ring drawn round the open field (AT-96)");
            Assert.IsNull(f.Box.Q(className: "ts-field__notch"), "no notch (MD-481)");

            f.Open = false;
            f.Chosen = false;
            Assert.AreEqual(ButtonStateRule.State.Normal, f.ButtonState);
            Assert.IsNull(f.OpenHalo.parent);
        }

        // AT-100 (md-22): the open field's halo is a crisp band of --ts-field-open-halo in the accent ring, no blur, no drop
        [Test]
        public void Open_TheHaloIsACrispBandOfItsToken_InTheAccentRing()
        {
            foreach (string mode in new[] { "light", "dark" })
            foreach (string style in new[] { "glass", "balloons" })
            {
                var root = new VisualElement();
                foreach (string c in new[] { ThemeController.AppClass, "ts-theme-default", "ts-mode-" + mode, "ts-style-" + style }) root.AddToClassList(c);
                var f = new TsField("button") { Lead = "All" };
                root.Add(f);
                f.Open = true;
                Assert.IsTrue(ThemeController.TryResolverFor(f.Box, out var theme), "precondition: the look resolves");
                Assert.IsTrue(theme.TryPixels(TsField.OpenHaloToken, out float band) && band > 0f, $"{style} {mode}: the token holds a width");
                Assert.AreEqual(band, f.OpenHalo.BandWidth, 0.01f, $"{style} {mode}: one crisp band of the token's width");
                Assert.IsTrue(theme.TryColour("--ts-accent-ring", out var ring));
                Assert.AreEqual((Color32)ring, (Color32)f.OpenHalo.SoftColour.Value, $"{style} {mode}: in the accent ring");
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
