using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;
using Object = UnityEngine.Object;

namespace TileStories.Editor.Tests
{
    // MediaService (MD-27, 114, 143, 364): one per session.
    // The stack opens, steps, goes back and closes handing the origin back; a fifth level is refused; one playback at a time; the events in order; the records are the one list the card reads (CardHost delegates).
    [Category("Media")]
    public class MediaServiceTests
    {
        private GameObject _go;
        private WallSession _session;

        private sealed class FakePlayer : IMediaPlayer
        {
            public bool Playing { get; private set; }
            public bool IsVideo { get; }
            public bool IsVoice { get; }
            public event Action Changed;
            public FakePlayer(bool video, bool voice = false) { IsVideo = video; IsVoice = voice; }
            public void Start() { Playing = true; Changed?.Invoke(); }
            public void Pause() { if (!Playing) return; Playing = false; Changed?.Invoke(); }
            public void Resume() => Start();
        }

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject("MediaServiceTests");
            _go.SetActive(false);
            _session = _go.AddComponent<WallSession>();
            var config = new WallConfigData { pois = new List<POIData> { new POIData { id = "p" } }, card_settings = new CardSettings() };
            typeof(WallSession).GetField("_config", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(_session, config);
        }

        [TearDown]
        public void TearDown()
        {
            MediaService.ResetStaticState();
            Object.DestroyImmediate(_go);
        }

        private static List<MediaRecord> Records() => new List<MediaRecord>
        {
            new MediaRecord { id = "m_1", file = "a.jpg" }, new MediaRecord { id = "m_2", file = "b.jpg" }, new MediaRecord { id = "m_3", file = "c.jpg" },
        };

        private MediaService Service()
        {
            var s = MediaService.Of(_session);
            s.UseRecords(Records());
            return s;
        }

        [Test]
        public void OpenGoBackClose_AndTheOriginComesBack()
        {
            var s = Service();
            var set = new MediaSet("poi:p", s.Records);
            var events = new List<string>();
            s.Opened += () => events.Add("opened");
            s.Changed += () => events.Add("changed:" + s.State.Item);
            s.Closed += () => events.Add("closed");

            Assert.IsTrue(s.Open(set, "", new MediaOrigin("b:block_3")));
            Assert.IsTrue(s.Open(set, "m_2", null));
            CollectionAssert.AreEqual(new[] { MediaDepthRule.Gallery, MediaDepthRule.Item }, s.Levels);
            Assert.AreEqual(("m_2", 3), (s.State.Item, s.State.List.Count));
            s.Go(1);
            s.Go(1);
            Assert.AreEqual("m_3", s.State.Item, "clamped at the end; the second step changes nothing");
            s.Back();
            CollectionAssert.AreEqual(new[] { MediaDepthRule.Gallery }, s.Levels);
            var origin = s.Close();
            Assert.AreEqual("b:block_3", origin?.Path, "Close hands the origin back for CloseToOrigin");
            Assert.IsFalse(s.IsOpen);
            CollectionAssert.AreEqual(new[] { "opened", "opened", "changed:m_3", "changed:", "closed" }, events);
        }

        [Test]
        public void AFifthLevel_IsRefused()
        {
            var s = Service();
            var set = new MediaSet("poi:p", s.Records);
            Assert.IsTrue(s.Open(set, "", null));
            for (int i = 0; i < 3; i++) Assert.IsTrue(s.Open(set, "m_1", null), "level " + (i + 2));
            Assert.IsFalse(s.Open(set, "m_2", null), "the fifth");
            Assert.AreEqual(MediaDepthRule.Max, s.Levels.Count);
        }

        [Test]
        public void OnePlayback_TheOneThatStartsPausesTheOther()
        {
            var s = Service();
            var audio = new FakePlayer(false);
            var video = new FakePlayer(true);
            s.Play(audio);
            s.Play(video);
            int changes = 0;
            s.PlaybackChanged += () => changes++;
            audio.Start();
            Assert.AreSame(audio, s.Playing);
            video.Start();
            Assert.AreEqual((false, true), (audio.Playing, video.Playing), "the video started: the audio paused");
            audio.Start();
            Assert.AreEqual((true, false), (audio.Playing, video.Playing), "the audio started again: the video paused");
            s.Release(video);
            video.Start();
            Assert.IsTrue(audio.Playing, "a released player is no longer kept to the one playback");
            Assert.Greater(changes, 0);
        }

