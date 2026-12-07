// The world class resolver's order, field by field, and the stored cells
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The world container's data (WP-35, WP-39, WP-46, WP-60): a client's class = its cell > the wall's world.json > the framework's class,
    // field by field (the Lab's world.js worldClassOf, worldChanged); empty = -1 or ""; the stored records read back the same and a
    // missing file or field reads as empty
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
        }
    }
}
