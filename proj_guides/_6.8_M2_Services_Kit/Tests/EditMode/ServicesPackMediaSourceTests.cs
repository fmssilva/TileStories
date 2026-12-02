using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Part 5, packs and the Wi-Fi rule (the Lab's services/packs.js; test15i [packs]) and the media records' source beside Resources
    // with the move test's pure part (_6.0 §3, M2a)
    public class ServicesPackMediaSourceTests
    {
        [Test]
        public void Packs_TheWifiRule_OnMobileDataItWaits_WifiAgainLoadsIt_Remove()
        {
            var policy = new PacksPolicy();
            bool any = policy.wifi == "any";
            Assert.AreEqual((60f, 250f, "wifi", "wifi", "wifi"), (policy.essential, policy.full, policy.wifi, policy.stream, policy.offer), "the Lab's D.app.packs");
            Assert.IsFalse(PackRule.MayLoad(any, NetState.Mobile), "On Wi-Fi only: not on mobile data");
            Assert.IsTrue(PackRule.MayLoad(true, NetState.Mobile), "On any network");
            Assert.IsFalse(PackRule.MayLoad(true, NetState.Slow), "never on a network that is not live");
            var s = PackRule.Ask(PackState.None, PackRule.MayLoad(any, NetState.Mobile));
            Assert.AreEqual(PackState.Waiting, s, "test15i [packs]: on mobile data Download waits for Wi-Fi");
            s = PackRule.NetChanged(s, PackRule.MayLoad(any, NetState.Wifi));
            Assert.AreEqual(PackState.Loading, s, "Wi-Fi again: it loads");
            Assert.AreEqual(PackState.Paused, PackRule.NetChanged(s, false), "the network lost while loading: it pauses at its share (L2e)");
            Assert.AreEqual(PackState.Done, PackRule.Finished(s, true));
            Assert.AreEqual(PackState.Paused, PackRule.Finished(s, false));
            Assert.AreEqual(PackState.Done, PackRule.Ask(PackState.Done, false), "on the phone stays");
            Assert.AreEqual(PackState.None, PackRule.Remove(PackState.Done));
            Assert.AreEqual(PackState.None, PackRule.NetChanged(PackState.None, true), "nothing asked: nothing starts");
            Assert.AreEqual("pack_get pack_waiting pack_loading pack_done pack_paused pack_storage",
                string.Join(" ", new[] { PackState.None, PackState.Waiting, PackState.Loading, PackState.Done, PackState.Paused, PackState.Storage }.Select(PackRule.StateWord)));
            foreach (var st in new[] { PackState.None, PackState.Waiting, PackState.Loading, PackState.Done, PackState.Paused, PackState.Storage })
                Assert.AreEqual(st, PackRule.Parse(PackRule.Name(st)));
            Assert.IsFalse(PackRule.ShowcasePlays(false, NetState.Mobile), "Showcase on mobile data: its still");
        }

        [Test]
        public void Packs_PausedAtItsShare_NotEnoughSpace_AsTheLabsPackLoadAndItsJoiner()
        {
            foreach (var c in LabPacksFixture.Load)
            {
                var s = PackRule.Parse(c.Full);
                long? free = c.FreeMb < 0 ? (long?)null : (long)(c.FreeMb * 1024 * 1024);
                string at = c.Full + " got " + c.Got + " free " + c.FreeMb + " may " + c.MayLoad;
                Assert.AreEqual(c.Load, PackRule.Name(PackRule.Ask(s, c.MayLoad, c.Got, free, LabPacksFixture.FullBytes)), "packLoad: " + at);
                Assert.AreEqual(c.NetChanged == "asked" ? c.Load : c.NetChanged, PackRule.Name(PackRule.NetChanged(s, c.MayLoad, c.Got, free, LabPacksFixture.FullBytes)), "net.changed: " + at);
            }
            Assert.AreEqual(PackState.Paused, PackRule.Progress(PackState.Loading, 0.4, false), "the network cut it: paused at 40 %");
            Assert.AreEqual(PackState.Done, PackRule.Progress(PackState.Loading, 1, true));
            Assert.AreEqual(PackState.Loading, PackRule.Progress(PackState.Loading, 0.6, true));
            Assert.AreEqual(PackState.Storage, PackRule.Progress(PackState.Storage, 1, true), "only a running download moves");
            Assert.AreEqual((40, 180.0 * 1024 * 1024), (PackRule.Percent(0.4), PackRule.NeedBytes(300L * 1024 * 1024, 0.4)), "pack_paused's percent; pack_storage's need");
            Assert.AreEqual("pack_get_btn pack_remove pack_retry  ", string.Join(" ", new[] { PackState.None, PackState.Done, PackState.Storage, PackState.Paused, PackState.Loading }.Select(PackRule.ButtonWord)),
                "Settings' button: Download, Remove, Try again, none while it pauses or loads");
            Assert.AreEqual(0, new PacksSlice().got);
        }

        [Test]
        public void Packs_TheOfferOnceOnWifiAfterTheConsent_ABudgetUnderThePackWarns()
        {
            Assert.IsTrue(PackRule.OfferDue(true, false, PackState.None, NetState.Wifi, false));
            Assert.IsFalse(PackRule.OfferDue(true, true, PackState.None, NetState.Wifi, false), "once (Not now: never again)");
            Assert.IsFalse(PackRule.OfferDue(true, false, PackState.None, NetState.Wifi, true), "never over the consent");
            Assert.IsFalse(PackRule.OfferDue(true, false, PackState.None, NetState.Mobile, false), "on Wi-Fi only");
            Assert.IsFalse(PackRule.OfferDue(true, false, PackState.Done, NetState.Wifi, false), "already on the phone");
            Assert.IsFalse(PackRule.OfferDue(false, false, PackState.None, NetState.Wifi, false), "Never");
            const long MB = 1024 * 1024;
            var over = PackRule.Over(40 * MB, 120 * MB, 60, 50);
            Assert.AreEqual("full", over.Single().Tier, "test15i [packs]: a budget under the pack's size warns on 5.5");
            Assert.AreEqual((120 * MB, 50 * MB), (over[0].Size, over[0].Budget));
            Assert.IsEmpty(PackRule.Over(40 * MB, 120 * MB, 0, 250), "a budget of 0 is none");
        }

        [Test]
        public void MediaSource_ARecordFromAddressables_ALegacyPathFromResources_TheDefaultStock()
        {
            var lib = new List<MediaRecord> { new MediaRecord { id = "castle_hero", file = "castle_hero.jpg" }, new MediaRecord { id = "paco_map", file = "paco_map.jpg" } };
            System.Func<string, bool> catalog = id => id == "castle_hero";
            const string Root = "LivingRoom/CardMedia";
            var a = MediaSourceRule.Pick("media:castle_hero", lib, catalog, Root);
            Assert.AreEqual((MediaSourceKind.Addressables, "castle_hero", "castle_hero"), (a.Kind, a.Key, a.RecordId), "address = the media id");
            Assert.AreEqual(MediaSourceKind.Addressables, MediaSourceRule.Pick("castle_hero", lib, catalog, Root).Kind, "a bare id names its record");
            Assert.AreEqual(MediaSourceKind.Missing, MediaSourceRule.Pick("media:paco_map", lib, catalog, Root).Kind, "a record outside the build's groups");
            Assert.AreEqual(MediaSourceKind.Missing, MediaSourceRule.Pick("media:nothing", lib, catalog, Root).Kind);
            var r = MediaSourceRule.Pick("images/castle_then.jpg", lib, catalog, Root);
            Assert.AreEqual((MediaSourceKind.Resources, "LivingRoom/CardMedia/images/castle_then"), (r.Kind, r.Key), "a legacy path, beside: Resources without its extension");
            Assert.AreEqual("audio/guide_castle_en", MediaSourceRule.ResourcesPath("", "\\audio\\guide_castle_en.mp3"));
            var d = MediaSourceRule.Pick("default:azulejo_arch", lib, catalog, Root);
            Assert.AreEqual((MediaSourceKind.DefaultLibrary, "azulejo_arch"), (d.Kind, d.Key));
            Assert.AreEqual(MediaSourceKind.Missing, MediaSourceRule.Pick("  ", lib, catalog, Root).Kind);
        }

        [Test]
        public void MoveTest_EveryFieldTheSameBytesBeforeAndAfter_TheIdsOfLivingRoomsFiles()
        {
            var before = new[] { new MediaFieldUse("lamp/hero/img", "images/castle_hero.jpg"), new MediaFieldUse("lamp/gallery/1", "images/castle_gallery_1.jpg"),
                new MediaFieldUse("lamp/audio/pt", "audio/guide_castle_pt.mp3"), new MediaFieldUse("paco/map", "images/gone.jpg") };
            var after = new[] { new MediaFieldUse("lamp/hero/img", "media:castle_hero"), new MediaFieldUse("lamp/gallery/1", "media:castle_gallery_1"),
                new MediaFieldUse("lamp/audio/pt", "media:guide_castle_pt"), new MediaFieldUse("paco/map", "media:gone") };
            var bytes = new Dictionary<string, string> { { "images/castle_hero.jpg", "h1" }, { "images/castle_gallery_1.jpg", "h2" }, { "audio/guide_castle_pt.mp3", "h3" },
                { "media:castle_hero", "h1" }, { "media:castle_gallery_1", "h2x" } };
            System.Func<MediaFieldUse, string> hash = u => bytes.TryGetValue(u.Value, out var h) ? h : null;
            var p = MediaMoveRule.Compare(before, after, hash, hash);
            Assert.AreEqual("Lost lamp/audio/pt | Changed lamp/gallery/1 | MissingBefore paco/map",
                string.Join(" | ", p.OrderBy(x => x.Kind).Select(x => x.Kind + " " + x.Where)), "a clean move: no Lost, no Changed");
            Assert.IsEmpty(MediaMoveRule.Compare(before.Take(1), after.Take(1), hash, hash));
            Assert.AreEqual(("castle_hero", "guide_castle_en", "guide_castle_en_captions", "lisbon_square_castle_55s_pt_captions", "146267_livingroom2_tex"),
                (MediaMoveRule.IdOf("images/castle_hero.jpg"), MediaMoveRule.IdOf("audio/guide_castle_en.mp3"), MediaMoveRule.IdOf("audio/guide_castle_en.vtt"),
                 MediaMoveRule.IdOf("video/lisbon_square_castle_55s_pt.vtt"), MediaMoveRule.IdOf("models/146267-LivingRoom2-tex.glb")), "a lowercase snake slug");
            var problems = new List<MediaMoveProblem>();
            var ids = MediaMoveRule.Ids(new[] { "images/azulejo_detail.jpg", "images/castle_map.jpg", "maps/castle_map.png" }, problems);
            Assert.AreEqual(2, ids.Count);
            Assert.AreEqual((MediaMoveProblemKind.IdClash, "maps/castle_map.png"), (problems.Single().Kind, problems.Single().Where), "two files on one id: named by hand");
        }
    }
}