        [Test]
        public void TheRecordsAreTheCardsList_AndUseRecordsSwapsBoth()
        {
            var s = Service();
            var swapped = Records().Take(1).ToList();
            s.UseRecords(swapped);
            Assert.AreSame(swapped, s.Records);
            Assert.AreSame(s.Records, CardHost.Of(_session).MediaRecords, "one reader: the card reads Media's list");
            CardHost.Of(_session).UseMedia(Records());
            Assert.AreEqual(3, s.Records.Count, "the card's swap reaches Media's list");
            Assert.AreSame(s, MediaService.Of(_session), "one service per session");
        }

        [Test]
        public void UseRecordsNull_GivesTheWallsRecordsBack_NotAnEmptyList()
        {
            var s = MediaService.Of(_session);
            var wall = s.Records;
            Assert.IsNotNull(wall, "precondition: the wall's records were read");
            s.UseRecords(Records());
            Assert.AreEqual(3, s.Records.Count, "precondition: a test's records are in");
            s.UseRecords(null);
            Assert.AreSame(wall, s.Records, "a test's reset gives the wall's own list back (the card bar's Media entry needs it)");
        }

        [Test]
        public void SetOf_APlaceReadsTheCardsFiles_TheWallTheKit_AndThePortOpensIt()
        {
            var s = Service();
            MediaService.FilesOf = (place, settings) => new[] { new MediaFile("b.jpg", MediaRecordKinds.Picture), new MediaFile("z.mp4", MediaRecordKinds.Video) };
            var set = s.SetOf("poi:p");
            CollectionAssert.AreEqual(new[] { "m_2", "" }, set.Items.Select(r => r.id).ToArray());
            Assert.IsEmpty(s.SetOf("poi:nowhere").Items);
            s.UseKit(null, new MediaKitDocument { set = { items = { "m_3", "m_1" } } });
            CollectionAssert.AreEqual(new[] { "m_3", "m_1" }, s.SetOf(MediaSet.Wall).Items.Select(r => r.id).ToArray());
            IMediaPort port = s;
            Assert.IsTrue(port.Open(MediaSet.Wall, "m_1", "w:wall"));
            Assert.AreEqual(("m_1", "w:wall"), (s.State.Item, s.Origin.Path));
            port.Close();
            Assert.IsFalse(port.IsOpen);
        }

        [Test]
        public void Filter_SetsTheGalleryList_RaisesChanged_AndIsRefusedWithoutAGallery()
        {
            var s = Service();
            var set = new MediaSet("poi:p", new List<MediaRecord>
            {
                new MediaRecord { id = "m_1", kind = MediaRecordKinds.Picture }, new MediaRecord { id = "m_2", kind = MediaRecordKinds.Video },
                new MediaRecord { id = "m_3", kind = MediaRecordKinds.Picture },
            });
            var time = GalleryFixtures.Time();
            int changed = 0;
            s.Changed += () => changed++;
            Assert.IsFalse(s.Filter(new GalleryFilter { Kind = "video" }, time, 2026), "nothing open");
            Assert.IsTrue(s.Open(set, "", null));
            Assert.IsTrue(GalleryFilterRule.IsAll(s.State.Filter));
            Assert.AreEqual(3, s.State.List.Count);

            Assert.IsTrue(s.Filter(new GalleryFilter { Kind = MediaRecordKinds.Video }, time, 2026));
            CollectionAssert.AreEqual(new[] { "m_2" }, s.State.List);
            Assert.AreEqual((1, MediaRecordKinds.Video), (changed, s.State.Filter.Kind));
            Assert.IsTrue(s.Filter(null, time, 2026), "null = All");
            Assert.AreEqual(3, s.State.List.Count);

            s.Filter(new GalleryFilter { Kind = MediaRecordKinds.Picture }, time, 2026);
            Assert.IsTrue(s.Open(set, "m_3", null));
            Assert.AreEqual(2, s.State.List.Count, "the item page opened from the gallery keeps the filtered list (MD-111, 368)");
            Assert.IsFalse(s.Filter(new GalleryFilter(), time, 2026), "an item level is not a gallery");
            s.Close();
            Assert.IsTrue(GalleryFilterRule.IsAll(s.State.Filter), "closed: the filter is forgotten");
        }


