// 9.2 Content: its lines from the home rows' checks, a planted problem per kind, and the readiness report
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // 9 Publish > 9.2 Content stores nothing: each line is a home row's check (PublishChecks), its state, its count and its home node.
    //   - the real index's 9.2 lines are the home rows that carry a 9.2 check, each with its check built;
    //   - on the real LivingRoom every line is ready; a planted problem per kind (a place with no name in PT, a place whose level is
    //     gone, two sections that overlap, a look over the flash cap) appears once, on its own line, named, with its home;
    //   - a row whose check is not built is "checked later", never "ready";
    //   - the readiness report counts each section's places, cards and guide scripts.
    [Category("PoiEditor")]
    public class ContentTabTests
    {
        private static readonly string[] Homes =
        {
            "places.a-poi.identity.name-and-summary", "places.a-poi.identity.what-it-is", "library.media-looks.looks-by-kind",
        };

        // The zones' line: its home row's check names 9.1 Setup (a section), where the index lists it
        private const string ZonesHome = "places.a-zone.a-section";

        private static WallDocumentSet Wall()
        {
            var documents = new WallDocumentSet { Config = TestWall.LoadWithoutSwitches() };
            documents.FillMissing(TileStories.AppShell.AppDocumentFamilies.Build());
            return documents;
        }

        private static List<PublishLine> Lines(WallDocumentSet documents, string group = ContentTabRows.Group) =>
            PublishChecks.Lines(EditorIndex.Shared, group, documents, PublishChecks.All);

        [Test]
        public void TheIndexs92Lines_AreTheHomeRowsWithA92Check_EachCheckBuilt_NoneUnplaced()
        {
            CollectionAssert.IsEmpty(PublishChecks.Problems, "every [PublishCheck] fits and names one row");
            CollectionAssert.IsEmpty(PublishChecks.Unplaced(EditorIndex.Shared, PublishChecks.All.Keys), "every check's row carries a check in the index");
            var lines = Lines(Wall());
            foreach (string home in Homes)
                Assert.AreNotEqual(PublishLine.States.NotChecked, lines.Single(l => l.RowId == home).State, home + ": its line, checked");
            Assert.AreEqual(PublishLine.States.NotChecked, lines.Single(l => l.RowId == "tools.the-scope-bar.n-empty").State,
                "the scope bar's empty cells: its check is not built, so it says so");
        }

        [Test]
        public void TheLivingRoom_IsReady_APlantedProblemPerKind_AppearsOnceOnItsLine_NamedWithItsHome()
        {
            var documents = Wall();
            foreach (string home in Homes)
                Assert.AreEqual(PublishLine.States.Ready, Lines(documents).Single(l => l.RowId == home).State, home + " on the real wall");
            Assert.AreEqual(PublishLine.States.Ready, Lines(documents, "publish.setup").Single(l => l.RowId == ZonesHome).State, "no zones, nothing to say");

            var pois = documents.Config.pois;
            pois[0].name = new List<ScopeCell> { new ScopeCell("en", "Lamp") };
            pois[1].hierarchy_level_key = "gone_level";
            documents.Config.plane = PanoramaFixture.Plane();
            var zones = documents.Items(WallRegistrations.Zones);
            zones.AddRange(PanoramaFixture.Sections());
            zones.Single(z => z.id == "belem").shape.knots[1].x = 1100f;
            foreach (var poi in pois) poi.position = new PositionData { x = 3f };
            documents.Record(WallRegistrations.Life).looks.Add(new EffectDefinition
            {
                id = "wl_strobe", name = "Strobe lanterns", kind = WallLifeLookRule.Kind, calm = new LookForm { kind = LookForms.Still },
                reduced = new LookForm { kind = LookForms.Still },
                knobs = new List<ScopeCell> { new ScopeCell("part", "glow"), new ScopeCell("flicker", "0.5"), new ScopeCell("flicker_hz", "4") },
            });

            var lines = Lines(documents);
            var names = lines.Single(l => l.RowId == Homes[0]);
            Assert.AreEqual(new[] { EditorNames.Poi(pois, pois[0]) + ": no name in PT" }, names.Items.ToArray(), "the place, by its list title");
            Assert.AreEqual(("3.3.1", PublishLine.States.ToLookAt), (names.NodeNumber, names.State), "its home: 3.3.1 Identity");
            var levels = lines.Single(l => l.RowId == Homes[1]);
            Assert.AreEqual(new[] { EditorNames.Poi(pois, pois[1]) + ": level gone_level (missing), the default level shows" }, levels.Items.ToArray());
            var zoneLine = Lines(documents, "publish.setup").Single(l => l.RowId == ZonesHome);
            Assert.AreEqual(1, zoneLine.Items.Count(i => i.EndsWith("overlaps " + WallZoneRule.NameOf(PanoramaFixture.Sections()[1]))), "the overlap, once");
            Assert.AreEqual("3.2", zoneLine.NodeNumber);
            var looks = lines.Single(l => l.RowId == Homes[2]);
            Assert.AreEqual(1, looks.Items.Count(i => i.StartsWith("Strobe lanterns: flashes 4 times a second")), "the strobe, once");
            Assert.AreEqual("5.2", looks.NodeNumber);
            StringAssert.Contains("to look at", ContentTabRows.Summary(looks));
        }

        [Test]
        public void ARowWhoseCheckIsNotBuilt_IsCheckedLater_NeverReady()
        {
            var index = EditorIndex.Parse("{\"tabs\":[{\"id\":\"t\",\"nodes\":[{\"id\":\"n\",\"number\":\"9.9\",\"name\":\"Node\",\"rows\":["
                + "{\"id\":\"a\",\"name\":\"A\",\"kind\":\"row\",\"check\":{\"group\":\"publish.content\",\"severity\":\"warn\"}},"
                + "{\"id\":\"b\",\"name\":\"B\",\"kind\":\"row\",\"check\":{\"group\":\"publish.content\",\"severity\":\"blocks-build\"}},"
                + "{\"id\":\"c\",\"name\":\"C\",\"kind\":\"row\",\"check\":{\"group\":\"publish.setup\",\"severity\":\"warn\"}}]}]}]}");
            var checks = new Dictionary<string, PublishChecks.Check> { ["b"] = d => new PublishCheckResult(new[] { "x", "y" }) };
            var lines = PublishChecks.Lines(index, "publish.content", Wall(), checks);
            CollectionAssert.AreEqual(new[] { "a", "b" }, lines.Select(l => l.RowId), "the node's rows only, in the index's order");
            Assert.AreEqual("Checked later", ContentTabRows.Summary(lines[0]));
            Assert.AreEqual("2 to look at (blocks the build)", ContentTabRows.Summary(lines[1]));
            Assert.AreEqual(("9.9", "Node"), (lines[1].NodeNumber, lines[1].NodeName), "its home");
            CollectionAssert.AreEqual(new[] { "zz" }, PublishChecks.Unplaced(index, new[] { "b", "zz", "c" }), "a check on a row the index lacks");
        }

        [Test]
        public void TheReadinessReport_CountsEachSectionsPlacesCardsAndGuideScripts()
        {
            var config = TestWall.LoadWithoutSwitches();
            var whole = ContentReadinessRule.Sections(config, new List<ZoneData>()).Single();
            Assert.AreEqual(ContentReadinessRule.WholeWall, whole.Name, "a room: one line");
            Assert.AreEqual(config.pois.Count, whole.Places);
            Assert.AreEqual(config.pois.Count(ContentReadinessRule.HasCard), whole.WithCard);
            Assert.Greater(whole.WithCard, 0, "the LivingRoom has cards (not vacuous)");

            config.plane = PanoramaFixture.Plane();
            foreach (var poi in config.pois) poi.position = new PositionData { x = 3f };
            config.pois[0].position = new PositionData { x = 12f };
            config.pois[1].position = new PositionData { x = 8f };
            var sections = ContentReadinessRule.Sections(config, PanoramaFixture.Sections());
            Assert.AreEqual(config.pois.Count - 2, sections[0].Places, "Belem holds the places at 3 m");
            Assert.AreEqual(1, sections[1].Places, "Santos the one at 12 m");
            Assert.AreEqual(0, sections[2].Places);
            Assert.AreEqual((ContentReadinessRule.Outside, 1), (sections[3].Name, sections[3].Places), "the one at 8 m lies in a gap");

            var written = new POIData { tour = new GuideScript { source = "written" } };
            Assert.IsFalse(ContentReadinessRule.HasGuideScript(written), "a written tour with no steps is none");
            written.tour.steps.Add(new GuideStep());
            Assert.IsTrue(ContentReadinessRule.HasGuideScript(written));
        }
    }
}
