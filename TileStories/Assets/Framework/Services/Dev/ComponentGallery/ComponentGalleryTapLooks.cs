// The gallery's tap option sheet: press looks and selection tick picks.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    public static class ComponentGalleryTapLooks
    {
        public const double PressFrame = 0.3;
        public const string CellClass = "cg-tap-cell";
        public const string StageClass = "cg-tap-stage";
        public const string StackClass = "cg-tap-strip--stack";
        public const string EdgeAreaClass = "cg-tap-edge-area";

        private static readonly (string Part, TsTap.Looks[] Options, TsTap.Looks Recommended)[] Parts =
        {
            ("List row", new[] { TsTap.Looks.Shade, TsTap.Looks.Style, TsTap.Looks.None }, TsTap.Looks.Shade),
            ("Media tile", new[] { TsTap.Looks.Style, TsTap.Looks.Shade, TsTap.Looks.None }, TsTap.Looks.Style),
            ("Point marker", new[] { TsTap.Looks.Style, TsTap.Looks.None }, TsTap.Looks.Style),
            ("Picture link", new[] { TsTap.Looks.Style, TsTap.Looks.Shade }, TsTap.Looks.Style),
            ("Edge pill", new[] { TsTap.Looks.Style, TsTap.Looks.Shade }, TsTap.Looks.Style),
            ("Timeline lane", new[] { TsTap.Looks.Shade, TsTap.Looks.Style }, TsTap.Looks.Shade),
            ("Grabber", new[] { TsTap.Looks.None, TsTap.Looks.Shade }, TsTap.Looks.None),
        };

        private static readonly (string Pick, string[] Options, int Recommended)[] Tick =
        {
            ("Haptic", new[] { "Selection", "Light" }, 0),
            ("Sound", new[] { "Tick", "None" }, 0),
            ("Volume", new[] { "0.3", "0.6" }, 0),
            ("Slider step", new[] { "10 %", "On release" }, 0),
        };

        public static VisualElement Build(Texture2D backdrop)
        {
            var scroll = new ScrollView(ScrollViewMode.Vertical) { verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            scroll.AddToClassList("cg-page");
            var press = new VisualElement();
            press.AddToClassList("cg-section");
            press.Add(new TsText("F7 · press look per part, at the press frame", "eyebrow"));
            foreach (var (part, options, recommended) in Parts) press.Add(Row(part, options, recommended, backdrop));
            press.Add(new TsText("Path line: shade recommended (it needs a live path; its page shows it)", "caption"));
            scroll.Add(press);
            var tick = new VisualElement();
            tick.AddToClassList("cg-section");
            tick.Add(new TsText("F11 · the selection tick", "eyebrow"));
            foreach (var (pick, options, recommended) in Tick)
            {
                tick.Add(new TsText(pick, "caption"));
                var seg = new TsSegmented(options) { name = "tick-" + pick.ToLowerInvariant().Replace(' ', '-') };
                seg.Choose(recommended);
                tick.Add(seg);
            }
            scroll.Add(tick);
            return scroll;
        }

        private static VisualElement Row(string part, TsTap.Looks[] options, TsTap.Looks recommended, Texture2D backdrop)
        {
            var row = new VisualElement();
            row.AddToClassList("cg-fx-row");
            row.Add(new TsText(part, "caption"));
            var strip = new VisualElement();
            strip.AddToClassList("cg-fx-strip");
            strip.EnableInClassList(StackClass, part == "Picture link" || part == "Edge pill");
            foreach (var look in options)
            {
                var cell = new VisualElement();
                cell.AddToClassList(CellClass);
                cell.Add(new TsText(Name(look) + (look == recommended ? " · recommended" : ""), "small") { Weight = look == recommended ? "bold" : "regular" });
                var stage = new VisualElement();
                stage.AddToClassList(ComponentGalleryEffects.StageClass);
                stage.AddToClassList(StageClass);
                var (target, tap) = Make(part, backdrop, stage);
                tap.Look = look;
                cell.Add(stage);
                var pressed = new TsText("", "small") { name = "pressed" };
                cell.Add(pressed);
                strip.Add(cell);
                bool shown = false;
                stage.RegisterCallback<GeometryChangedEvent>(_ =>
                {
                    if (shown || float.IsNaN(stage.layout.width) || stage.layout.width <= 0) return;
                    shown = true;
                    pressed.text = PressFrameOf(target, tap);
                });
            }
            row.Add(strip);
            return row;
        }

        private static (VisualElement Target, TsTap Tap) Make(string part, Texture2D backdrop, VisualElement stage)
        {
            switch (part)
            {
                case "List row":
                {
                    var r = new TsListRow("Azulejo room", "Floor 2", "place");
                    stage.Add(r);
                    return (r, r.Answer);
                }
                case "Media tile":
                {
                    var t = new TsMediaTile();
                    t.Picture.style.backgroundImage = backdrop;
                    stage.Add(t);
                    return (t, t.Answer);
                }
                case "Point marker":
                {
                    var m = new TsPointMarker(2);
                    stage.Add(m);
                    return (m, m.Answer);
                }
                case "Picture link":
                {
                    var l = new TsPictureLink(backdrop, "3D", "The palace in 3D");
                    stage.Add(l);
                    return (l, l.Answer);
                }
                case "Edge pill":
                {
                    var area = new VisualElement();
                    area.AddToClassList(EdgeAreaClass);
                    var e = new EdgeIndicatorView();
                    e.style.position = Position.Absolute;
                    e.style.left = 0;
                    e.style.right = 0;
                    e.style.top = 0;
                    e.style.bottom = 0;
                    area.Add(e);
                    stage.Add(area);
                    e.Hold(backdrop, "The Domed church");
                    e.RegisterCallback<GeometryChangedEvent>(_ => e.Show(EdgeSide.Right, new Vector2(e.layout.width, e.layout.height / 2f), 1f, 0f, true, 1f));
                    return (e.Answer.Target, e.Answer);
                }
                case "Timeline lane":
                {
                    var tl = new TsTimeline();
                    var lane = tl.AddLane("1755", "The great earthquake");
                    stage.Add(tl);
                    return (lane.Card, lane.Answer);
                }
                default:
                {
                    var g = new TsGrabber(() => { });
                    stage.Add(g);
                    return (g, g.Answer);
                }
            }
        }

        private static string PressFrameOf(VisualElement target, TsTap tap)
        {
            if (tap.Look == TsTap.Looks.None) return "Pressed: no change, the cue only";
            if (tap.Look == TsTap.Looks.Shade)
            {
                target.AddToClassList(TsParts.PressedClass);
                return "Pressed: the press shade";
            }
            double now = 0;
            var driver = new UiEffectDriver(() => now, false);
            var keep = UiEffects.Driver;
            UiEffects.Driver = driver;
            EffectHandle h;
            try { h = UiEffects.Play(tap.Face, EffectRoles.Press); }
            finally { UiEffects.Driver = keep; }
            if (h == null || !h.Playing) return "Pressed: no change (the press is still here)";
            now = h.DelayS + PressFrame * h.DurationS;
            driver.Tick();
            var p = h.Current;
            var parts = new List<string>();
            if (Math.Abs(p.ScaleX - 1) > 0.001 || Math.Abs(p.ScaleY - 1) > 0.001)
                parts.Add(Math.Abs(p.ScaleX - p.ScaleY) < 0.001 ? "scale " + Pct(p.ScaleX) : "squash " + Pct(p.ScaleX) + " x " + Pct(p.ScaleY));
            if (Math.Abs(p.Opacity - 1) > 0.001) parts.Add("light " + Pct(p.Opacity));
            if (Math.Abs(p.Y) > 0.01) parts.Add("down " + p.Y.ToString("0.#") + " pt");
            return "Pressed (held): " + (parts.Count > 0 ? string.Join(", ", parts) : "no change");
        }

        private static string Pct(double v) => Math.Round(v * 100) + " %";

        private static string Name(TsTap.Looks look) => look == TsTap.Looks.Style ? "Style press" : look == TsTap.Looks.Shade ? "Shade" : "None";
    }
}
