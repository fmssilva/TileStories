// A piece's size and frame from its record's world data.
// media › records[].world.width_cm (≤ 0 = 40 cm, height from the picture) and .frame ("" by kind: picture and video on, 3D off; on; off); a record without the keys loads, nothing migrates. Pure.
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WorldItemDataTests
    {
        [Test]
        public void Size_EmptyIsFortyCm_ItsOwnWins_TheHeightFromThePicture()
        {
            var item = new WorldItem();
            Assert.AreEqual(0.4f, item.WidthM, 1e-6, "empty: 40 cm");
            item.World.width_cm = -1f;
            Assert.AreEqual(0.4f, item.WidthM, 1e-6, "-1: 40 cm");
            item.World.width_cm = 62f;
            Assert.AreEqual(0.62f, item.WidthM, 1e-6, "its own");
            var picture = new Texture2D(200, 100);
            item.Picture = picture;
            Assert.AreEqual(new Vector2(0.62f, 0.31f), item.SizeM, "the height from the picture, never distorted");
            Object.DestroyImmediate(picture);
        }

        [Test]
        public void Frame_ByKind_PictureAndVideoOn_3DOff_OnAndOffWin()
        {
            Assert.IsTrue(new WorldItem { Kind = MediaKind.Image }.Framed, "a picture: on");
            Assert.IsTrue(new WorldItem { Kind = MediaKind.Video }.Framed, "a video: on");
            Assert.IsFalse(new WorldItem { Kind = MediaKind.Model }.Framed, "3D: off");
            var off = new WorldItem { Kind = MediaKind.Image };
            off.World.frame = MediaFrames.Off;
            Assert.IsFalse(off.Framed, "off wins");
            var on = new WorldItem { Kind = MediaKind.Model };
            on.World.frame = MediaFrames.On;
            Assert.IsTrue(on.Framed, "on wins");
        }

        [Test]
        public void ARecordWithoutTheKeys_Loads_EmptyStaysEmpty_OwnValuesRoundTrip()
        {
            var old = JsonUtility.FromJson<MediaRecord>("{\"id\":\"a\",\"kind\":\"picture\",\"world\":{\"verb\":\"float\"}}");
            Assert.AreEqual(-1f, old.world.width_cm, "no key: empty");
            Assert.AreEqual("", old.world.frame, "no key: by kind");
            Assert.AreEqual(0.4f, new WorldItem { World = old.world }.WidthM, 1e-6);
            old.world.width_cm = 55f;
            old.world.frame = MediaFrames.Off;
            var back = JsonUtility.FromJson<MediaRecord>(JsonUtility.ToJson(old));
            Assert.AreEqual((55f, MediaFrames.Off), (back.world.width_cm, back.world.frame), "media › world.width_cm and .frame round trip");
        }
    }
}
