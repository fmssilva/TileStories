using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The celebration over an element: Premium's gold seal or Playful's confetti (MD-144, 305, 315, 624).
    // UiEffects.Play(el, EffectRoles.Celebrate) lands here with the style's pick. A layer over the element, removed at the end:
    //   - gold_seal: the seal's gold stroke drawn round the element (ConfettiRule.SealStroke), the gold glow (TsHalo, box), a sheen
    //     crossing it in the look's shine (its own Painter2D band, not TsLight's moving light), 10 slow gold sparks, the "In place" chip;
    //   - confetti_pop: 34 confetti in the role colours (the theme's role lips; a look whose lips carry no hue: ButtonStateRule's
    //     strong role tones) and the "Yes!" stamp;
    //   - Off: nothing seen; Reduce Motion: a still sheen and "In place".
    // Every look plays the Snapped cue (the success haptic and sound). Its seconds are ConfettiRule's (MD-144: the seal 1.0 s, the
    // confetti 1.2 s), on the driver's Attention slot.
    public static class CelebrateEffect
    {
        public const string Block = "ts-celebrate";
        public const int Seed = 7;
        private static readonly string[] Roles = { ButtonStateRule.Story, ButtonStateRule.Guide, ButtonStateRule.Media, ButtonStateRule.Save, ButtonStateRule.Play };

        public static EffectHandle Play(VisualElement el, string look, MotionForm form, Action done = null)
        {
            if (el == null) throw new ArgumentNullException(nameof(el));
            UiEffects.Feedback(el, UiCueRule.Snapped);
            bool off = look != ConfettiRule.GoldSeal && look != ConfettiRule.ConfettiPop;
            if (off) return UiEffects.Driver.Play(el, EffectSlot.Attention, 0, 0, _ => EffectPose.Rest, done: done);
            bool still = form != MotionForm.Play;
            float seconds = ConfettiRule.Duration(look);
            var layer = new Layer(el, look, still);
            el.Add(layer);
            return UiEffects.Driver.Play(el, EffectSlot.Attention, seconds, 0, _ => EffectPose.Rest,
                extra: t => layer.At((float)t * seconds), finish: layer.RemoveFromHierarchy, done: done);
        }

        public static Layer LayerOf(VisualElement el) => el.Q<Layer>(className: Block);

        public sealed class Layer : VisualElement
        {
            private readonly string _look;
            private readonly bool _still;
            private readonly IReadOnlyList<ConfettiRule.Piece> _pieces;
            private readonly TsHalo _glow;
            private readonly Label _words;
            private Color _gold, _shine;
            private readonly Color[] _colours = new Color[ConfettiRule.RoleColours];

            public float Seconds { get; private set; }
            public string Look => _look;
            public bool Still => _still;
            public int PiecesShown { get; private set; }
            public float Stroke => _still || _look != ConfettiRule.GoldSeal ? 0f : ConfettiRule.SealStroke(Seconds);
            public Label Words => _words;
            public TsHalo Glow => _glow;

            public Layer(VisualElement host, string look, bool still)
            {
                _look = look;
                _still = still;
                _pieces = still ? new List<ConfettiRule.Piece>() : ConfettiRule.Burst(look, Seed);
                AddToClassList(Block);
                AddToClassList(Block + "--" + look.Replace('_', '-'));
                EnableInClassList(Block + "--still", still);
                pickingMode = PickingMode.Ignore;
                style.position = Position.Absolute;
                style.left = 0;
                style.top = 0;
                style.right = 0;
                style.bottom = 0;
                if (look == ConfettiRule.GoldSeal && !still)
                {
                    _glow = new TsHalo { Shape = TsHalo.Box, name = "glow" };
                    Add(_glow);
                }
                bool yes = look == ConfettiRule.ConfettiPop && !still;
                if (yes)
                {
                    _words = new TsText(AppWords.Get("celebrate_yes"), "title") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore, Weight = "role" };
                    _words.AddToClassList(Block + "__stamp");
                    Add(_words);
                }
                else
                {
                    // «In place» on the wall's gold: the kit's badge (TsBadge wall, U-CL K5)
                    var chip = new TsBadge(AppWords.Get("celebrate_in_place"), "wall") { name = "chip" };
                    chip.AddToClassList(Block + "__chip");
                    Add(chip);
                    _words = chip.Text;
                }
                generateVisualContent += Draw;
                RegisterCallback<CustomStyleResolvedEvent>(_ => ReadColours(host));
                ReadColours(host);
            }

            public void At(float seconds)
            {
                Seconds = seconds;
                PiecesShown = 0;
                foreach (var piece in _pieces)
                    if (ConfettiRule.At(piece, seconds, ConfettiRule.Gravity).Alpha > 0f) PiecesShown++;
                MarkDirtyRepaint();
            }

            private void ReadColours(VisualElement host)
            {
                if (!ThemeController.TryResolverFor(host, out var theme)) return;
                theme.TryColour("--ts-wall-mark", out _gold);
                theme.TryColour("--ts-shine", out _shine);
                for (int i = 0; i < _colours.Length; i++)
                {
                    string role = Roles[i % Roles.Length];
                    theme.TryColour("--ts-role-" + role + "-lip", out var lip);
                    _colours[i] = ButtonStateRule.Carries(lip) ? lip : ButtonStateRule.StrongOf(ButtonStateRule.RoleHue(role).Value);
                }
                MarkDirtyRepaint();
            }

            private void Draw(MeshGenerationContext mgc)
            {
                var r = contentRect;
                if (r.width <= 0f || r.height <= 0f) return;
                var p = mgc.painter2D;
                DrawSheen(p, r);
                if (_still) return;
                if (_look == ConfettiRule.GoldSeal) DrawSeal(p, r);
                DrawPieces(p, r);
            }

            private void DrawSheen(Painter2D p, Rect r)
            {
                if (_look != ConfettiRule.GoldSeal && !_still) return;
                float u = _still ? 0.5f : Mathf.Clamp01(Seconds / Mathf.Max(0.0001f, ConfettiRule.Duration(_look)));
                float band = r.width * 0.25f, x = Mathf.Lerp(r.xMin - band, r.xMax, u);
                var c = _shine;
                c.a *= _still ? 1f : Mathf.Sin(u * Mathf.PI);
                p.fillColor = c;
                p.BeginPath();
                p.MoveTo(new Vector2(Mathf.Max(r.xMin, x), r.yMax));
                p.LineTo(new Vector2(Mathf.Min(r.xMax, x + band * 0.5f), r.yMin));
                p.LineTo(new Vector2(Mathf.Min(r.xMax, x + band * 1.5f), r.yMin));
                p.LineTo(new Vector2(Mathf.Min(r.xMax, x + band), r.yMax));
                p.ClosePath();
                p.Fill();
            }

            private void DrawSeal(Painter2D p, Rect r)
            {
                float stroke = Stroke;
                if (stroke <= 0f) return;
                var corners = new[] { new Vector2(r.xMin, r.yMin), new Vector2(r.xMax, r.yMin), new Vector2(r.xMax, r.yMax), new Vector2(r.xMin, r.yMax), new Vector2(r.xMin, r.yMin) };
                float total = 2f * (r.width + r.height), left = total * stroke;
                p.strokeColor = _gold;
                p.lineWidth = resolvedStyle.borderTopWidth > 0f ? resolvedStyle.borderTopWidth : Mathf.Max(1f, r.height * 0.04f);
                p.lineCap = LineCap.Round;
                p.BeginPath();
                p.MoveTo(corners[0]);
                for (int i = 1; i < corners.Length && left > 0f; i++)
                {
                    float side = Vector2.Distance(corners[i - 1], corners[i]);
                    p.LineTo(side <= left ? corners[i] : Vector2.Lerp(corners[i - 1], corners[i], left / side));
                    left -= side;
                }
                p.Stroke();
            }

            private void DrawPieces(Painter2D p, Rect r)
            {
                var centre = r.center;
                bool pop = _look == ConfettiRule.ConfettiPop;
                float size = Mathf.Max(2f, Mathf.Min(r.width, r.height) * 0.06f);
                foreach (var piece in _pieces)
                {
                    var at = ConfettiRule.At(piece, Seconds, ConfettiRule.Gravity);
                    if (at.Alpha <= 0f) continue;
                    var c = pop ? _colours[piece.ColourIndex % _colours.Length] : _gold;
                    c.a *= at.Alpha;
                    p.fillColor = c;
                    var o = centre + new Vector2(at.X, at.Y);
                    p.BeginPath();
                    if (pop)
                    {
                        float a = at.Angle * Mathf.Deg2Rad, cs = Mathf.Cos(a) * size, sn = Mathf.Sin(a) * size;
                        p.MoveTo(o + new Vector2(-cs + sn * 0.5f, -sn - cs * 0.5f));
                        p.LineTo(o + new Vector2(cs + sn * 0.5f, sn - cs * 0.5f));
                        p.LineTo(o + new Vector2(cs - sn * 0.5f, sn + cs * 0.5f));
                        p.LineTo(o + new Vector2(-cs - sn * 0.5f, -sn + cs * 0.5f));
                        p.ClosePath();
                    }
                    else p.Arc(o, size * 0.5f, 0f, 360f);
                    p.Fill();
                }
            }
        }
    }
}