        private MediaService LinkedService()
        {
            var s = Service();
            MediaService.FilesOf = (place, settings) => new[]
            {
                new MediaFile("a.jpg", MediaRecordKinds.Picture), new MediaFile("b.jpg", MediaRecordKinds.Picture), new MediaFile("c.jpg", MediaRecordKinds.Picture),
            };
            return s;
        }

        [Test]
        public void Follow_ALinkReplacesTheTop_WithItsPoint_SaysWhereFrom_AndBackReturnsTheLevelBelowAsItWas()
        {
            var s = LinkedService();
            var set = s.SetOf("poi:p");
            var followed = new List<string>();
            s.Followed += (from, to, missing) => followed.Add(from + " -> " + to + (missing ? " (missing)" : ""));
            Assert.IsTrue(s.Open(set, "", new MediaOrigin("b:block_3")));
            s.State.Page.Item.Scroll = 120f;
            s.State.Page.At = 7f;
            Assert.IsTrue(s.Open(set, "m_1", null));
            s.State.Page.Point = "d:torreao";

            Assert.IsNull(s.Follow("m:m_2", "poi:p/m:m_1/d:torreao"), "a media link: the stack stays open");
            CollectionAssert.AreEqual(new[] { MediaDepthRule.Gallery, MediaDepthRule.Item }, s.Levels, "the link replaced the top: the stack never grows by a link");
            Assert.AreEqual(("m_2", ""), (s.State.Item, s.State.Page.Point), "the new page starts fresh");
            s.Follow("poi:p/m:m_3/d:r1", "poi:p/m:m_2");
            Assert.AreEqual(("m_3", "d:r1", 2), (s.State.Item, s.State.Page.Point, s.Levels.Count), "a point in the link is the page's selected point");
            CollectionAssert.AreEqual(new[] { "poi:p/m:m_1/d:torreao -> poi:p/m:m_2", "poi:p/m:m_2 -> poi:p/m:m_3/d:r1" }, followed,
                "Followed: the app's path history records each link (from, to), Media keeps none");

            s.Back();
            CollectionAssert.AreEqual(new[] { MediaDepthRule.Gallery }, s.Levels, "Back as today: one level");
            Assert.AreEqual((120f, 7f), (s.State.Page.Item.Scroll, s.State.Page.At), "the gallery's own state comes back");
            s.Back();
            Assert.IsFalse(s.IsOpen, "the last one closes");
        }

        [Test]
        public void APlaceLink_ClosesTheStack_ReturnsTheOrigin_AndNothingOpenDoesNothing()
        {
            var s = LinkedService();
            var set = s.SetOf("poi:p");
            bool? missing = null;
            s.Followed += (from, to, m) => missing = m;
            s.Open(set, "m_1", new MediaOrigin("b:block_3"));
            Assert.AreEqual("b:block_3", s.Follow("poi:q", "poi:p/m:m_1")?.Path, "a place link: the card takes over (MD-101)");
            Assert.IsFalse(s.IsOpen);
            Assert.AreEqual(false, missing);
            Assert.IsNull(s.State.Page);
            s.Open(set, "m_1", new MediaOrigin("b:block_3"));
            Assert.AreEqual("b:block_3", s.Follow("poi:p/b:block_9", "poi:p/m:m_1")?.Path, "a card's block: the card's");
            Assert.IsNull(s.Follow("poi:p/m:m_2", ""), "nothing open: a link does nothing");
            Assert.IsFalse(s.IsOpen);
        }

