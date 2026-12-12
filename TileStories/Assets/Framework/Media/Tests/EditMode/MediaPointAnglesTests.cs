using NUnit.Framework;
using UnityEngine;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // The one equirectangular core (MD-458, 473): Angles is unrounded, DirectionOf is Angles to one decimal
    [Category("Media")]
    public class MediaPointAnglesTests
    {
        [Test]
        public void Angles_AreUnrounded_YTopToBottom()
        {
            var (yaw, pitch) = MediaPointRule.Angles(new Vector2(0.50123f, 0.25f));
            Assert.AreEqual(0.4428f, yaw, 1e-3f, "not rounded to a decimal");
            Assert.AreEqual(45f, pitch, 1e-4f, "the top is up");
            Assert.AreEqual((0f, 0f), MediaPointRule.Angles(new Vector2(0.5f, 0.5f)));
            Assert.AreEqual((-180f, 90f), MediaPointRule.Angles(new Vector2(-3f, -1f)), "clamped to the picture like DirectionOf");
        }

        [Test]
        public void DirectionOf_IsAnglesRoundedToOneDecimal_AsBefore()
        {
            var uv = new Vector2(0.50123f, 0.25f);
            Assert.AreEqual((0.4f, 45f), MediaPointRule.DirectionOf(uv));
            Assert.AreEqual((75f, 4.5f), MediaPointRule.DirectionOf(new Vector2(0.7083333f, 0.475f)));
        }
    }
}
