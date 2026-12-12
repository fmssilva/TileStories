using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // A point with a link as data (U-MD16a; MD-403, 424): a region IS a point (one shape), an older record's regions (U-DC16: id, name,
    // rect) write the same bytes, a video moment and a span round-trip, and the new fields are written only when set.
    [Category("Media")]
    public class MediaPointDataTests
    {
        // (no "kind": a picture is the default, never written)
        private const string Old =
            "{\"id\":\"m_painting_1\",\"file\":\"images/paco_before_1755.jpg\"," +
            "\"regions\":[{\"id\":\"torreao\",\"name\":[{\"key\":\"en\",\"value\":\"the tower\"}],\"rect\":[0.1,0.2,0.3,0.4]}]}";

        private const string Moment =
            "{\"id\":\"m_painting_3\",\"kind\":\"video\",\"file\":\"video/tiles.mp4\"," +
            "\"regions\":[{\"id\":\"kiln\",\"name\":[{\"key\":\"en\",\"value\":\"The kiln\"}],\"time\":[12.5],\"opens\":\"poi:fabric/m:m_fabric_2\"}]}";

        private static MediaRecord Read(string json) => JsonUtility.FromJson<MediaRecord>(json);

        private static string Written(MediaRecord record) => CanonicalJsonWriter.RecordText(record, WallRegistrations.Media);

        private static string Canonical(string json)
        {
            var doc = (JsonObject)JsonTree.Parse(json);
            doc.Set("format", new JsonString(WallRegistrations.Media.Id));
            doc.Set("version", new JsonNumber(WallRegistrations.Media.Version.ToString()));
            return JsonTree.Canonical(doc);
        }

        [Test]
        public void ARegion_IsAPoint()
        {
            Assert.IsTrue(typeof(MediaPoint).IsAssignableFrom(typeof(MediaRegion)), "one shape: a region is a point (MD-424)");
            var region = Read(Old).regions[0];
            Assert.AreEqual("torreao", region.id);
            CollectionAssert.AreEqual(new[] { 0.1f, 0.2f, 0.3f, 0.4f }, region.rect);
            Assert.AreEqual(0, region.time.Length, "no time: a picture's box");
            Assert.AreEqual("", region.opens, "no link: a label only");
        }

        [Test]
        public void AnOlderRecordsRegions_WriteTheSameBytes()
        {
            string written = Written(Read(Old));
            Assert.AreEqual(Canonical(Old), written, "U-DC16's regions (id, name, rect) write exactly as before");
            var region = (JsonObject)((JsonArray)((JsonObject)JsonTree.Parse(written)).Get("regions")).Items[0];
            CollectionAssert.AreEquivalent(new[] { "id", "name", "rect" }, region.Keys.ToList(), "the new fields are written only when set");
        }

        [Test]
        public void AMomentAndASpan_RoundTrip()
        {
            var moment = Read(Written(Read(Moment))).regions[0];
            CollectionAssert.AreEqual(new[] { 12.5f }, moment.time);
            Assert.AreEqual("poi:fabric/m:m_fabric_2", moment.opens);
            Assert.AreEqual(0, moment.rect.Length);

            var span = Read(Moment);
            span.regions[0].time = new[] { 30f, 42f };
            span.regions[0].text.Add(new ScopeCell("en", "Where the tiles were fired"));
            var back = Read(Written(span)).regions[0];
            CollectionAssert.AreEqual(new[] { 30f, 42f }, back.time);
            Assert.AreEqual("Where the tiles were fired", back.text.Single().value);
        }
    }
}
