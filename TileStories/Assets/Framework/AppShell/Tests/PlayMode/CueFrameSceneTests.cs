// A tour step's cues on the real LivingRoom scene (U-DC16).
// Each d: cue opens the story picture's record on Média's item page, its gold frame on the detail (DC-245); the page open, the next cues frame at once (the line leaves the first cue's hand walk its time).
// Its prints are the round's Game view walk (TestEvidence/U-DC16/udc16_cue_<n>_<word>.png).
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
using TileStories.DevTools;
using TileStories.Guide;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class CueFrameSceneTests : SearchSceneFixture
    {
        private const string Painting = "painting", Picture = "block_19";
        private const string Line = "Look: the long palace along the river front, and on its far end the corner tower, and a fountain for the fireworks.";
        private static readonly (string Id, string Word, Rect Rect)[] Details =
        {
            ("dpalace", "palace", new Rect(0.2f, 0.42f, 0.8f, 0.2f)),
            ("dtower0", "tower", new Rect(0f, 0.2f, 0.25f, 0.42f)),
            ("dfount0", "fountain", new Rect(0.34f, 0.5f, 0.34f, 0.34f)),
        };

        private PoiCardSheetView Sheet => Card.Sheet;
        private GuideTourHost _tour;
        private POIData _place;
        private string _tourBefore, _record, _addedItem;

        [UnityTearDown]
        public IEnumerator Restore()
        {
            _tour?.Runner?.Stop();
            _tour?.Voice?.Stop();
            if (_place != null && _tourBefore != null) _place.tour = JsonUtility.FromJson<GuideScript>(_tourBefore);
            for (int i = 0; i < 4 && Session != null && MediaService.Of(Session).IsOpen; i++) MediaService.Of(Session).Close();
            if (_addedItem != null) _place?.media?.items?.Remove(_addedItem);
            _addedItem = null;
            if (Session != null) CardHost.Of(Session).UseMedia(null);
            Card?.ShowMark.Clear();
            SelectionEventBus.Clear();
            yield return null;
            yield return CardTestInput.EffectsDone();
        }

        private string File0 => BlockMediaRule.Images(_place.card.blocks.Single(b => b.key == Picture))[0];

        private IEnumerator Open(string gone = null)
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            _place = Session.Config.pois.Single(p => p.id == Painting);
            _tourBefore = JsonUtility.ToJson(_place.tour ?? new GuideScript());
            var records = new List<MediaRecord>();
            foreach (string json in Directory.GetFiles(Path.Combine(Application.dataPath, "Apps/LivingRoom/Data/media"), "*.json"))
            {
                var real = JsonUtility.FromJson<MediaRecord>(File.ReadAllText(json));
                if (real == null) continue;
                if (real.file == File0)
                {
                    _record = real.id;
                    real.regions = Details.Select(d => new MediaRegion { id = d.Id, name = new List<ScopeCell> { new("en", "the " + d.Word) }, rect = RegionRectRule.Stored(d.Rect) }).ToList();
                }
                records.Add(real);
            }
            Assert.IsNotNull(_record, "precondition: the story's first picture has a record");
            if (_place.media?.items != null && !_place.media.items.Contains(_record)) { _place.media.items.Add(_record); _addedItem = _record; }
            CardHost.Of(Session).UseMedia(records);
            var cues = Details.Select(d => new GuideCue { at = new List<ScopeCell> { new("en", d.Word) }, target = RegionLookupRule.Path(Painting, Picture, 0, d.Id) }).ToList();
            if (gone != null) cues = new List<GuideCue> { new GuideCue { at = new List<ScopeCell> { new("en", gone) }, target = RegionLookupRule.Path(Painting, Picture, 0, "dgone00") } };
            _place.tour = new GuideScript
            {
                source = "written",
                steps = new List<GuideStep> { new GuideStep { id = "u16", @ref = "b:" + Picture, text = new List<ScopeCell> { new("en", Line) }, cues = cues } },
            };

            _tour = GuideTourHost.Of(Session);
            _tour.UseOutput(new ManualAudioOutput());
            _tour.Voice.Secrets = () => new MemorySecretStore();
            if (!Sheet.IsOpen || Card.ShownPoiId != Painting) SelectionEventBus.Select(Painting);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return CardTestInput.EffectsDone();
            Assert.IsTrue(Sheet.IsOpen && Card.ShownPoiId == Painting, "precondition: the painting's card is open");
            Sheet.ScrollToBlock(Picture, "");
            yield return CardTestInput.UntilStill(Sheet);
            yield return CardTestInput.EffectsDone();
            Assert.IsNull(Card.ShowMark.On, "precondition: nothing marked");
        }

        private static string PointShown()
        {
            var page = MediaPageMount.Current?.Page;
            if (page == null || !MediaPageMount.Current.View.IsOpen) return null;
            var frame = page.Picture?.Chosen;
            bool drawn = frame != null && frame.resolvedStyle.display == DisplayStyle.Flex && frame.worldBound.width > 0f;
            return drawn ? page.State.Point : null;
        }

        private static IEnumerator Print(string name)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("U-DC16", "udc16_" + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest]
        public IEnumerator EachWord_PutsTheMarkOnItsDetail_InTheLinesOrder()
        {
            yield return Open();
            var fired = new List<string>();
            _tour.Runner.CueFired += (s, c) => fired.Add(c.at[0].value);
            _tour.StartTour(_place);
            Assert.IsTrue(_tour.Runner.Playing, "precondition: the tour plays");

            var seen = new List<string>();
            var media = MediaService.Of(Session);
            var trace = new List<string>();
            string last = "";
            for (int frame = 0; frame < 1200 && seen.Count < Details.Length && _tour.Runner.Playing; frame++)
            {
                yield return null;
                string point = PointShown();
                string now = fired.LastOrDefault() + ">" + (media.IsOpen ? media.State.Page?.Point ?? "-" : "shut") + "/" + (point ?? "-") + " [" + string.Join(" | ", _tour.Shows.Log) + "]";
                if (now != last) trace.Add(Time.frameCount + ":" + (last = now));
                if (point == null) continue;
                foreach (var d in Details)
                    if (!seen.Contains(d.Word) && fired.LastOrDefault() == d.Word && point == ShowTarget.Detail + ":" + d.Id)
                    {
                        seen.Add(d.Word);
                        Assert.AreEqual(_record, media.State.Item, "the story picture's own record");
                        yield return Print("cue_" + seen.Count + "_" + d.Word);
                    }
            }
            CollectionAssert.AreEqual(new[] { "palace", "tower", "fountain" }, fired, "each cue fired once, at its word, in the line's order");
            CollectionAssert.AreEqual(new[] { "palace", "tower", "fountain" }, seen, "the item page's gold frame stood on each detail in turn (DC-245): " + string.Join(" ; ", trace));
            Assert.IsTrue(media.IsOpen && media.Levels.Last() == MediaDepthRule.Item, "Média's item page, not a zoom in the card");
            Assert.IsNull(Card.ShowMark.Frame, "no corners left on the card");
        }

        [UnityTest]
        public IEnumerator ACueWhoseDetailIsGone_MarksNothing_AndAWarningNamesItByItsWord()
        {
            yield return Open(gone: "tower");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"\[Guide\] painting step u16: .*tower \(missing\)"));
            bool fired = false;
            _tour.Runner.CueFired += (s, c) => fired = true;
            _tour.StartTour(_place);
            for (int frame = 0; frame < 900 && !fired; frame++) yield return null;
            Assert.IsTrue(fired, "precondition: the cue's word was reached");
            for (int i = 0; i < 10; i++) yield return null;
            Assert.IsNull(Card.ShowMark.On, "nothing is marked");
            Assert.IsFalse(MediaService.Of(Session).IsOpen, "no item page opens for a gone detail");
        }
    }
}
