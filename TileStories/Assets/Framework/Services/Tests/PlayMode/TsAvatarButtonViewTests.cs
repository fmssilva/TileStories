using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Tests
{
    // The avatar button in its four places, in four looks.
    // DC-57, DC-64, DC-75, DC-83: the same TsAvatarButton in a panel's top row (L), the card bar (M), floating at half screen (M) and the
    // Mini (S), built under the four look roots on a real runtime panel (the shared PanelSettings' copy drawing into a texture, on a
    // host the scene never saves): its size, the gold CTA light in every state (Selected and talking too), the badge on the face's
    // corner; the voice widens the ring and grows the face while talking, and Reduce motion keeps it still (no voice, no spin).
    [Category("Services")]
    public class TsAvatarButtonViewTests
    {
        private const int MaxFrames = 240;
        private const float LayoutTolerancePx = 1.5f;
        private const float PageWidthPx = 390f, PageHeightPx = 900f;

        private static readonly (string style, string mode)[] Looks =
            { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        // The four places: (name, size)
        private static readonly (string place, string size)[] Places =
            { ("panel head", AvatarBadgeRule.L), ("card bar", AvatarBadgeRule.M), ("floating", AvatarBadgeRule.M), ("mini", AvatarBadgeRule.S) };

        private GameObject _host;
        private PanelSettings _panel;
        private RenderTexture _texture;
        private readonly List<(string Look, string Place, string Size, TsAvatarButton Button)> _buttons = new();

        [UnitySetUp]
        public IEnumerator OpenTheFourLooks()
        {
            var shared = AssetDatabase.LoadAssetAtPath<PanelSettings>(FrameworkPaths.PanelSettings);
            Assert.IsNotNull(shared, "precondition: the shared PanelSettings at " + FrameworkPaths.PanelSettings);
            _panel = Object.Instantiate(shared);
            _panel.scaleMode = PanelScaleMode.ConstantPixelSize;
            _panel.scale = 1f;
            _texture = new RenderTexture((int)PageWidthPx, (int)PageHeightPx, 24);
            _panel.targetTexture = _texture;
            _host = new GameObject("TsAvatarButtonViewTests") { hideFlags = HideFlags.HideAndDontSave };
            var document = _host.AddComponent<UIDocument>();
            document.panelSettings = _panel;
            var top = document.rootVisualElement;
            _buttons.Clear();
            float y = 0f;
            foreach (var (style, mode) in Looks)
            {
                var root = new VisualElement { name = style + "-" + mode };
                root.style.position = Position.Absolute;
                root.style.top = y;
                root.style.width = PageWidthPx;
                root.style.height = PageHeightPx / Looks.Length;
                ThemeController.ApplyLook(root, style, mode);
                top.Add(root);
                y += PageHeightPx / Looks.Length;
                var row = new VisualElement();
                row.style.flexDirection = FlexDirection.Row;
                row.style.justifyContent = Justify.SpaceAround;
                row.style.alignItems = Align.Center;
                row.style.flexGrow = 1f;
                root.Add(row);
                foreach (var (place, size) in Places)
                {
                    var b = new TsAvatarButton(size);
                    var holder = place == "panel head" ? new TsPanel("solid") : new VisualElement();
                    if (holder is TsPanel p) p.TopRow.Add(b); else holder.Add(b);
                    row.Add(holder);
                    _buttons.Add((style + " " + mode, place, size, b));
                }
            }
            for (int f = 0; f < MaxFrames && !Ready(); f++)
            {
                // - one player-loop frame: the panel lays out and paints
                yield return null;
            }
            Assert.IsTrue(Ready(), $"the buttons never laid out within {MaxFrames} frames -- SETUP (panel) is wrong");
        }

        [TearDown]
        public void ClosePanel()
        {
            if (_host != null) Object.DestroyImmediate(_host);
            if (_panel != null) Object.DestroyImmediate(_panel);
            if (_texture != null) { _texture.Release(); Object.DestroyImmediate(_texture); }
        }

        private bool Ready() => _buttons.All(b => b.Button.layout.width > 0f && b.Button.Halo.Paints > 0);

        [Test]
        public void FourPlaces_FourLooks_ItsSize_TheBadgeOnTheCorner()
        {
            foreach (var (look, place, size, b) in _buttons)
            {
                string at = look + ", " + place;
                float px = AvatarBadgeRule.Px(size);
                Assert.AreEqual(px, b.layout.width, LayoutTolerancePx, at + ": its width");
                Assert.AreEqual(px, b.layout.height, LayoutTolerancePx, at + ": its height");
                Assert.AreEqual(px, b.Disc.layout.width, LayoutTolerancePx, at + ": the face's disc fills it");
                var box = b.worldBound;
                var badge = b.Badge.worldBound;
                Assert.AreEqual(AvatarBadgeRule.Badge(size), badge.width, LayoutTolerancePx, at + ": the badge's size");
                Assert.Greater(badge.center.x, box.center.x, at + ": the badge on the right");
                Assert.Greater(badge.center.y, box.center.y, at + ": the badge at the bottom");
                Assert.IsTrue(box.Overlaps(badge), at + ": the badge sits on the face's corner");
            }
        }

        [UnityTest]
        public IEnumerator TheCtaLight_InEveryState_SelectedAndTalkingToo()
        {
            foreach (var (look, place, _, b) in _buttons)
            {
                foreach (AvatarState s in System.Enum.GetValues(typeof(AvatarState)))
                {
                    b.State = s;
                    b.Selected = s == AvatarState.Talk;
                    bool lit = s != AvatarState.Normal;
                    Assert.AreEqual(lit, b.ClassListContains(TsAvatarButton.Block + "--cta"), look + ", " + place + ", " + s + ": the CTA light's class (Normal: none, AT-91)");
                    Assert.IsTrue(b.ClassListContains(TsAvatarButton.Block + "--selected") == b.Selected, look + ", " + s + ": Selected as set");
                    Assert.AreEqual(lit ? DisplayStyle.Flex : DisplayStyle.None, b.Halo.style.display.value, look + ", " + s + ": the halo shows only when lit");
                }
                b.State = AvatarState.Cta;
            }
            yield return null;
            yield return null;
            foreach (var (look, place, _, b) in _buttons)
            {
                Assert.IsTrue(b.Halo.Resolve(), look + ", " + place + ": the halo reads its look");
                Assert.Greater(b.Halo.Gold.a, 0.5f, look + ": the light is the look's gold");
                Assert.AreEqual(b.layout.width, b.Halo.layout.width, LayoutTolerancePx, look + ", " + place + ": the light wraps the button");
            }
        }

        [UnityTest]
        public IEnumerator TheVoice_RingAndFaceMove_ReduceMotion_KeepsItStill()
        {
            var (look, place, _, b) = _buttons[0];
            b.State = AvatarState.Talk;
            b.Level = 1f;
            yield return null;
            Assert.AreEqual(6f, b.RingWidthNow, 1e-3f, look + ", " + place + ": full voice, the ring at 6");
            Assert.AreEqual(1.06f, b.Face.resolvedStyle.scale.value.x, 1e-3f, "full voice: the face 6 % larger");
            b.ReduceMotion = true;
            yield return null;
            Assert.AreEqual(3f, b.RingWidthNow, 1e-3f, "Reduce motion: the ring at rest");
            Assert.AreEqual(1f, b.Face.resolvedStyle.scale.value.x, 1e-3f, "Reduce motion: the face still");
            b.State = AvatarState.Think;
            float turn = b.Turn;
            for (int f = 0; f < 12; f++) yield return null;
            Assert.AreEqual(turn, b.Turn, "Reduce motion: thinking does not spin");
            b.ReduceMotion = false;
            float t0 = Time.realtimeSinceStartup;
            while (Mathf.Approximately(b.Turn, turn) && Time.realtimeSinceStartup - t0 < 2f) yield return null;
            Assert.AreNotEqual(turn, b.Turn, "thinking spins when motion is allowed");
            b.State = AvatarState.Pause;
            yield return null;
            Assert.AreEqual(1f, b.Face.resolvedStyle.scale.value.x, 1e-3f, "paused: the face still");
            Assert.AreEqual("play", b.BadgeIcon.Key, "paused: the badge offers play");
        }
    }
}
