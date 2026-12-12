using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Media;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The entry view of a 3D or a 360 (MD-350, 467, 493): the author's only when it carries has_view, never read from zeros
    [Category("Media")]
    public class MediaViewRuleTests
    {
        [Test]
        public void AViewIsSet_OnlyByItsFlag_NeverByItsNumbers()
        {
            Assert.IsFalse(MediaViewRule.IsSet(null));
            Assert.IsFalse(MediaViewRule.IsSet(new MediaView()), "a fresh view is not set");
            Assert.IsFalse(MediaViewRule.IsSet(new MediaView { yaw = 90f, pitch = 5f, zoom = 2f }), "numbers without the flag: not set");
            Assert.IsTrue(MediaViewRule.IsSet(new MediaView { has_view = true }), "yaw 0, pitch 0 is a valid view");
        }

        [Test]
        public void TheRecordsEntryView_IsItsModelsOrItsPanoramas_BySetAndKind()
        {
            var set = new MediaView { has_view = true, yaw = 30f };
            var model = new MediaRecord { kind = MediaRecordKinds.Model, model = new MediaModel { entry_view = set } };
            var pano = new MediaRecord { kind = MediaRecordKinds.Panorama, panorama = new MediaPanorama { entry_view = set } };
            Assert.AreSame(set, MediaViewRule.EntryOf(model));
            Assert.AreSame(set, MediaViewRule.EntryOf(pano));
            Assert.IsNull(MediaViewRule.EntryOf(new MediaRecord { kind = MediaRecordKinds.Model }), "not set: none");
            Assert.IsNull(MediaViewRule.EntryOf(new MediaRecord { kind = MediaRecordKinds.Picture, model = model.model }), "another kind reads none");
            Assert.IsNull(MediaViewRule.EntryOf(null));
        }

        [Test]
        public void TheZoom_IsAFactor_AndZeroIsOne()
        {
            Assert.AreEqual(1f, MediaViewRule.Zoom(null));
            Assert.AreEqual(1f, MediaViewRule.Zoom(new MediaView()));
            Assert.AreEqual(1.5f, MediaViewRule.Zoom(new MediaView { zoom = 1.5f }));
        }

        [Test]
        public void TheFlag_SurvivesTheWriter_AtYawZero_AndAnUnsetViewWritesNothing()
        {
            var set = new MediaRecord { id = "m_a", kind = MediaRecordKinds.Panorama, panorama = new MediaPanorama { entry_view = new MediaView { has_view = true } } };
            string text = TileStories.Editor.CanonicalJsonWriter.RecordText(set, WallRegistrations.Media);
            StringAssert.Contains("\"has_view\":true", text.Replace(" ", ""), "yaw 0 with the flag is written");
            Assert.IsTrue(MediaViewRule.IsSet(JsonUtility.FromJson<MediaRecord>(text).panorama.entry_view), "and read back as set");

            var unset = new MediaRecord { id = "m_b", kind = MediaRecordKinds.Panorama, panorama = new MediaPanorama { entry_view = new MediaView { yaw = 0f } } };
            StringAssert.DoesNotContain("entry_view", TileStories.Editor.CanonicalJsonWriter.RecordText(unset, WallRegistrations.Media));
            Assert.IsFalse(MediaViewRule.IsSet(JsonUtility.FromJson<MediaRecord>(
                "{\"id\":\"m_c\",\"kind\":\"panorama\",\"panorama\":{\"entry_view\":{\"yaw\":90}}}").panorama.entry_view), "a view with numbers and no flag is not set");
        }
    }
}
