// The Wall life kit's one entry, content only.
// WallLife.Play(recipe, target, cue), never a look parameter or field. Every recipe but R8 has targets and materials; a use built the 3.3.5 way (a seed look), by role (3.1.5) or as an item preset reaches the same entry.
// An item plays on its host through the real entry, on a bare session (inactive: no AR, no wall data), and leaves nothing behind.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WallLifeKitEntryTests
    {
        private GameObject _wall, _host;
        private WallSession _session;
        private Texture2D _picture;

        [SetUp]
        public void SetUp()
        {
            _wall = new GameObject("kit entry wall");
            _wall.SetActive(false);
            _session = _wall.AddComponent<WallSession>();
            _host = new GameObject("kit entry item");
            _picture = new Texture2D(8, 8);
        }

        [TearDown]
        public void TearDown()
        {
            EffectDirector.Of(_session)?.Life.StopAll();
            UnityEngine.Object.DestroyImmediate(_host);
            UnityEngine.Object.DestroyImmediate(_wall);
            UnityEngine.Object.DestroyImmediate(_picture);
        }

        private static readonly Type[] Content = { typeof(string), typeof(LifeTarget), typeof(EffectUse), typeof(WallSession) };

        [Test]
        public void TheEntry_TakesContentOnly_NoLookParameterOrField()
        {
            var plays = typeof(WallLife).GetMethods().Where(m => m.IsStatic && m.ReturnType == typeof(LifeHandle)).ToList();
            CollectionAssert.AreEqual(new[] { "Play", "Play" }, plays.Select(m => m.Name), "one entry (recipe + target + cue) and its use form");
            foreach (var m in plays)
                foreach (var p in m.GetParameters())
                    CollectionAssert.Contains(Content, p.ParameterType, m + ": " + p.Name + " is not content");
            var looks = new[] { typeof(Color), typeof(float), typeof(double), typeof(int), typeof(LifeLook), typeof(Material) };
            foreach (var f in typeof(LifeTarget).GetFields())
                CollectionAssert.DoesNotContain(looks, f.FieldType, "LifeTarget." + f.Name + " would be a look");
            Assert.IsFalse(typeof(LifeTarget).GetMethods().Where(m => m.IsStatic).SelectMany(m => m.GetParameters()).Any(p => looks.Contains(p.ParameterType)),
                "no target is built with a look value");
        }

        [Test]
        public void EveryRecipeButR8_HasTargetsAndMaterials_AndEveryTargetKindIsServed()
        {
            var codes = LifeRecipeRule.All.Select(r => r.Code).Distinct().ToList();
            CollectionAssert.AreEquivalent(new[] { "R1", "R2", "R3", "R4", "R5", "R6", "R7", "R9", "R10", "R11", "R10+R4" }, codes, "R8 waits for U-WL-MORE");
            foreach (var r in LifeRecipeRule.All)
            {
                Assert.IsNotEmpty(r.Targets, r.Id);
                Assert.IsNotEmpty(r.Materials, r.Id);
                Assert.IsNotEmpty(r.Still, r.Id + ": its still (Reduced, thumbnails)");
                Assert.AreSame(r, LifeRecipeRule.Of(r.Id));
            }
            foreach (LifeTargetKind k in Enum.GetValues(typeof(LifeTargetKind)))
                Assert.IsTrue(LifeRecipeRule.All.Any(r => r.On(k)), k + ": some recipe plays on it");
            Assert.AreEqual(LifeRecipeRule.All.Count, LifeRecipeRule.All.Select(r => r.Id).Distinct().Count(), "one id each");
        }

        [Test]
        public void AUseBuiltThe335Way_ASeedLook_ReachesItsRecipe_TheAnchorItsTarget()
        {
            var seeds = new[] { ("wl_colour", LifeRecipeRule.Colour), ("wl_curtain", LifeRecipeRule.Wind), ("wl_lanterns", LifeRecipeRule.Lights),
                ("wl_flow_river", LifeRecipeRule.River), ("wl_window", LifeRecipeRule.Highlight), ("wl_golden", LifeRecipeRule.Dusk) };
            foreach (var (look, recipe) in seeds)
            {
                Assert.IsTrue(WallLifeLooks.Seed.Any(l => l.id == look), "precondition: " + look + " is a seed look");
                Assert.AreEqual(recipe, LifeRecipeRule.OfSeed(look)?.Id, look);
            }
            LifeShapes.Of(_session).Lay(new WallShape { key = "z1", type = "rect" });
            EffectUse Use(string anchor) => new EffectUse { id = "u", look = "wl_colour", cue = "moment", placement = new EffectPlacement { anchor = anchor } };
            Assert.AreEqual((LifeTargetKind.Zone, "z1"), (WallLife.TargetOf(Use("z1"), "p", _session).Kind, WallLife.TargetOf(Use("z1"), "p", _session).Id), "a zone anchor");
            Assert.AreEqual((LifeTargetKind.Place, "p"), (WallLife.TargetOf(Use(""), "p", _session).Kind, WallLife.TargetOf(Use(""), "p", _session).Id), "on a place");
            Assert.AreEqual(LifeTargetKind.Wall, WallLife.TargetOf(Use("nowhere"), "", _session).Kind, "the wall");
            Assert.IsNull(WallLife.Play(new EffectUse { id = "x", look = "wl_birds" }, "", _session), "an agent is not the kit's (U-WL-MORE)");
        }

        [Test]
        public void ARole_NamesItsRecipe_The315Way_EverySeedRoleIsRead()
        {
            string[] By(string role) => LifeRecipeRule.All.Where(r => r.Roles.Contains(role)).Select(r => r.Id).ToArray();
            CollectionAssert.AreEqual(new[] { LifeRecipeRule.Lights }, By(LifeRecipeRule.Window));
            CollectionAssert.AreEqual(new[] { LifeRecipeRule.Lights }, By(LifeRecipeRule.Lamp));
            CollectionAssert.AreEqual(new[] { LifeRecipeRule.Wind }, By(LifeRecipeRule.Tree));
            CollectionAssert.AreEqual(new[] { LifeRecipeRule.River }, By(LifeRecipeRule.RiverRole));
            CollectionAssert.AreEqual(new[] { LifeRecipeRule.Out }, By(LifeRecipeRule.Piece));
            var read = LifeRecipeRule.All.SelectMany(r => r.Roles).Concat(WallLife.Painted).ToList();
            foreach (var role in WallLifeLooks.Seed.SelectMany(l => l.knobs.Where(k => k.key == "roles")).SelectMany(k => k.value.Split(',')))
                CollectionAssert.Contains(read, role, "the seed's role " + role + " is one the kit draws");
        }

        [Test]
        public void AnItemPreset_PlaysOnTheItemsHost_ThroughTheSameEntry_AndStops()
        {
            var item = LifeTarget.Item(_session, _picture, _host.transform, new Vector2(20, 30));
            Assert.IsNull(WallLife.Play(LifeRecipeRule.Quake, item), "a quake is the wall's, never an item's");
            Assert.IsNull(WallLife.Play("r8", item), "no such recipe");
            foreach (string preset in new[] { LifeRecipeRule.Highlight, LifeRecipeRule.Out, LifeRecipeRule.PaintVivid })
            {
                var h = WallLife.Play(preset, item);
                Assert.IsNotNull(h, preset + ": animation.preset = the recipe id");
                Assert.AreSame(_host.transform, h.Root.transform.parent, preset + ": drawn on the item's host");
                Assert.Greater(h.Pieces.Count, 0, preset + ": pieces");
                Assert.IsTrue(h.Renderers().All(r => r.sharedMaterial != null), preset + ": every piece has its kit material");
                CollectionAssert.Contains(EffectDirector.Of(_session).Life.Handles, h, preset + ": on the session's clock");
                Assert.IsNotNull(h.Look, preset + ": the look is the tokens'");
                h.Stop();
                Assert.AreEqual(0, _host.transform.childCount, preset + ": Stop takes every piece away");
            }
        }
    }
}
