// The world layers: typed list, band numbers, Seat, the panel's number.
// WorldStackRule.Layers is one row per WorldLayerId (= _app-tab 4b); every number fits a sorting order (int16), the ranges never overlap and run in the table's order; WorldLayers.Seat writes the row's number once and tags the drawer.
// The panel lift: Classes › Wall panel › In front of the wall (classes.panel.lift_cm), empty = WorldDepth.PanelCm; On tap reads it, capped at its 12 cm (U-WORLD-LAYERS-1).
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WorldLayersTests
    {
        [Test]
        public void TheTypedList_OneRowAnId_NamedOnce_TheScreenFirst()
        {
            var ids = WorldStackRule.Layers.Select(l => l.Id).ToArray();
            CollectionAssert.AreEqual(System.Enum.GetValues(typeof(WorldLayerId)), ids, "front to back, one row an id");
            CollectionAssert.AllItemsAreUnique(WorldStackRule.Layers.Select(l => l.Name), "each row named once");
            Assert.IsTrue(WorldStackRule.Layers.Take(5).All(l => l.By == LayerBy.Screen) && WorldStackRule.Layers.Skip(5).All(l => l.By != LayerBy.Screen), "every screen row over every world row");
            Assert.AreEqual(LayerBy.Surface, WorldStackRule.Row(WorldLayerId.Surface).By);
            Assert.AreEqual(LayerBy.Opaque, WorldStackRule.Row(WorldLayerId.Opaque3D).By);
            StringAssert.Contains(WallRegistrations.Labels, WorldStackRule.Row(WorldLayerId.Markers).Setting, "the visitor's keys hide whole rows, from the registry");
            StringAssert.Contains("In front of the wall", WorldStackRule.Row(WorldLayerId.WallPanel).Row, "the panel's number lives in its class row");
        }

        [Test]
        public void TheBands_FitASortingOrder_NeverOverlap_RunInTheTablesOrder()
        {
            var numbered = WorldStackRule.Layers.Where(l => WorldStackRule.Numbered(l.Id)).Select(l => (l.Id, R: WorldStackRule.Range(l.Id))).ToList();
            foreach (var (id, r) in numbered)
            {
                Assert.That(r.x, Is.InRange((int)short.MinValue, (int)short.MaxValue), id + ": a sorting order is an int16");
                Assert.That(r.y, Is.InRange(r.x, (int)short.MaxValue), id + ": its range");
            }
            var bands = numbered.Where(n => WorldStackRule.Row(n.Id).By != LayerBy.Depth).ToList();
            for (int i = 1; i < bands.Count; i++)
                Assert.Greater(bands[i - 1].R.x, bands[i].R.y, bands[i - 1].Id + " over " + bands[i].Id + ", no overlap");
            var depth = WorldStackRule.Range(WorldLayerId.Markers);
            Assert.Less(depth.y, WorldStackRule.Held, "the deepest depth step under the held piece");
            Assert.Greater(depth.x, WorldStackRule.LineCore, "every depth over the lines");
            Assert.Less(WorldStackRule.Range(WorldLayerId.Surface).y, WorldStackRule.LineHalo, "the surface under the lines");
            Assert.Greater(WorldStackRule.Range(WorldLayerId.Surface).x, WorldStackRule.Wall, "over the wall photo");
            Assert.AreEqual(WorldStackRule.Surface + 4 * (int)WallSurfaceStep.SeeThrough, WorldStackRule.Order(WorldLayerId.Surface, 0, (int)WallSurfaceStep.SeeThrough), "See through the top step of the surface");
            Assert.IsFalse(WorldStackRule.Numbered(WorldLayerId.Opaque3D), "opaque 3D: the depth buffer, no number");
            Assert.IsFalse(WorldStackRule.Numbered(WorldLayerId.WorldScreen), "a screen row has no world number");
        }

        [Test]
        public void TheOrder_IsTheRulesOwn_ForEveryRow()
        {
            Assert.AreEqual(WorldStackRule.Mark(5f) + WorldStackRule.MarkRank, WorldStackRule.Order(WorldLayerId.Markers, 5f, WorldStackRule.MarkRank), "a marker one over its leader line");
            Assert.AreEqual(WorldStackRule.Mark(5f), WorldStackRule.Order(WorldLayerId.Markers, 5f, WorldStackRule.LeaderRank), "the leader line at its marker's step");
            var held = new StackPiece(0, false, true);
            var laid = new StackPiece(0, true, false);
            var floating = new StackPiece(0, false, false, 12f);
            foreach (var p in new[] { held, laid, floating })
                for (int rank = 0; rank < WorldStackRule.Ranks; rank++)
                    Assert.AreEqual(WorldStackRule.Piece(p, rank), WorldStackRule.Order(WorldStackRule.LayerOf(p), p.Cm, rank), WorldStackRule.LayerOf(p) + " rank " + rank);
            Assert.AreEqual(WorldStackRule.LineHalo, WorldStackRule.Order(WorldLayerId.Lines, 0, 0));
            Assert.AreEqual(WorldStackRule.LineCore, WorldStackRule.Order(WorldLayerId.Lines, 0, 1));
            Assert.AreEqual(WorldStackRule.Panel, WorldStackRule.Order(WorldLayerId.WallPanel));
            Assert.Greater(WorldStackRule.Order(WorldLayerId.Helpers3D), WorldStackRule.Panel, "the 3D helpers over the panel");
            Assert.Less(WorldStackRule.Order(WorldLayerId.Helpers3D), WorldStackRule.Controls, "under the move arrows");
        }

        [Test]
        public void Seat_WritesTheRowsNumberOnce_TagsTheDrawer_TheShadowJustUnder_OpaqueOnlyTagged()
        {
            var go = new GameObject("seat");
            var shadow = new GameObject("shadow");
            var canvasGo = new GameObject("canvas");
            try
            {
                var r = go.AddComponent<MeshRenderer>();
                Assert.AreEqual(WorldStackRule.Order(WorldLayerId.FloatingPieces, 12f, 1), WorldLayers.Seat(r, WorldLayerId.FloatingPieces, 12f, 1));
                Assert.AreEqual(WorldStackRule.Order(WorldLayerId.FloatingPieces, 12f, 1), r.sortingOrder);
                Assert.AreEqual(WorldLayerId.FloatingPieces, go.GetComponent<WorldLayerTag>().Layer, "tagged");
                WorldLayers.Seat(r, WorldLayerId.HeldPiece);
                Assert.AreEqual(1, go.GetComponents<WorldLayerTag>().Length, "one tag, retagged");
                Assert.AreEqual(WorldLayerId.HeldPiece, go.GetComponent<WorldLayerTag>().Layer);
                var s = shadow.AddComponent<MeshRenderer>();
                WorldLayers.Seat(s, WorldLayerId.HeldPiece, under: true);
                Assert.AreEqual(r.sortingOrder - 1, s.sortingOrder, "the shadow just under its body");
                var c = canvasGo.AddComponent<Canvas>();
                WorldLayers.Seat(c, WorldLayerId.Markers, 5f, WorldStackRule.MarkRank);
                Assert.AreEqual(WorldStackRule.Order(WorldLayerId.Markers, 5f, WorldStackRule.MarkRank), c.sortingOrder);
                r.sortingOrder = 3;
                WorldLayers.Seat(r, WorldLayerId.Opaque3D);
                Assert.AreEqual(3, r.sortingOrder, "opaque 3D: tagged only");
                Assert.AreEqual(WorldLayerId.Opaque3D, go.GetComponent<WorldLayerTag>().Layer);
                Assert.Throws<System.ArgumentException>(() => WorldLayers.Seat(r, WorldLayerId.ScreenUi), "a screen row has no world drawer");
                var wall = new GameObject("wall").transform;
                wall.rotation = Quaternion.Euler(0, 30, 0);
                var p = WorldLayers.Place(wall, Vector3.one, 10f);
                Assert.AreEqual(10f, WorldDepth.Cm(p, Vector3.one, wall.forward), 1e-3f, "Place stands a point its cm in front of the wall");
                Object.DestroyImmediate(wall.gameObject);
            }
            finally
            {
                Object.DestroyImmediate(go);
                Object.DestroyImmediate(shadow);
                Object.DestroyImmediate(canvasGo);
            }
        }

        [Test]
        public void ThePanelsNumber_Empty10_TheAppTab_TheWallWins_LoadsFromJson_OnTapReadsItCapped()
        {
            Assert.AreEqual(10f, WorldDepth.PanelCm);
            Assert.AreEqual(WorldDepth.PanelCm, WorldClassResolver.PanelCmOf(null, null), "empty: 10 cm, no migration");
            var app = JsonUtility.FromJson<AppWorldDocument>("{\"classes\":{\"panel\":{\"lift_cm\":14}}}");
            Assert.AreEqual(14f, app.classes.panel.lift_cm, 1e-6, "classes.panel.lift_cm loads");
            var wall = new WorldDocument();
            Assert.AreEqual(14f, WorldClassResolver.PanelCmOf(wall, app), "the App tab's");
            wall.classes.panel.lift_cm = 6f;
            Assert.AreEqual(6f, WorldClassResolver.PanelCmOf(wall, app), "the wall's wins");
            Assert.AreEqual(WorldDepth.MarkerCm, WorldClassResolver.MarkerCmOf(wall, app), "the marker's own cell untouched");
            CollectionAssert.Contains(WorldClassResolver.Changed(WorldClasses.Panel, wall.classes.panel), "6 cm in front of the wall", "the collapsed row names it");
            StringAssert.Contains("lift 14 cm", OnTapRows.WidthsLine(14f), "2.7's declarations line reads the panel's number");
            Assert.AreEqual(6, OnTapDepthRule.Of("lifted", default(TapFacing), 0, 0, 0, 1, null, null, 6).Z, 1e-6, "On tap lifts by the panel's number");
            Assert.AreEqual(OnTapDecl.LiftMaxCm, OnTapDepthRule.Of("lifted", default(TapFacing), 0, 0, 0, 1, null, null, 20).Z, 1e-6, "capped at On tap's 12 cm");
            Assert.AreEqual(WorldDepth.PanelCm, OnTapDepthRule.Of("lifted", default(TapFacing), 0, 0, 0, 1, null).Z, 1e-6, "empty: 10 cm");
        }
    }
}
