// On tap's close check (U-OT13): the decided looks with no assert yet, by arithmetic on the rules, the theme's resolved tokens and the
// Editor's offered options; the scene half (faces, lines, geometry as drawn in the four looks) is OnTapSceneTests' CloseCheck* steps
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Editor;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class OnTapCloseCheckTests
    {
        // OT-10: the picture always covers its frame, centred, never stretched (Premium's face, Playful's round portrait)
        [Test]
        public void ThePicture_CoversItsFrame_Centred_NeverStretched()
        {
            foreach (float pic in new[] { 0.5f, 0.75f, 1f, 1.5f, 2.4f })
                foreach (float frame in new[] { 0.6f, 1f, 280f / 330f, 1.8f })
                {
                    var s = OnTapView.CoverScale(pic, frame);
                    string at = "picture " + pic + " in frame " + frame;
                    Assert.AreEqual(1f, Mathf.Max(s.x, s.y), 1e-5f, at + ": one side whole (it covers)");
                    Assert.LessOrEqual(Mathf.Min(s.x, s.y), 1f + 1e-5f, at + ": the other cut, never shrunk under the frame");
                    Assert.AreEqual(frame, pic * s.x / s.y, 1e-4f, at + ": the part shown keeps the picture's own aspect (never stretched)");
                }
        }

        // OT-109: a small balloon's tie is the Lab's natural S: from the knot, rising, swinging into its balloon from below, cut at its foot
        [Test]
        public void ATie_LeavesTheKnotRising_ReachesItsBalloonFromBelow_CutAtItsFoot()
        {
            var k = new Vector2(145f, 322f);
            foreach (var slot in OnTapDecl.Bunch.Slots)
            {
                var c = OnTapView.Centre + new Vector2((float)slot[0], (float)slot[1]);
                const float foot = 27f;
                var pts = OnTapView.TieS(k, c, foot);
                string at = "slot " + slot[0] + "," + slot[1];
                Assert.AreEqual(k, pts[0], at + ": from the knot");
                Assert.Less(pts[1].y, k.y, at + ": rising from the knot");
                Assert.AreEqual(foot, Vector2.Distance(pts[pts.Count - 1], c), 0.5f, at + ": cut where it reaches the balloon's foot");
                Assert.Greater(pts[pts.Count - 1].y, c.y, at + ": it comes in from below");
                // - an S: it bends one way, then the other (the turn's sign changes along it)
                var turns = new List<float>();
                for (int i = 1; i < pts.Count - 1; i++)
                {
                    Vector2 a = pts[i] - pts[i - 1], b = pts[i + 1] - pts[i];
                    float z = a.x * b.y - a.y * b.x;
                    if (Mathf.Abs(z) > 1e-3f) turns.Add(Mathf.Sign(z));
                }
                Assert.IsTrue(turns.Contains(1f) && turns.Contains(-1f), at + ": a natural S (it bends both ways)");
            }
        }

        // OT-126: the pilot's Editor offers neither the Arc round the marker nor its Ring turn, nor the Panel + ring recipe; every other
        // option stays, and the rule keeps them for later (the Lab's parity)
        [Test]
        public void ThePilotsEditor_OffersNoArcNoRingTurn_TheRuleKeepsThem()
        {
            foreach (var part in OnTapComposeRule.Parts)
            {
                var offered = OnTapRows.Offered(part).Select(o => o.Key).ToList();
                var expected = part.Options.Select(o => o.Key).Where(k => !(part.Key == OnTapComposeRule.Place && k == "arc") && !(part.Key == OnTapComposeRule.Sub && k == "ringturn"));
                CollectionAssert.AreEqual(expected, offered, part.Name + ": every option but the Arc's");
            }
            CollectionAssert.DoesNotContain(OnTapRows.OfferedRecipes.Select(r => r.Key), "ring", "no Panel + ring recipe");
            Assert.AreEqual(OnTapComposeRule.Recipes.Count - 1, OnTapRows.OfferedRecipes.Count, "the other recipes all offered");
            Assert.IsNotNull(OnTapComposeRule.Def(OnTapComposeRule.Place, "arc"), "the rule keeps the Arc (for later)");
            Assert.IsNotNull(OnTapComposeRule.Def(OnTapComposeRule.Sub, "ringturn"), "the rule keeps Ring turn (for later)");
        }

        // OT-128 / OT-C2: Selected fills the shape in the category's own colour (never the status shade), its icon whole; the ring and the
        // badge are the marker's own (no On tap ring); a wall with no shape takes a circle; no category: nothing to show
        [Test]
        public void TheSelectedMarker_ItsCategorysColour_ItsOwnRingAndBadge()
        {
            var category = new Color(0.8f, 0.3f, 0.2f, 1f);
            var own = new MarkerVisualState
            {
                HasConfiguredCategory = true, Background = SymbolBackgroundState.Hidden, SymbolFill = new Color(0.3f, 0.1f, 0.1f, 1f), IconOpacity = 0.4f,
                ShowRing = true, RingHueColor = Color.green, RingUsesCategoryHue = true, Badge = BadgeSource.Category, BadgeColor = Color.blue,
            };
            var s = MarkerVisualResolver.Selected(own, category);
            Assert.AreEqual(SymbolBackgroundState.Visible, s.Background, "its shape shown");
            Assert.IsTrue(s.DrawShapeFill && s.ShowIcon, "filled, its icon on it");
            Assert.AreEqual(category, s.SymbolFill, "the category's own colour");
            Assert.AreEqual(1f, s.IconOpacity, "the icon whole");
            Assert.AreEqual((own.ShowRing, own.RingHueColor, own.RingUsesCategoryHue, own.Badge, own.BadgeColor), (s.ShowRing, s.RingHueColor, s.RingUsesCategoryHue, s.Badge, s.BadgeColor),
                "OT-C2: the marker's own ring and badge, no On tap ring");
            Assert.AreEqual(MarkerShape.Circle, MarkerVisualResolver.SelectedShape(MarkerShape.None), "no shape: a circle");
            Assert.AreEqual(MarkerShape.Hexagon, MarkerVisualResolver.SelectedShape(MarkerShape.Hexagon), "its own shape");
            own.HasConfiguredCategory = false;
            Assert.AreEqual(own.Background, MarkerVisualResolver.Selected(own, category).Background, "no category: unchanged");
        }

        // OT-22/23/131: each role's ink reads 4.5:1 on its own face in every look the theme draws (the base glass, the Soft and Bold
        // papers, light and dark), the Saved role too; Saved is red: the heart on the glass, the paper itself where the hues are on
        [Test]
        public void EveryRolesInk_ReadsOnItsFace_SavedRedInEveryLook()
        {
            var theme = AssetDatabase.LoadAssetAtPath<ThemeAsset>(FrameworkPaths.ThemeDefaultAsset);
            Assert.IsNotNull(theme);
            foreach (string mode in theme.ModeKeys)
                foreach (string buttons in new[] { null, "buttons-soft", "buttons-bold" })
                {
                    var look = theme.ResolverFor(mode, buttons != null ? new[] { buttons } : null);
                    string at = mode + "/" + (buttons ?? "glass") + ": ";
                    foreach (string role in TsButton.Roles)
                    {
                        Assert.IsTrue(look.TryColour("--ts-role-" + role, out var face), at + role + " resolves");
                        Assert.IsTrue(look.TryColour("--ts-role-" + role + "-ink", out var ink), at + role + "'s ink resolves");
                        // - a glass face (alpha < 1) reads over its own mode's ground at worst: drawn opaque here, the scene test measures as drawn
                        face.a = 1f;
                        Assert.GreaterOrEqual(UIAccessibility.ContrastRatio(ink, face), 4.5f, at + role + "'s ink on its face");
                    }
                    look.TryColour("--ts-role-saved", out var saved);
                    look.TryColour("--ts-role-saved-ink", out var savedInk);
                    Assert.IsTrue(IsRed(buttons == null ? savedInk : saved), at + "Saved is red (" + (buttons == null ? "the heart" : "the paper") + ")");
                }
        }

        private static bool IsRed(Color c)
        {
            Color.RGBToHSV(c, out float h, out float s, out _);
            return (h < 15f / 360f || h > 335f / 360f) && s > 0.5f;
        }
    }
}
