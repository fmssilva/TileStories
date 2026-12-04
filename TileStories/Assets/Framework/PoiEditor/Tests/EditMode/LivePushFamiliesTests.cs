using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The live push by document (`_6.3_M1_Data_Kit/undo_and_io.md` section 3): each domain declares the wall documents it reads, and a
    // push whose edit touched none of them skips the domain. On the real registry an edit on one place reaches only the domains that
    // read places; with counting appliers the dispatcher checks only those.
    [Category("PoiEditor")]
    public class LivePushFamiliesTests
    {
        private static List<ILivePlayModeApplier> Registry() =>
            (List<ILivePlayModeApplier>)typeof(LivePlayModeConfigDispatcher).GetField("_appliers", BindingFlags.Instance | BindingFlags.NonPublic)
                .GetValue(LivePlayModeConfigPush.CreateDispatcher());

        [Test]
        public void AnEditOnOnePlace_ReachesOnlyTheDomainsThatReadPlaces()
        {
            var families = LivePlayModeConfigDispatcher.FamiliesOf(new[] { "places/lamp.json" });
            var reached = Registry().Where(a => a.Families.Any(families.Contains)).Select(a => a.Name).OrderBy(n => n).ToList();
            CollectionAssert.AreEqual(new[] { "detail card", "marker", "orientation", "places", "poi-level", "select filter search" }, reached,
                "a place holds its position, its marker picks, its facing, its search keywords and its card");
        }

        [Test]
        public void EveryDomain_DeclaresOnlyKnownFamilies()
        {
            var known = new HashSet<string>(WallDataFileMap.NodeFiles.Select(f => f.Family))
                { WallDataFileMap.PlaceFamily, WallDataFileMap.DeveloperSwitchesFamily };
            // - a record family's applier reads its record from the push's documents
            foreach (var family in TileStories.AppShell.AppDocumentFamilies.Build().Records) known.Add(family.Id);
            foreach (var applier in Registry())
            {
                Assert.IsNotEmpty(applier.Families, applier.Name);
                foreach (string family in applier.Families) Assert.IsTrue(known.Contains(family), applier.Name + ": '" + family + "' is no family");
            }
            Assert.IsNull(LivePlayModeConfigDispatcher.FamiliesOf(null), "unknown changes check everything");
            Assert.IsNull(LivePlayModeConfigDispatcher.FamiliesOf(new[] { "#whole-wall" }), "a whole-wall step checks everything");
            CollectionAssert.AreEquivalent(new[] { "dev" }, LivePlayModeConfigDispatcher.FamiliesOf(new[] { WallDataFiles.DeveloperSwitchesKey }));
            CollectionAssert.AreEquivalent(new[] { "time", "markers" },
                LivePlayModeConfigDispatcher.FamiliesOf(new[] { TileStories.WallTime.WallTimeRegistrations.Time.Path, "markers.json" }),
                "a record family's document resolves through the registry, as a config file does");
            Assert.IsNull(LivePlayModeConfigDispatcher.FamiliesOf(new[] { "stories.json" }), "a document of no family checks everything");
        }

        private sealed class CountingApplier : ILivePlayModeApplier
        {
            public int Fingerprints;
            public int Applies;
            public string Name { get; set; }
            public int Order { get; set; }
            public IReadOnlyCollection<string> Families { get; set; }
            public string Fingerprint(WallConfigData c) { Fingerprints++; return PlaceText.EditorName(c.pois[0]) + "|" + c.marker_shape; }
            public void Apply(WallSession s, WallConfigData copy) => Applies++;
        }

        [Test]
        public void ThePush_SkipsADomainWhoseDocumentsTheEditDidNotTouch()
        {
            var go = new GameObject("LivePushFamiliesTests");
            try
            {
                var session = go.AddComponent<WallSession>();
                var places = new CountingApplier { Name = "places", Families = new[] { "place" } };
                var card = new CountingApplier { Name = "card", Families = new[] { "card" } };
                var d = new LivePlayModeConfigDispatcher(new ILivePlayModeApplier[] { places, card });
                var config = TestWall.Load();
                d.Push(session, config);
                Assert.AreEqual(1, places.Applies, "a new wall hears every domain once");
                Assert.AreEqual(1, card.Applies);

                config.pois[0].name = PlaceText.Words("edited");
                var applied = d.Push(session, config, new[] { WallDataFileMap.PlaceFile(config.pois[0].id) });
                CollectionAssert.AreEqual(new[] { "places" }, applied);
                Assert.AreEqual(1, card.Fingerprints, "the card domain was not even fingerprinted again");
                Assert.AreEqual(2, places.Applies);

                config.pois[0].name = PlaceText.Words("edited again");
                d.Push(session, config);
                Assert.AreEqual(3, places.Applies, "with no document keys every domain is checked, as before");
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
