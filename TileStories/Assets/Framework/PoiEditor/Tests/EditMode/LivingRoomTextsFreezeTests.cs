using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    // LivingRoom's card texts against the freeze taken before they became cells (M2a3 part 3 step 0,
    // Data/Words/livingroom_texts_v1.json: every stored {lang, value} text and what the v1 reader showed in EN and PT, the old chain
    // filling a missing language from another). The wall is loaded through the POI Editor's own load, so an older file migrates first.
    [Category("PoiEditor")]
    public class LivingRoomTextsFreezeTests
    {
        private const string DataFolder = "Assets/Apps/LivingRoom/Data";
        private const string FreezeFile = "Assets/Framework/PoiEditor/Tests/EditMode/Data/Words/livingroom_texts_v1.json";

        [Serializable] private class Frozen { public string fallback; public List<FrozenText> texts = new(); }
        [Serializable] private class FrozenEntry { public string lang; public string value; }
        [Serializable]
        private class FrozenText
        {
            public string file, place, block, field, sub, list, en, pt, shared;
            public int item, n;
            public List<FrozenEntry> stored = new();
            public override string ToString() =>
                file + " > " + (place != "" ? block + " > " : "") + field + (item >= 0 ? "[" + item + "]." + sub : "") + " (" + list + ")";
        }

        private static Frozen Freeze() => JsonUtility.FromJson<Frozen>(File.ReadAllText(FreezeFile));

        private static WallConfigData LivingRoom()
        {
            var load = WallDataStore.LoadAuthoring(DataFolder, null);
            Assert.IsEmpty(load.Refused, "LivingRoom loads");
            return load.Config;
        }

        // The live word cells a frozen text names (null when it is gone)
        private static List<ScopeCell> Live(WallConfigData config, FrozenText t)
        {
            switch (t.list)
            {
                case "definition": return config.card_settings.glossary.FirstOrDefault(g => g.term == t.field)?.definition;
                case "label_by_language": return config.category_styles.FirstOrDefault(c => c.key == t.field)?.label;   // - folded into the label's cells (markers 3)
                case "label": return config.card_settings.navigation.bar.items.FirstOrDefault(i => i.key == t.field)?.label;
            }
            var block = config.pois.FirstOrDefault(p => p.id == t.place)?.card?.blocks?.FirstOrDefault(b => b.key == t.block);
            var field = t.item < 0 ? block?.fields?.Where(f => f.key == t.field).ElementAtOrDefault(t.n) : block?.fields?.FirstOrDefault(f => f.key == t.field);
            if (t.item < 0) return t.list == "text" ? field?.text : field?.asset_by_language;
            // - a row may hold one key twice (a picture pair's two media): the n-th of that key
            var sub = field?.items?.ElementAtOrDefault(t.item)?.fields?.Where(f => f.key == t.sub).ElementAtOrDefault(t.n);
            return t.list == "text" ? sub?.text : sub?.asset_by_language;
        }

        private static readonly string[] Languages = { "en", "pt" };
        private static readonly string[] Audiences = { "expert", "fun" };

        // What the text holds in one language as written (no other language): "" when it was never written in it
        private static string Written(FrozenText t, string lang) =>
            t.stored.FirstOrDefault(e => e.lang == lang && !string.IsNullOrWhiteSpace(e.value))?.value ?? "";

        // The frozen texts that the old chain showed in a language they were never written in (another language stood in): with cells
        // they show nothing there. LivingRoom's texts are each written in both its languages: none (place > block > field > language)
        private static readonly string[] Declared = { };

        [Test]
        public void TheFreezeHoldsEveryLocalizedTextOfLivingRoom()
        {
            var frozen = Freeze();
            Assert.Greater(frozen.texts.Count, 500, "the freeze holds LivingRoom's texts");
            Assert.AreEqual(508, frozen.texts.Count(t => t.list == "text"), "block and item texts frozen");
        }

        // Cells: every text reads, for Expert and for Fun, exactly what was written in that language; a per-language file and a
        // category's name read as before
        [Test]
        public void EveryTextReadsAsWrittenInItsLanguage_ForEachAudience()
        {
            var config = LivingRoom();
            var wrong = new List<string>();
            foreach (var t in Freeze().texts)
            {
                var live = Live(config, t);
                if (live == null) { wrong.Add(t + ": gone"); continue; }
                foreach (string lang in Languages)
                {
                    string before = lang == "en" ? t.en : t.pt;
                    if (t.list == "asset_by_language")
                    {
                        if (BlockFieldReader.AssetFor(live, t.shared, lang) != before) wrong.Add(t + ": " + lang + " file differs");
                        continue;
                    }
                    if (t.list == "label_by_language")
                    {
                        if ((WordAt.OwnCell(live, lang) ?? t.shared) != before) wrong.Add(t + ": " + lang + " name differs");
                        continue;
                    }
                    foreach (string audience in Audiences)
                    {
                        string now = new WordAt(lang, audience).Of(live);
                        if (now != Written(t, lang)) wrong.Add(t + ": " + lang + "|" + audience + " reads '" + now + "'");
                    }
                }
            }
            Assert.IsEmpty(wrong, string.Join("\n", wrong.Take(20)));
        }

        // The texts the old chain filled from another language now show nothing there: exactly the declared list
        [Test]
        public void TheTextsThatNowShowNothing_AreTheDeclaredList()
        {
            var nothing = new List<string>();
            foreach (var t in Freeze().texts.Where(t => t.list == "text" || t.list == "definition" || t.list == "label"))
                foreach (string lang in Languages)
                    if ((lang == "en" ? t.en : t.pt).Length > 0 && Written(t, lang).Length == 0)
                        nothing.Add((t.place != "" ? t.place + " > " + t.block : t.file) + " > " + t.field + (t.item >= 0 ? "[" + t.item + "]." + t.sub : "") + " > " + lang);
            CollectionAssert.AreEqual(Declared, nothing, "the blocks that show nothing in a language they were never written in");
            Assert.AreEqual(0, Declared.Length, "pinned: LivingRoom's count");
        }
    }
}
