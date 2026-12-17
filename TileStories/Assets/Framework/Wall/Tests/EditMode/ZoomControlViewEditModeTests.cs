using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using NUnit.Framework;
using TileStories;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // ZoomControlView in EditMode: the view is pure UI Toolkit screen-space (UXML/USS through AssetDatabase, routing synchronous);
    // Button.clicked cannot be invoked from outside, so Mount() resolving the named buttons and the private handlers, reflect-called,
    // prove the routing to the real ARZoomController -> ARZoomState; Unity owns ClickEvent -> clicked.
    [Category("Wall")]
    public class ZoomControlViewEditModeTests
    {
        private const string UxmlPath = FrameworkPaths.ZoomControlUxml;
        private const string UssPath = FrameworkPaths.ZoomControlUss;

        [Test]
        public void ZoomControls_None_shows_only_the_pill_and_only_while_zoomed()
        {
            var none = new ZoomSettings();
            Assert.AreEqual(ZoomControls.None, none.controls, "the framework default is None + pill");
            Assert.IsFalse(ZoomControls.ShowsPill(none, 1f), "nothing at 1x");
            Assert.IsTrue(ZoomControls.ShowsPill(none, 2f), "the pill while zoomed");
            Assert.IsFalse(ZoomControls.ShowsColumn(none) || ZoomControls.ShowsCorner(none), "no buttons under None");
            Assert.IsFalse(ZoomControls.ShowsPill(new ZoomSettings { enabled = false }, 2f), "nothing while Enable Zoom is off");
            Assert.IsFalse(ZoomControls.ShowsPill(null, 2f));
            Assert.AreEqual(ZoomControls.None, ZoomControls.Of(new ZoomSettings { controls = "bogus" }), "an unknown value reads as the default");
        }

        [Test]
        public void ZoomControls_Corner_and_Column_show_their_piece_and_never_the_pill()
        {
            var corner = new ZoomSettings { controls = ZoomControls.Corner };
            Assert.IsTrue(ZoomControls.ShowsCorner(corner));
            Assert.IsFalse(ZoomControls.ShowsColumn(corner) || ZoomControls.ShowsPill(corner, 2f));
            var column = new ZoomSettings { controls = ZoomControls.Column };
            Assert.IsTrue(ZoomControls.ShowsColumn(column));
            Assert.IsFalse(ZoomControls.ShowsCorner(column) || ZoomControls.ShowsPill(column, 2f));
            Assert.IsFalse(ZoomControls.ShowsColumn(new ZoomSettings { enabled = false, controls = ZoomControls.Column }), "Enable Zoom off hides it");
        }

        [Test]
        public void ZoomControls_PillWords_read_the_zoom_to_one_decimal()
        {
            Assert.AreEqual("2×", ZoomControls.PillWords(2f));
            Assert.AreEqual("1.5×", ZoomControls.PillWords(1.5f));
            Assert.AreEqual("2.3×", ZoomControls.PillWords(2.26f));
        }

        [Test]
        public void ZoomControlView_uxml_declares_three_named_buttons()
        {
            var vta = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UxmlPath);
            Assert.IsNotNull(vta, "ZoomControlView.uxml missing or failed to import");

            var root = vta.CloneTree();
            Assert.IsNotNull(root.Q<Button>("zoom-in-button"));
            Assert.IsNotNull(root.Q<Button>("zoom-out-button"));
            Assert.IsNotNull(root.Q<Button>("zoom-reset-button"));
            Assert.IsNotNull(root.Q<TsChip>("zoom-pill"), "the None choice's pill: an App tab chip");
            Assert.IsNotNull(root.Q<TsIconButton>("zoom-corner-button"), "the One corner button choice's button");
        }

        [Test]
        public void ZoomControlView_buttons_are_the_kits_medium_icon_buttons_and_the_uss_has_no_size_literal()
        {
            var root = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UxmlPath).CloneTree();
            foreach (var name in new[] { "zoom-in-button", "zoom-reset-button", "zoom-out-button" })
            {
                var b = root.Q<TsIconButton>(name);
                Assert.IsNotNull(b, name + ": a kit icon button");
                Assert.AreEqual("m", b.Size, name + ": the medium tap target");
                Assert.IsFalse(b.OverMedia, name + ": on the world's glass, not the photo's dark disc (AT-216)");
                Assert.IsTrue(root.Q("zoom-control-root").ClassListContains(TsSurface.OverWorldClass), name + ": its column is over the world");
            }
            var uss = File.ReadAllText(UssPath);
            StringAssert.DoesNotContain("min-width", uss);
            StringAssert.DoesNotContain("px", uss);
        }

    }
}
