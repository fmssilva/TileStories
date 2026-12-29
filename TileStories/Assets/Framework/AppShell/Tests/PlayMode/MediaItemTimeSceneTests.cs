using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // The item page's time kinds on the real LivingRoom, by real taps.
    // Video and audio time, chapters, transcript seek, Animate's in-page play list.
    [Category("AppShell")]
    [Category("Media")]
    public class MediaItemTimeSceneTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private string Folder = "U-MD7b";
        private static AppScreensHost Screens => Object.FindFirstObjectByType<AppScreensHost>();
        private MediaService Media => MediaService.Of(Session);
        private VisualElement Page => Screens.PagesLayer.Q("md-item");
        private MediaItemPage ItemPage => MediaPageMount.Current?.Page;
        private string _suffix = "";

        private static List<ScopeCell> En(string words) => new() { new ScopeCell("en", words) };

        private static MediaChapter Chapter(float at, string name) => new() { at = at, name = En(name) };

        private static List<MediaRecord> Records()
        {
            var video = new MediaRecord
            {
                id = "m_video", kind = MediaRecordKinds.Video, file = "video/lisbon_square_castle_55s.mp4", name = "The square at dusk", length = 55,
                transcript = "video/lisbon_square_castle_55s.vtt", preview = new MediaPreview { image = "video/lisbon_square_castle_poster.jpg" },
                chapters = new List<MediaChapter> { Chapter(0, "The river"), Chapter(14, "The square"), Chapter(28, "The palace"), Chapter(42, "The castle") },
                caption = En("From the river to the castle in one walk across the square."), credit = En("TileStories \u00b7 2026"),
                when = new List<TimeTag> { new TimeTag { from = MediaWhenRule.Today, to = MediaWhenRule.Today } }, world = new MediaWorld { verb = MediaWorldVerbs.Fit },
            };
            var audio = new MediaRecord
            {
                id = "m_audio", kind = MediaRecordKinds.Audio, file = "audio/guide_paco_en.mp3", name = "The Palace Yard", length = 191,
                transcript = "audio/guide_paco_en.vtt", preview = new MediaPreview { image = "images/paco_gallery_2.jpg" },
                chapters = new List<MediaChapter> { Chapter(0, "The palace on the water"), Chapter(19, "The king moves down"), Chapter(90, "The earthquake") },
                credit = En("Read by Ryan \u00b7 TileStories"), when = new List<TimeTag> { new TimeTag { from = "1580s" } },
                world = new MediaWorld { verb = MediaWorldVerbs.Fit },
            };
            var image = new MediaRecord
            {
                id = "m_audio_image", kind = MediaRecordKinds.Audio, file = "audio/guide_castle_en.mp3", name = "The castle (image)",
                audio_picture = MediaAudioPictures.Image, picture = new List<string> { "images/castle_photo_1.jpg" },
            };
            var carousel = new MediaRecord
            {
                id = "m_audio_carousel", kind = MediaRecordKinds.Audio, file = "audio/guide_paco_en.mp3", name = "The Palace Yard (carousel)",
                audio_picture = MediaAudioPictures.Carousel, picture = new List<string> { "images/paco_before_1755.jpg", "images/paco_after_today.jpg", "images/paco_hotspots.jpg" },
                chapters = audio.chapters,
            };
            var silent = new MediaRecord
            {
                id = "m_audio_video", kind = MediaRecordKinds.Audio, file = "audio/guide_castle_en.mp3", name = "The castle (silent video)",
                audio_picture = MediaAudioPictures.Video, picture = new List<string> { "video/lisbon_square_castle_55s.mp4" },
            };
            var procession = new MediaRecord
            {
                id = "m_procession", kind = MediaRecordKinds.Picture, file = "images/paco_hotspots.jpg", name = "The royal procession", world = new MediaWorld { verb = MediaWorldVerbs.Fit },
                when = new List<TimeTag> { new TimeTag { from = "1662", to = "1662" } }, caption = En("The procession crosses the square on its way to the chapel."),
            };
            var list = new List<MediaRecord> { procession, video, audio, image, carousel, silent };
            string[] names = { "The flags in the wind", "The procession moves", "The river at dusk" };
            for (int i = 0; i < 3; i++)
                list.Add(new MediaRecord
                {
                    id = "m_anim_" + (i + 1), kind = MediaRecordKinds.Animation, name = names[i], length = i == 1 ? 24 : 20,
                    caption = En("The look plays over the painting: watch the square come alive."),
                    animation = new MediaAnimation { @base = new MediaAnimationBase { m = "m:m_procession" }, loops = i == 1 ? "off" : "on", styles = new List<string> { "dusk", "comic" } },
                    when = i == 1 ? new List<TimeTag> { new TimeTag { from = "1755", to = "1755" } } : new List<TimeTag>(),
                });
            return list;
        }

        private MediaSet Set(List<MediaRecord> records) =>
            new(MediaSet.PlacePrefix + Place, records.Where(r => r.id == "m_procession" || r.id == "m_video" || r.id == "m_audio").ToList());

        [UnityTearDown]
        public IEnumerator Restore()
        {
            if (Media.IsOpen) Media.Close();
            AppScreens.Router?.ClosePath();
            Card.Audio?.Stop();
            Card.VideoService?.Stop();
            Card.VideoService?.SetSpeed(1f);
            Card.Audio?.SetSpeed(1f);
            FloatingVideo.Current?.Close(true);
            Media.UseKit(null, null);
            Look("premium", "light");
            yield return null;
        }

        private IEnumerator Open(string item, List<MediaRecord> records = null, bool path = false)
        {
            for (int i = 0; i < 120 && (Session.Config == null || Screens == null); i++) yield return null;
            records ??= Records();
            Media.UseRecords(records);
            SelectionEventBus.Select(Place);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            if (path) Media.Open(Set(records), "", new MediaOrigin("poi:" + Place));
            Media.Open(Set(records), item, new MediaOrigin("poi:" + Place));
            yield return Frames(6);
            Assert.IsNotNull(Page, "the item page is mounted on the pages layer");
            Assert.IsNotNull(ItemPage, "the mount holds the page");
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static IEnumerator Seconds(float s)
        {
            float end = Time.realtimeSinceStartup + s;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        private static Vector2 Middle(VisualElement e) => e.worldBound.center;

        private IEnumerator Tap(VisualElement e)
        {
            yield return CardTestInput.Tap(Page.panel, Middle(e));
            yield return Frames(3);
        }

        private IEnumerator Play()
        {
            yield return Tap(Page.Q("key-play"));
            for (int i = 0; i < 300 && !(ItemPage.Playback.Playing && ItemPage.Playback.Position > 0.05f); i++) yield return null;
            Assert.IsTrue(ItemPage.Playback.Playing, "a real tap on the main key plays the item through the card's owner");
        }

        [UnityTest]
        public IEnumerator Video_PlusAndMinusTenMoveTheTime_OneXStepsTheSpeed_AndCCTogglesTheCaption()
        {
            yield return Open("m_video");
            Assert.AreEqual("speed back_10 play forward_10 captions", string.Join(" ", ItemPage.Keys.Keys), "md-03's row: 1x -10 play +10 CC");
            yield return Play();
            float before = ItemPage.Playback.Position;
            yield return Tap(Page.Q("key-forward_10"));
            Assert.Greater(ItemPage.Playback.Position, before + 8f, "+10 moves the video ten seconds on");
            float mid = ItemPage.Playback.Position;
            yield return Tap(Page.Q("key-back_10"));
            Assert.Less(ItemPage.Playback.Position, mid - 8f, "-10 moves it ten seconds back");
            yield return Tap(Page.Q("key-speed"));
            Assert.AreEqual(1.25f, ItemPage.Playback.Speed, 0.001f, "1x steps to the narration's next speed");
            Assert.AreEqual("1.25x", Page.Q<TsButton>("key-speed").Words);
            Assert.IsTrue(ItemPage.Video.CaptionsOn, "captions start on (item.captions, MD-10)");
            yield return Tap(Page.Q("key-captions"));
            Assert.IsFalse(ItemPage.Video.CaptionsOn, "CC turns the caption off");
            Assert.AreEqual(DisplayStyle.None, ItemPage.Video.Caption.resolvedStyle.display);
        }

        [UnityTest]
        public IEnumerator ATapOnASegment_SeeksToItsChapter()
        {
            yield return Open("m_video");
            yield return Frames(4);
            var third = ItemPage.TimeBar.Segments[2];
            yield return CardTestInput.Tap(Page.panel, new Vector2(third.worldBound.xMin + 2f, ItemPage.TimeBar.Band.worldBound.center.y));
            yield return Frames(3);
            Assert.AreEqual(28f, ItemPage.Playback.Position, 1.5f, "a tap at the third segment's start seeks to its chapter (0:28)");
            yield return Play();
            Assert.GreaterOrEqual(ItemPage.Playback.Position, 27f, "the seek made before the first play waits for it");
        }

        [UnityTest]
        public IEnumerator AChaptersName_ShowsAsThePanelsTitle_WithItsNumber_WhileItPlays()
        {
            yield return Open("m_video");
            yield return Frames(4);
            var third = ItemPage.TimeBar.Segments[2];
            yield return CardTestInput.Tap(Page.panel, new Vector2(third.worldBound.xMin + 2f, ItemPage.TimeBar.Band.worldBound.center.y));
            yield return Frames(4);
            Assert.AreEqual("The palace", Page.Q<TsText>("heading").Words, "the chapter's name is the panel's title");
            Assert.AreEqual(string.Format(AppWords.Get("md_chapter_of"), 3, 4), Page.Q<TsText>("chapter").Words, "its eyebrow: 3 of 4");
            ItemPage.Playback.Seek(1f);
            yield return Frames(4);
            Assert.AreEqual("The river", Page.Q<TsText>("heading").Words, "back in chapter 1: its name");
        }

        private const float MockupAt = 29.5f;

        [UnityTest]
        public IEnumerator Audio_AtRest_ThePanelsFirstLineShowsWhole()
        {
            yield return Open("m_audio", null, true);
            yield return Play();
            ItemPage.Playback.Seek(MockupAt);
            yield return Seconds(1.2f);
            var panel = ItemPage.Panel;
            Assert.AreEqual(DisplayStyle.Flex, panel.FirstLine.resolvedStyle.display, "precondition: the first line shows (the head shows the path)");
            Assert.AreEqual(1, panel.LitLine, "precondition: chapter 2's second line is said");
            Assert.AreEqual(0f, panel.Scroll.scrollOffset.y, 0.5f, "the panel rests unscrolled");
            var view = panel.Scroll.contentViewport.worldBound;
            Assert.GreaterOrEqual(panel.FirstLine.worldBound.yMin, view.yMin - 0.5f, "the first line's top is in view");
            Assert.LessOrEqual(panel.FirstLine.worldBound.yMax, view.yMax + 0.5f, "and its foot");
        }

        [UnityTest]
        public IEnumerator Audio_ATapOnATranscriptLine_SeeksThere_AndThatLineLights()
        {
            yield return Open("m_audio");
            Assert.AreEqual("speed back_10 play forward_10 words", string.Join(" ", ItemPage.Keys.Keys), "md-04: Words, never CC (MD-288)");
            Assert.AreEqual(DisplayStyle.Flex, ItemPage.Panel.Transcript.resolvedStyle.display, "the transcript shows with Words on");
            var credit = ItemPage.Panel.CreditRow;
            Assert.IsNotNull(credit.Q<TsIcon>(), "md-04: the credit opens on the info glyph");
            Assert.AreEqual("Read by Ryan \u00b7 TileStories", ItemPage.Panel.Credit.Words, "its words beside it");
            Assert.Greater(credit.parent.IndexOf(credit), credit.parent.IndexOf(ItemPage.Panel.Transcript), "md-04: \u00abRead by...\u00bb closes the panel, under the lines (MD-631)");
            var heading = new TsText("x", "heading");
            ItemPage.Panel.Transcript.Add(heading);
            yield return Frames(2);
            Assert.AreEqual(heading.resolvedStyle.fontSize, ItemPage.Panel.TranscriptHeading.resolvedStyle.fontSize, 0.5f, "md-04: the chapter's title at the heading size");
            heading.RemoveFromHierarchy();
            yield return Play();
            ItemPage.Playback.Seek(40f);
            yield return Frames(4);
            var third = ItemPage.Panel.Lines[2];
            third.GetFirstAncestorOfType<ScrollView>().ScrollTo(third);
            yield return Frames(2);
            yield return Tap(third);
            yield return Frames(4);
            Assert.AreEqual(34.0f, ItemPage.Playback.Position, 1f, "a tap on the third line seeks to its start (0:34)");
            Assert.AreEqual(2, ItemPage.Panel.LitLine, "and that line lights");
            Assert.IsTrue(ItemPage.Panel.Lines.Take(3).All(l => l.resolvedStyle.display == DisplayStyle.Flex), "the lines up to the lit one show");
            Assert.Greater(ItemPage.Panel.Lines.Count, 3, "precondition: chapter 2 has more lines");
            Assert.IsTrue(ItemPage.Panel.Lines.Skip(3).All(l => l.resolvedStyle.display == DisplayStyle.None), "the later ones wait (md-04)");
            yield return Tap(Page.Q("key-words"));
            Assert.AreEqual(DisplayStyle.None, ItemPage.Panel.Transcript.resolvedStyle.display, "Words off hides the transcript");
            Assert.Less(credit.parent.IndexOf(credit), credit.parent.IndexOf(ItemPage.Panel.Transcript), "Words off: the credit back under the caption");
        }

        [UnityTest]
        public IEnumerator Animate_PlaysTheFirstOverThePicture_SwapsTheKindRow_AndScrollsThePanelToTheList()
        {
            yield return Open("m_procession");
            Assert.AreEqual(3, ItemPage.Animations.Count);
            Assert.AreEqual(0f, ItemPage.Panel.Scroll.scrollOffset.y, 0.5f);
            yield return Tap(Page.Q("slot-animate"));
            Assert.AreEqual(0, ItemPage.AnimationPlaying, "Animate plays the first at once (MD-140)");
            Assert.IsNotNull(ItemPage.KindRow.Q("progress"), "the kind row swaps to the animation's: play, progress, time, Style");
            var first = ItemPage.Panel.AnimationRows[0];
            Assert.AreEqual("main", first.Q<TsIconButton>("play-key").Kind, "the playing row is marked by its key (md-08: no chosen ring)");
            Assert.GreaterOrEqual(first.Progress, 0f, "and its progress line");
            yield return Seconds(0.45f);
            Assert.Greater(ItemPage.Panel.Scroll.scrollOffset.y, 10f, "the panel scrolled to Watch it come alive (MD-153)");
            yield return Tap(ItemPage.Panel.AnimationRows[1]);
            Assert.AreEqual(1, ItemPage.AnimationPlaying, "a row plays its animation");
            ItemPage.Animation.Seek(ItemPage.Animation.Length - 0.05f);
            yield return Seconds(0.3f);
            Assert.IsTrue(ItemPage.Animation.Ended, "a one-shot ends");
            Assert.AreEqual(DisplayStyle.Flex, ItemPage.Animation.Again.resolvedStyle.display, "on Again (MD-559)");
        }

        [UnityTest]
        public IEnumerator LeavingWhilePlaying_TheMiniHoldsTheSound_AndUpBringsThePageBackAtTheSamePoint()
        {
            yield return Open("m_audio");
            yield return Play();
            yield return Tap(Page.Q("key-forward_10"));
            Media.Close();
            AppScreens.Router?.ClosePath();
            SelectionEventBus.Clear();
            yield return Frames(10);
            Assert.IsTrue(Card.Audio.State == MediaAudioState.Playing, "the sound plays on with no page and no card (MD-274)");
            var mini = Card.Mini;
            Assert.IsTrue(mini.Shown, "the Mini holds it");
            Assert.AreEqual("The Palace Yard", mini.Mini.TitleLabel.text);
            StringAssert.StartsWith("3 of 3 \u00b7 ", mini.Mini.SubLabel.text, "its place in the list, then the time (MD-389)");
            Assert.AreEqual(DisplayStyle.Flex, mini.Mini.Foot.resolvedStyle.display, "the chapter marks at the Mini's foot");
            float at = Card.Audio.Position;
            yield return CardTestInput.Tap(mini.Mini.panel, Middle(mini.Mini.EndButton));
            yield return Frames(8);
            Assert.IsTrue(Media.IsOpen && ItemPage != null && ItemPage.Record.id == "m_audio", "Up brings the item page back");
            Assert.IsTrue(ItemPage.Playback.Mine && ItemPage.Playback.Playing, "at the same point, still playing");
            Assert.GreaterOrEqual(ItemPage.Playback.Position, at - 0.5f);
            Assert.IsFalse(mini.Shown, "and the Mini gives way to the page");
        }

        private static string Look(string style, string mode)
        {
            ThemeController.SetTheme(style);
            ThemeController.SetMode(mode);
            return style + "_" + mode;
        }

        private IEnumerator Print(string id)
        {
            yield return Frames(4);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor(Folder, id + _suffix + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        private IEnumerator Close()
        {
            Media.Close();
            AppScreens.Router?.ClosePath();
            Card.Audio?.Stop();
            Card.VideoService?.Stop();
            yield return Frames(3);
        }

        private IEnumerator Screens5()
        {
            yield return Open("m_video", null, true);
            yield return Play();
            ItemPage.Playback.Seek(21f);
            yield return Seconds(1.2f);
            yield return Print("md-03");
            yield return Tap(Page.Q("slot-full"));
            yield return Print("walk_full_video");
            yield return Close();
            yield return Open("m_audio", null, true);
            yield return Play();
            ItemPage.Playback.Seek(MockupAt);
            yield return Seconds(1.2f);
            yield return Print("md-04");
            ItemPage.Panel.Scroll.scrollOffset = new Vector2(0f, ItemPage.Panel.Scroll.contentContainer.layout.height);
            yield return Frames(3);
            yield return Print("md-04-foot");
            Media.Close();
            AppScreens.Router?.ClosePath();
            SelectionEventBus.Clear();
            yield return Frames(10);
            yield return Print("md-24");
            Card.Audio?.Stop();
            yield return Frames(2);
            yield return Open("m_procession", null, true);
            yield return Tap(Page.Q("slot-animate"));
            ItemPage.Animation.Seek(8f);
            yield return Seconds(0.5f);
            yield return Print("md-08");
            yield return Close();
            yield return Open("m_procession", null, true);
            yield return Tap(Page.Q("slot-full"));
            yield return Print("md-23");
            yield return Close();
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_PropMediaG4([Values("final")] string run)
        {
            var found = new System.Collections.Generic.List<string>();
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                try
                {
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return MediaPagePrints.Wall(Session, "normal");
                        yield return Open("m_audio", null, true);
                        yield return Play();
                        ItemPage.Playback.Seek(MockupAt);
                        yield return Seconds(0.6f);
                        Media.Close();
                        AppScreens.Router?.ClosePath();
                        SelectionEventBus.Clear();
                        yield return Frames(10);
                        Assert.IsTrue(Card.Mini.Shown, pair + ": the Mini holds the sound");
                        yield return MediaPagePrints.Shot(run, "s22_mini", pair, "normal");
                        MediaPagePrints.Fit(Card.Mini.Mini, "s22_mini", pair, found);
                        Card.Audio?.Stop();
                        yield return CardTestInput.Settle(0.4f);
                    }
                }
                finally { MediaPagePrints.Leave(Session); }
            }
            Assert.IsEmpty(found, string.Join("\n", found));
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_PropMediaInterior([Values("final")] string run)
        {
            MediaPagePrints.Over = MediaPagePrints.Interior;
            try
            {
                yield return Prints_PropMedia(run);
            }
            finally { MediaPagePrints.Over = ""; }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_PropMedia([Values("final")] string run)
        {
            var found = new System.Collections.Generic.List<string>();
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                try
                {
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return MediaPagePrints.Wall(Session, "normal");
                        yield return Open("m_video", null, true);
                        yield return Play();
                        ItemPage.Playback.Seek(21f);
                        yield return Seconds(1.2f);
                        yield return MediaPagePrints.Shot(run, "s07_video", pair, "normal");
                        MediaPagePrints.Fit(Page, "s07_video", pair, found);
                        yield return Close();
                        yield return Open("m_audio", null, true);
                        yield return Play();
                        ItemPage.Playback.Seek(MockupAt);
                        yield return Seconds(1.2f);
                        yield return MediaPagePrints.Shot(run, "s08_audio", pair, "normal");
                        MediaPagePrints.Fit(Page, "s08_audio", pair, found);
                        yield return Close();
                        yield return Open("m_procession", null, true);
                        yield return Tap(Page.Q("slot-animate"));
                        ItemPage.Animation.Seek(8f);
                        yield return Seconds(0.5f);
                        yield return MediaPagePrints.Shot(run, "s12_animation", pair, "normal");
                        MediaPagePrints.Fit(Page, "s12_animation", pair, found);
                        yield return Close();
                        SelectionEventBus.Clear();
                        yield return CardTestInput.Settle(0.4f);
                    }
                }
                finally { MediaPagePrints.Leave(Session); }
            }
            Assert.IsEmpty(found, string.Join("\n", found));
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_ItemAnimate([Values("final")] string run)
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                try
                {
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return MediaPagePrints.Wall(Session, "normal");
                        yield return Open("m_procession", null, true);
                        yield return Tap(Page.Q("slot-animate"));
                        ItemPage.Animation.Seek(8f);
                        yield return Seconds(0.8f);
                        yield return new WaitForEndOfFrame();
                        var tex = ScreenCapture.CaptureScreenshotAsTexture();
                        try { File.WriteAllBytes(TestEvidence.PathFor("rounds/U-KIT-ITEM/prints", "md_animate_" + pair + ".png"), tex.EncodeToPNG()); }
                        finally { Object.Destroy(tex); }
                        yield return Close();
                        SelectionEventBus.Clear();
                        yield return CardTestInput.Settle(0.4f);
                    }
                }
                finally { MediaPagePrints.Leave(Session); }
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Screens_Phone([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair)
        {
            var parts = pair.Split('_');
            string look = Look(parts[0], parts[1]);
            _suffix = look == "premium_light" ? "" : "_" + look;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                yield return Screens5();
            }
            _suffix = "";
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_NoMockup()
        {
            Look("premium", "light");
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                foreach (var id in new[] { "m_audio_image", "m_audio_carousel", "m_audio_video" })
                {
                    var records = Records();
                    yield return Open(id, records);
                    yield return Play();
                    if (id == "m_audio_carousel") ItemPage.Playback.Seek(95f);
                    yield return Seconds(1.5f);
                    yield return Print("walk_" + id);
                    yield return Close();
                }
                ThemeController.SetMotion(MotionLevel.Reduced, false);
                yield return Open("m_audio");
                yield return Play();
                yield return Seconds(0.6f);
                yield return Print("walk_effect_reduced");
                yield return Close();
                ThemeController.SetMotion(MotionLevel.Follow, false);
                var kit = new MediaKitDocument { changes = new MediaKitSettings { item = new MediaItemSettings { leaving = FloatingVideo.Option } } };
                Media.UseKit(null, kit);
                yield return Open("m_video");
                yield return Play();
                yield return Seconds(1f);
                Media.Close();
                AppScreens.Router?.ClosePath();
                SelectionEventBus.Clear();
                yield return Seconds(0.8f);
                yield return Print("walk_floating_video");
                Assert.IsNotNull(FloatingVideo.Current, "Leaving while playing = Floating video leaves the video small at the top right");
                Assert.IsFalse(Card.Mini.Shown, "and no Mini with it");
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_K5([Values("before", "after")] string run, [Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair)
        {
            var parts = pair.Split('_');
            _suffix = "_" + Look(parts[0], parts[1]);
            Folder = "U-CL/k5/" + run;
            try
            {
                using (new CardTestInput.FixedGameViewSize(390, 844))
                {
                    yield return null;
                    yield return Open("m_audio_carousel", Records());
                    yield return Play();
                    ItemPage.Playback.Seek(95f);
                    yield return Seconds(1.5f);
                    yield return Print("md_audio_carousel");
                    yield return Close();
                    var kit = new MediaKitDocument { changes = new MediaKitSettings { item = new MediaItemSettings { leaving = FloatingVideo.Option } } };
                    Media.UseKit(null, kit);
                    yield return Open("m_video");
                    yield return Play();
                    yield return Seconds(1f);
                    Media.Close();
                    AppScreens.Router?.ClosePath();
                    SelectionEventBus.Clear();
                    yield return Seconds(0.8f);
                    yield return Print("md_floating_video");
                }
            }
            finally
            {
                Folder = "U-MD7b";
                _suffix = "";
            }
        }
    }
}
