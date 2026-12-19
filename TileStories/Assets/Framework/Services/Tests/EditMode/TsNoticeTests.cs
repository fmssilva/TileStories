using System.Linq;
using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The message component's parts (the Lab's components/messages.js "message"): a quieter line, an icon in place of the status dot,
    // one or two actions (main + text), the compact mark that is a button, the wide and stacked forms, the app's look or its own; the
    // old constructor still makes the one-line notice its two callers use.
    [Category("Services")]
    public class TsNoticeTests
    {
        [TearDown]
        public void TearDown() => ThemeController.SetPartOptions(null);

        [Test]
        public void TheOldConstructor_StillMakesTheOneLineNotice()
        {
            var n = new TsNotice("You are offline.", "system", "warn");
            Assert.AreEqual("You are offline.", n.Q<Label>("words").text);
            CollectionAssert.IsSubsetOf(new[] { "ts-message", "ts-message--system", "ts-message--warn", "ts-message--notice-disc" }, n.GetClasses().ToList());
            Assert.IsFalse(n.ClassListContains("ts-message--icon"), "no icon: the status dot");
            Assert.IsTrue(n.Q<Label>("sub").ClassListContains("ts-message__sub--none"), "no quieter line");
            Assert.IsTrue(n.Actions.ClassListContains("ts-message__acts--none"), "no actions");
        }

        [Test]
        public void SubAndIcon_ShowTheirParts()
        {
            var n = new TsNotice("You're offline") { Sub = "What you send goes later.", Icon = "cloud" };
            Assert.AreEqual("What you send goes later.", n.Q<Label>("sub").text);
            Assert.IsFalse(n.Q<Label>("sub").ClassListContains("ts-message__sub--none"), "the quieter line shows");
            Assert.IsTrue(n.ClassListContains("ts-message--icon"));
            Assert.AreEqual(("disc", "cloud"), (n.Q<TsStatusDot>("status").Kind, n.Q<TsStatusDot>("status").Icon), "the icon rides the state disc (AT-268)");
        }

        [Test]
        public void Actions_MainThenText_TheTextOneUnderlinedOnAPlate()
        {
            int pressed = 0;
            var offer = new TsNotice("Take the visit with you?", "toast") { Stack = true, Wide = true };
            var main = offer.AddAction("Download", () => pressed++, "main");
            var later = offer.AddAction("Not now", null);
            Assert.AreEqual(new[] { "main", "text" }, offer.Actions.Children().Cast<TsButton>().Select(b => b.Kind).ToArray());
            Assert.AreEqual("Not now", later.Words, "a toast's text action keeps its words");
            Assert.IsFalse(offer.Actions.ClassListContains("ts-message__acts--none"));
            CollectionAssert.IsSubsetOf(new[] { "ts-message--stack", "ts-message--wide" }, offer.GetClasses().ToList());
            var banner = new TsNotice("You're offline", "system", "warn");
            Assert.AreEqual("<u>OK</u>", banner.AddAction("OK", null).Words, "a system plate's text action is underlined");
        }

        [Test]
        public void TwoActions_OnASystemPlate_WearTheSameNeutralFace()
        {
            var lost = new TsNotice("Lost the wall", "system", "warn");
            lost.AddAction("Use the wall photo", null, "outline");
            lost.AddAction("Try again", null, "positive");
            var acts = lost.Actions.Children().Cast<TsButton>().ToArray();
            Assert.AreEqual(new[] { TsNotice.NeutralAct, TsNotice.NeutralAct }, acts.Select(b => b.Kind).ToArray());
            Assert.AreEqual(new[] { "Use the wall photo", "Try again" }, acts.Select(b => b.Words).ToArray(), "no underline once there are two");
        }

        [Test]
        public void Compact_IsAButtonOnlyWhenItOpensMore()
        {
            var mark = new TsNotice("Offline", "system", "warn") { Compact = true };
            Assert.IsTrue(mark.ClassListContains("ts-message--compact"));
            Assert.IsFalse(mark.focusable, "not a button without Tapped");
            mark.Tapped = () => { };
            Assert.IsTrue(mark.focusable && mark.ClassListContains("ts-message--button"), "a button once it opens more");
            mark.Tapped = null;
            Assert.IsFalse(mark.focusable || mark.ClassListContains("ts-message--button"));
        }

        [Test]
        public void TheLook_IsTheAppsUnlessItsOwn_AndAnUnknownPickIsTheDefault()
        {
            var follows = new TsNotice("Offline");
            var own = new TsNotice("Offline") { Look = "tile" };
            int told = 0;
            ThemeController.PartOptionsChanged += Told;
            ThemeController.SetPartOption(KitOptions.Notice.Name, "edge");
            ThemeController.PartOptionsChanged -= Told;
            follows.ApplyLook();
            own.ApplyLook();
            Assert.AreEqual((1, "edge", "tile"), (told, follows.ShownLook, own.ShownLook));
            Assert.IsTrue(follows.ClassListContains("ts-message--notice-edge") && !follows.ClassListContains("ts-message--notice-disc"), "one look class at a time");
            ThemeController.SetPartOption(KitOptions.Notice.Name, "glass");
            Assert.AreEqual("disc", KitOptions.Notice.App, "an unknown look is the default, Status disc");
            void Told() => told++;
        }
    }
}
