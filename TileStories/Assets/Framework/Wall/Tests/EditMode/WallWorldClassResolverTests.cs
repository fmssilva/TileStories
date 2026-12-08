// The world class resolver's order, field by field, and the stored cells
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The world container's data (WP-35, WP-39, WP-46, WP-60, WP-67): a client's class = its cell > the wall's world.json > the App tab's
    // app/world.json > the framework's class, field by field (the Lab's world.js worldClassOf, worldRule, worldGuide, worldChanged); empty =
    // -1 or ""; the stored records read back the same, a missing file or field reads as empty; a wall's old definition moves to the app
    [Category("Wall")]
    public class WallWorldClassResolverTests
    {
        private static WorldClassEntry Panel(WorldCell cell = null, WorldDocument wall = null) => WorldClassResolver.Of(WorldClasses.Panel, cell, wall);

        [Test]
        public void EmptyCellAndRules_AreTheFrameworksClass_EveryField()
        {
            foreach (var d in WorldClasses.All)
            {
                var r = WorldClassResolver.Of(d.Key, new WorldCell(), new WorldDocument());
                Assert.AreEqual((d.Key, d.TurnMode, d.Cm, d.Min, d.Max, d.Hide, d.LineCm), (r.Key, r.TurnMode, r.Cm, r.Min, r.Max, r.Hide, r.LineCm), d.Key);
                Assert.AreEqual(d.TurnMode == WorldTurnMode.Cap ? 30 : (double?)null, r.TurnCap, d.Key + ": a capped class takes 30");
            }
            Assert.AreEqual(Panel().TurnCap, Panel(new WorldCell(), new WorldDocument()).TurnCap, "a null cell or document = all empty");
            Assert.IsNull(WorldClassResolver.Of("nothing"), "an unknown class: none");
        }

        [Test]
        public void TheTurnCap_CellOverTheWallsRuleOverThirty()
        {
            var wall = new WorldDocument { turn_cap = 10 };
            Assert.AreEqual(10, Panel(null, wall).TurnCap, "the wall's rule over the code's 30");
            Assert.AreEqual(20, Panel(new WorldCell { turn_cap = 20 }, wall).TurnCap, "the client's own over the wall's rule");
            Assert.AreEqual(0, Panel(new WorldCell { turn_cap = 0 }, wall).TurnCap, "0 is a value: lies flat, never inherits");
            Assert.IsNull(Panel(new WorldCell { turn_mode = "face", turn_cap = 20 }, wall).TurnCap, "an uncapped mode has no cap");
            Assert.AreEqual(WorldTurnMode.Face, Panel(new WorldCell { turn_mode = "face" }).TurnMode);
            Assert.AreEqual(WorldTurnMode.Cap, Panel(new WorldCell { turn_mode = "sideways" }).TurnMode, "an unknown mode reads as the class's");
        }

        [Test]
        public void UnderAControl_CellOverTheWallsRuleOverTheClasses()
        {
            var wall = new WorldDocument { hide = "stay" };
            Assert.AreEqual(WorldHide.Stay, Panel(null, wall).Hide, "the wall's rule over the panel's Hide");
            Assert.AreEqual(WorldHide.Stay, WorldClassResolver.Of(WorldClasses.Line, null, wall).Hide, "every class takes it: the line's Fade too");
            Assert.AreEqual(WorldHide.Fade, Panel(new WorldCell { hide = "fade" }, wall).Hide, "the client's own over the wall's rule");
            Assert.AreEqual(WorldHide.Hide, Panel(new WorldCell { hide = "?" }, new WorldDocument { hide = "?" }).Hide, "unknown words read as the class's");
        }

        [Test]
        public void SizeAndLine_TheCellOverTheClass_InTheClassesUnits()
        {
            var r = Panel(new WorldCell { size_cm = 90, size_min = 10, size_max = 50, line_cm = 40 }, new WorldDocument { turn_cap = 5 });
            Assert.AreEqual((90.0, 10.0, WorldUnit.Percent, 50.0, WorldUnit.Percent, 40.0), (r.Cm.Value, r.Min.Value.Value, r.Min.Value.Unit, r.Max.Value.Value, r.Max.Value.Unit, r.LineCm.Value));
            var marker = WorldClassResolver.Of(WorldClasses.Marker, new WorldCell { size_max = 80, line_cm = 40 });
            Assert.AreEqual((80.0, WorldUnit.Px), (marker.Max.Value.Value, marker.Max.Value.Unit), "a class with no max takes px");
            Assert.IsNull(marker.LineCm, "only a panel has a line");
            Assert.AreEqual(0, Panel(new WorldCell { size_cm = 0 }).Cm, "0 is a value");
        }

        [Test]
        public void WhatACellChanges_InWords_AndTheBandsMargin()
        {
            CollectionAssert.IsEmpty(WorldClassResolver.Changed(WorldClasses.Panel, new WorldCell()));
            CollectionAssert.AreEqual(new[] { "turn: face", "turn up to 20 deg", "45 cm", "at least 10 %", "at most 300 %", "stays under controls", "line 40 cm" },
                WorldClassResolver.Changed(WorldClasses.Panel, new WorldCell { turn_mode = "face", turn_cap = 20, size_cm = 45, size_min = 10, size_max = 300, hide = "stay", line_cm = 40 }));
            CollectionAssert.AreEqual(new[] { "0.5 cm" }, WorldClassResolver.Changed(WorldClasses.Line, new WorldCell { size_cm = 0.5f, line_cm = 9 }), "a line has no line");
            Assert.AreEqual(16, WorldClassResolver.MarginOf(null));
            Assert.AreEqual(16, WorldClassResolver.MarginOf(new WorldDocument()), "empty: the theme's space-4");
            Assert.AreEqual(24, WorldClassResolver.MarginOf(new WorldDocument { band_margin = 24 }));
        }

        [Test]
        public void FourLevels_TheClientOverTheWallOverTheAppOverTheCode_FieldByField()
        {
            var app = new AppWorldDocument { turn_cap = 12, hide = "fade", band_margin = 30, guide_squeeze_m = 1.5f, guide_burst_m = 3 };
            app.classes.panel.size_cm = 80;
            app.classes.panel.line_cm = 50;
            app.classes.panel.turn_cap = 25;
            var wall = new WorldDocument { band_margin = 20 };
            wall.classes.panel.size_cm = 70;
            var cell = new WorldCell { line_cm = 40 };
            // - code: nothing set anywhere
            var code = WorldClassResolver.Of(WorldClasses.Panel);
            Assert.AreEqual((60.0, 60.0, 30.0, WorldHide.Hide), (code.Cm.Value, code.LineCm.Value, code.TurnCap.Value, code.Hide), "code");
            // - app: its class row over its rules over the code
            var a = WorldClassResolver.Of(WorldClasses.Panel, null, null, app);
            Assert.AreEqual((80.0, 50.0, 25.0, WorldHide.Fade), (a.Cm.Value, a.LineCm.Value, a.TurnCap.Value, a.Hide), "the App tab's row, then its rules");
            Assert.AreEqual(12, WorldClassResolver.Of(WorldClasses.Object3D, null, null, app).TurnCap, "a class with no row of its own: the app's rule");
            // - wall: its row over the app's; what it leaves empty the app's
            var w = WorldClassResolver.Of(WorldClasses.Panel, null, wall, app);
            Assert.AreEqual((70.0, 50.0, 25.0), (w.Cm.Value, w.LineCm.Value, w.TurnCap.Value), "the wall's row over the App tab's");
            // - client: its own over everything
            var c = WorldClassResolver.Of(WorldClasses.Panel, cell, wall, app);
            Assert.AreEqual((70.0, 40.0), (c.Cm.Value, c.LineCm.Value), "the client's own line over the App tab's");
            // - a class row's cap beats a lower level's rule; the wall's rule beats the app's rule
            var wallRule = new WorldDocument { turn_cap = 8 };
            Assert.AreEqual(25, WorldClassResolver.Of(WorldClasses.Panel, null, wallRule, app).TurnCap, "the App tab's row over the wall's rule");
            Assert.AreEqual(8, WorldClassResolver.Of(WorldClasses.Object3D, null, wallRule, app).TurnCap, "the wall's rule over the App tab's rule");
            // - the rules: margin and guide, wall > app > code
            Assert.AreEqual(20, WorldClassResolver.MarginOf(wall, app));
            Assert.AreEqual(30, WorldClassResolver.MarginOf(new WorldDocument(), app));
            Assert.AreEqual((1.5, 3.0), WorldClassResolver.GuideOf(null, app));
            Assert.AreEqual((2.0, 4.0), WorldClassResolver.GuideOf(null, null), "the code's 2 m and 4 m");
            Assert.AreEqual((2.0, 4.0), WorldClassResolver.GuideOf(new WorldDocument { guide_burst_m = 1 }, app), "a burst not past its squeeze: the code's pair");
        }

        // WP-105: a client's own Guiding cell, per field, over the wall's, the App tab's and the code's; what it changes in words
        [Test]
        public void GuideOf_TheClientsCell_WinsPerField_OverWallAppAndCode()
        {
            var app = new AppWorldDocument { guide_squeeze_m = 1.5f, guide_burst_m = 3 };
            var wall = new WorldDocument { guide_burst_m = 5 };
            Assert.AreEqual((1.5, 5.0), WorldClassResolver.GuideOf(wall, app, new WorldCell()), "an empty cell: the wall's burst, the App tab's squeeze");
            Assert.AreEqual((2.5, 5.0), WorldClassResolver.GuideOf(wall, app, new WorldCell { guide_squeeze_m = 2.5f }), "its own squeeze, the wall's burst");
            Assert.AreEqual((2.5, 8.0), WorldClassResolver.GuideOf(wall, app, new WorldCell { guide_squeeze_m = 2.5f, guide_burst_m = 8 }), "both its own");
            Assert.AreEqual((3.0, 6.0), WorldClassResolver.GuideOf(null, null, new WorldCell { guide_squeeze_m = 3, guide_burst_m = 6 }), "its own over the code's");
            Assert.AreEqual((2.0, 4.0), WorldClassResolver.GuideOf(wall, app, new WorldCell { guide_squeeze_m = 6 }), "a squeeze past the burst: the code's pair");
            var cell = new WorldCell { guide_burst_m = 7 };
            Assert.IsFalse(cell.IsEmpty, "a Guiding value counts as the cell's own");
            CollectionAssert.Contains(WorldClassResolver.Changed(WorldClasses.Panel, cell), "bursts at 7 m");
        }

        [Test]
        public void AWallsOldDefinition_MovesToTheApp_OnceAndOnlyWhenTheAppHasNone()
        {
            var old = new WorldDocument { turn_cap = 15, hide = "stay" };
            old.classes.panel.size_cm = 45;
            var docs = new WallDocumentSet();
            docs.Records[WallRegistrations.World.Id] = old;
            Assert.IsTrue(WorldDocumentMove.Apply(docs), "a wall that sets values and no app/world.json: moved");
            var app = (AppWorldDocument)docs.Records[WallRegistrations.AppWorld.Id];
            Assert.AreEqual((15f, "stay", 45f, "app.world"), (app.turn_cap, app.hide, app.classes.panel.size_cm, app.format), "the same values, the app's");
            Assert.IsTrue(((WorldDocument)docs.Records[WallRegistrations.World.Id]).IsEmpty, "the wall's emptied: it only overrides now");
            Assert.AreEqual(45, WorldClassResolver.Of(WorldClasses.Panel, null, (WorldDocument)docs.Records[WallRegistrations.World.Id], app).Cm, "what the visitor sees is unchanged");
            Assert.IsFalse(WorldDocumentMove.Apply(docs), "once: the app has its file now");

            var both = new WallDocumentSet();
            both.Records[WallRegistrations.World.Id] = new WorldDocument { turn_cap = 5 };
            both.Records[WallRegistrations.AppWorld.Id] = new AppWorldDocument { turn_cap = 20 };
            Assert.IsFalse(WorldDocumentMove.Apply(both), "an app with its file is never touched");
            Assert.AreEqual(5, ((WorldDocument)both.Records[WallRegistrations.World.Id]).turn_cap, "the wall's override stays");
            var empty = new WallDocumentSet();
            empty.Records[WallRegistrations.World.Id] = new WorldDocument();
            Assert.IsFalse(WorldDocumentMove.Apply(empty), "an empty world.json: nothing to move (LivingRoom, Panorama today)");
        }

        [Test]
        public void TheStoredCells_ReadBackTheSame_AndAMissingFieldOrFileIsEmpty()
        {
            var doc = new WorldDocument { band_margin = 24, turn_cap = 15, hide = "fade" };
            Assert.AreEqual(JsonUtility.ToJson(doc), JsonUtility.ToJson(JsonUtility.FromJson<WorldDocument>(JsonUtility.ToJson(doc))), "round trip");
            var old = JsonUtility.FromJson<WorldDocument>("{\"format\":\"world\",\"version\":1}");
            Assert.AreEqual((-1f, -1f, ""), (old.band_margin, old.turn_cap, old.hide), "a missing field reads empty");
            var tap = JsonUtility.FromJson<OnTapSettings>("{}");
            Assert.IsFalse(WorldCell.IsSet(tap.world.size_cm) || WorldCell.IsSet(tap.world.turn_mode), "On tap's cell: empty until set");
            var card = JsonUtility.FromJson<CardSettings>("{\"enabled\":true}");
            Assert.IsFalse(WorldCell.IsSet(card.on_the_wall.world.line_cm) || WorldCell.IsSet(card.on_the_wall.line.hide), "an older card.json: empty cells");

            WorldDocument none = null;
            var read = new WallDocuments("__NoSuchWall", new AuthoringWallDataSource()).Read(WallRegistrations.World, r => none = r);
            while (read.MoveNext()) { }
            Assert.AreEqual(JsonUtility.ToJson(new WorldDocument()), JsonUtility.ToJson(none), "no world.json: every rule empty = the framework's");
            AppWorldDocument noApp = null;
            read = new WallDocuments("__NoSuchWall", new AuthoringWallDataSource()).Read(WallRegistrations.AppWorld, r => noApp = r);
            while (read.MoveNext()) { }
            Assert.IsTrue(noApp != null && noApp.IsEmpty && noApp.format == "app.world", "no app/world.json: every field empty = the framework's");
            var full = new AppWorldDocument { guide_squeeze_m = 2.5f };
            full.classes.object3d.size_cm = 120;
            var back = JsonUtility.FromJson<AppWorldDocument>(JsonUtility.ToJson(full));
            Assert.AreEqual((2.5f, 120f, -1f), (back.guide_squeeze_m, back.classes.object3d.size_cm, back.classes.azu.size_cm), "the app's classes read back");
        }
    }
}
