// The ComponentGallery's Effects page: each motion role as a frame strip, played by UiEffects.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    public static class ComponentGalleryEffects
    {
        public static readonly IReadOnlyList<double> Frames = new[] { 0, 0.25, 0.5, 0.75, 1 };

        public const string StageClass = "cg-fx-stage";
        public const string SubjectClass = "cg-fx-subject";

        public static VisualElement Build(Texture2D backdrop) => Build(backdrop, EffectRoles.Motion, Frames, true);

        private static VisualElement Build(Texture2D backdrop, IReadOnlyList<string> roles, IReadOnlyList<double> frames, bool withCues)
        {
            var scroll = ComponentGalleryPages.Page(backdrop);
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
                line.RegisterCallback<AttachToPanelEvent>(_ => line.text = RoleName(role) + ": " + PresetName(line, role));
                cues.Add(line);
            }
            scroll.Add(cues);
            return scroll;
        }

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
            row.RegisterCallback<AttachToPanelEvent>(_ => name.text = RoleName(role) + ": " + PresetName(row, role));
            return row;
        }

        private static VisualElement Stage(string role, double t, Texture2D backdrop)
        {
            var stage = Stage();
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
                    a = new VisualElement { pickingMode = PickingMode.Ignore }; // the wall's picture moving under the stage, not a surface
                    a.AddToClassList("cg-fx-picture");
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

        // the stage an effect plays on and its pieces: the kit's one glass (TsPanel) over the page's wall, never a surface of the gallery's own;
        // the gallery classes only place them (KIT-30)
        internal static TsPanel Stage(string extra = "")
        {
            var stage = new TsPanel();
            stage.AddToClassList(StageClass);
            foreach (string c in extra.Split(' ')) if (c != "") stage.AddToClassList(c);
            return stage;
        }

        internal static VisualElement Piece(string cls)
        {
            var e = new TsPanel { pickingMode = PickingMode.Ignore };
            foreach (string c in cls.Split(' ')) e.AddToClassList(c);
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