        [Test]
        public void ATargetNotThereYet_OpensTheItemLevelInMissing_WithTheNearestAndWhereItCameFrom()
        {
            var s = LinkedService();
            var places = new List<POIData> { new POIData { id = "p" } };
            var card = new CardShowTargets(() => places, () => new CardSettings());
            var registry = new ShowTargetRegistry();
            card.RegisterInto(registry);
            new MediaShowTargets(() => s.Records, s.SetOf, card.BlockPicture).RegisterInto(registry);
            MediaService.Targets = () => registry;

            var set = s.SetOf("poi:p");
            s.Open(set, "", null);
            s.Open(set, "m_1", null);
            bool? said = null;
            s.Followed += (from, to, m) => said = m;
            s.Follow("m:m_gone", "poi:p/m:m_1/d:torreao");
            Assert.AreEqual(true, said, "Followed says missing");
            var missing = s.State.Missing;
            Assert.IsNotNull(missing, "not there yet");
            Assert.AreEqual(("poi:p/m:m_gone", "poi:p", "poi:p/m:m_1/d:torreao"), (missing.Target, missing.Nearest.Deepest?.Path, missing.From));
            CollectionAssert.AreEqual(new[] { MediaDepthRule.Gallery, MediaDepthRule.Item }, s.Levels, "the item level, in place of the top");
            Assert.AreEqual(("", CarouselRule.ListFor(set, "", false).Count), (s.State.Item, s.State.List.Count), "the set's list stays: the item bar shows under Coming soon (§23)");
            s.Follow("poi:p/m:m_2/d:nowhere", "poi:p/m:m_gone");
            Assert.AreEqual(("m_2", "", (MediaMissing)null), (s.State.Item, s.State.Page.Point, s.State.Missing), "a point not there: the item without it");
        }

        [Test]
        public void SingleOpens_AGalleryThatOpensWithOneRecord_IsThatItem_NeverWhenAFilterNarrowsIt()
        {
            var s = Service();
            var one = new MediaSet("poi:p", s.Records.Take(1).ToList());
            Assert.IsTrue(s.Open(one, "", null));
            CollectionAssert.AreEqual(new[] { MediaDepthRule.Gallery }, s.Levels, "off by default: the gallery with one large tile");
            s.Close();

            s.UseKit(new AppMediaDocument { gallery = { single_opens = MediaKitDefaults.On } }, null);
            Assert.IsTrue(s.Open(one, "", null));
            CollectionAssert.AreEqual(new[] { MediaDepthRule.Item }, s.Levels, "on: the item at once, no gallery level");
            Assert.AreEqual("m_1", s.State.Item);
            s.Back();
            Assert.IsFalse(s.IsOpen, "‹ goes back to the origin");

            var set = new MediaSet("poi:p", new List<MediaRecord>
            {
                new MediaRecord { id = "m_1", kind = MediaRecordKinds.Picture }, new MediaRecord { id = "m_2", kind = MediaRecordKinds.Video },
            });
            s.Open(set, "", null);
            s.Filter(new GalleryFilter { Kind = MediaRecordKinds.Video }, GalleryFixtures.Time(), 2026);
            CollectionAssert.AreEqual(new[] { MediaDepthRule.Gallery }, s.Levels, "a filter narrowing to one never jumps away from the grid");
        }

        [Test]
        public void Address_TheGalleryFromItsBlock_TheItemUnderThePlace()
        {
            var s = Service();
            var set = new MediaSet("poi:p", s.Records);
            Assert.AreEqual("", s.Address);
            s.Open(set, "", new MediaOrigin("poi:p/b:block_3"));
            Assert.AreEqual("poi:p/b:block_3", s.Address, "MD-549: the block it opened from");
            s.Open(set, "m_2", null);
            Assert.AreEqual(("poi:p/m:m_2", MediaDepthRule.Item, "poi:p/b:block_3"), (s.Line.Address, s.Line.Kind, s.Line.Origin));
            s.Close();
            s.Open(set, "", null);
            Assert.AreEqual("poi:p/s:media", s.Address, "no block: the place's Media section");
        }

