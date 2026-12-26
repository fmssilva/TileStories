// A wall_fixed marker in the Editor's preview shows its authored facing.
// The SceneView camera may stand behind it; the read-from-front turn is the running marker's (MarkerBillboard), never the
// authoring preview's, so the scene-edit path neither saves nor reverts a turn it did not make (U-CL-WALL review).
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Editor;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class WallFixedAuthoringPreviewTests
    {
        private POIEditorToolWindow _window;
        private GameObject _rig, _marker, _cam;

        [SetUp]
        public void SetUp()
        {
            _window = ScriptableObject.CreateInstance<POIEditorToolWindow>();
            _rig = new GameObject("POIEditorRig");
            _marker = new GameObject("poi_a");
            _marker.transform.SetParent(_rig.transform);
            _cam = new GameObject("PreviewCam", typeof(Camera));
        }

        [TearDown]
        public void TearDown()
        {
            if (_window != null) Object.DestroyImmediate(_window);
            if (_rig != null) Object.DestroyImmediate(_rig);
            if (_cam != null) Object.DestroyImmediate(_cam);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void WallFixedPreview_FromBehind_ShowsTheAuthoredFacing_AndSavesOrRevertsNothing(bool verified)
        {
            var poi = new POIData
            {
                id = "poi_a", editor_rotation_x_deg = 0f, editor_rotation_deg = 180f, editor_rotation_z_deg = 0f,
                position_verified = verified, position = new PositionData { x = 0f, y = 0f, z = 0f },
            };
            var config = new WallConfigData
            {
                wall_id = "test_wall",
                orientation_settings = new OrientationSettings { vertical_alignment_mode = "world_up", facing_mode = "wall_fixed", edit_mode_preview_enabled = true },
            };
            config.pois.Add(poi);
            typeof(POIEditorToolWindow).GetField("_config", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(_window, config);
            Quaternion authored = PoiRotationResolver.ToEulerQuaternion(0f, 180f, 0f);
            _marker.transform.localRotation = authored;
            var cam = _cam.GetComponent<Camera>();
            cam.transform.position = new Vector3(0f, 0f, -5f);
            cam.transform.rotation = Quaternion.identity;
            Assert.Less(Vector3.Dot(authored * Vector3.forward, _marker.transform.position - cam.transform.position), 0f,
                "precondition: the preview camera sees the wall_fixed marker from behind");

            _window.ApplyOrientationPreview(cam);

            Assert.Less(Quaternion.Angle(_marker.transform.localRotation, authored), 0.01f, "the authoring preview shows the authored facing");
            bool changed = _window.ProcessMarkerTransformEdit(poi, _marker.transform, true, "wall_fixed", false, out string message);
            Assert.IsFalse(changed, "nothing is saved from the preview");
            Assert.AreEqual(180f, poi.editor_rotation_deg, 1e-4f, "the authored yaw is untouched");
            Assert.IsEmpty(message, "nothing is reverted");
        }

        [Test]
        public void TheRunningMarker_StillTurnsToBeRead_FromBehind()
        {
            var settings = new OrientationSettings { vertical_alignment_mode = "world_up", facing_mode = "wall_fixed" };
            Quaternion authored = Quaternion.Euler(0f, 180f, 0f);
            var shown = MarkerOrientationResolver.ResolveRootRotation(settings, null, Vector3.zero, new Vector3(0f, 0f, -5f), Vector3.forward,
                Vector3.up, Vector3.up, Quaternion.identity, authored, readFromFront: true);
            Assert.Greater(Vector3.Dot(shown.Rotation * Vector3.forward, Vector3.forward), 0f, "the running marker is read from the front");
        }
    }
}
