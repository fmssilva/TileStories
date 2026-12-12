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
    // MediaService (MD-27, 114, 143, 364): one per session; the stack opens, steps, goes back and closes handing the origin back; a fifth
    // level is refused; one playback at a time; the events in order; the records are the one list the card reads (CardHost delegates).
    [Category("Media")]
    public class MediaServiceTests
    {
        private GameObject _go;
        private WallSession _session;

        private sealed class FakePlayer : IMediaPlayer
        {
            public bool Playing { get; private set; }
            public bool IsVideo { get; }
            public event Action Changed;
            public FakePlayer(bool video) => IsVideo = video;
            public void Start() { Playing = true; Changed?.Invoke(); }
            public void Pause() { if (!Playing) return; Playing = false; Changed?.Invoke(); }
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
    }
}
