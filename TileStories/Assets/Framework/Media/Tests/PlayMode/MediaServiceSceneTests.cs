using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Tests
{
    // MediaService on the REAL LivingRoom wall (MD-27, 364): composed at boot (the port finds it, the card's files feed the implicit set),
    // one reader of the records (CardHost.MediaRecords is Media's list, the same object), and a live swap reaches both.
    [Category("Media")]
    public class MediaServiceSceneTests : SearchSceneFixture
    {
        [UnityTearDown]
        public IEnumerator GiveTheRecordsBack()
        {
            CardHost.Of(Session)?.UseMedia(null);
            yield return null;
        }

        [UnityTest]
        public IEnumerator TheCardReadsMediasRecords_TheSameList_AndALiveSwapReachesBoth()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            var media = MediaService.Of(Session);
            Assert.AreSame(media.Records, CardHost.Of(Session).MediaRecords, "one reader: the card's list is Media's");
            var pushed = new List<MediaRecord> { new MediaRecord { id = "m_live_1", file = "images/paco_gallery_1.jpg" } };
            media.UseRecords(pushed);
            yield return null;
            Assert.AreSame(pushed, CardHost.Of(Session).MediaRecords, "the live swap reaches the card");
            Assert.AreEqual("m_live_1", RegionLookupRule.RecordOf(CardHost.Of(Session).MediaRecords, "images/paco_gallery_1.jpg")?.id);
        }

        [UnityTest]
        public IEnumerator TheBootComposedThePort_AndThePaintingsImplicitSetIsItsCardsFiles()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            Assert.AreSame(MediaService.Of(Session), MediaPort.For(Session.gameObject) as MediaService, "AppMediaHost composed the port at boot");
            var painting = Session.Config.pois.Single(p => p.id == "painting");
            var files = CardMediaFilesRule.Files(painting, Session.Config.card_settings, BlockRegistry.Shared);
            var set = MediaService.Of(Session).SetOf("poi:painting");
            Assert.IsNotEmpty(set.Items, "the painting's card shows media");
            CollectionAssert.AreEqual(files.Select(f => RegionLookupRule.Key(f.File)).Distinct().ToArray(), set.Items.Select(r => r.file).ToArray());
            Assert.IsFalse(MediaService.Of(Session).IsOpen);
        }
    }
}
