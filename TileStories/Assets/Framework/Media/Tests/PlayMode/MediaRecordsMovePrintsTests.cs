// Prints of the record move: galleries and moved items, before and after.
// Real LivingRoom records; galleries, the film and the castle panel in the 4 looks, the other items in premium light.
// Out: TestEvidence/rounds/U-CARD-MEDIA-DATA/prints/<run>/<page>_<look>.png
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
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Media")]
    public class MediaRecordsMovePrintsTests : SearchSceneFixture
    {
        private static readonly string[] Places = { "lamp", "lamp_military", "painting" };
        private static readonly string[] EveryLook = { "video/lisbon_square_castle_55s.mp4", "images/castle_then.jpg" };
        private static readonly string[] OneLook =
        {
            "images/castle_gallery_1.jpg", "images/castle_gallery_2.jpg", "images/castle_gallery_3.jpg", "images/castle_gallery_4.jpg",
            "images/paco_gallery_1.jpg", "images/paco_gallery_2.jpg", "images/paco_gallery_3.jpg", "images/paco_gallery_4.jpg", "images/paco_hotspots.jpg",
        };

        private MediaService Media => MediaService.Of(Session);
        private static AppScreensHost Screens => Object.FindFirstObjectByType<AppScreensHost>();
        private string _folder;

        [UnityTearDown]
        public IEnumerator Restore()
        {
            if (Media.IsOpen) Media.Close();
            AppScreens.Router?.ClosePath();
            SelectionEventBus.Clear();
            MediaPagePrints.Leave(Session);
            yield return null;
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_GalleriesAndItems([Values("before", "after")] string run)
        {
            _folder = "rounds/U-CARD-MEDIA-DATA/prints/" + run;
            for (int i = 0; i < 120 && (Session.Config == null || Screens == null); i++) yield return null;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                foreach (string pair in MediaPagePrints.Pairs)
                {
                    MediaPagePrints.Look(pair);
                    yield return MediaPagePrints.Wall(Session, "normal");
                    foreach (string place in Places)
                    {
                        yield return Open(place, "");
                        yield return Print(place + "_gallery_" + pair);
                        yield return Leave();
                    }
                    foreach (string file in EveryLook) yield return Item("lamp", file, pair);
                    if (pair != MediaPagePrints.Pairs[0]) continue;
                    foreach (string file in OneLook) yield return Item(file.Contains("paco") ? "painting" : "lamp", file, pair);
                }
            }
        }

        private IEnumerator Item(string place, string file, string pair)
        {
            string name = Path.GetFileNameWithoutExtension(file) + "_" + pair;
            var record = RegionLookupRule.RecordOf(Media.Records, file);
            if (record == null || string.IsNullOrEmpty(record.id))
            {
                Debug.Log("[U-CARD-MEDIA-DATA] " + file + ": no record, no item page of its own");
                yield break;
            }
            yield return Open(place, record.id);
            yield return Print(name);
            var point = Page?.Q<TsPointMarker>("point-2");
            if (point != null)
            {
                yield return CardTestInput.Tap(Page.panel, point.worldBound.center);
                yield return CardTestInput.Settle(0.6f);
                yield return Print(name + "_point2");
            }
            yield return Leave();
        }

        private VisualElement Page => Screens.PagesLayer.Q("md-item");

        private IEnumerator Open(string place, string item)
        {
            SelectionEventBus.Select(place);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            var set = Media.SetOf(MediaSet.PlacePrefix + place);
            Assert.IsNotEmpty(set.Items, place + ": its media");
            if (item != "")
            {
                Media.Open(set, item, new MediaOrigin(MediaSet.PlacePrefix + place));
                yield return CardTestInput.Settle(0.8f);
                yield break;
            }
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            var bar = Card.Sheet.Slots.Bar;
            int index = bar.Entries.ToList().FindIndex(e => e.Item.Families != null && e.Item.Families.Count > 0 && e.Item.Families[0] == BuiltInFamilies.Media);
            if (index < 0)
            {
                Media.Open(set, "", new MediaOrigin(MediaSet.PlacePrefix + place, way: MediaOrigin.Kind.SeeAll));
                yield return CardTestInput.Settle(0.8f);
                yield break;
            }
            var button = bar.Drawing.Items[index + bar.Actions.Count].Button;
            for (int i = 0; i < 120 && button.worldBound.height <= 0f; i++) yield return null;
            yield return CardTestInput.Tap(button.panel, button.worldBound.center);
            yield return CardTestInput.Settle(0.8f);
        }

        private IEnumerator Leave()
        {
            if (Media.IsOpen) Media.Close();
            AppScreens.Router?.ClosePath();
            SelectionEventBus.Clear();
            for (int i = 0; i < 4; i++) yield return null;
        }

        private IEnumerator Print(string id)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor(_folder, id + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }
    }
}
