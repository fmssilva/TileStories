// The real Panorama wall: a record's spot from points or box.
// U-WC2-6: WorldStatesDemo.Record (5.1's ▶) lays a fitting record by Placing; with 3 points its spot's corners land on the points' wall positions (< 1 cm) and the snapped piece takes them, size and turn;
// with none, its place's outline box round the picture at its aspect; on the wall bent into a U, a side arm's place's spot lies on its own face, never the root's plane; the print walk (the ▶ on the plane wall and on the U) by name.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class WorldSpotSceneTests : PanoramaWorldFixture
    {
        private static MediaWorld Fits(string place, List<MediaMatch> match = null) =>
            new() { verb = MediaWorldVerbs.Fit, w = WorldMediaRule.Address(place), match = match ?? new List<MediaMatch>() };

        private Texture Photo(string place) => WallPanelDemo.Guide(_session, place).Photo;

        private static double Aspect(Texture t) => t != null && t.width > 0 ? (double)t.height / t.width : 0.75;

        private POIData Poi(string place) => _session.Config.pois.Find(p => p != null && p.id == place);

        private Vector3[] OnWall(WorldMatch m, double aspect)
        {
            var c = WorldMatchRule.Corners(m, aspect);
            var face = _session.Faces.At((c[0].x + c[2].x) / 2 * 100.0);
            return c.Select(p => WorldDepth.OnWall(face.TransformPoint(p), face.position, face.forward)).ToArray();
        }

        private static void Near(Vector3[] want, Vector3[] got, string what)
        {
            Assert.IsNotNull(got, what + ": a spot");
            for (int i = 0; i < 4; i++) Assert.Less(Vector3.Distance(want[i], got[i]) * 100f, 1f, what + ": corner " + i + " within 1 cm");
        }

        [UnityTest]
        public IEnumerator ThreePoints_TheSpotOnThePoints_TheSnappedPieceTakesIt()
        {
            string place = Place;
            Assert.IsTrue(POIPositionResolver.TryResolvePosition(Poi(place), out var at, false), "precondition: the place's position");
            var photo = Photo(place);
            double aspect = Aspect(photo);
            var pose = new WorldMatch(new Vector3(at.x - 0.12f, at.y + 0.1f, 0f), Quaternion.AngleAxis(6f, Vector3.forward), 0.26f);
            var piece = WorldStatesDemo.Record(_session, Fits(place, WorldMatchRule.PicturePairs(pose, aspect)), photo, MediaKind.Image);
            Assert.IsNotNull(piece, "the ▶ laid the record");
            var want = OnWall(pose, aspect);
            Near(want, piece.Spot, "its spot from its 3 points");
            yield return Until(() => piece.IsSnapped && !piece.Flying && !piece.Settling, 10f);
            Assert.IsTrue(piece.IsSnapped, "it flew to its spot and snapped");
            var wall = piece.Wall;
            var body = piece.Corners(wall).Select(c => WorldDepth.OnWall(c, wall.position, wall.forward)).ToArray();
            Near(want, body, "the snapped piece: its size and turn");
        }

        [UnityTest]
        public IEnumerator NoPoints_ThePlacesOutlineBox()
        {
            string place = Place;
            var photo = Photo(place);
            double aspect = Aspect(photo);
            var box = WorldMatchRule.Box(Poi(place), _session.Config.plane, aspect);
            Assert.IsTrue(box.HasValue, "precondition: the Panorama place has an outline");
            Assert.Greater(Mathf.Abs(WorldItem.DefaultWidthM - box.Value.Scale), 1e-3f, "precondition: not the 40 cm default");
            var piece = WorldStatesDemo.Record(_session, Fits(place), photo, MediaKind.Image);
            Near(OnWall(box.Value, aspect), piece.Spot, "the place's box round the picture");
            Assert.AreEqual(box.Value.Scale, piece.Item.SizeM.x, 1e-4, "the piece takes the box's size");
            yield return null;
        }

        [UnityTest]
        public IEnumerator UWall_ASideArmsPlace_ItsSpotOnItsOwnFace()
        {
            WorldStatesDemo.Shape(_session, WorldStatesDemo.WallShape.U);
            yield return null;
            var faces = _session.Faces;
            Assert.IsTrue(faces.Turns, "precondition: the U turns");
            var side = _session.SpawnedMarkers.Where(m => m != null && m.Face != null && m.Face != faces.Root).Select(m => m.PoiId).FirstOrDefault();
            Assert.IsNotNull(side, "precondition: a place on a side arm");
            var photo = Photo(side);
            var piece = WorldStatesDemo.Record(_session, Fits(side), photo, MediaKind.Image, side);
            Assert.IsNotNull(piece);
            var spot = piece.Spot;
            var face = piece.Wall;
            Assert.AreNotSame(faces.Root, face, "the piece stands on its arm's face");
            foreach (var c in spot) Assert.Less(Mathf.Abs(WorldDepth.Cm(c, face.position, face.forward)), 0.1f, "each corner on that face's plane");
            Assert.Greater(Vector3.Angle(face.forward, faces.Root.forward), 45f, "a turned face, not the root's plane");
        }

        private static IEnumerator Print(string name)
        {
            yield return Wait(0.8f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { System.IO.File.WriteAllBytes(System.IO.Path.GetFullPath(Application.dataPath + "/../../TestEvidence/rounds/U-WC2-6/" + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest, Explicit("print walk: run by name")]
        public IEnumerator Prints_ThePlay_PlacingAtItsSpot_PlaneAndUWall()
        {
            string place = Place;
            var piece = WorldStatesDemo.Record(_session, Fits(place), Photo(place), MediaKind.Image);
            yield return Until(() => piece.IsSnapped && !piece.Flying && !piece.Settling, 10f);
            yield return Print("e_play_plane");
            WorldStatesDemo.Shape(_session, WorldStatesDemo.WallShape.U);
            yield return null;
            var faces = _session.Faces;
            string side = _session.SpawnedMarkers.Where(m => m != null && m.Face != null && m.Face != faces.Root).Select(m => m.PoiId).First();
            piece = WorldStatesDemo.Record(_session, Fits(side), Photo(side), MediaKind.Image, side);
            yield return Until(() => piece.IsSnapped && !piece.Flying && !piece.Settling, 10f);
            yield return Print("e_play_u_wall");
        }
    }
}
