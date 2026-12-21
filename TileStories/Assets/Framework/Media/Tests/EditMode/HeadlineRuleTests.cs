// HeadlineRule: the panel's title from the caption's first sentence, else the item's name.
using NUnit.Framework;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    [Category("Media")]
    public class HeadlineRuleTests
    {
        [TestCase("The procession crosses the square. The painter stood there.", "Name", "The procession crosses the square", "The painter stood there.")]
        [TestCase("Who built it? Nobody knows.", "Name", "Who built it?", "Nobody knows.")]
        [TestCase("The painter stood where the square opens today: the procession crosses it.", "Name", "Name", "The painter stood where the square opens today: the procession crosses it.")]
        [TestCase("c. 1750 the palace stood here.", "", "", "c. 1750 the palace stood here.")]
        [TestCase("", "Name", "Name", "")]
        public void TwoSentences_TheFirstIsTheTitle_OneSentence_TheNameIs(string caption, string name, string title, string body)
        {
            Assert.AreEqual((title, body), HeadlineRule.Split(caption, name));
        }
    }
}
