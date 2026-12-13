// The Panorama dev wall's data: validity, ids, faces and the face-cm mapping, markers, media
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Editor;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Panorama.Tests
{
    // The printed dev wall (proj_guides/_6.5_Panorama_Dev_Wall/printed_dev_wall/HANDOFF.md) as Apps/Panorama/Data holds it: the 26
    // printed places and the kit's others (36, the 10 shared ids once each), the 3 printed sections and faces, its own marker sizes,
    // the Castelo's draft media. Read through the POI Editor's own load (WallDataStore, the migrator, the validator).
    [Category("Panorama")]
    public class PanoramaWallDataTests
    {
        private const string Data = FrameworkPaths.Apps + "/Panorama/Data";
        private const string Castelo = "castelo_de_sao_jorge";

        private static readonly string[] Merged =
        {
            "castelo_de_sao_jorge", "convento_do_bom_sucesso", "mosteiro_de_sao_bento_da_saude", "mosteiro_dos_jeronimos", "noviciado_da_cotovia",
            "ponte_do_ribeiro_de_alges", "quinta_do_duque_de_cadaval", "se_de_lisboa", "terreiro_do_trigo", "torre_de_belem",
        };

        private static WallDataLoad Load()
        {
            var load = WallDataStore.LoadAuthoring(Data, null);
            Assert.IsEmpty(load.Refused, string.Join(" | ", load.Refused));
            return load;
        }

        // Check the folder loads with no error and no migration left (every file at its family's version), and Save would write nothing
        [Test]
        public void TheData_ValidatesWithNoError_IsAtTheCurrentVersions_AndASaveWritesNothing()
        {
            var findings = WallDataValidator.Run(Data, ValidationMoment.Save);
            Assert.IsEmpty(WallDataValidator.Errors(findings), string.Join("\n", findings));
            var load = Load();
            var offPrint = load.Config.pois.Where(p => WallFaceRule.FaceAt(load.Config.plane.faces, p.position.x * 100.0) == null)
                .Select(p => EditorNames.Poi(load.Config.pois, p) + ": lies in no section").ToList();
            var unexpected = findings.Where(f => !f.IsError && !offPrint.Contains(f.Message) && !f.Message.StartsWith("The knowledge check has no knowledge items")).ToList();
            Assert.IsEmpty(unexpected, "the only warnings: a kit place between the prints lies in no section; no feedback items: " + string.Join("\n", unexpected));
            Assert.LessOrEqual(findings.Count(f => f.Message.EndsWith("lies in no section")), 10, "only the kit's places off the prints");
            Assert.IsEmpty(load.Migrated, "every file is at its family's version: " + string.Join(", ", load.Migrated));

            string copy = Path.Combine("Temp", "PanoramaDataSaveCheck");
            if (Directory.Exists(copy)) Directory.Delete(copy, true);
            CopyFolder(Data, copy);
            try
            {
                var again = WallDataStore.LoadAuthoring(copy, null);
                var result = WallDataStore.Save(copy, again.Documents, again.SavedTexts, out _);
                Assert.IsNull(result.Refusal, result.Refusal);
                Assert.IsEmpty(result.Written, "a load + Save changes no file (nothing the records lack is dropped): " + string.Join(", ", result.Written));
                Assert.IsEmpty(result.Deleted);
            }
            finally { Directory.Delete(copy, true); }
        }

        // Check the 36 places, each id once, the 10 shared with the kit among them, and the place order west to east
        [Test]
        public void ThePlaces_AreThePrintedSetAndTheKitsOthers_EachIdOnce_WestToEast()
        {
            var config = Load().Config;
            var ids = config.pois.Select(p => p.id).ToList();
            Assert.AreEqual(36, ids.Count, "26 printed + 10 kit places on no print (the Paco excluded)");
            Assert.AreEqual(ids.Count, ids.Distinct().Count(), "no duplicate id");
            CollectionAssert.IsSubsetOf(Merged, ids, "the 10 shared ids, merged once each");
            var xs = config.pois.Select(p => p.position.x).ToList();
            CollectionAssert.AreEqual(xs.OrderBy(x => x).ToList(), xs, "place_order runs west to east");
            Assert.IsFalse(config.pois.Single(p => p.id == Castelo).soon, "the Castelo has a card");
            Assert.AreEqual(35, config.pois.Count(p => p.soon), "every other place is Coming soon");
            var se = config.pois.Single(p => p.id == "se_de_lisboa");
            Assert.AreEqual(1919.9f + 13.6f * 1.0033f, se.regions.Single().knots.Min(k => k.x), 0.6f, "the Se's outline is the towers only (the draft's)");
        }

        // Check the 3 printed faces and sections replace the kit's v3 ones, and every printed place stands on its face
        [Test]
        public void TheFacesAndSections_AreThePrints_AndEachFaceCmMapsToItsUnityPoint()
        {
            var load = Load();
            var faces = load.Config.plane.faces;
            CollectionAssert.AreEquivalent(new[] { "print_v1_c", "print_v2_a", "print_v2_b" }, faces.Select(f => f.id));
            Assert.IsEmpty(WallFaceRule.Problems(faces, new WallUnits(load.Config.plane)));
            var zones = load.Documents.Items(WallRegistrations.Zones);
            CollectionAssert.AreEquivalent(new[] { "castelo_se", "belem_torre_jeronimos", "santos_sao_bento" }, zones.Select(z => z.id));

            // - the hand-off's face cm (printed_dev_wall_pois.json centres): v2 prints are rectified (panel = x0 + u, within 0.1 cm);
            //   v1-C is not (panel = 1919.9 + u x 1.0033, within 1 cm)
            Check(load.Config, "torre_de_belem", "print_v2_a", 45.0, 82.0, 0.1);
            Check(load.Config, "ermida_de_santo_cristo", "print_v2_a", 139.3, 34.4, 0.1);
            Check(load.Config, "mosteiro_de_sao_bento_da_saude", "print_v2_b", 169.7, 54.7, 0.1);
            Check(load.Config, Castelo, "print_v1_c", 29.2, 6.2, 1.0);
        }

        private static void Check(WallConfigData config, string placeId, string faceId, double u, double v, double tolCm)
        {
            var face = config.plane.faces.Single(f => f.id == faceId);
            var place = config.pois.Single(p => p.id == placeId);
            double panelX = face.w_cm > 200 ? face.x0_cm + u : face.x0_cm + u * 1.0033;
            Assert.AreEqual(panelX / 100.0, place.position.x, tolCm / 100.0, placeId + ": x in metres from the panel's left end");
            Assert.AreEqual(-v / 100.0, place.position.y, 0.001, placeId + ": y in metres down from the panel's top");
            Assert.AreEqual(0f, place.position.z, placeId + ": on the wall's plane");
            Assert.AreEqual(face, WallFaceRule.FaceAt(config.plane.faces, place.position.x * 100.0), placeId + " stands on its print");
            var (centre, size) = WallPrintsBackdrop.Quad(face.x0_cm, face.w_cm, face.h_cm, 0f);
            Assert.That(place.position.x, Is.InRange(centre.x - size.x / 2, centre.x + size.x / 2), placeId + " inside its print's quad");
            Assert.That(place.position.y, Is.InRange(centre.y - size.y / 2, centre.y + size.y / 2), placeId + " inside its print's quad");
        }

        // Check the Panorama's own marker sizes (9 / 7 / 6 / 5 / 4 cm), the seventh category, and PT labels that are PT
        [Test]
        public void TheMarkers_HaveThePanoramasSizes_TheSeventhCategory_AndPortugueseLabels()
        {
            var config = Load().Config;
            CollectionAssert.AreEqual(new[] { 9f, 7f, 6f, 5f, 4f }, config.hierarchy_levels.Select(l => l.size_cm).ToArray());
            var squares = config.category_styles.SingleOrDefault(c => c.key == "squares_landscape");
            Assert.IsNotNull(squares, "squares_landscape declared");
            Assert.AreEqual("Praças e marcos", squares.label.Single(c => c.key == "pt").value);
            foreach (var c in config.category_styles)
                Assert.AreNotEqual(c.label.Single(l => l.key == "en").value, c.label.Single(l => l.key == "pt").value, c.key + ": its PT label is Portuguese");
            foreach (var p in config.pois)
                Assert.IsTrue(config.category_styles.Any(c => c.key == p.category), p.id + "'s category " + p.category + " is declared");
        }

        // Check the Castelo's draft media: one record of every kind (and a then and now, chapters, two linked points), all in its set
        [Test]
        public void TheCastelo_HasOneMediaOfEveryKind_InItsSet_WithChaptersThenAndNowAndTwoLinkedPoints()
        {
            var load = Load();
            var records = load.Documents.Items(WallRegistrations.Media);
            var castelo = load.Config.pois.Single(p => p.id == Castelo);
            Assert.AreEqual(9, castelo.media.items.Count);
            CollectionAssert.AreEquivalent(castelo.media.items, records.Select(r => r.id), "every record sits in the Castelo's set (MD-430)");
            CollectionAssert.IsSubsetOf(MediaRecordKinds.All, records.Select(r => r.kind).Distinct().ToList(), "every kind");
            Assert.AreEqual(3, records.Single(r => r.kind == MediaRecordKinds.Audio).chapters.Count);
            Assert.IsTrue(records.Any(r => r.then_now.now != ""), "a then and now");
            var points = records.SelectMany(r => r.regions).ToList();
            Assert.AreEqual(2, points.Count(p => p.opens != ""), "two points with links");
            var pictures = records.Where(r => r.kind == MediaRecordKinds.Picture).ToList();
            Assert.IsTrue(pictures.Any(r => r.file == "images/castle_hero.jpg") && pictures.Any(r => r.file == "images/castle_gallery_3.jpg"), "a wide and a tall photo");
        }

        private static void CopyFolder(string from, string to)
        {
            foreach (string dir in Directory.GetDirectories(from, "*", SearchOption.AllDirectories))
                Directory.CreateDirectory(dir.Replace(from, to));
            Directory.CreateDirectory(to);
            foreach (string file in Directory.GetFiles(from, "*.json", SearchOption.AllDirectories))
                File.Copy(file, file.Replace(from, to));
        }
    }
}
