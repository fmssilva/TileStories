// Tests for OnTapBunchRule against the Lab's bunch scenes
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The balloon bunch (on-tap-compose.js tcpBunchFit, tcpTiesDraw, tcpTieAt, rounds L3b, L3c, L3e): each scene laid out by the Lab's own
    // tcpBunchFit on a fake page (1-5 buttons on a portrait, a landscape and a large-text balloon, panels, the picture balloon, Media's
    // kinds blooming) and matched item by item at the Lab's 0.1 px (LabComposeExpected.Bunches)
    [Category("Wall")]
    public class WallOnTapBunchRuleTests
    {
        private static TapBunchItem Item(LabComposeExpected.BunchItem t) => new TapBunchItem(t.W, t.H, t.BallX, t.BallY, t.BallW, t.BallH, t.Media);

        [Test]
        public void EveryBunch_AsTheLab_PortraitLandscapeLargeTextPanelsPictureAndBloom()
        {
            var scenes = LabComposeExpected.Bunches();
            Assert.GreaterOrEqual(scenes.Count, 27);
            foreach (var s in scenes)
            {
                var btn = s.Items.Where(t => t.Kind == "").ToList();
                var pic = s.Items.FirstOrDefault(t => t.Kind == "pic");
                var kinds = s.Items.Where(t => t.Kind == "kind").ToList();
                var l = OnTapBunchRule.Layout(s.CoreW, s.CoreH, s.Balloon, s.Land, s.Big, btn.Select(Item).ToList(), pic == null ? null : Item(pic), kinds.Select(Item).ToList());
                void Near(double want, double got, string what) => Assert.AreEqual(want, got, 0.051, s.Name + ": " + what);
                Near(s.W, l.W, "the bunch's width");
                Near(s.H, l.H, "the bunch's height");
                Near(s.CoreX, l.Core.X, "the core x");
                Near(s.CoreY, l.Core.Y, "the core y");
                for (int i = 0; i < btn.Count; i++)
                {
                    Near(btn[i].X, l.Buttons[i].X, "button " + i + " x");
                    Near(btn[i].Y, l.Buttons[i].Y, "button " + i + " y");
                    Assert.AreEqual(btn[i].Hub, l.Hub == i, s.Name + ": button " + i + " the hub");
                    Assert.AreEqual(btn[i].Gone, l.Gone.Contains(i), s.Name + ": button " + i + " gives way");
                }
                if (pic != null)
                {
                    Near(pic.X, l.Picture.Value.X, "the picture x");
                    Near(pic.Y, l.Picture.Value.Y, "the picture y");
                    Assert.AreEqual(pic.Hub, l.Hub == btn.Count, s.Name + ": the picture the hub");
                }
                else Assert.IsNull(l.Picture);
                Assert.AreEqual(kinds.Count, l.Kinds.Count, s.Name);
                for (int j = 0; j < kinds.Count; j++)
                {
                    Near(kinds[j].X, l.Kinds[j].X, "kind " + j + " x");
                    Near(kinds[j].Y, l.Kinds[j].Y, "kind " + j + " y");
                }
                if (kinds.Count == 0) Assert.AreEqual(-1, l.Hub, s.Name + ": no bloom, no hub");
            }
        }

        [Test]
        public void TheBunch_IsHeldBesideOnALandscapeBand_AndTheKindsBloomOnTheHubsFreeSide()
        {
            var b = OnTapDecl.Bunch;
            var four = Enumerable.Range(0, 4).Select(i => new TapBunchItem(60, 70, 8, 0, 44, 52, i == 3)).ToList();
            var portrait = OnTapBunchRule.Layout(150, 170, true, false, false, four);
            var land = OnTapBunchRule.Layout(150, 170, true, true, false, four);
            Assert.Less(land.H, portrait.H, "held beside: no taller than the balloon and its string");
            Assert.IsTrue(land.Buttons.All(p => p.X > land.Core.X + 150 - 8), "every small balloon at the balloon's side");
            var bloom = OnTapBunchRule.Layout(150, 170, true, false, false, four, null, Enumerable.Range(0, 4).Select(i => new TapBunchItem(50, 62, 7, 0, 36, 42)).ToList());
            Assert.AreEqual(3, bloom.Hub, "the kinds bloom from the Media balloon");
            var hub = bloom.Buttons[3];
            Assert.IsTrue(bloom.Kinds.All(k => k.X > hub.X), "on its outer side (it stands right of the tie)");
            Assert.Greater(bloom.Kinds[0].Y, bloom.Kinds[3].Y, "the first lowest");
            var big = OnTapBunchRule.Layout(150, 170, true, false, true, four, null, Enumerable.Range(0, 2).Select(i => new TapBunchItem(50, 62, 7, 0, 36, 42)).ToList());
            CollectionAssert.AreEqual(new[] { 0, 1 }, big.Gone, "large text on a portrait balloon: the kinds take the other balloons' places");
        }

        [Test]
        public void TheTies_MeetTheMainStringAtTheHandOrTheirSeededPoint_AsTheLabsTieAt()
        {
            var s = LabComposeExpected.TieString;
            var pts = Enumerable.Range(0, s.Length / 2).Select(i => new SpotPoint(s[2 * i], s[2 * i + 1])).ToList();
            foreach (var t in LabComposeExpected.Ties)
            {
                var p = OnTapBunchRule.TieAt(pts, t[0]);
                Assert.AreEqual(t[1], p.X, 1e-5, "x at " + t[0]);
                Assert.AreEqual(t[2], p.Y, 1e-5, "y at " + t[0]);
            }
            Assert.AreEqual(98, OnTapBunchRule.TieDistance(2, true, false, 1));
            Assert.AreEqual(98 * 0.6 * 1.25, OnTapBunchRule.TieDistance(0, true, true, 1.25), 1e-9, "a landscape band's hand is nearer; the float's scale");
            Assert.AreEqual(new[] { 16.0, 26, 34, 22, 30, 16 }, Enumerable.Range(0, 6).Select(i => OnTapBunchRule.TieDistance(i, false, false, 1)).ToArray(), "a panel's seeded points");
            var tie = OnTapBunchRule.Tie(150, 170);
            Assert.AreEqual((75.0, 179.0), (tie.X, tie.Y), "the balloon's tie under its foot");
        }
    }
}
