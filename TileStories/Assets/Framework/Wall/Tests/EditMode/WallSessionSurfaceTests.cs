// Guard: WallSession's public Apply* methods stay today's nine; a new part is its own host
using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // Every new part of the wall (the AR session, On tap, the effect director, the ports) is its own host on the session's object, never
    // another Apply* on WallSession: the list of its public Apply* methods is pinned. A planted type proves the check sees a new one.
    [Category("Wall")]
    public class WallSessionSurfaceTests
    {
        private static readonly string[] Today =
        {
            "ApplyDisplacementSettings", "ApplyEffectSettings", "ApplyLodSettings", "ApplyMarkerSettings", "ApplyOrientationSettings",
            "ApplyPoiFacing", "ApplyPoiHierarchyLevels", "ApplySelectFilterSearch", "ApplyZoomSettings",
        };

        // A type's public instance Apply* methods, by name, sorted
        private static string[] ApplyMethodsOf(Type type) =>
            type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => m.Name.StartsWith("Apply", StringComparison.Ordinal)).Select(m => m.Name).Distinct()
                .OrderBy(n => n, StringComparer.Ordinal).ToArray();

        [Test]
        public void WallSession_PublicApplyMethods_AreExactlyTodaysNine()
        {
            CollectionAssert.AreEqual(Today, ApplyMethodsOf(typeof(WallSession)),
                "a new part of the wall is its own host (<Host>.Of(session)), never a new WallSession.Apply*");
        }

        private sealed class Planted
        {
            public void ApplyZoomSettings() { }
            public void ApplyX() { }
        }

        [Test]
        public void TheCheck_SeesAPlantedApply()
        {
            Assert.AreEqual(new[] { "ApplyX", "ApplyZoomSettings" }, ApplyMethodsOf(typeof(Planted)));
            CollectionAssert.AreNotEqual(Today, ApplyMethodsOf(typeof(Planted)), "a planted ApplyX turns the pin red");
        }
    }
}
