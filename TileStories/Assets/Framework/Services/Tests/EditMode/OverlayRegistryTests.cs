// The overlay registry's records: presentation per screen format, the CTA its owner declares, keys.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // OverlayDef (DC-74, DC-55): how an overlay stands on each screen format (one for every format, a format's own wins) and whether its
    // owner declares it lit; the registry keeps keys unique.
    [Category("Services")]
    public class OverlayRegistryTests
    {
        [Test]
        public void Presentation_OneForEveryFormat_AFormatsOwnWins()
        {
            var floating = new OverlayDef("menu", "The guide's panel", false, "Guide", OverlayPresentation.Floating);
            foreach (string f in new[] { ScreenFormats.PhonePortrait, ScreenFormats.PhoneLandscape, ScreenFormats.TabletPortrait, ScreenFormats.TabletLandscape })
                Assert.AreEqual(OverlayPresentation.Floating, floating.Presentation(f), f);
            var mixed = new OverlayDef("ask", "Ask", true, "Guide", OverlayPresentation.Sheet,
                new Dictionary<string, OverlayPresentation> { [ScreenFormats.TabletLandscape] = OverlayPresentation.Floating });
            Assert.AreEqual(OverlayPresentation.Sheet, mixed.Presentation(ScreenFormats.PhonePortrait));
            Assert.AreEqual(OverlayPresentation.Floating, mixed.Presentation(ScreenFormats.TabletLandscape), "the tablet's own");
            Assert.AreEqual(OverlayPresentation.Sheet, mixed.Presentation(null), "no format: the one for every format");
            Assert.AreEqual(OverlayPresentation.Sheet, new OverlayDef("x", "X").Presentation(ScreenFormats.PhonePortrait), "undeclared: a sheet");
        }

        [Test]
        public void Cta_DeclaredByTheOwner_OffByDefault()
        {
            Assert.IsTrue(new OverlayDef("menu", "The guide's panel", cta: true).Cta);
            Assert.IsFalse(new OverlayDef("settings", "Settings", true).Cta);
        }

        [Test]
        public void Register_ADoubledOrEmptyKey_IsAnErrorNamingBoth()
        {
            var r = new OverlayRegistry();
            r.Register(new OverlayDef("menu", "The guide's panel", owner: "Guide"));
            var e = Assert.Throws<ArgumentException>(() => r.Register(new OverlayDef("menu", "Another panel")));
            StringAssert.Contains("The guide's panel; Another panel", e.Message);
            Assert.Throws<ArgumentException>(() => r.Register(new OverlayDef("", "No key")));
            Assert.AreEqual(1, r.All.Count);
        }
    }
}
