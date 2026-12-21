// Best of prints (Explicit; U-MD12c, MD-676 in U-MD4b): Best of, motion, wow, captions; TestEvidence/U-MD4b/<id>.png at x2 (390 pt on 780 px).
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
    [Category("AppShell")]
    [Category("Media")]
    public class MediaBestOfPrintsTests : SearchSceneFixture
    {
        private const string Folder = "U-MD4b", Place = "painting";
        private MediaService Media => MediaService.Of(Session);
        private VisualElement Look => Card.Sheet.Stack.Scroll.Q(className: GalleryMediaLook.Block);
        private PlaceMediaSet _before;
        private string _suffix = "";

        private static readonly (string Place, string Block)[] CaptionBlocks =
        {
            ("lamp", "block_56"), ("lamp", "block_57"), ("lamp", "block_55"), ("lamp_military", "block_5"),
            ("lamp_residential", "block_4"), ("lamp_residential", "block_7"), ("painting", "block_30"), ("painting", "block_7"),
        };

        private static List<MediaRecord> Records() => new List<MediaRecord>
        {
            new MediaRecord { id = "m_b_anim", kind = MediaRecordKinds.Animation, name = "Lights on at dusk", preview = new MediaPreview { image = "images/paco_gallery_2.jpg" } },
            new MediaRecord { id = "m_b_model", kind = MediaRecordKinds.Model, file = "default:azulejo_arch" },
            new MediaRecord { id = "m_b_pano", kind = MediaRecordKinds.Panorama, file = "default:tiled_room_360" },
            new MediaRecord { id = "m_b_anim_2", kind = MediaRecordKinds.Animation, preview = new MediaPreview { image = "images/paco_hotspots.jpg" } },
            new MediaRecord { id = "m_b_anim_3", kind = MediaRecordKinds.Animation, preview = new MediaPreview { image = "images/paco_before_1755.jpg" } },
            new MediaRecord { id = "m_b_square", kind = MediaRecordKinds.Video, file = "images/paco_gallery_2.jpg", picture = new List<string> { "images/paco_gallery_2.jpg" } },
            new MediaRecord { id = "m_b_procession", file = "images/paco_hotspots.jpg" },
            new MediaRecord { id = "m_b_tower", file = "images/castle_photo_1.jpg" },
            new MediaRecord { id = "m_b_then", file = "images/paco_before_1755.jpg" },
            new MediaRecord { id = "m_b_now", file = "images/paco_after_today.jpg" },
            new MediaRecord { id = "m_b_gate", file = "images/castle_photo_1.jpg" },
            new MediaRecord { id = "m_b_river", file = "images/paco_hotspots.jpg" },
        };

        [UnityTearDown]
        public IEnumerator Restore()
        {
            if (Media.IsOpen) Media.Close();
            AppScreens.Router?.ClosePath();
            CardHost.Of(Session)?.UseMedia(null);
            var place = Session.Config?.pois?.FirstOrDefault(p => p != null && p.id == Place);
            if (place != null && _before != null) place.media = _before;
            _before = null;
            LookAs("premium", "light");
            yield return null;
        }

        private static string LookAs(string style, string mode)
        {
            ThemeController.SetTheme(style);
            ThemeController.SetMode(mode);
            return style + "_" + mode;
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator Print(string id)
        {
            yield return Frames(4);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture(2);
            try { File.WriteAllBytes(TestEvidence.PathFor(Folder, id + _suffix + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        private IEnumerator OpenCardAtTheBestOf(List<MediaRecord> records)
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            CardHost.Of(Session).UseMedia(records);
            var place = Session.Config.pois.First(p => p != null && p.id == Place);
            _before ??= place.media;
            place.media = new PlaceMediaSet { items = records.Select(r => r.id).ToList() };
            SelectionEventBus.Clear();
            yield return CardTestInput.UntilSettled(Card.Sheet);
            SelectionEventBus.Select(Place);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Card.ShowAt(Place, BlockStackBuilder.MediaMainKey);
            yield return CardTestInput.Settle(0.8f);
            Assert.IsNotNull(Look, "the painting's card shows the Best of");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_ExploreAll_Today()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return OpenCardAtTheBestOf(Records());
                yield return Print("explore_before_tap");
                var explore = Look.Q("explore");
                yield return CardTestInput.Tap(explore.panel, explore.worldBound.center);
                yield return CardTestInput.Settle(0.6f);
                yield return Print("explore_after_tap");
                Debug.Log("[U-MD12c] Explore all: Media open " + Media.IsOpen + ", level " + Media.Levels.LastOrDefault()
                    + ", item page shown " + (Object.FindFirstObjectByType<AppScreensHost>()?.PagesLayer?.Q("md-item")?.resolvedStyle.display));
            }
        }

        private GalleryMediaLook LookOf(string variant) => Card.Sheet.Stack.BoundViews.OfType<GalleryBlockView>().Select(v => v.MediaLook)
            .FirstOrDefault(l => l != null && l.Root.ClassListContains(GalleryMediaLook.Block + "--" + variant));

        private IEnumerator HoldAt(float seconds)
        {
            var look = LookOf(BuiltInBlocks.GalleryBestOf);
            var rings = look.Motions.Where(m => m.Motion == MediaTileMotionRule.Motion.Ring).ToList();
            float until = Time.realtimeSinceStartup + 10f;
            while (rings.Any(m => !m.IsReady) && Time.realtimeSinceStartup < until) yield return null;
            foreach (var m in rings)
            {
                m.Held = true;
                m.At(seconds);
            }
            yield return Frames(3);
        }

        private void LogRect(string what, VisualElement e)
        {
            var r = e.worldBound;
            Debug.Log("[U-MD12c] " + what + " rect " + r.x.ToString("0") + "," + r.y.ToString("0") + "," + r.width.ToString("0") + "," + r.height.ToString("0"));
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_PropMediaG4([Values("final")] string run)
        {
            var found = new List<string>();
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                try
                {
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return MediaPagePrints.Wall(Session, "normal");
                        yield return OpenCardAtTheBestOf(Records());
                        yield return HoldAt(1.5f);
                        yield return MediaPagePrints.Shot(run, "s25_entries", pair, "normal");
                        MediaPagePrints.Fit(LookOf(BuiltInBlocks.GalleryBestOf).Root, "s25_entries", pair, found);
                        SelectionEventBus.Clear();
                        yield return CardTestInput.UntilSettled(Card.Sheet);
                    }
                }
                finally { MediaPagePrints.Leave(Session); }
            }
            Assert.IsEmpty(found, string.Join("\n", found));
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_BestOf_AndWow([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair)
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                var parts = pair.Split('_');
                LookAs(parts[0], parts[1]);
                yield return OpenCardAtTheBestOf(Records());
                yield return HoldAt(1.5f);
                yield return Print("best_" + pair);
                var place = Session.Config.pois.First(p => p != null && p.id == Place);
                var blocks = place.card.blocks.ToList();
                try
                {
                    place.card.blocks = blocks.Take(5).ToList();
                    SelectionEventBus.Clear();
                    yield return CardTestInput.UntilSettled(Card.Sheet);
                    SelectionEventBus.Select(Place);
                    yield return CardTestInput.UntilSettled(Card.Sheet);
                    Card.ShowAt(Place, BlockStackBuilder.MediaWowKey + "_animation");
                    yield return CardTestInput.Settle(0.8f);
                    yield return HoldAt(1.5f);
                    var scroll = Card.Sheet.Stack.Scroll;
                    scroll.scrollOffset -= new Vector2(0f, LookOf(BuiltInBlocks.GalleryWow).Root.worldBound.y - LookOf(BuiltInBlocks.GalleryBestOf).Mosaic.worldBound.y);
                    yield return Frames(4);
                    yield return Print("wow_" + pair);
                }
                finally { place.card.blocks = blocks; }
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_BestOf_Tablet()
        {
            using (new CardTestInput.FixedGameViewSize(800, 1280))
            {
                yield return OpenCardAtTheBestOf(Records());
                yield return HoldAt(1.5f);
                yield return Print("best_tablet");
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_FourHighlights()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                var records = Records();
                foreach (var r in records.Take(4)) r.highlight = true;
                records[3] = new MediaRecord { id = "m_b_tower_hl", file = "images/castle_photo_1.jpg", highlight = true };
                yield return OpenCardAtTheBestOf(records);
                yield return HoldAt(1.5f);
                yield return Print("best_4");
                Debug.Log("[U-MD12c] four highlights: tiles " + LookOf(BuiltInBlocks.GalleryBestOf).Tiles.Count);
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Motion()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return OpenCardAtTheBestOf(Records());
                foreach (var (s, id) in new[] { (0f, "motion_0"), (1.5f, "motion_15"), (3f, "motion_30"), (4f, "motion_40") })
                {
                    yield return HoldAt(s);
                    yield return Print(id);
                    var at = LookOf(BuiltInBlocks.GalleryBestOf);
                    Debug.Log("[U-MD4b] " + id + ": yaw " + Mathf.DeltaAngle(0f, at.MotionOf("m_b_model").Turntable.Yaw).ToString("0.0")
                        + ", pan yaw " + Mathf.DeltaAngle(0f, at.MotionOf("m_b_pano").Panorama.Yaw).ToString("0.0"));
                }
                var look = LookOf(BuiltInBlocks.GalleryBestOf);
                LogRect("mosaic", look.Mosaic);
                LogRect("model tile", look.TileOf("m_b_model").Root);
                var model = look.MotionOf("m_b_model");
                Debug.Log("[U-MD12c] at 4 s: rested " + model.Rested + ", ring shown " + (model.Ring.resolvedStyle.display == DisplayStyle.Flex)
                    + ", yaw " + model.Turntable.Yaw.ToString("0.0") + ", pan yaw " + look.MotionOf("m_b_pano").Panorama.Yaw.ToString("0.0"));
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_ReduceMotion()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
                var container = Session.Config.card_settings.container;
                bool before = container.reduce_motion;
                container.reduce_motion = true;
                try
                {
                    yield return OpenCardAtTheBestOf(Records());
                    yield return CardTestInput.Settle(1.5f);
                    yield return Print("reduce_motion");
                    var look = LookOf(BuiltInBlocks.GalleryBestOf);
                    Debug.Log("[U-MD12c] reduce motion: " + string.Join(", ", look.Motions.Select(m => m.Tile.Record.id + " " + m.Motion + " ring " + (m.Ring != null))));
                }
                finally { container.reduce_motion = before; }
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_CardCaptions([Values("before", "after")] string tag)
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
                foreach (var (place, block) in CaptionBlocks)
                {
                    SelectionEventBus.Clear();
                    yield return CardTestInput.UntilSettled(Card.Sheet);
                    SelectionEventBus.Select(place);
                    yield return CardTestInput.UntilSettled(Card.Sheet);
                    Card.ShowAt(place, block);
                    yield return CardTestInput.Settle(1.0f);
                    yield return CardTestInput.EffectsDone();
                    yield return Print("captions_" + place + "_" + block + "_" + tag);
                }
            }
        }
    }
}
