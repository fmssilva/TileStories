using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // The Effects library's records: motion, sound and haptic presets, style defaults per role.
    // App > 1.2.7 Effects and Effect defaults, the Lab's V7e: one library for every style; a style only picks
    // its default per role (EffectRoles); a part may name its own preset. Values are token names where a token exists, so the knobs,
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

    public enum EffectChannel
    {
        Motion,
        Sound,
        Haptic,
    }

    public enum MoveUnit
    {
        Distance,
        Element,
    }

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

    public sealed class MotionPreset
    {
        public readonly string Key;
        public readonly string Name;
        public readonly MotionFamily Family;
        public readonly string MotionKind;
        public readonly IReadOnlyList<MotionKeyframe> Keyframes;
        public readonly MoveUnit Unit;
        public readonly string DistanceToken;
        public readonly string TiltToken;
        public readonly string DurationToken;
        public readonly string EaseToken;
        public readonly string StaggerToken;
        public readonly bool AtAnchor;
        public readonly bool Alternates;
        public readonly bool Loop;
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

    public sealed class EffectLibrary
    {
        public readonly IReadOnlyList<MotionPreset> Motion;
        public readonly IReadOnlyList<SoundPreset> Sound;
        public readonly IReadOnlyList<HapticPreset> Haptic;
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

        public bool AtRest(double tolerance = 1e-4) => Math.Abs(Opacity - 1) <= tolerance && Math.Abs(X) <= tolerance && Math.Abs(Y) <= tolerance
            && Math.Abs(ScaleX - 1) <= tolerance && Math.Abs(ScaleY - 1) <= tolerance && Math.Abs(RotateDeg) <= tolerance;

        public EffectPose Then(EffectPose o) => new EffectPose(Opacity * o.Opacity, X + o.X, Y + o.Y, ScaleX * o.ScaleX, ScaleY * o.ScaleY, RotateDeg + o.RotateDeg);
    }
}
