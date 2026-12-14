using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // The eras' wiring (U-TI-ERA): eras.json is WallTime's registered family (its own file, never a key of terms.json), the shipped
    // wall holds the Lab's five eras in it, and the time's live applier listens to the eras family and fingerprints them.
    [Category("WallTime")]
    public class EraWiringTests
    {
        private static ErasDocument Shipped() =>
            JsonUtility.FromJson<ErasDocument>(File.ReadAllText(TestPaths.WallData + "/" + WallTimeRegistrations.Eras.Path));

        [Test]
        public void TheErasFamily_IsRegisteredByWallTime_AtItsOwnFile_AndTheTermsFileIsUntouched()
        {
            var families = new WallDocumentFamilyRegistry();
            WallTimeRegistrations.Register(families);
            Assert.AreSame(WallTimeRegistrations.Eras, families.All.Single(f => f.Path == "eras.json"));
            Assert.AreEqual(("eras", "eras.json", 1, "WallTime"), (WallTimeRegistrations.Eras.Id, WallTimeRegistrations.Eras.Path,
                WallTimeRegistrations.Eras.Version, WallTimeRegistrations.Eras.Owner));
            var terms = WallDataFileMap.NodeFiles.Single(f => f.Family == "terms");
            CollectionAssert.AreEqual(new[] { "glossary", "synonym_groups" }, terms.Keys.Select(k => k.FileKey).ToArray(), "the glossary and the synonyms only");
        }

        [Test]
        public void TheShippedWall_HoldsTheLabsFiveEras_InTheirOrder_WithNoProblem()
        {
            var doc = Shipped();
            Assert.AreEqual(("eras", 1), (doc.format, doc.version));
            var eras = EraRule.Eras(doc.terms);
            CollectionAssert.AreEqual(LabWallTimeFixture.Eras().Select(e => e.key).ToArray(), eras.Select(e => e.key).ToArray());
            var manueline = eras.Single(e => e.key == "er_manueline");
            Assert.AreEqual(("Manueline", "Manuelino", "Manu."), (EraRule.Name(manueline, "en"), EraRule.Name(manueline, "pt"), EraRule.ShortName(manueline, "en")));
            Assert.AreEqual("Baroque", EraRule.ShortName(eras.Single(e => e.key == "er_baroque"), "en"), "no short form: the name");
            Assert.AreEqual(("", "1495"), (eras[0].from, eras[0].to), "medieval has an open start");
            Assert.AreEqual(("1755", ""), (eras[4].from, eras[4].to), "pombaline has an open end");
            CollectionAssert.IsEmpty(EraRule.Problems(doc.terms, new[] { "en", "pt" }, LabWallTimeFixture.NowYear));
        }

        [Test]
        public void TheTimeApplier_ListensToTheErasFamily_AndItsFingerprintMovesWithAnEra()
        {
            var applier = new LivePlayModeTimeApplier();
            CollectionAssert.Contains(applier.Families, WallTimeRegistrations.Eras.Id);
            var kept = LivePlayModeConfigPush.Records;
            try
            {
                var documents = new WallDocumentSet();
                var eras = Shipped();
                documents.Records[WallTimeRegistrations.Eras.Id] = eras;
                LivePlayModeConfigPush.Records = documents;
                string before = applier.Fingerprint(null);
                eras.terms[1].to = "1590";
                Assert.AreNotEqual(before, applier.Fingerprint(null), "an era's edit changes the fingerprint, so the push runs");
            }
            finally { LivePlayModeConfigPush.Records = kept; }
        }
    }
}
