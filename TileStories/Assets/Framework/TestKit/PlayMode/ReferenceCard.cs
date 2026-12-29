using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Tests
{
    // The card fixtures in one place.
    // the golden card and the role cards. A test reaches a block by its kind (BlockOf), never by a typed block key; ReferenceCardTests keeps the golden card whole.
    public static class ReferenceCard
    {
        public const string Golden = "painting";
        public const string SecondCard = "lamp";

        public static class Edge
        {
            public const string VideoLoopHero = "lamp_military";
            public const string TurntableHero = "lamp_religious";
            public const string NoHeader = "lamp_residential";
            public const string NoCard = "lamp_infrastructure";
            public const string EmptyPoint = "camera";
        }

        public static readonly IReadOnlyDictionary<string, string> KeptOffTheGoldenCard = new Dictionary<string, string>
        {
            { BuiltInBlocks.NavContentsKind, "Contents, kept for a later rebuild (_3.3 TODOs); its edge card is Edge.NoHeader" },
            { BuiltInBlocks.AnimateKind, "Animate, drawn by no card until its page (U-MD9b part 2); the golden card takes it then" },
        };

        public static WallConfigData Config() => TestWall.Load();

        public static POIData GoldenPoi(WallConfigData config = null) => (config ?? Config()).pois.Single(p => p.id == Golden);

        public static string BlockOf(string kind, string look = null) => BlockOf(GoldenPoi(), kind, look);

        public static string BlockOf(POIData poi, string kind, string look = null)
        {
            var blocks = (poi.card?.blocks ?? new List<BlockInstanceData>()).Where(b => b.kind == kind).ToList();
            if (look != null) blocks = blocks.Where(b => LookOf(b) == look).ToList();
            if (blocks.Count == 1) return blocks[0].key;
            if (blocks.Count > 1 && look == null && BlockRegistry.Shared.TryGet(kind, out var definition))
            {
                var atDefault = blocks.Where(b => LookOf(b) == definition.DefaultVariant).ToList();
                if (atDefault.Count == 1) return atDefault[0].key;
            }
            Assert.Fail($"{PlaceText.EditorName(poi)} has {blocks.Count} {kind} block(s){(look != null ? " in the " + look + " look" : "")}: " +
                (blocks.Count == 0 ? "add one to its card, or pick another kind" : "name a look"));
            return null;
        }

        public static string LookOf(BlockInstanceData block) =>
            !string.IsNullOrEmpty(block.variant) ? block.variant
                : BlockRegistry.Shared.TryGet(block.kind, out var definition) ? definition.DefaultVariant : "";

        public static WallConfigData WithArAlone(WallConfigData config)
        {
            var nav = config.card_settings.navigation;
            var rows = NavBarRule.DefaultRows(nav, BlockRegistry.Shared);
            rows.Single(r => r.families.Contains(BuiltInFamilies.Ar)).families.Remove(BuiltInFamilies.Ar);
            rows.Add(new CardNavBarItem { key = BuiltInFamilies.Ar, families = new List<string> { BuiltInFamilies.Ar } });
            nav.bar.items = rows;
            var lamp = config.pois.Single(p => p.id == SecondCard).card.blocks;
            lamp.RemoveAll(block => block.kind == BuiltInBlocks.ShowOnWallKind);
            return config;
        }
    }
}
