using NUnit.Framework;
using TileStories.Guide;
using Place = TileStories.Guide.ReadAlongPlaceRule.Place;

namespace TileStories.Editor.Tests
{
    // ReadAlongPlaceRule (DC-199): the reading lights the text in view: the block › the captions › nowhere; the bubble only in the chat.
    [Category("Guide")]
    public class ReadAlongPlaceRuleTests
    {
        [TestCase(true, true, Place.Block)]
        [TestCase(true, false, Place.Block)]
        [TestCase(false, true, Place.Captions)]
        [TestCase(false, false, Place.None)]
        public void TheBlockInView_ThenTheCaptions_ThenNowhere(bool blockInView, bool captionsOn, Place expected)
        {
            Assert.AreEqual(expected, ReadAlongPlaceRule.Where(blockInView, captionsOn, chatOpen: false));
        }

        [TestCase(true, true)]
        [TestCase(false, false)]
        public void TheOpenChat_LightsItsBubble_WhateverIsBehind(bool blockInView, bool captionsOn)
        {
            Assert.AreEqual(Place.Bubble, ReadAlongPlaceRule.Where(blockInView, captionsOn, chatOpen: true));
        }

        [Test]
        public void TheBubble_NeverLights_OutsideTheChat()
        {
            foreach (bool block in new[] { true, false })
                foreach (bool captions in new[] { true, false })
                    Assert.AreNotEqual(Place.Bubble, ReadAlongPlaceRule.Where(block, captions, chatOpen: false));
        }

        private static string[] W(string s) => s.Split(' ');

        [Test]
        public void TheMinisSentence_IsARunOfTheLine_AtItsIndex()
        {
            Assert.AreEqual(3, ReadAlongPlaceRule.Offset(W("Hi! I'm Azu. Kings lived here."), W("Kings lived here.")));
        }

        [Test]
        public void ABlockSayingItsOwnWords_HoldsTheLine_AtMinusItsIndex()
        {
            Assert.AreEqual(-2, ReadAlongPlaceRule.Offset(W("lived by the river"), W("The kings lived by the river for years")));
            Assert.AreEqual(0, ReadAlongPlaceRule.Offset(W("the same words"), W("the same words")));
        }

        [Test]
        public void ATextSayingSomethingElse_NeverLights()
        {
            Assert.IsNull(ReadAlongPlaceRule.Offset(W("The palace stood here"), W("A story of the river")));
            Assert.IsNull(ReadAlongPlaceRule.Offset(W("a b"), new string[0]));
        }
    }
}
