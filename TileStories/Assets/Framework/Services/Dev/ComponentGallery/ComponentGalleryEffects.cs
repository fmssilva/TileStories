using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    // The ComponentGallery's Effects page: each motion role as a frame strip, played by UiEffects.
    // One row per motion role (EffectRoles.Motion): its style's preset, then five frames at t = 0, 0.25, 0.5, 0.75, 1, each a stage
    // with its own UiEffectDriver on a frozen clock (the player and the rules a screen will use; only the time is the gallery's).
    // Enter, exit, press, attention play on a sample piece; the page role opens a page out of a preview; the carousel turns two slides;
    // parallax moves a picture inside its frame by a share of a scroll swept from top to bottom. Then the sound and haptic roles by
    // name. Provisional presets carry "(draft)". Dev only.
    public static class ComponentGalleryEffects
    {
        // The frames' times (a share of each play's duration); the dense strip's eleven, on the four roles a visitor meets most
        public static readonly IReadOnlyList<double> Frames = new[] { 0, 0.25, 0.5, 0.75, 1 };
        public static readonly IReadOnlyList<double> DenseFrames = new[] { 0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1 };
        public static readonly IReadOnlyList<string> DenseRoles = new[] { EffectRoles.Page, EffectRoles.Press, EffectRoles.EnterContent, EffectRoles.Exit };

        public const string StageClass = "cg-fx-stage";
        public const string SubjectClass = "cg-fx-subject";

        // Every motion role at five frames, then the sound and haptic roles
        public static VisualElement Build(Texture2D backdrop) => Build(backdrop, EffectRoles.Motion, Frames, true);

        // The dense strip: open from origin, press, enter and exit at eleven frames
        public static VisualElement BuildDense(Texture2D backdrop) => Build(backdrop, DenseRoles, DenseFrames, false);

        private static VisualElement Build(Texture2D backdrop, IReadOnlyList<string> roles, IReadOnlyList<double> frames, bool withCues)
        {
            var scroll = new ScrollView(ScrollViewMode.Vertical) { verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            scroll.AddToClassList("cg-page");
            var motion = new VisualElement();
            motion.AddToClassList("cg-section");
            motion.Add(new TsText("Effects: each role, " + frames.Count + " frames", "eyebrow"));
            foreach (string role in roles) motion.Add(Row(role, frames, backdrop));
            scroll.Add(motion);
            if (!withCues) return scroll;
            var cues = new VisualElement();
            cues.AddToClassList("cg-section");
            cues.Add(new TsText("Sound and haptic", "eyebrow"));
            foreach (string role in EffectRoles.All)
            {
                if (EffectRoles.ChannelOf(role) == EffectChannel.Motion) continue;
                var line = new TsText(RoleName(role), "caption");
                // - its preset once the line knows its style (attached under the column's look)
                line.RegisterCallback<AttachToPanelEvent>(_ => line.text = RoleName(role) + ": " + PresetName(line, role));
                cues.Add(line);
            }
            scroll.Add(cues);
            return scroll;
        }

        // One role's row: its name and preset over five stages
        private static VisualElement Row(string role, IReadOnlyList<double> frames, Texture2D backdrop)
        {
            var row = new VisualElement();
            row.AddToClassList("cg-fx-row");
            var name = new TsText(RoleName(role), "caption");
            row.Add(name);
            var strip = new VisualElement();
            strip.AddToClassList("cg-fx-strip");
            row.Add(strip);
            foreach (double t in frames) strip.Add(Stage(role, t, backdrop));
            // - the preset's name once the row knows its style (it is attached under the column's look)
            row.RegisterCallback<AttachToPanelEvent>(_ => name.text = RoleName(role) + ": " + PresetName(row, role));
            return row;
        }

        // One frame: a stage played at time t once it is laid out
        private static VisualElement Stage(string role, double t, Texture2D backdrop)
        {
            var stage = new VisualElement();
            stage.AddToClassList(StageClass);
            stage.userData = t;
            var family = EffectRoles.FamilyOf(role);
            VisualElement a = null, b = null;
            switch (family)
            {
                case MotionFamily.Page:
                    a = Piece("cg-fx-preview");
                    b = Piece("cg-fx-page");
                    stage.Add(a);
                    stage.Add(b);
                    break;
                case MotionFamily.Carousel:
                    a = Piece("cg-fx-slide");
                    b = Piece("cg-fx-slide cg-fx-slide--next");
                    stage.Add(b);
                    stage.Add(a);
                    break;
                case MotionFamily.Parallax:
                    a = Piece("cg-fx-picture");
                    if (backdrop != null) a.style.backgroundImage = backdrop;
                    stage.Add(a);
                    break;
                default:
                    a = Piece(SubjectClass);
                    stage.Add(a);
                    break;
            }
            bool played = false;
            stage.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                if (played || float.IsNaN(stage.layout.width) || stage.layout.width <= 0) return;
                played = true;
                PlayAt(role, family, t, stage, a, b);
            });
            return stage;
        }

        // Play the role on the stage's pieces through UiEffects with a driver frozen at time t of the play
        private static void PlayAt(string role, MotionFamily family, double t, VisualElement stage, VisualElement a, VisualElement b)
        {
            double now = 0;
            var driver = new UiEffectDriver(() => now, false);
            var keep = UiEffects.Driver;
            UiEffects.Driver = driver;
            EffectHandle h = null;
            try
            {
                switch (family)
                {
                    case MotionFamily.Page:
                        h = UiEffects.OpenFromOrigin(b, a, done: () => { });
                        break;
                    case MotionFamily.Carousel:
                        h = UiEffects.Turn(a, b, 1, done: () => { });
                        break;
                    case MotionFamily.Parallax:
                    {
                        // - a scroll swept from the frame's top to its bottom: the picture lags it by the preset's share
                        var preset = UiEffects.Resolve(a, role).Motion;
                        double room = stage.layout.height / 2;
                        double sweep = (t - 0.5) * stage.layout.height * 2;
                        a.style.translate = new Translate(0f, (float)ParallaxRule.Offset(sweep, preset.Factor, room, UiEffects.FormOf(a, preset)));
                        return;
                    }
                    case MotionFamily.Exit:
                        h = UiEffects.Exit(a, done: () => { });
                        break;
                    default:
                        h = UiEffects.Play(a, role, done: () => { });
                        break;
                }
            }
            finally
            {
                UiEffects.Driver = keep;
            }
            if (h == null || !h.Playing) return;
            now = h.DelayS + t * h.DurationS;
            driver.Tick();
        }

        private static VisualElement Piece(string cls)
        {
            var e = new VisualElement();
            foreach (string c in cls.Split(' ')) e.AddToClassList(c);
            e.pickingMode = PickingMode.Ignore;
            return e;
        }

        private static string PresetName(VisualElement under, string role)
        {
            try
            {
                var pick = UiEffects.Resolve(under, role);
                string name = pick.Motion?.Name ?? pick.Sound?.Name ?? pick.Haptic?.Name ?? pick.Key;
                bool draft = pick.Motion?.Provisional ?? pick.Sound?.Provisional ?? pick.Haptic?.Provisional ?? false;
                return name + (draft ? " (draft)" : "");
            }
            catch (ArgumentException e)
            {
                return "[" + e.Message + "]";
            }
        }

        // A role as the 1.2.9 rows name it
        public static string RoleName(string role)
        {
            switch (role)
            {
                case EffectRoles.EnterContent: return "Enter · content";
                case EffectRoles.EnterPanel: return "Enter · panel";
                case EffectRoles.EnterList: return "Enter · list";
                case EffectRoles.Exit: return "Exit";
                case EffectRoles.Press: return "Press";
                case EffectRoles.Attention: return "Attention";
                case EffectRoles.Page: return "Page open · close";
                case EffectRoles.CarouselTurn: return "Carousel turn";
                case EffectRoles.Parallax: return "Parallax";
                case EffectRoles.Celebrate: return "Celebration";
                case EffectRoles.TapSound: return "Tap sound";
                case EffectRoles.OpenSound: return "Open sound";
                case EffectRoles.SuccessSound: return "Success sound";
                case EffectRoles.PressHaptic: return "Press haptic";
                case EffectRoles.SuccessHaptic: return "Success haptic";
                default: return role;
            }
        }
    }
}
