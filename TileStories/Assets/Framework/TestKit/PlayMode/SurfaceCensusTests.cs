// SurfaceCensus verdicts: V8 glass, kit-flat, by design (pictures, notices, hidden volumes) and off.
using NUnit.Framework;
using UnityEngine;

namespace TileStories.Tests
{
    [Category("TestKit")]
    public class SurfaceCensusTests
    {
        private static SurfaceCensus.Box Painted(string classes) =>
            new() { Classes = classes, Bound = new Rect(0, 0, 200, 60), Face = new Color(1f, 1f, 1f, 0.8f) };

        [Test]
        public void ALocalPaintedBox_IsOff_AndAWornSurface_IsV8()
        {
            var local = Painted("card-footer");
            Assert.IsTrue(SurfaceCensus.Seen(local), "precondition: 200x60 at 0.8 is seen");
            Assert.AreEqual(SurfaceCensus.Off, SurfaceCensus.Verdict(local));

            var worn = Painted("ts-surface ts-surface--glass");
            worn.VolumeShown = true;
            worn.Glint = true;
            worn.Layers = 4;
            worn.Kind = "glass";
            Assert.AreEqual(SurfaceCensus.KitV8, SurfaceCensus.Verdict(worn));

            var playful = Painted("ts-surface ts-surface--glass");
            playful.Hand = true;
            playful.Glint = true;
            Assert.AreEqual(SurfaceCensus.KitV8, SurfaceCensus.Verdict(playful), "Playful: the hand line with its glints");
        }

        [Test]
        public void AKitPartWithAnEmptyVolume_IsFlat_NoticesAndPicturesAreByDesign()
        {
            var flat = Painted("ts-commands__floor");
            flat.Kind = "commands-item";
            flat.Kit = SurfaceCensus.IsKit(flat.Classes);
            Assert.IsTrue(flat.Kit, "ts-commands is a kit block");
            Assert.IsFalse(SurfaceCensus.IsKit("poi-card ts-card ts-theme-default"), "a domain box with root classes");
            Assert.AreEqual(SurfaceCensus.KitFlat, SurfaceCensus.Verdict(flat), "a volume kind with no layers");

            Assert.AreEqual(SurfaceCensus.ByDesign, SurfaceCensus.Verdict(Painted("ts-message ts-message--system")), "PR-27: notices are ink, never glass");
            var hidden = Painted("ts-ibtn__disc");
            hidden.Kit = true;
            hidden.KitHidden = true;
            Assert.AreEqual(SurfaceCensus.ByDesign, SurfaceCensus.Verdict(hidden), "a volume the kit hides on purpose (in a field, plain)");
            var picture = Painted("card-hero");
            picture.Picture = true;
            Assert.AreEqual(SurfaceCensus.ByDesign, SurfaceCensus.Verdict(picture));
        }

        [Test]
        public void SmallOrClearBoxes_AreNotCounted_AndGoldIsTold()
        {
            Assert.IsFalse(SurfaceCensus.Seen(new SurfaceCensus.Box { Bound = new Rect(0, 0, 10, 10), Face = Color.white }), "under 300 pt2");
            Assert.IsFalse(SurfaceCensus.Seen(new SurfaceCensus.Box { Bound = new Rect(0, 0, 200, 60), Face = new Color(1, 1, 1, 0.02f) }), "clear");
            Assert.IsFalse(SurfaceCensus.Seen(new SurfaceCensus.Box { Bound = new Rect(0, 0, 390, 1), Face = Color.white }), "a hairline");
            Assert.IsTrue(SurfaceCensus.Gold(new Color32(0xF2, 0xB5, 0x44, 0xFF)), "the CTA gold");
            Assert.IsFalse(SurfaceCensus.Gold(new Color32(0x93, 0xB5, 0xEE, 0xFF)), "the sky accent");
        }
    }
}
