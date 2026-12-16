using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // CardShowActions (DC-86, DC-211): show_block and show_media are shortcuts — each writes its target's path and runs the one
    // show action through the registry (never a Guide type), keeping its keys and arguments.
    [Category("Card")]
    public class CardShowActionsTests
    {
        [Test]
        public void ShowBlock_IsThePathOfTheBlock()
        {
            Assert.AreEqual("poi:paco/b:b_gal", CardShowActions.BlockPath("paco", "b_gal"));
        }

        [Test]
        public void ShowBlockWithAPoint_IsTheAreaRoundItOnTheFirstPicture()
        {
            Assert.AreEqual("poi:paco/b:b_ba/m:0/@0.47,0.47,0.06,0.06", CardShowActions.BlockPath("paco", "b_ba", new Vector2(0.5f, 0.5f)));
        }

        [Test]
        public void ShowMedia_IsThePathOfThePicture_AndOfTheAreaRoundItsPoint()
        {
            Assert.AreEqual("poi:paco/b:b_gal/m:2", CardShowActions.MediaPath("paco", "b_gal", 2, null));
            Assert.AreEqual("poi:paco/b:b_gal/m:0/@0.27,0.32,0.06,0.06", CardShowActions.MediaPath("paco", "b_gal", 0, CardShowActions.Point("0.3,0.35")));
            Assert.AreEqual("poi:paco/b:b_gal/m:0/@0.94,0,0.06,0.06", CardShowActions.MediaPath("paco", "b_gal", 0, new Vector2(1f, 0f)), "kept inside the picture");
            Assert.IsNotNull(ShowTarget.Parse(CardShowActions.MediaPath("paco", "b_gal", 0, new Vector2(1f, 0f))), "a path the registry reads");
        }

        // The viewer's line on the app's path and the show target of the same picture are one address (0-based m:, CardPath.ViewerAddress)
        [Test]
        public void TheViewersPathLine_IsTheSameAddressAsThePicturesShowTarget()
        {
            string page = CardPath.BlockAddress("paco", "b_gal");
            for (int item = 0; item < 3; item++)
                Assert.AreEqual(CardShowActions.MediaPath("paco", "b_gal", item, null), CardPath.ViewerAddress(page, item), "picture " + item);
            Assert.AreEqual("", CardPath.ViewerAddress("", 0), "under nothing: no line");
        }

        [Test]
        public void TheShortcuts_RunTheOneShowAction_WithTheirPath()
        {
            var registry = new ActionRegistry();
            CardShowActions.Register(registry);
            var seen = new List<(string Target, string Says)>();
            registry.Register(new ActionDef(ShowTarget.Action, "Show", "sparkles", "show_target",
                c => { seen.Add((c.Arg(ShowTarget.TargetArg), c.Arg(ShowTarget.SaysArg))); return true; }));
            var args = new Dictionary<string, string> { [CardShowActions.BlockArg] = "b_gal", [CardShowActions.ItemArg] = "1", [CardShowActions.SaysArg] = "Look." };
            Assert.IsTrue(registry.Run(CardShowActions.ShowMedia, new ActionContext { Place = "paco", Args = args }));
            Assert.IsTrue(registry.Run(CardShowActions.ShowBlock, new ActionContext { Place = "paco", Args = args }));
            CollectionAssert.AreEqual(new[] { ("poi:paco/b:b_gal/m:1", "Look."), ("poi:paco/b:b_gal", "Look.") }, seen);
            Assert.IsFalse(registry.Offered(CardShowActions.ShowBlock, new ActionContext { Place = "paco" }), "no block: not offered");
        }
    }
}
