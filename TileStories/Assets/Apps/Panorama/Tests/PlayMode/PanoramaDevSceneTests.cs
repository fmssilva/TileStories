// The Panorama dev scene: each print with its markers, and the Castelo's media for real
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Panorama.Tests
{
    // The printed dev wall in the Editor (fake AR: the mock tracker, WallPrintsBackdrop's prints): the REAL Panorama data through the
    // REAL WallSession. Each print shows every place that stands on it, at its face cm, in view; the Castelo's records each open in
    // Media and their files load from the Editor-only Resources folder by the wall's media path. A print of each goes to
    // TestEvidence/Panorama/.
    [Category("Panorama")]
    public class PanoramaDevSceneTests
    {
        private const string ScenePath = FrameworkPaths.Apps + "/Panorama/Dev/PanoramaDevScene.unity";
        private const string Castelo = "castelo_de_sao_jorge";
        // - a marker stands at its place's own point (float positions through two transforms)
        private const float SpotToleranceM = 0.001f;

        private WallSession _session;
        private WallPrintsBackdrop _backdrop;

        [UnitySetUp]
        public IEnumerator LoadTheScene()
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#endif
            _session = null;
            _backdrop = null;
            for (int i = 0; i < 600 && (_session == null || _session.Config == null || _session.SpawnedMarkers.Count == 0); i++)
            {
                if (_session == null) _session = Object.FindFirstObjectByType<WallSession>();
                yield return null;
            }
            Assert.IsNotNull(_session?.Config, "the Panorama wall loaded");
            _backdrop = Object.FindFirstObjectByType<WallPrintsBackdrop>();
            Assert.IsNotNull(_backdrop, "the scene's print backdrop");
            for (int i = 0; i < 120 && _backdrop.Root == null; i++) yield return null;
            Assert.IsNotNull(_backdrop.Root, "the backdrop built");
        }

        // Check, per print, that each place on it has its marker at its own point, inside the camera's view, and print it
        [UnityTest]
        public IEnumerator EachPrint_ShowsItsPlacesMarkers_AtTheirFaceCm_InView([Values("print_v1_c", "print_v2_a", "print_v2_b")] string faceId)
        {
            Assert.IsTrue(_backdrop.Stand(faceId), "the camera stands at " + faceId);
            yield return null;
            yield return new WaitForEndOfFrame();
            var face = _session.Config.plane.faces.Single(f => f.id == faceId);
            var cam = Camera.main;
            var root = _session.MarkerSpawnRoot;
            var on = _session.Config.pois.Where(p => WallFaceRule.FaceAt(_session.Config.plane.faces, p.position.x * 100.0) == face).ToList();
            Assert.GreaterOrEqual(on.Count, 8, faceId + " holds its printed places");
            foreach (var poi in on)
            {
                var marker = _session.SpawnedMarkers.FirstOrDefault(m => m != null && m.GetComponentInParent<POIAnchor>()?.Data?.id == poi.id);
                Assert.IsNotNull(marker, poi.id + " has a marker");
                Vector3 expected = root.TransformPoint(new Vector3(poi.position.x, poi.position.y, 0f));
                Assert.Less(Vector3.Distance(expected, marker.transform.position), SpotToleranceM, poi.id + " at its place's point");
                Vector3 vp = cam.WorldToViewportPoint(marker.transform.position);
                Assert.That(vp.z, Is.GreaterThan(0f), poi.id + " in front of the camera");
                Assert.That(vp.x, Is.InRange(0f, 1f), poi.id + " inside the view");
                Assert.That(vp.y, Is.InRange(0f, 1f), poi.id + " inside the view");
            }
            yield return Print(faceId);
        }

        // Check every Castelo record opens in Media at its item, and every file it names loads by the wall's media path
        [UnityTest]
        public IEnumerator TheCastelo_OpensEveryMediaKind_AndEachFileLoadsFromItsEditorResources()
        {
            var media = MediaService.Of(_session);
            var set = media.SetOf(MediaSet.PlacePrefix + Castelo);
            Assert.AreEqual(9, set.Items.Count, "the Castelo's set");
            CollectionAssert.IsSubsetOf(MediaRecordKinds.All, set.Items.Select(r => r.kind).Distinct().ToList(), "every kind");

            var source = new ResourcesMediaSource(_session.Config.card_settings.media_resources_path);
            foreach (var record in set.Items)
            {
                Assert.IsTrue(media.Open(set, record.id, new MediaOrigin("poi:" + Castelo)), record.id + " opens");
                Assert.AreEqual(record.id, media.State.Item, record.id + " is the item shown");
                media.Close();
                if (record.kind == MediaRecordKinds.Animation || MediaPathRule.IsDefaultKey(record.file)) continue;
                Object asset = record.kind == MediaRecordKinds.Video ? source.Load<UnityEngine.Video.VideoClip>(record.file)
                    : record.kind == MediaRecordKinds.Audio ? source.Load<AudioClip>(record.file)
                    : source.Load<Texture2D>(record.file);
                Assert.IsNotNull(asset, record.file + " loads from Resources/" + source.Root + " (an Editor folder's)");
                source.Release(record.file);
            }

            SelectionEventBus.Select(Castelo);
            var card = Object.FindFirstObjectByType<PoiCardHost>();
            Assert.IsNotNull(card, "the scene's card host");
            yield return CardTestInput.UntilSettled(card.Sheet);
            card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(card.Sheet);
            yield return Print("castelo_card_top");
            var gallery = card.Sheet.Stack.BoundViews.FirstOrDefault(v => v is GalleryBlockView);
            Assert.IsNotNull(gallery, "the Castelo's card shows its gallery");
            card.Sheet.Stack.Scroll.ScrollTo(card.Sheet.Stack.SlotOf(gallery));
            yield return CardTestInput.Settle(0.3f);
            yield return Print("castelo_card_gallery");
        }

        private static IEnumerator Print(string name)
        {
            yield return new WaitForSecondsRealtime(0.3f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("Panorama", name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }
    }
}