        [Test]
        public void Return_ALevelStillOpen_ShownAgain_TheOnesAboveLeave_NoFollowed()
        {
            var s = Service();
            var set = new MediaSet("poi:p", s.Records);
            s.Open(set, "", null);
            var gallery = s.Line;
            s.Open(set, "m_2", null);
            var events = new List<string>();
            s.Opened += () => events.Add("opened");
            s.Changed += () => events.Add("changed");
            s.Followed += (a, b, c) => events.Add("followed");
            Assert.IsTrue(s.Return(gallery));
            CollectionAssert.AreEqual(new[] { MediaDepthRule.Gallery }, s.Levels);
            CollectionAssert.AreEqual(new[] { "changed" }, events);
            Assert.IsFalse(s.Return(null));
        }

        [Test]
        public void Return_AfterClose_RebuiltAtTheItem_WithItsPageState_Paused()
        {
            var s = Service();
            var set = new MediaSet("poi:p", s.Records);
            MediaService.FilesOf = (place, settings) => new[] { new MediaFile("b.jpg", MediaRecordKinds.Picture) };
            var player = new FakePlayer(true);
            s.Play(player);
            s.Open(set, "m_2", new MediaOrigin("poi:p/b:block_3"));
            s.State.Page.Point = "d:a";
            var line = s.Line;
            s.State.Page.Point = "d:b";
            Assert.AreEqual("d:a", line.Page.Point, "the line holds a copy");
            s.Close();
            int opened = 0;
            s.Opened += () => opened++;
            Assert.IsTrue(s.Return(line));
            Assert.AreEqual(1, opened);
            Assert.AreEqual(("m_2", "d:a", "poi:p/b:block_3"), (s.State.Item, s.State.Page.Point, s.Origin.Path));
            CollectionAssert.AreEqual(new[] { MediaDepthRule.Item }, s.Levels, "a line beyond the stack: rebuilt at its level");
            Assert.IsFalse(player.Playing, "MD-506: nothing plays on return");
        }

        [Test]
        public void Return_AnItemNotThere_ComesBackMissing()
        {
            var s = Service();
            Assert.IsTrue(s.Return(new MediaLineState { Address = "poi:p/m:zz", Kind = MediaDepthRule.Item, Subject = "poi:p", Item = "zz" }));
            Assert.IsNotNull(s.State.Missing);
            Assert.AreEqual("", s.State.Item);
            Assert.AreEqual("poi:p/m:zz", s.Address, "the same line's address");
        }

        [Test]
        public void EachLevel_KeepsItsPagesState_AnotherItemStartsFresh()
        {
            var s = Service();
            var set = new MediaSet("poi:p", s.Records);
            s.Open(set, "", null);
            Assert.IsNotNull(s.State.Page);
            s.Open(set, "m_1", null);
            s.State.Page.Point = "d:a";
            var first = s.State.Page;
            s.Go(1);
            Assert.AreEqual(("m_2", ""), (s.State.Item, s.State.Page.Point), "another item: a fresh page state");
            Assert.AreNotSame(first, s.State.Page);
            s.Back();
            Assert.IsNotNull(s.State.Page, "the gallery's own state");
        }

        [Test]
        public void TheGuidesVoice_PausesWhatPlays_AndResumesOnlyWhatItPaused()
        {
            var s = Service();
            var video = new FakePlayer(true);
            var voice = new FakePlayer(false, true);
            s.Play(video);
            s.Play(voice);
            video.Start();
            voice.Start();
            Assert.AreEqual((false, true), (video.Playing, voice.Playing), "the voice starts: the video pauses");
            voice.Pause();
            Assert.IsTrue(video.Playing, "the voice ended: the video it paused resumes");

            voice.Start();
            Assert.IsFalse(video.Playing);
            video.Start();
            Assert.AreEqual((true, false), (video.Playing, voice.Playing), "the visitor starts the video while it talks: the visitor wins");
            video.Pause();
            voice.Start();
            voice.Pause();
            Assert.IsFalse(video.Playing, "the visitor paused it: it never resumes by itself");
        }
    }
}
