// GuideShowRule (DC-77, DC-85): a show folds the panel into the guide's Mini (Stay leaves it); the end of the words keeps the Mini; Up opens.
using NUnit.Framework;
using TileStories.Data;
using TileStories.Guide;
using Shows = TileStories.Guide.GuideShowRule.Shows;
using Moment = TileStories.Guide.GuideShowRule.Moment;

namespace TileStories.Editor.Tests
{
    [Category("Guide")]
    public class GuideShowRuleTests
    {
        [TestCase(Shows.Panel)]
        [TestCase(Shows.Closed)]
        [TestCase(Shows.Mini)]
        public void AShow_FoldsThePanelIntoTheMini_ByDefault(Shows now)
        {
            Assert.AreEqual(Shows.Mini, GuideShowRule.Next(now, Moment.Show, AskOptions.ShowMini));
            Assert.AreEqual(Shows.Mini, GuideShowRule.Next(now, Moment.Show, new AskSettings().show_while_talking), "Mini is the default");
        }

        [TestCase(Shows.Panel)]
        [TestCase(Shows.Closed)]
        [TestCase(Shows.Mini)]
        public void Stay_LeavesThePanelAsItIs(Shows now) =>
            Assert.AreEqual(now, GuideShowRule.Next(now, Moment.Show, AskOptions.ShowStay));

        [Test]
        public void TheEndOfTheWords_LeavesTheMini_NeverBackToTheChat()
        {
            Assert.AreEqual(Shows.Mini, GuideShowRule.Next(Shows.Mini, Moment.SpeechEnded, AskOptions.ShowMini));
            Assert.AreEqual(Shows.Panel, GuideShowRule.Next(Shows.Panel, Moment.SpeechEnded, AskOptions.ShowStay));
        }

        [Test]
        public void Up_OpensTheConversation_OnlyFromTheMini()
        {
            Assert.AreEqual(Shows.Panel, GuideShowRule.Next(Shows.Mini, Moment.Up, AskOptions.ShowMini));
            Assert.AreEqual(Shows.Closed, GuideShowRule.Next(Shows.Closed, Moment.Up, AskOptions.ShowMini));
        }

        [TestCase(Moment.Down)]
        [TestCase(Moment.CardLeft)]
        public void DownOrTheCardLeaving_ClosesBoth(Moment m)
        {
            Assert.AreEqual(Shows.Closed, GuideShowRule.Next(Shows.Mini, m, AskOptions.ShowMini));
            Assert.AreEqual(Shows.Closed, GuideShowRule.Next(Shows.Panel, m, AskOptions.ShowMini));
        }

        [Test]
        public void ShowingYou_OnlyOnTheMini()
        {
            Assert.IsTrue(GuideShowRule.Showing(Shows.Mini));
            Assert.IsFalse(GuideShowRule.Showing(Shows.Panel));
            Assert.IsFalse(GuideShowRule.Showing(Shows.Closed));
        }
    }
}
