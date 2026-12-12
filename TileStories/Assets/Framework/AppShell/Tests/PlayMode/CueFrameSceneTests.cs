// A tour step's cues on the real LivingRoom scene (U-DC16; DC-182, DC-212): each word of the line puts the show mark on its named detail.
// Its prints are the round's Game view walk (TestEvidence/U-DC16/udc16_cue_<n>_<word>.png).
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.DevTools;
using TileStories.Guide;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // - a fixture place (the Ribeira Palace's Zoom Image picture) with 3 named details (palace, tower, fountain: the Lab's g3 regions) and
    //   one written step whose line names them, a cue each: as the voice reaches each word the mark stands on that detail's centre
    //   (where the frame shows it), in the line's order
    // - a cue whose detail was deleted: nothing is marked and a warning names it by its word, "tower (missing)"
    [Category("AppShell")]
    public class CueFrameSceneTests : SearchSceneFixture
    {
        private const string Painting = "painting", Picture = "block_10";
        private const string Line = "Look: the long palace, its corner tower, and a fountain for the fireworks.";
        private static readonly (string Id, string Word, Rect Rect)[] Details =
        {
            ("dpalace", "palace", new Rect(0.2f, 0.42f, 0.8f, 0.2f)),
            ("dtower0", "tower", new Rect(0f, 0.2f, 0.25f, 0.42f)),
            ("dfount0", "fountain", new Rect(0.34f, 0.5f, 0.34f, 0.34f)),
        };

        private PoiCardSheetView Sheet => Card.Sheet;
        private GuideTourHost _tour;
        private POIData _place;
        private string _tourBefore;

        [UnityTearDown]
        public IEnumerator Restore()
        {
            _tour?.Runner?.Stop();
            _tour?.Voice?.Stop();
            if (_place != null && _tourBefore != null) _place.tour = JsonUtility.FromJson<GuideScript>(_tourBefore);
            if (Session != null) CardHost.Of(Session).UseMedia(new List<MediaRecord>());
            Card?.ShowMark.Clear();
            SelectionEventBus.Clear();
            yield return null;
            yield return CardTestInput.EffectsDone();
        }

        private string File0 => BlockMediaRule.Images(_place.card.blocks.Single(b => b.key == Picture))[0];

        // The painting's card at Half, its picture's details given, its tour one written step with a cue per detail (`gone`: a cue whose
        // detail is not in the record)
        private IEnumerator Open(string gone = null)
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            _place = Session.Config.pois.Single(p => p.id == Painting);
            _tourBefore = JsonUtility.ToJson(_place.tour ?? new GuideScript());
            CardHost.Of(Session).UseMedia(new List<MediaRecord>
            {
                new MediaRecord
                {
                    id = "m_painting_1", file = File0,
                    regions = Details.Select(d => new MediaRegion { id = d.Id, name = new List<ScopeCell> { new("en", "the " + d.Word) }, rect = RegionRectRule.Stored(d.Rect) }).ToList(),
                },
            });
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
            // - the picture already in view: a cue's way to it is nothing to walk (U-DC17's hand would take ~1 s, longer than the gap
            //   between two cue words), so each cue shows at its word
            Sheet.ScrollToBlock(Picture, "");
            yield return CardTestInput.UntilStill(Sheet);
            yield return CardTestInput.EffectsDone();
            Assert.IsNull(Card.ShowMark.On, "precondition: nothing marked");
        }

        // Where a detail's centre is on the screen now: its picture's frame, scale-and-crop, and the guide's zoom (U-DC15) as it stands
        private Vector2 CentreOf(Rect natural)
        {
            var frame = Sheet.Stack.SlotOfBlock(Picture).Q(className: "card-image");
            var texture = frame.Q(className: "card-image__picture").resolvedStyle.backgroundImage.texture;
            var at = RegionRectRule.InFrame(natural, (float)texture.width / texture.height, frame.layout.width / frame.layout.height);
            var zoom = Card.ShowMark.ZoomState;
            var local = zoom.Offset + new Vector2(at.center.x * frame.layout.width, at.center.y * frame.layout.height) * zoom.Scale;
            return frame.worldBound.position + local;
        }

        // The centre of the camera corners on the screen (null: none drawn)
        private Vector2? CornersCentre()
        {
            var corners = Card.ShowMark.Frame;
            if (corners?.Target == null || corners.worldBound.width <= 0f) return null;
            return corners.worldBound.position + corners.Target.Value.center;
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
            for (int frame = 0; frame < 1200 && seen.Count < Details.Length && _tour.Runner.Playing; frame++)
            {
                yield return null;
                var at = CornersCentre();
                if (!at.HasValue) continue;
                var centre = at.Value;
                foreach (var d in Details)
                    if (!seen.Contains(d.Word) && fired.LastOrDefault() == d.Word && Vector2.Distance(centre, CentreOf(d.Rect)) < 3f)
                    {
                        seen.Add(d.Word);
                        yield return Print("cue_" + seen.Count + "_" + d.Word);
                    }
            }
            CollectionAssert.AreEqual(new[] { "palace", "tower", "fountain" }, fired, "each cue fired once, at its word, in the line's order");
            CollectionAssert.AreEqual(new[] { "palace", "tower", "fountain" }, seen, "the camera corners stood on each detail in turn (U-DC15)");
            Assert.IsTrue(Sheet.Stack.SlotOfBlock(Picture).Contains(Card.ShowMark.Frame), "on the picture's block");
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
        }
    }
}
