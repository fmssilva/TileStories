// Guard: WallSession's public Apply* methods stay today's set
using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WallSessionSurfaceTests
    {
        private static readonly string[] Today =
        {
            "ApplyDisplacementSettings", "ApplyEffectSettings", "ApplyLodSettings", "ApplyMarkerSettings", "ApplyOrientationSettings",
            "ApplyPoiFacing", "ApplyPoiHierarchyLevels", "ApplySelectFilterSearch",
        };

        private static string[] ApplyMethodsOf(Type type) =>
            type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => m.Name.StartsWith("Apply", StringComparison.Ordinal)).Select(m => m.Name).Distinct()
                .OrderBy(n => n, StringComparer.Ordinal).ToArray();

        [Test]
        public void WallSession_PublicApplyMethods_AreExactlyTodaysEight()
        {
            CollectionAssert.AreEqual(Today, ApplyMethodsOf(typeof(WallSession)),
                "a new part of the wall is its own host (<Host>.Of(session)), never a new WallSession.Apply*");
        }

        private sealed class Planted
        {
            public void ApplyWidget() { }
            public void ApplyX() { }
        }

        [Test]
        public void TheCheck_SeesAPlantedApply()
        {
            Assert.AreEqual(new[] { "ApplyWidget", "ApplyX" }, ApplyMethodsOf(typeof(Planted)));
            CollectionAssert.AreNotEqual(Today, ApplyMethodsOf(typeof(Planted)), "a planted ApplyX turns the pin red");
        }
    }
}
