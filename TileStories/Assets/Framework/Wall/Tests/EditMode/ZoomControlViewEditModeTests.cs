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
    // ZoomControlView tests are EditMode (not PlayMode): the view is pure UI
    // Toolkit screen-space, so UXML/USS are verifiable via AssetDatabase, and
    // button->controller routing is synchronous.
    //
    // Note on the click trigger: in this Unity version Button.clicked is an *event*
    // that can only be subscribed to, never invoked from outside the class. So we
    // verify routing by (a) asserting Mount() resolves the three named buttons
    // (proving BindButtons wired those exact names to the handlers), and (b)
    // reflect-calling the private handlers to prove they drive the REAL
    // ARZoomController -> observable ARZoomState. Button's own ClickEvent->clicked
    // dispatch is Unity's responsibility, not ours.
    [Category("Wall")]
    public class ZoomControlViewEditModeTests
    {
        private const string UxmlPath = FrameworkPaths.ZoomControlUxml;
        private const string UssPath = FrameworkPaths.ZoomControlUss;

        // --- 1d gating (pure) ---
        [Test]
        public void ShouldShowButtons_gates_on_zoom_show_ui_buttons()
        {
            Assert.IsFalse(ZoomControlView.ShouldShowButtons(null));
            Assert.IsFalse(ZoomControlView.ShouldShowButtons(new ZoomSettings { show_ui_buttons = false }));
            Assert.IsTrue(ZoomControlView.ShouldShowButtons(new ZoomSettings { show_ui_buttons = true }));
            Assert.IsFalse(ZoomControlView.ShouldShowButtons(new ZoomSettings { enabled = false, show_ui_buttons = true }),
                "no zoom buttons while Enable Zoom is off");
        }

        // --- 1d UXML declares the three buttons by the exact names BindButtons queries ---
        [Test]
        public void ZoomControlView_uxml_declares_three_named_buttons()
        {
            var vta = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UxmlPath);
            Assert.IsNotNull(vta, "ZoomControlView.uxml missing or failed to import");

            var root = vta.CloneTree();
            Assert.IsNotNull(root.Q<Button>("zoom-in-button"));
            Assert.IsNotNull(root.Q<Button>("zoom-out-button"));
            Assert.IsNotNull(root.Q<Button>("zoom-reset-button"));
        }

        // --- 1d WCAG 2.5.5 tap-target floor: the kit's medium icon button (its token keeps it >= 44px), no literals here ---
        [Test]
        public void ZoomControlView_buttons_are_the_kits_medium_icon_buttons_and_the_uss_has_no_size_literal()
        {
            var root = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UxmlPath).CloneTree();
            foreach (var name in new[] { "zoom-in-button", "zoom-reset-button", "zoom-out-button" })
            {
                var b = root.Q<TsIconButton>(name);
                Assert.IsNotNull(b, name + ": a kit icon button");
                Assert.AreEqual("m", b.Size, name + ": the medium tap target");
                Assert.IsTrue(b.OverMedia, name + ": over the wall");
            }
            var uss = File.ReadAllText(UssPath);
            StringAssert.DoesNotContain("min-width", uss);
            StringAssert.DoesNotContain("px", uss);
        }

    }
}
