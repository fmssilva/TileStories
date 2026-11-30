using NUnit.Framework;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The wall unit to cm and metres (the Lab's pxcm reads, rtWall, routeMetres, zoneMetres, ssUnitsPerM); 3.1.2 the-wall-s-scale
    public class WallUnitsTests
    {
        [Test]
        public void TheLabsWall_ItsPhotosUnits_3Point8ACm()
        {
            var u = LabWallFixture.Units();
            Assert.AreEqual(3.8, u.UnitsPerCm, 1e-6);
            Assert.AreEqual(1, u.ToCm(3.8), 1e-6);
            Assert.AreEqual(38, u.ToUnits(10), 1e-4);
            Assert.AreEqual(1.684, u.PhotoLengthM, 1e-3, "640 units at 3.8 a cm: the Lab's short wall, 1.68 m");
            Assert.AreEqual(116.2, u.HeightCm, 0.1);
        }

        [Test]
        public void UntilVerified_TheWalkingLengthIsThePhotos_AndNoDistanceIsShown()
        {
            var u = LabWallFixture.Units();
            Assert.IsFalse(u.Verified);
            var unverified = new WallUnits(WallUnits.FromLab(640, 441.5, 3.8, verified: false, measuredM: 22.5));
            Assert.AreEqual(unverified.PhotoLengthM, unverified.LengthM, 1e-9, "a measured length counts only once verified");
            Assert.AreEqual(u.PhotoLengthM, u.LengthM, 1e-9);
            Assert.IsNull(u.ShownMetres(0, 320), "a wrong scale never says a wrong distance");
            var real = new WallUnits(WallUnits.FromLab(640, 441.5, 3.8, verified: true, measuredM: 22.5));
            Assert.AreEqual(22.5, real.Metres(0, 640), 1e-9, "the Lab's Real length");
            Assert.AreEqual(11.25, real.MetresAt(320), 1e-9);
            Assert.AreEqual(640 / 22.5, real.UnitsPerM, 1e-9);
            Assert.AreEqual(11.25, real.ShownMetres(320, 0).Value, 1e-9, "shown once verified, whatever the order");
            var verifiedOnly = new WallUnits(WallUnits.FromLab(640, 441.5, 3.8, verified: true));
            Assert.AreEqual(verifiedOnly.PhotoLengthM, verifiedOnly.LengthM, 1e-9, "verified with no measured length: the photo's");
        }

        [Test]
        public void ThePanorama_UnitsAreCm_ItsLengthAbout23Point9M_ASectionsMetres()
        {
            var u = PanoramaFixture.Units();
            Assert.AreEqual(1, u.UnitsPerCm, 1e-9);
            Assert.AreEqual(1806, u.ToCm(1806), 1e-9);
            Assert.AreEqual(23.9, u.PhotoLengthM, 0.05, "the panel: about 23.9 m");
            Assert.AreEqual(2.8, u.Metres(212.2, 492.2), 1e-4, "Belem's print: 2.8 m");
            Assert.AreEqual(1, new WallUnits(new WallPlaneData { w = 100, h = 10, cm_per_unit = 0 }).CmPerUnit, "no scale: a unit is a cm");
            Assert.AreEqual((2393.4f, 114f), (u.MediaPlane.W, u.MediaPlane.H), "M2's media rules read the same plane");
        }
    }
}
