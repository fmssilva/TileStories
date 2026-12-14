using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // The Effects library's records: motion, sound and haptic presets, style defaults per role.
    // App > 1.2 Styles > Effects (1.2.5) and Effect defaults (1.2.9), the Lab's V7e: one library for every style; a style only picks
    // its default per role (EffectRoles); a part may name its own preset. Values are token names where a token exists, so the knobs,
    // Calm and Reduced reach them. A preset marked Provisional holds the V7e mockup's numbers until the Lab's export lands.
    //
    // How an enter or exit preset moves besides its opacity: not at all, rising from below by a distance, growing from a scale, revealed
    // upward through its frame, dropping in from above, sliding in from the top edge, or coming in from the side tilted (every other one
    // from the right)
    public enum PresetMove
    {
        None,
        Rise,
        Scale,
        Reveal,
        Drop,
        Slide,
        Side,
    }

    // The library's shelves (the 1.2.5 table's groups); a role takes presets of its own family only
    public enum MotionFamily
    {
        Enter,
        Exit,
        Press,
        Attention,
        Page,
        Carousel,
        Parallax,
        Celebrate,
    }

    // What a role plays through: a motion, a sound or a haptic
    public enum EffectChannel
    {
        Motion,
        Sound,
        Haptic,
    }

    // What a keyframe's x and y count in: the preset's distance token, or the element's own width and height
    public enum MoveUnit
    {
        Distance,
        Element,
    }

    // One keyframe of a motion preset at At (0..1 of its time): opacity, travel (in the preset's MoveUnit), scale on each axis, tilt in
    // degrees. Between keyframes values are linear on the preset's one eased progress (the Lab's WAAPI keyframes with one easing)
    public sealed class MotionKeyframe
    {
        public readonly double At;
        public readonly double Opacity;
        public readonly double X;
        public readonly double Y;
        public readonly double ScaleX;
        public readonly double ScaleY;
        public readonly double RotateDeg;

        public MotionKeyframe(double at, double opacity = 1, double x = 0, double y = 0, double scaleX = 1, double scaleY = double.NaN,
            double rotateDeg = 0)
        {
            At = at;
            Opacity = opacity;
            X = x;
            Y = y;
            ScaleX = scaleX;
            ScaleY = double.IsNaN(scaleY) ? scaleX : scaleY;
            RotateDeg = rotateDeg;
        }
    }

    // The shape of one of the shared enter or exit presets EnterExitPresetRule plays with USS transitions (null on every other preset):
    // how it moves and the scale it grows from (its distance and tilt are the preset's tokens)
    public sealed class EnterExitShape
    {
        public readonly PresetMove Move;
        public readonly double FromScale;

        public EnterExitShape(PresetMove move, double fromScale = 1)
        {
            Move = move;
            FromScale = fromScale;
        }
    }

    // One motion preset of the library: its family, its keyframes, its timing tokens, its motion kind (MotionRule decides what Reduce
    // Motion and Calm make of it), whether it loops, and the parallax factor of a Parallax preset
    public sealed class MotionPreset
    {
        public readonly string Key;
        public readonly string Name;
        public readonly MotionFamily Family;
        public readonly string MotionKind;
        public readonly IReadOnlyList<MotionKeyframe> Keyframes;
        public readonly MoveUnit Unit;
        public readonly string DistanceToken;
        // the keyframes' tilt counts in this number token's degrees ("" = plain degrees)
        public readonly string TiltToken;
        public readonly string DurationToken;
        public readonly string EaseToken;
        // the delay between one item and the next in a row (a duration token; "" = none)
        public readonly string StaggerToken;
        // the scale grows from the element's anchor (its marker, a bubble's tail), not its centre
        public readonly bool AtAnchor;
        // every other item of a row comes from the other side (x and tilt mirrored)
        public readonly bool Alternates;
        public readonly bool Loop;
        // Parallax: the picture's share of the scroll; Page: the overshoot past the full screen (Pop page)
        public readonly double Factor;
        public readonly bool Provisional;
        public readonly EnterExitShape Shape;

        public MotionPreset(string key, string name, MotionFamily family, string motionKind, IReadOnlyList<MotionKeyframe> keyframes,
            string durationToken, string easeToken, MoveUnit unit = MoveUnit.Distance, string distanceToken = "", string tiltToken = "", string staggerToken = "",
            bool atAnchor = false, bool alternates = false, bool loop = false, double factor = 0, bool provisional = false,
            EnterExitShape shape = null)
        {
            Key = key;
            Name = name;
            Family = family;
            MotionKind = motionKind;
            Keyframes = keyframes ?? Array.Empty<MotionKeyframe>();
            DurationToken = durationToken ?? "";
            EaseToken = easeToken ?? "";
            Unit = unit;
            DistanceToken = distanceToken ?? "";
            TiltToken = tiltToken ?? "";
            StaggerToken = staggerToken ?? "";
            AtAnchor = atAnchor;
            Alternates = alternates;
            Loop = loop;
            Factor = factor;
            Provisional = provisional;
            Shape = shape;
        }

        public bool IsExit => Family == MotionFamily.Exit;
    }

    // One sound preset: its clip under Resources/TileStories/Cues/ ("" = a draft not made yet: it plays nothing)
    public sealed class SoundPreset
    {
        public readonly string Key;
        public readonly string Name;
        public readonly string Clip;
        public readonly bool Provisional;

        public SoundPreset(string key, string name, string clip, bool provisional = false)
        {
            Key = key;
            Name = name;
            Clip = clip ?? "";
            Provisional = provisional;
        }
    }

    // One haptic preset: the pattern the haptics port plays
    public sealed class HapticPreset
    {
        public readonly string Key;
        public readonly string Name;
        public readonly HapticKind Kind;
        public readonly bool Provisional;

        public HapticPreset(string key, string name, HapticKind kind, bool provisional = false)
        {
            Key = key;
            Name = name;
            Kind = kind;
            Provisional = provisional;
        }
    }

    // The library: every preset once, and each style's preset key per role (EffectRoles.All)
    public sealed class EffectLibrary
    {
        public readonly IReadOnlyList<MotionPreset> Motion;
        public readonly IReadOnlyList<SoundPreset> Sound;
        public readonly IReadOnlyList<HapticPreset> Haptic;
        // style key ("premium", "playful") -> role -> preset key
        public readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Defaults;

        public EffectLibrary(IReadOnlyList<MotionPreset> motion, IReadOnlyList<SoundPreset> sound, IReadOnlyList<HapticPreset> haptic,
            IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> defaults)
        {
            Motion = motion ?? Array.Empty<MotionPreset>();
            Sound = sound ?? Array.Empty<SoundPreset>();
            Haptic = haptic ?? Array.Empty<HapticPreset>();
            Defaults = defaults ?? new Dictionary<string, IReadOnlyDictionary<string, string>>();
        }

        public MotionPreset FindMotion(string key) => Motion.FirstOrDefault(p => p.Key == key);
        public SoundPreset FindSound(string key) => Sound.FirstOrDefault(p => p.Key == key);
        public HapticPreset FindHaptic(string key) => Haptic.FirstOrDefault(p => p.Key == key);
    }

    // A pose an effect writes on an element: opacity, travel in px, scale on each axis, tilt in degrees; Rest = where its USS puts it
    public readonly struct EffectPose
    {
        public readonly double Opacity;
        public readonly double X;
        public readonly double Y;
        public readonly double ScaleX;
        public readonly double ScaleY;
        public readonly double RotateDeg;

        public EffectPose(double opacity, double x, double y, double scaleX, double scaleY, double rotateDeg)
        {
            Opacity = opacity;
            X = x;
            Y = y;
            ScaleX = scaleX;
            ScaleY = scaleY;
            RotateDeg = rotateDeg;
        }

        public static EffectPose Rest => new EffectPose(1, 0, 0, 1, 1, 0);

        // Whether it stands where its USS puts it (opacity 1, no travel, its own scale, level)
        public bool AtRest(double tolerance = 1e-4) => Math.Abs(Opacity - 1) <= tolerance && Math.Abs(X) <= tolerance && Math.Abs(Y) <= tolerance
            && Math.Abs(ScaleX - 1) <= tolerance && Math.Abs(ScaleY - 1) <= tolerance && Math.Abs(RotateDeg) <= tolerance;

        // Two poses at once (the slots of one element): opacities and scales multiply, travel and tilt add
        public EffectPose Then(EffectPose o) => new EffectPose(Opacity * o.Opacity, X + o.X, Y + o.Y, ScaleX * o.ScaleX, ScaleY * o.ScaleY, RotateDeg + o.RotateDeg);
    }
}
