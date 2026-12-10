// guide.json mascot.catalog[]: its round trip, its home in the wall's data files, and the same-name rule over a model and stills.
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // DC-198 data (layer A): {"mascot": {"catalog": [{"id", "poses": [{"pose", "clip", "picture"}]}]}}. An empty clip = the model's clip of
    // the pose's name (or its alias); "none" = no clip; a clip the model lacks counts as none. The same for pictures over the mascot's
    // stills. A fresh document has an empty catalog (no file = the rule alone). The group is guide.json's (WallDataFileMap).
    [Category("Guide")]
    public class MascotPosesDataTests
    {
        private static readonly Mascot Stock = new Mascot("m", "The test mascot", "m.glb", "idle", "point");
        private static readonly MascotModel Model = new MascotModel(new[] { "idle", "talk", "point", "sit", "wave", "Take 001" }, new[] { "head", "body", "arm.L" });

        [Test]
        public void TheCatalog_RoundTrips_AndAFreshDocumentHasNone()
        {
            var doc = new GuideDocument();
            Assert.IsNotNull(doc.mascot);
            CollectionAssert.IsEmpty(doc.mascot.catalog, "no file: the same-name rule alone");
            doc.mascot.catalog.Add(new MascotPoses
            {
                id = "explorer",
                poses = { new MascotPoseSource { pose = "idle", clip = "", picture = "idle" }, new MascotPoseSource { pose = "sit_on", clip = "none", picture = "" } },
            });
            var back = JsonUtility.FromJson<GuideDocument>(JsonUtility.ToJson(doc));
            Assert.AreEqual("explorer", back.mascot.catalog.Single().id);
            Assert.AreEqual("none", back.mascot.catalog[0].poses[1].clip);
            Assert.AreEqual("idle", back.mascot.catalog[0].poses[0].picture);
            var old = JsonUtility.FromJson<GuideDocument>("{\"voice\":{\"set\":\"x\"}}");
            CollectionAssert.IsEmpty(old.mascot.catalog, "an older guide.json with no mascot group reads as none");
        }

        [Test]
        public void TheGroup_IsGuideJsons()
        {
            var guide = WallDataFileMap.NodeFiles.Single(f => f.Path == "guide.json");
            Assert.IsTrue(guide.Keys.Any(k => k.FileKey == "mascot" && k.ModelPath == "guide.mascot"), "guide.json holds mascot (else it is never read or saved)");
        }

        [Test]
        public void TheSameNameRule_EmptyIsTheModelsOwn_NoneIsNone_APickWins()
        {
            var rule = new MascotSources(Stock, null, Model);
            Assert.AreEqual("talk", rule.ClipOf("talk"), "empty: the clip of the same name");
            Assert.AreEqual("sit", rule.ClipOf("sit_edge"), "its alias");
            Assert.AreEqual("", rule.ClipOf("walk"), "no clip of that name");
            Assert.IsTrue(rule.LookBones("look"), "look: the model's head and body bones");
            Assert.AreEqual("point", rule.PictureOf("point"), "the still of the same name");
            Assert.AreEqual("", rule.PictureOf("talk"));

            var entry = new MascotPoses
            {
                id = "m",
                poses =
                {
                    new MascotPoseSource { pose = "talk", clip = MascotPoseSource.None },
                    new MascotPoseSource { pose = "walk", clip = "Take 001" },
                    new MascotPoseSource { pose = "hop", clip = "no-such-clip" },
                    new MascotPoseSource { pose = "point", picture = MascotPoseSource.None },
                    new MascotPoseSource { pose = "look", picture = "point", clip = MascotPoseSource.None },
                },
            };
            var picked = new MascotSources(Stock, entry, Model);
            Assert.AreEqual("", picked.ClipOf("talk"), "none: no clip");
            Assert.AreEqual("Take 001", picked.ClipOf("walk"), "a pick wins");
            Assert.AreEqual("", picked.ClipOf("hop"), "a clip the model lacks counts as none");
            Assert.AreEqual("", picked.PictureOf("point"));
            Assert.AreEqual("point", picked.PictureOf("look"), "another pose's still");
            Assert.IsFalse(picked.LookBones("look"), "look's clip none: no bones either");
            Assert.IsTrue(picked.Has("look"), "look still has its picture");
            Assert.IsTrue(picked.Has("point"), "point keeps its clip");
            Assert.IsFalse(picked.Has("talk"));
        }

        [Test]
        public void A2DMascot_NoModel_ItsStillsAlone()
        {
            var flat = new MascotSources(Stock);
            CollectionAssert.AreEquivalent(new[] { "idle", "point" }, flat.Poses());
            CollectionAssert.IsEmpty(flat.Moving());
            var still = flat.Still("walk");
            Assert.AreEqual("idle", still.Pose, "walk -> idle's still");
            Assert.IsTrue(still.Fallback);
            Assert.AreEqual("ts-mascot--m--idle", still.Picture);
            Assert.AreEqual("ts-mascot--m--point", flat.Still("point").Picture);
            Assert.IsTrue(flat.Still("wave").Skipped, "a gesture with no picture is skipped");
        }
    }
}
