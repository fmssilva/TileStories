using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // ShowPathRule (DC-179, DC-216): the visitor's way from what is in view to a show target -- the same block = no step; another
    // section = its bar item, then the scroll; a page = bar, scroll, link; the card closed = its sheet stop first; the wall = marker /
    // world move; a target's own link (and the picture of a point on it) is never walked; more than 3 steps = the first, a fade with the
    // path's label, the last. And the registry's Expand puts back the section a short path skipped (the shipped wall).
    [Category("Guide")]
    public class ShowPathRuleTests
    {
        private static ShowNode N(string path, ReachKind reach, string name = "")
        {
            int colon = path.LastIndexOf(':'), slash = path.LastIndexOf('/');
            string last = path.Substring(slash + 1);
            return new ShowNode
            {
                Path = path, Name = name, Reach = new Reach(reach),
                Prefix = last.StartsWith("@") ? "" : last.Substring(0, last.IndexOf(':')),
                Id = last.StartsWith("@") ? last : path.Substring(colon + 1),
            };
        }

        private static readonly ShowNode Place = N("poi:paco", ReachKind.SheetStop, "The Ribeira Palace");
        private static readonly ShowNode About = N("poi:paco/s:about", ReachKind.BarItem, "About");
        private static readonly ShowNode Facts = N("poi:paco/s:about/b:b_facts", ReachKind.Scroll, "Quick facts");
        private static readonly ShowNode Life = N("poi:paco/s:about/b:b_life", ReachKind.Scroll, "Its life");
        private static readonly ShowNode Media = N("poi:paco/s:media", ReachKind.BarItem, "Media");
        private static readonly ShowNode Gal = N("poi:paco/s:media/b:b_gal", ReachKind.Scroll, "Gallery");
        private static readonly ShowNode Pic = N("poi:paco/s:media/b:b_gal/m:2", ReachKind.Link, "Gallery · picture 3");
        private static readonly ShowNode Tower = N("poi:paco/s:media/b:b_gal/m:2/d:torreao", ReachKind.None, "the tower");
        private static readonly ShowNode Area = N("poi:paco/s:media/b:b_gal/m:2/@0.3,0.3,0.06,0.06", ReachKind.None, "Gallery · picture 3");

        private static readonly ShowNode[] HereAbout = { Place, About, Facts };

        private static List<string> Kinds(IEnumerable<ShowPathRule.Step> steps) =>
            steps.Select(s => s.Kind == ShowPathRule.StepKind.Fade ? "fade" : s.Reach + " " + s.Node.Id).ToList();

        [Test]
        public void TheSameBlock_IsNoStep()
        {
            CollectionAssert.IsEmpty(ShowPathRule.Steps(HereAbout, HereAbout));
        }

        [Test]
        public void AnotherBlockOfTheSection_IsAScroll()
        {
            CollectionAssert.AreEqual(new[] { "Scroll b_life" }, Kinds(ShowPathRule.Steps(HereAbout, new[] { Place, About, Life })));
        }

        [Test]
        public void AnotherSection_IsItsBarItem_ThenTheScroll()
        {
            CollectionAssert.AreEqual(new[] { "BarItem media", "Scroll b_gal" }, Kinds(ShowPathRule.Steps(HereAbout, new[] { Place, Media, Gal })));
        }

        [Test]
        public void APage_IsBar_Scroll_Link_AndTheDetailIsShownNotReached()
        {
            var steps = ShowPathRule.Steps(HereAbout, new[] { Place, Media, Gal, Pic, Tower });
            CollectionAssert.AreEqual(new[] { "BarItem media", "Scroll b_gal", "Link 2" }, Kinds(steps));
            CollectionAssert.AreEqual(Kinds(steps), Kinds(ShowPathRule.Visible(steps)), "3 steps: all shown");
        }

        [Test]
        public void ATargetsOwnLink_AndThePictureOfAPointOnIt_AreNeverWalked()
        {
            CollectionAssert.AreEqual(new[] { "BarItem media", "Scroll b_gal" }, Kinds(ShowPathRule.Steps(HereAbout, new[] { Place, Media, Gal, Pic })),
                "a picture is shown in its preview");
            CollectionAssert.AreEqual(new[] { "BarItem media", "Scroll b_gal" }, Kinds(ShowPathRule.Steps(HereAbout, new[] { Place, Media, Gal, Pic, Area })),
                "a point the guide names stays on what the visitor sees");
        }

        [Test]
        public void TheCardClosed_StartsWithItsSheetStop()
        {
            var steps = ShowPathRule.Steps(null, new[] { Place, Media, Gal });
            CollectionAssert.AreEqual(new[] { "SheetStop paco", "BarItem media", "Scroll b_gal" }, Kinds(steps));
            CollectionAssert.AreEqual(new[] { "SheetStop paco", "BarItem media", "Scroll b_gal" },
                Kinds(ShowPathRule.Steps(new[] { N("poi:other", ReachKind.SheetStop) }, new[] { Place, Media, Gal })), "another place's card: the same");
        }

        [Test]
        public void MoreThanThree_ShowsTheFirst_AFadeLabelledWithThePath_AndTheLast()
        {
            var steps = ShowPathRule.Steps(null, new[] { Place, Media, Gal, Pic, Tower });
            Assert.AreEqual(4, steps.Count, "sheet stop, bar, scroll, link");
            var shown = ShowPathRule.Visible(steps);
            CollectionAssert.AreEqual(new[] { "SheetStop paco", "fade", "Link 2" }, Kinds(shown));
            Assert.AreEqual("Media › Gallery", shown[1].Label, "the label: the middle's names, a picture's name that repeats its block's left out");
            CollectionAssert.AreEqual(new[] { Media, Gal }, shown[1].Middle, "the middle's reaches are done under the fade");
            Assert.LessOrEqual(2 * DemoHandRule.TapS + ShowPathRule.FadeS + 2 * DemoHandRule.BetweenS, ShowPathRule.LongWayMaxS + 1e-4f,
                "DC-179: a long way stays near 3 s (two taps, the fade, the pauses: 3.6 s)");
        }

        [Test]
        public void TheWall_GivesMarkerAndWorldMove()
        {
            var wall = N("w:paco", ReachKind.Marker, "The Ribeira Palace on the wall");
            var spot = N("w:paco/w:spot", ReachKind.WorldMove, "its tower");
            CollectionAssert.AreEqual(new[] { "Marker paco", "WorldMove spot" }, Kinds(ShowPathRule.Steps(HereAbout, new[] { wall, spot })));
        }

        [Test]
        public void TheLabel_KeepsAtMostTwoNames()
        {
            Assert.AreEqual("Stories › The Ribeira Palace", ShowPathRule.Label(new[] { N("a:x", ReachKind.None, "Stories"), N("a:y", ReachKind.None, ""),
                N("a:z", ReachKind.None, "Middle"), N("a:w", ReachKind.None, "The Ribeira Palace") }));
        }

        [Test]
        public void ShortPaths_GetTheirSectionBack_SoTheWayTapsItsBarItem()
        {
            var wall = TestWall.Load();
            var registry = AppShowTargets.Build(() => wall.pois, () => wall.card_settings);
            var short_ = registry.Resolve("poi:painting/b:block_5/m:0");
            Assert.IsNotNull(short_, registry.LastError);
            var full = registry.Expand(short_);
            Assert.AreEqual(short_.Count + 1, full.Count, "the section put back");
            Assert.AreEqual(ShowTarget.Section, full[1].Prefix);
            Assert.AreEqual(ReachKind.BarItem, full[1].Reach.Kind);
            StringAssert.EndsWith("/b:block_5/m:0", full[full.Count - 1].Path);
            Assert.AreSame(full, registry.Expand(full), "a full path stays as it is");
        }
    }
}
