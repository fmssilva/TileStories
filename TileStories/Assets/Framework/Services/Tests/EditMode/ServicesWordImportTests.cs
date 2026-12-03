using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Part 3, the words importer (_6.0 §3, M2a): the Lab's ui_words.csv split by owner into one word file per domain; stable keys,
    // re-runnable (adds, moves by stable key, reports orphans, never overwrites a changed cell); the cells read through WordCellRule as
    // the Lab's own D.words.tx (LabWordsFixture, exported from the committed Lab)
    [Category("Services")]
    public class ServicesWordImportTests
    {
        private static readonly string[] Auds = { "expert", "fun" };

        private static WordImportPlan Run(string csv, Dictionary<string, WordFile> existing = null, WordOwnerMap owners = null) =>
            WordImportRule.Plan(WordCsvRule.Parse(csv), Auds, owners ?? WordOwners.Lab(), existing ?? new Dictionary<string, WordFile>());

        private static WordEntry Entry(WordImportPlan p, string key) => p.Files.Values.SelectMany(f => f.words).FirstOrDefault(w => w.key == key);

        private static string DomainOf(WordImportPlan p, string key) => p.Files.First(f => f.Value.words.Any(w => w.key == key)).Key;

        // A file as the importer wrote it, read back (what the next run starts from)
        private static Dictionary<string, WordFile> Files(WordImportPlan p) => p.Files.ToDictionary(f => f.Key, f => f.Value);

        [Test]
        public void Csv_TheLabsColumnsQuotesAndCommas_OwnerBeforeTheDot_LanguagesFromTheHeader()
        {
            var csv = WordCsvRule.Parse(LabWordsFixture.Csv);
            Assert.AreEqual(new[] { "en", "pt" }, csv.Langs.ToArray());
            var offer = csv.Rows.First(r => r.Key == "pack_offer_title");
            Assert.AreEqual(("ml:offer", "The offer before the visit (once, after the consent, on Wi-Fi): its title."), (offer.Owner, offer.Where), "a quoted field with commas");
            Assert.AreEqual("Levar a visita consigo?", offer.Texts["pt"]);
            var q = WordCsvRule.Parse("Key,Id,Shared Comments,English(en),Portuguese(pt)\r\na,,x · y,\"say \"\"hi\"\"\nthen\",\r\n");
            Assert.AreEqual(("say \"hi\"\nthen", ""), (q.Rows[0].Texts["en"], q.Rows[0].Texts["pt"]), "doubled quotes and a line break inside a quoted field");
            Assert.AreEqual(("tour_deal", "expert"), WordCsvRule.AudienceRow("tour_deal.expert", Auds).Value);
            Assert.IsNull(WordCsvRule.AudienceRow("tour_deal.kids", Auds), "an unknown audience is no audience row");
        }

        [Test]
        public void Csv_TheLabsCheck_DuplicateKeysSnakeCaseEnglishAndOrphanAudienceRows()
        {
            Assert.IsEmpty(WordCsvRule.Problems(WordCsvRule.Parse(LabWordsFixture.Csv), Auds), "the Lab's own rows pass (an Expert row may be empty)");
            var bad = WordCsvRule.Parse("Key,Id,Shared Comments,English(en),Portuguese(pt)\nok,,a · b,Hi,Olá\nok,,a · b,Hi,Olá\nBad-Key,,a · b,Hi,\nnone,,a · b, ,x\nghost.expert,,a · b,Hi,\n");
            var p = WordCsvRule.Problems(bad, Auds);
            Assert.AreEqual(new[] { "duplicate key ok", "key not lower snake case: Bad-Key", "no English text: none", "audience words for a key with no row: ghost.expert" }, p.ToArray());
        }

        [Test]
        public void Split_EachWordInItsOwnersDomain_TheCellsAreTheLabsOwn()
        {
            var plan = Run(LabWordsFixture.Csv);
            Assert.AreEqual("Card", DomainOf(plan, "close"));
            Assert.AreEqual("Card", DomainOf(plan, "fun_fact_label"), "el: an element of the card");
            Assert.AreEqual("Services", DomainOf(plan, "net_back"));
            Assert.AreEqual("Stories", DomainOf(plan, "ws_show_beat"));
            Assert.AreEqual("Guide", DomainOf(plan, "ask_list_offer_one"));
            foreach (var kv in LabWordsFixture.Cells)
            {
                var e = Entry(plan, kv.Key);
                Assert.IsNotNull(e, kv.Key);
                foreach (var lang in new[] { "en", "pt" })
                    foreach (var aud in Auds)
                    {
                        string lab = kv.Value.TryGetValue(lang + "|" + aud, out var a) ? a : kv.Value.TryGetValue(lang, out var b) ? b : "";
                        Assert.AreEqual(lab, WordCellRule.For(e.cells, lang, aud, kv.Key), kv.Key + " " + lang + "|" + aud);
                    }
            }
            var plain = Entry(plan, "close");
            Assert.AreEqual("en=Close;pt=Fechar", string.Join(";", plain.cells.Select(c => c.key + "=" + c.value)), "an interface word: one cell a language");
            Assert.AreEqual(4, Entry(plan, "ask_list_offer_one").cells.Count, "an audience word: Language x Audience");
            Assert.IsFalse(Entry(plan, "ws_show_beat").cells.Any(c => c.key.EndsWith("|expert")), "Expert has none: no cell, and no other audience stands in");
            Assert.AreEqual("", WordCellRule.For(Entry(plan, "ws_show_beat").cells, "en", "expert"));
        }

        [Test]
        public void ReRun_ChangesNothing_AndWritesTheSameBytes()
        {
            var first = Run(LabWordsFixture.Csv);
            var again = Run(LabWordsFixture.Csv, Files(first));
            Assert.IsEmpty(again.Changed, "nothing to write");
            Assert.AreEqual(0, again.Report.Domains.Sum(d => d.Added + d.Updated + d.MovedIn));
            foreach (var d in first.Files.Keys)
                Assert.AreEqual(WordFileJson.Write(first.Files[d]), WordFileJson.Write(again.Files[d]), d);
            StringAssert.StartsWith("{\n  \"format\": \"words\",\n  \"version\": 1,\n  \"domain\": \"Card\"", WordFileJson.Write(first.Files["Card"]));
            StringAssert.Contains("\"key\": \"close\",\n      \"owner\": \"s5top\",", WordFileJson.Write(first.Files["Card"]));
            StringAssert.Contains("\"cells\": [{\"key\": \"en\", \"value\": \"Close\"}, {\"key\": \"pt\", \"value\": \"Fechar\"}],\n      \"lab\": [{\"key\": \"en\"",
                WordFileJson.Write(first.Files["Card"]), "the cells, then the importer's memory of them");
        }

        [Test]
        public void ReRun_TheLabsNewText_ReachesAnUntouchedCell_NeverOneTheAuthorChanged()
        {
            var first = Files(Run(LabWordsFixture.Csv));
            first["Card"].words.First(w => w.key == "close").cells.First(c => c.key == "pt").value = "Fechar já";
            string csv = LabWordsFixture.Csv.Replace(",Close,Fechar", ",Close the card,Fechar o cartão").Replace(",Condition,Estado", ",State,Condição");
            var plan = Run(csv, first);
            var close = Entry(plan, "close");
            Assert.AreEqual(("Close the card", "Fechar já"), (WordCellRule.For(close.cells, "en", ""), WordCellRule.For(close.cells, "pt", "")),
                "the untouched English takes the Lab's; the author's Portuguese stays");
            Assert.AreEqual(1, plan.Report.Conflicts.Count, "the Lab changed the cell the author changed: reported");
            Assert.AreEqual(("close", "pt", "Fechar já", "Fechar o cartão"), (plan.Report.Conflicts[0].Key, plan.Report.Conflicts[0].Cell, plan.Report.Conflicts[0].Authors, plan.Report.Conflicts[0].Labs));
            Assert.AreEqual("Condição", WordCellRule.For(Entry(plan, "status_heading").cells, "pt", ""));
            CollectionAssert.AreEquivalent(new[] { "Card" }, plan.Changed.ToArray());
            var third = Run(csv, Files(plan));
            Assert.AreEqual("Fechar já", WordCellRule.For(Entry(third, "close").cells, "pt", ""), "still the author's");
            Assert.IsEmpty(third.Report.Conflicts, "said once");
            Assert.IsEmpty(third.Changed);
        }

        [Test]
        public void ReRun_AMovedOwner_TakesTheWordToItsNewDomain_WithTheAuthorsCells()
        {
            var first = Files(Run(LabWordsFixture.Csv));
            first["Card"].words.First(w => w.key == "close").cells.First(c => c.key == "en").value = "Close it";
            var plan = Run(LabWordsFixture.Csv.Replace("close,,s5top ·", "close,,s7dock ·"), first);
            Assert.AreEqual("Guide", DomainOf(plan, "close"));
            Assert.AreEqual(("s7dock", "Close it"), (Entry(plan, "close").owner, WordCellRule.For(Entry(plan, "close").cells, "en", "")));
            Assert.AreEqual(("close", "Card", "Guide"), plan.Report.Moved.Single());
            Assert.IsFalse(plan.Files["Card"].words.Any(w => w.key == "close"), "never in two files");
            CollectionAssert.AreEquivalent(new[] { "Card", "Guide" }, plan.Changed.ToArray());
        }

        [Test]
        public void ReRun_AKeyTheLabDropped_IsAnOrphan_KeptAndReported_AndAnUnownedRowIsNeverWritten()
        {
            var first = Files(Run(LabWordsFixture.Csv));
            string csv = string.Join("\r\n", LabWordsFixture.Csv.Split(new[] { "\r\n" }, System.StringSplitOptions.None).Where(l => !l.StartsWith("status_heading,")))
                + "lab_only,,zz:new · A part no domain owns yet.,Hi,Olá\r\n";
            var plan = Run(csv, first);
            Assert.AreEqual(("Card", "status_heading"), plan.Report.Orphans.Single());
            Assert.IsNotNull(Entry(plan, "status_heading"), "kept: the builder decides");
            Assert.IsNull(Entry(plan, "lab_only"));
            Assert.AreEqual(("zz:new", 1), plan.Report.Unowned.Single());
            Assert.IsFalse(plan.Report.Clean);
            Assert.AreEqual(1, plan.Report.Domains.First(d => d.Domain == "Card").Orphans);
        }

        [Test]
        public void ReRun_ACellTheLabDropped_GoesOnlyIfUntouched_AndAnEmptyTextWritesNoCell()
        {
            var first = Files(Run(LabWordsFixture.Csv));
            var guide = first["Guide"].words.First(w => w.key == "ask_list_line_one");
            guide.cells.First(c => c.key == "pt|expert").value = "Um lugar à vista. Junto-o?";
            string csv = string.Join("\r\n", LabWordsFixture.Csv.Split(new[] { "\r\n" }, System.StringSplitOptions.None).Where(l => !l.StartsWith("ask_list_line_one.expert,")))
                .Replace(",Take the visit with you?,Levar a visita consigo?", ",Take the visit with you?,");
            var plan = Run(csv, first);
            var e = Entry(plan, "ask_list_line_one");
            CollectionAssert.AreEquivalent(new[] { "en", "pt", "pt|expert" }, e.cells.Select(c => c.key).ToArray(),
                "the Lab's audience cells gone, the author's Expert Portuguese kept beside the new language cells");
            Assert.AreEqual("", WordCellRule.For(Entry(plan, "pack_offer_title").cells, "pt", ""), "an emptied Lab text: the untouched cell goes, nothing stands in");
            Assert.AreEqual("en", string.Join(",", Entry(plan, "pack_offer_title").cells.Select(c => c.key)), "no empty cell is written");
            Assert.AreEqual(1, plan.Report.Domains.First(d => d.Domain == "Services").Empty["pt"], "counted for the missing translations");
        }

        [Test]
        public void Owners_ExactFirst_ThenTheLongestPrefix_ElseNone()
        {
            var m = new WordOwnerMap().Prefix("ex", "X").Prefix("exp:", "Games").Exact("exp:time", "WallTime");
            Assert.AreEqual(("WallTime", "Games", "X", ""), (m.DomainOf("exp:time"), m.DomainOf("exp:hunt"), m.DomainOf("extra"), m.DomainOf("bd:x")));
            var lab = WordOwners.Lab();
            Assert.AreEqual(("Card", "Guide", "WallTime", "Geo", "Album", "DevTools"),
                (lab.DomainOf("bd:knowledge_check"), lab.DomainOf("gd:i:dontsay"), lab.DomainOf("wall:time"), lab.DomainOf("wall:geo"), lab.DomainOf("s7end"), lab.DomainOf("s0bar")));
        }
    }
}
