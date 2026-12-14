using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // U-FX3: App > 1.2.9 Effect per role edits the style's own pick in the theme asset, one cell per style, each line offering only its
    // shelf; the kit plays the pick. Run on a copy of the shipped asset (never saved).
    [Category("Services")]
    public class EffectRoleRowsTests
    {
        private ThemeAsset _copy;

        [SetUp]
        public void Copy() => _copy = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath));

        [TearDown]
        public void Drop() => Object.DestroyImmediate(_copy);

        [Test]
        public void APick_WritesOnlyItsStylesRole_AndTheKitPlaysIt()
        {
            Assert.AreEqual("dim_shrink", EffectRoleRows.Own(_copy, "glass", EffectRoles.Press), "the shipped pick");
            Assert.IsTrue(EffectRoleRows.Set(_copy, "glass", EffectRoles.Press, "squash"));
            Assert.AreEqual("squash", EffectRoleRows.Own(_copy, "glass", EffectRoles.Press));
            Assert.AreEqual("lip_down", EffectRoleRows.Own(_copy, "balloons", EffectRoles.Press), "the other style's cell untouched");
            var lib = UiEffects.FromTheme(_copy);
            Assert.AreEqual("squash", EffectRoleRule.Resolve(lib, "glass", EffectRoles.Press).Key, "the kit plays the pick");
            Assert.IsFalse(EffectRoleRows.Set(_copy, "nope", EffectRoles.Press, "squash"), "no such style");
        }

        [Test]
        public void EachLine_OffersOnlyItsShelf()
        {
            var lib = EffectLibraryDefaults.Shared;
            CollectionAssert.AreEquivalent(new[] { "dim_shrink", "lip_down", "squash" }, EffectRoleRows.ShelfOf(lib, EffectRoles.Press).Select(o => o.Key));
            CollectionAssert.AreEquivalent(lib.Sound.Select(s => s.Key), EffectRoleRows.ShelfOf(lib, EffectRoles.TapSound).Select(o => o.Key));
            CollectionAssert.AreEquivalent(lib.Haptic.Select(s => s.Key), EffectRoleRows.ShelfOf(lib, EffectRoles.SuccessHaptic).Select(o => o.Key));
            Assert.IsTrue(EffectRoleRows.ShelfOf(lib, EffectRoles.EnterContent).All(o => lib.FindMotion(o.Key).Family == MotionFamily.Enter), "entrances only");
            Assert.AreEqual(15, EffectRoles.All.Select(EffectRoles.NameOf).Distinct().Count(), "every line named as people say it");
        }
    }
}
