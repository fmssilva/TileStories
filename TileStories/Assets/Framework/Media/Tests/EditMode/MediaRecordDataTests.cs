using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // The media record as data (U-MD1a; MD-330..357): every part of the whole record round-trips (the five examples of the brief as
    // literals), an older record (U-DC16: id, kind, file, regions) reads unchanged, an empty field is never written, and every date is
    // WallTime's TimeTag list (MD-348).
    [Category("Media")]
    public class MediaRecordDataTests
    {
        private const string Picture =
            "{\"id\":\"m_paco_2\",\"kind\":\"picture\",\"file\":\"paco_gallery_1.jpg\",\"name\":\"Royal procession, 23 April 1662\"," +
            "\"caption\":[{\"key\":\"en|expert\",\"value\":\"The royal procession in the square\"}]," +
            "\"when\":[{\"axis\":\"years\",\"from\":\"1662\",\"to\":\"1662\"}],\"highlight\":true,\"focus\":[0.5,0.47]," +
            "\"spot\":{\"lat\":38.7075,\"lon\":-9.1364,\"facing_deg\":200},\"world\":{\"verb\":\"fit\",\"w\":\"w:paco\"}}";

        private const string Panorama =
            "{\"id\":\"m_miradouro_1\",\"kind\":\"panorama\",\"file\":\"miradouro_n.jpg\",\"name\":\"Viewpoint, north corner\"," +
            "\"when\":[{\"axis\":\"years\",\"stops\":[\"today\"]}],\"spot\":{\"w\":\"w:miradouro\"}," +
            "\"panorama\":{\"name\":[{\"key\":\"en|expert\",\"value\":\"North corner\"}],\"group\":[{\"key\":\"en|expert\",\"value\":\"The terrace\"}],\"order\":1," +
            "\"entry_view\":{\"yaw\":120,\"pitch\":0},\"north\":12,\"links\":[{\"to\":\"m_miradouro_2\",\"yaw\":200,\"pitch\":-5}]," +
            "\"points\":[{\"id\":\"p3f9a21\",\"name\":[{\"key\":\"en|expert\",\"value\":\"The castle\"}],\"yaw\":75,\"pitch\":4,\"opens\":\"m:m_castelo_1\"}]}," +
            "\"preview\":{\"from\":0,\"to\":90}}";

        private const string Bridge =
            "{\"id\":\"m_ponte_1\",\"kind\":\"model\",\"file\":\"ponte.glb\",\"name\":\"The bridge, c. 1890\"," +
            "\"when\":[{\"axis\":\"years\",\"from\":\"c. 1890\",\"to\":\"c. 1890\"}]," +
            "\"model\":{\"entry_view\":{\"yaw\":30,\"pitch\":10},\"size_m\":220,\"stands\":\"ground\"," +
            "\"parts\":[{\"id\":\"pt1\",\"name\":[{\"key\":\"en|expert\",\"value\":\"The iron arch\"}],\"nodes\":[\"Arch_L\",\"Arch_R\"],\"color\":\"role.accent\",\"when\":[{\"axis\":\"years\",\"stops\":[\"c1890\"]}]}," +
            "{\"id\":\"pt2\",\"name\":[{\"key\":\"en|expert\",\"value\":\"The toll house\"}],\"nodes\":[\"Toll\"],\"opens\":\"m:m_ponte_toll\"}]," +
            "\"points\":[{\"id\":\"p8c01d2\",\"part\":\"pt1\",\"name\":[{\"key\":\"en|expert\",\"value\":\"The 1890 plaque\"}],\"opens\":\"m:m_ponte_plaque\"}]," +
            "\"tour\":{\"stops\":[{\"part\":\"pt1\"},{\"point\":\"p8c01d2\"},{\"view\":{\"yaw\":200,\"pitch\":20}}]}}," +
            "\"preview\":{\"image\":\"ponte_cover.jpg\",\"from\":0,\"to\":360}}";

        private const string Video =
            "{\"id\":\"m_paco_7\",\"kind\":\"video\",\"file\":\"quake.mp4\",\"name\":\"The morning of 1755\",\"length\":55," +
            "\"when\":[{\"zoom\":\"hl_quake\",\"stops\":[\"z0940\"]}]," +
            "\"chapters\":[{\"at\":0,\"name\":[{\"key\":\"en|expert\",\"value\":\"The square\"}]},{\"at\":21,\"name\":[{\"key\":\"en|expert\",\"value\":\"The shaking\"}],\"part\":\"w:paco\"}]," +
            "\"transcript\":\"quake.en.vtt\",\"preview\":{\"from\":12,\"to\":15}}";

        private const string Animation =
            "{\"id\":\"m_paco_9\",\"kind\":\"animation\",\"name\":\"The palace lights up\",\"length\":20," +
            "\"animation\":{\"base\":{\"m\":\"m_paco_2\"},\"owner\":\"m_paco_2\",\"preset\":\"windows_glow\",\"styles\":[\"windows_glow_comic\"],\"loops\":\"\"}}";

        private static MediaRecord Read(string json) => JsonUtility.FromJson<MediaRecord>(json);

        // The record through its own canonical text (the writer drops the defaults, JsonUtility restores them) and back
        private static MediaRecord ThroughTheWriter(MediaRecord record)
        {
            string text = CanonicalJsonWriter.RecordText(record, WallRegistrations.Media);
            return JsonUtility.FromJson<MediaRecord>(text);
        }

        [TestCase(Picture)]
        [TestCase(Panorama)]
        [TestCase(Bridge)]
        [TestCase(Video)]
        [TestCase(Animation)]
        public void EveryExample_RoundTrips_ThroughJsonUtility_AndThroughTheCanonicalWriter(string json)
        {
            var record = Read(json);
            Assert.AreEqual(JsonUtility.ToJson(record), JsonUtility.ToJson(JsonUtility.FromJson<MediaRecord>(JsonUtility.ToJson(record))), "JsonUtility is stable");
            Assert.AreEqual(JsonUtility.ToJson(record), JsonUtility.ToJson(ThroughTheWriter(record)), "the writer drops only defaults");
        }

        [Test]
        public void ThePicture_HoldsItsFields()
        {
            var r = Read(Picture);
            Assert.AreEqual(("m_paco_2", "picture", "paco_gallery_1.jpg"), (r.id, r.kind, r.file));
            Assert.AreEqual("Royal procession, 23 April 1662", r.name);
            Assert.AreEqual("The royal procession in the square", WordCellRule.Cell(r.caption, "en", "expert"));
            Assert.IsTrue(r.highlight);
            CollectionAssert.AreEqual(new[] { 0.5f, 0.47f }, r.focus);
            Assert.AreEqual((38.7075, -9.1364, 200.0), (r.spot.lat, r.spot.lon, r.spot.facing_deg));
            Assert.AreEqual(("fit", "w:paco"), (r.world.verb, r.world.w));
            Assert.AreEqual(-1f, r.world.depth, "depth unsaid = the framework's");
        }

        [Test]
        public void TheWhen_IsWallTimesTagList_AndItsWordsAreReadByTimeTagRule()
        {
            var r = Read(Picture);
            Assert.AreEqual(typeof(List<TimeTag>), r.when.GetType());
            Assert.AreEqual(("years", "1662", "1662"), (r.when[0].axis, r.when[0].from, r.when[0].to), "a year is from = to (MD-348)");
            var years = new TimeAxisDefinition { id = "years", kind = TimeAxisKinds.Years, home = "today", stops = new List<TimeStop> { new TimeStop { id = "today", date = "today" } } };
            var time = new TimeRule(new WallTimeDefinition { axes = new List<TimeAxisDefinition> { years } }, 2026);
            StringAssert.Contains("1662", TimeTagRule.Words(time, r.when, "en"), "the head's own words are U-MD1b; the tag reads today");
            var moment = Read(Video).when.Single();
            Assert.AreEqual(("hl_quake", "z0940"), (moment.zoom, moment.stops.Single()), "a moment is {zoom, stops}");
        }

        [Test]
        public void TheThreeDViews_HoldPartsPointsAndATour_WithoutRoomsOrFloors()
        {
            var m = Read(Bridge).model;
            Assert.AreEqual((30f, 10f, 220f, "ground"), (m.entry_view.yaw, m.entry_view.pitch, m.size_m, m.stands));
            Assert.AreEqual(new[] { "pt1", "pt2" }, m.parts.Select(p => p.id).ToArray());
            CollectionAssert.AreEqual(new[] { "Arch_L", "Arch_R" }, m.parts[0].nodes);
            Assert.AreEqual("role.accent", m.parts[0].color);
            Assert.AreEqual("c1890", m.parts[0].when.Single().stops.Single(), "a part's when is the Time domain's");
            Assert.AreEqual("m:m_ponte_toll", m.parts[1].opens, "a part opens another media");
            Assert.AreEqual(("p8c01d2", "pt1"), (m.points[0].id, m.points[0].part));
            Assert.AreEqual(new[] { "pt1", "", "" }, m.tour.stops.Select(s => s.part).ToArray());
            Assert.AreEqual("p8c01d2", m.tour.stops[1].point);
            Assert.AreEqual((200f, 20f), (m.tour.stops[2].view.yaw, m.tour.stops[2].view.pitch));
            var r = Read(Bridge);
            Assert.AreEqual(("ponte_cover.jpg", 0f, 360f), (r.preview.image, r.preview.from, r.preview.to));
        }

        [Test]
        public void ThePanorama_IsOneView_WithGroupLinksAndPoints_AndItsSpotAndWhenAreTheRecords()
        {
            var r = Read(Panorama);
            var p = r.panorama;
            Assert.AreEqual("North corner", WordCellRule.Cell(p.name, "en", "expert"));
            Assert.AreEqual("The terrace", WordCellRule.Cell(p.group, "en", "expert"));
            Assert.AreEqual((1, 12f, 120f), (p.order, p.north, p.entry_view.yaw));
            Assert.AreEqual(("m_miradouro_2", 200f, -5f), (p.links[0].to, p.links[0].yaw, p.links[0].pitch));
            Assert.AreEqual(("p3f9a21", 75f, 4f, "m:m_castelo_1"), (p.points[0].id, p.points[0].yaw, p.points[0].pitch, p.points[0].opens));
            Assert.AreEqual("w:miradouro", r.spot.w, "one home for where it was taken: the record's");
            Assert.AreEqual("today", r.when.Single().stops.Single());
            Assert.AreEqual((0f, 90f), (r.preview.from, r.preview.to));
        }

        [Test]
        public void TheVideo_HoldsChaptersThatLightThePart_ATranscriptAndItsLength()
        {
            var r = Read(Video);
            Assert.AreEqual(55f, r.length);
            Assert.AreEqual(new[] { 0f, 21f }, r.chapters.Select(c => c.at).ToArray());
            Assert.AreEqual("w:paco", r.chapters[1].part);
            Assert.AreEqual("The shaking", WordCellRule.Cell(r.chapters[1].name, "en", "expert"));
            Assert.AreEqual("quake.en.vtt", r.transcript);
        }

        [Test]
        public void TheAnimation_KeepsItsBase_UnderTheJsonKeyBase_AndItsLookIds_WithNoCalmField()
        {
            var a = Read(Animation).animation;
            Assert.AreEqual(("m_paco_2", "m_paco_2", "windows_glow"), (a.@base.m, a.owner, a.preset));
            CollectionAssert.AreEqual(new[] { "windows_glow_comic" }, a.styles);
            StringAssert.Contains("\"base\":{", JsonUtility.ToJson(Read(Animation)), "the JSON key is base");
            Assert.IsNull(typeof(MediaAnimation).GetField("calm"), "calm and reduced are the Wall Life look's (MD-357)");
        }

        [Test]
        public void TheRemainingFields_RoundTrip_ThenAndNow_AudioPicture_AltAndTranscriptByLanguage_About()
        {
            var r = new MediaRecord
            {
                id = "m_x_1", kind = MediaRecordKinds.Audio, file = "a.mp3", audio_picture = MediaAudioPictures.Carousel,
                picture = new List<string> { "m_x_2", "b.jpg" }, then_now = new MediaThenNow { now = "wall" },
                alt = new List<ScopeCell> { new("en", "a bell") }, transcript_by_language = new List<ScopeCell> { new("pt", "a.pt.vtt") },
                about = new List<BlockInstanceData> { new BlockInstanceData { kind = "rich_text" } },
                world = new MediaWorld { verb = MediaWorldVerbs.Pass, depth = 2f, path = new List<WallKnot> { new WallKnot(), new WallKnot { x = 1f, y = 2f } } },
            };
            var back = ThroughTheWriter(r);
            Assert.AreEqual(JsonUtility.ToJson(r), JsonUtility.ToJson(back));
            Assert.AreEqual(("carousel", "wall", "pass", 2f), (back.audio_picture, back.then_now.now, back.world.verb, back.world.depth));
            CollectionAssert.AreEqual(new[] { "m_x_2", "b.jpg" }, back.picture);
            Assert.AreEqual(2, back.world.path.Count);
            Assert.AreEqual("a.pt.vtt", WordCellRule.Cell(back.transcript_by_language, "pt", ""));
            Assert.AreEqual("rich_text", back.about.Single().kind);
        }

        [Test]
        public void AnOldU_DC16Record_ReadsUnchanged_WithEveryNewFieldAtItsDefault()
        {
            var r = Read("{\"id\":\"m_painting_1\",\"kind\":\"picture\",\"file\":\"images/a.jpg\",\"regions\":[{\"id\":\"torreao\",\"name\":[{\"key\":\"en\",\"value\":\"the tower\"}],\"rect\":[0,0.2,0.25,0.42]}]}");
            Assert.AreEqual(("m_painting_1", "picture", "images/a.jpg"), (r.id, r.kind, r.file));
            Assert.AreEqual("torreao", r.regions.Single().id);
            Assert.AreEqual(JsonUtility.ToJson(new MediaRecord { id = "m_painting_1", file = "images/a.jpg", regions = r.regions }), JsonUtility.ToJson(r), "nothing else is set");
            Assert.AreEqual(("", "", 0f, false, -1f), (r.name, r.transcript, r.length, r.highlight, r.world.depth));
            Assert.IsEmpty(r.when);
            Assert.IsEmpty(r.about);
            Assert.AreEqual("picture", new MediaRecord().kind, "kind defaults to picture");
        }

        [Test]
        public void AnEmptyRecordWritesNothingButItsHeader_AndOnlyWhatIsSetIsWritten()
        {
            var family = WallRegistrations.Media;
            var empty = (JsonObject)JsonTree.Parse(CanonicalJsonWriter.RecordText(new MediaRecord(), family));
            CollectionAssert.AreEquivalent(new[] { "format", "version" }, empty.Keys.ToArray(), "every field at its default is dropped, the sub-records too");
            var some = (JsonObject)JsonTree.Parse(CanonicalJsonWriter.RecordText(new MediaRecord { id = "m_a_1", file = "a.jpg", highlight = true }, family));
            CollectionAssert.AreEquivalent(new[] { "format", "version", "id", "file", "highlight" }, some.Keys.ToArray());
        }

        [Test]
        public void TheRecordStaysInTileStoriesData_ThoughItsFolderHoldsTheMediaAssembly()
        {
            Assert.AreEqual("TileStories.Data", typeof(MediaRecord).Assembly.GetName().Name, "the asmref wins over the asmdef above it");
            Assert.AreEqual("TileStories.Media", typeof(TileStories.Media.MediaRegistrations).Assembly.GetName().Name);
            Assert.AreEqual(1, WallRegistrations.Media.Version);
            CollectionAssert.AreEqual(MediaRecordKinds.All, new[] { "picture", "video", "audio", "model", "panorama", "animation" });
        }

        [Test]
        public void TheRecordHoldsNoOwnDateType_EveryDateFieldIsATimeTagList()
        {
            foreach (var (type, field) in new[] { (typeof(MediaRecord), "when"), (typeof(MediaPart), "when") })
                Assert.AreEqual(typeof(List<TimeTag>), type.GetField(field).FieldType, type.Name + "." + field);
            Assert.IsNull(typeof(MediaRecord).GetField("depicts"), "depicts is the when (MD-300 to MD-348)");
            Assert.IsNull(typeof(MediaPanorama).GetField("room"), "no rooms or floors (MD-330, 331)");
            Assert.IsNull(typeof(MediaPanorama).GetField("floor"));
        }
    }
}
