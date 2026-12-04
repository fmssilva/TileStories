// The zones as records: their folder's round trip, the validator, a section's edges, the cut and the wall's scale row
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // M3k step 1, 2 and 4 over a temp copy of the real LivingRoom with the Panorama's three print zones planted (PanoramaFixture):
    //   - the zone family (zones/<id>.json, ZoneData, v1): load, a no-op Save, an edit writes one file, a removed zone takes its file
    //     and .meta, an added zone is born; the undo texts carry each zone; the validator names a zone whose id is not its file name;
    //   - a section's edges (WallSectionRule.MoveEdge): a shared edge moves both sections, a gap's edge one, clamped;
    //   - Cut into N sections over the wall's plane (ZoneRows.Cut), each named from its places; the zone rules' problems named;
    //   - the wall's scale (WallScaleRow): a distance only once verified.
    [Category("Wall")]
    public class ZoneRecordsTests
    {
        private string _dir;
        private string Data => Path.Combine(_dir, "Data");
        private string Zones => Path.Combine(Data, WallRegistrations.Zones.Path);

        [SetUp]
        public void SetUp()
        {
            _dir = Path.Combine(Path.GetFullPath("Temp"), "__ZoneRecordsTests");
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
            var config = TestWall.LoadWithoutSwitches();
            config.plane = PanoramaFixture.Plane();
            WallDataStore.WriteFolder(Data, config);
            Directory.CreateDirectory(Zones);
            foreach (var zone in PanoramaFixture.Sections())
                File.WriteAllText(Path.Combine(Data, WallRegistrations.Zones.ItemKey(zone.id)), CanonicalJsonWriter.RecordText(zone, WallRegistrations.Zones));
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        private static WallDataLoad Load(string data)
        {
            var load = WallDataStore.LoadAuthoring(data, null);
            CollectionAssert.IsEmpty(load.Refused, "the planted wall loads");
            return load;
        }

        [Test]
        public void APlantedZoneFolder_RoundTrips_ANoOpSaveWritesNothing_AnEditOneFile_ARemovedZoneItsFile()
        {
            var load = Load(Data);
            var zones = load.Documents.Items(WallRegistrations.Zones);
            CollectionAssert.AreEqual(new[] { "belem", "comercio_castelo_alfama", "santos_madragoa_cotovia" }, zones.Select(z => z.id),
                "the three zones, in their files' order");
            Assert.AreEqual(3, WallSectionRule.Sections(zones).Count, "each a section with its band");
            Assert.AreEqual(492.2f, zones[0].shape.knots[1].x, 1e-3f, "a knot read back exactly");

            var saved = WallDataStore.Save(Data, load.Documents, load.SavedTexts, out _);
            CollectionAssert.IsEmpty(saved.Written, "a no-op Save writes nothing");
            CollectionAssert.IsEmpty(saved.Deleted);

            zones[0].name = PlaceText.SetEditor(zones[0].name, "Belem and the river");
            saved = WallDataStore.Save(Data, load.Documents, load.SavedTexts, out _);
            CollectionAssert.AreEqual(new[] { "zones/belem.json" }, saved.Written, "an edit writes its zone's file alone");

            File.WriteAllText(Path.Combine(Zones, "santos_madragoa_cotovia.json.meta"), "meta");
            zones.RemoveAll(z => z.id == "santos_madragoa_cotovia");
            zones.Add(ZoneRows.NewFind(zones, new WallUnits(load.Config.plane)));
            saved = WallDataStore.Save(Data, load.Documents, load.SavedTexts, out _);
            CollectionAssert.AreEqual(new[] { "zones/find_1.json" }, saved.Written, "a new zone is born as its file");
            CollectionAssert.AreEqual(new[] { "zones/santos_madragoa_cotovia.json" }, saved.Deleted, "a removed zone takes its file");
            Assert.IsFalse(File.Exists(Path.Combine(Zones, "santos_madragoa_cotovia.json.meta")), "and its .meta");

            var again = Load(Data);
            CollectionAssert.AreEqual(new[] { "belem", "comercio_castelo_alfama", "find_1" }, again.Documents.Items(WallRegistrations.Zones).Select(z => z.id));
            Assert.AreEqual("Belem and the river", PlaceText.Editor(again.Documents.Items(WallRegistrations.Zones)[0].name), "the edit read back");
            CollectionAssert.IsEmpty(WallDataStore.Save(Data, again.Documents, again.SavedTexts, out _).Written, "what was saved is canonical");
        }

        [Test]
        public void TheUndoTexts_CarryEachZone_ARestoreBringsBackARemovedOne()
        {
            var families = TileStories.AppShell.AppDocumentFamilies.Build();
            var documents = Load(Data).Documents;
            var before = documents.Texts(families);
            Assert.IsTrue(before.ContainsKey("zones/belem.json") && before.ContainsKey("zones/santos_madragoa_cotovia.json"), "one text per zone, by its file");

            documents.Items(WallRegistrations.Zones).RemoveAt(0);
            Assert.IsFalse(documents.Texts(families).ContainsKey("zones/belem.json"), "a removed zone leaves the texts");
            documents.Restore(before, families);
            CollectionAssert.AreEqual(new[] { "belem", "comercio_castelo_alfama", "santos_madragoa_cotovia" },
                documents.Items(WallRegistrations.Zones).Select(z => z.id), "the restore puts the folder back whole");
        }

        [Test]
        public void TheValidator_NamesAZoneWhoseIdIsNotItsFileName_AndTheZoneRulesProblems()
        {
            CollectionAssert.IsEmpty(WallDataValidator.Run(Data, ValidationMoment.Build).Where(f => f.File.StartsWith("zones") && f.IsError),
                "the Panorama's zones pass at build");
            var wrong = PanoramaFixture.Sections()[0];
            wrong.id = "elsewhere";
            File.WriteAllText(Path.Combine(Zones, "belem.json"), CanonicalJsonWriter.RecordText(wrong, WallRegistrations.Zones));
            var findings = WallDataValidator.Run(Data, ValidationMoment.Load);
            var v3 = findings.Single(f => f.File == "zones/belem.json");
            Assert.IsTrue(v3.IsError && v3.Message.Contains("(V3)"), "an item's id must be its file name: " + v3);

            var overlap = PanoramaFixture.Sections()[1];
            overlap.shape.knots[1].x = 1100f;
            File.WriteAllText(Path.Combine(Zones, "belem.json"), CanonicalJsonWriter.RecordText(overlap, WallRegistrations.Zones));
            findings = WallDataValidator.Run(Data, ValidationMoment.Load);
            var named = findings.Where(f => f.File == WallRegistrations.Zones.Path).Select(f => f.Message).ToList();
            CollectionAssert.Contains(named, "Santos, Madragoa and Cotovia: overlaps " + WallZoneRule.NameOf(PanoramaFixture.Sections()[1]), "the zone rules' problem, by the zones' names");
            Assert.IsTrue(findings.Where(f => f.File == WallRegistrations.Zones.Path).All(f => !f.IsError), "the zone rules warn");
        }

        [Test]
        public void MoveEdge_ASharedEdgeMovesBothSections_AGapsEdgeOne_Clamped()
        {
            var units = PanoramaFixture.Units();
            var cut = WallSectionRule.Recut(3, units, new List<WallPlaceFacts>(), new List<ZoneData>(), null, null);
            var sections = WallSectionRule.Sections(cut);
            double shared = sections[0].X1;
            Assert.AreEqual(shared, sections[1].X0, 1e-3, "a cut lays its bands edge to edge");

            Assert.IsTrue(WallSectionRule.MoveEdge(cut, "sec_1", true, shared + 100));
            sections = WallSectionRule.Sections(cut);
            Assert.AreEqual(shared + 100, sections[0].X1, 1e-3, "its right edge moved");
            Assert.AreEqual(shared + 100, sections[1].X0, 1e-3, "the section beside it moved with it: no gap, no overlap");

            WallSectionRule.MoveEdge(cut, "sec_2", false, -50);
            sections = WallSectionRule.Sections(cut);
            Assert.AreEqual(sections[0].X0, sections[0].X1, 1e-3, "clamped at the band before's left edge: it never turns inside out");

            var gaps = PanoramaFixture.Sections();
            WallSectionRule.MoveEdge(gaps, "belem", true, 600);
            var after = WallSectionRule.Sections(gaps);
            Assert.AreEqual(600, after[0].X1, 1e-3, "a gap's edge moves alone");
            Assert.AreEqual(1003, after[1].X0, 1e-3, "the next print zone stays");
            Assert.IsFalse(WallSectionRule.MoveEdge(gaps, "nowhere", true, 1), "no section with that id");
        }

        [Test]
        public void Cut_LaysNSectionsOverThePlane_NamedFromTheirPlaces_KeepingTheFinds()
        {
            var load = Load(Data);
            var zones = load.Documents.Items(WallRegistrations.Zones);
            zones.Add(ZoneRows.NewFind(zones, new WallUnits(load.Config.plane)));
            foreach (var poi in load.Config.pois) poi.position = new PositionData { x = 20f };
            var lamp = load.Config.pois.First();
            lamp.position = new PositionData { x = 3f };

            ZoneRows.Cut(load.Documents, 4);
            var sections = WallSectionRule.Sections(zones);
            Assert.AreEqual(4, sections.Count, "four bands");
            Assert.AreEqual(0, sections[0].X0, 1e-3);
            Assert.AreEqual(PanoramaFixture.Plane().w, sections[3].X1, 0.1, "over the whole plane");
            Assert.AreEqual(PlaceText.Editor(lamp.name), PlaceText.Editor(sections[0].Zone.name), "the first band is named from the place at 3 m");
            Assert.AreEqual(1, zones.Count(z => z.kind == ZoneKinds.Find), "the find is kept");

            var room = TestWall.LoadWithoutSwitches();
            Assert.AreEqual(0, new WallUnits(room.plane).Width, "the LivingRoom is a room: no plane, the Cut is greyed");
        }

        [Test]
        public void TheWallsScale_ShowsADistanceOnlyOnceVerified()
        {
            var plane = PanoramaFixture.Plane();
            Assert.AreEqual("Not verified: no distance is shown (photo 23.9 m)", WallScaleRow.Shown(plane));
            var config = new WallConfigData { plane = plane };
            Assert.AreEqual(1, WallScaleRow.Check(new WallDocumentSet { Config = config }).Items.Count, "9.1 names the unverified scale");
            plane.measured_m = 22.5f;
            plane.scale_verified = true;
            Assert.AreEqual("Verified: 22.5 m", WallScaleRow.Shown(plane));
            Assert.IsEmpty(WallScaleRow.Check(new WallDocumentSet { Config = config }).Items);
            Assert.AreEqual("No plane: a room, no distances", WallScaleRow.Shown(new WallPlaneData()));
        }
    }
}
