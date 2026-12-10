// Azu's jump between two places on the screen: the arc, the short gold comet behind him, Playful's motion lines and dust.
using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Guide
{
    // DC-191, DC-192 (the dc3 strips g6_trail_strip, g6_one_strip): one layer over the screens that plays Azu's move from one place to
    // another (MascotPresence.Moves). The arc is the Lab's azJump (world/guide-button.js): 0.576 s in-out, the top 60 pt above the
    // straight line at half way, the figure 1 -> 0.75 there -> 0.3 and faded as it lands in the new place's button. Behind him the App
    // tab's comet (TsComet: ≤ 60 pt, gone 0.25 s after the landing; nothing stays). Playful, motion followed: 3 hand-drawn motion lines and
    // a dust puff for 0.2 s at the take-off and at the landing only. Reduce Motion: out 0.2 s, in 0.2 s, no trail. While he flies the
    // other movements wait (Flying: the panel rim's comet stands still, DC-199). Takes no finger.
    public sealed class MascotJumpView : VisualElement
    {
        public const string Block = "mascot-jump";
        private const long FrameMs = 16;
        // The motion lines' length and gap, the dust's puffs and spread (points)
        private const float LineLen = 12f, LineGap = 6f, DustR = 4f, DustSpread = 14f;

        private readonly MascotFigureView _figure = new() { name = "mascot-jump-figure" };
        private readonly TsComet _comet = new() { name = "mascot-jump-comet" };
        private readonly VisualElement _marks = new() { name = "mascot-jump-marks", pickingMode = PickingMode.Ignore };
        private readonly IVisualElementScheduledItem _tick;
        private Vector2 _from, _to, _control;
        private float _size, _start, _landedAt = -1f;
        private MascotJump _kind;
        private bool _lines;
        private Action _landed;

        public MascotJumpView()
        {
            name = Block;
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            style.position = Position.Absolute;
            style.left = style.top = style.right = style.bottom = 0f;
            _figure.style.position = Position.Absolute;
            _figure.style.display = DisplayStyle.None;
            _marks.StretchToParentSize();
            _marks.generateVisualContent += PaintMarks;
            _comet.Length = MascotPresence.TrailPt;
            Add(_comet);
            Add(_marks);
            Add(_figure);
            _tick = schedule.Execute(Step).Every(FrameMs);
            _tick.Pause();
        }

        // Azu is in the air (the other movements wait)
        public bool Flying => _kind != MascotJump.None && _landedAt < 0f;
        // The jump or its trail still on the screen
        public bool Playing => _kind != MascotJump.None;
        public MascotJump Kind => _kind;
        public TsComet Comet => _comet;
        public VisualElement Figure => _figure;
        // The clock (a test sets its own)
        public Func<float> Clock { get; set; } = () => Time.realtimeSinceStartup;

        // Fly from `from` to `to` (screen points, this layer's space = the panel's), a figure `size` wide; `landed` when he is in
        public void Play(Vector2 from, Vector2 to, float size, MascotJump kind, bool lines, Action landed)
        {
            Finish();
            if (kind == MascotJump.None) { landed?.Invoke(); return; }
            _from = from;
            _to = to;
            var mid = (from + to) * 0.5f + Vector2.down * MascotPresence.ArcLift;
            // - a quadratic through `mid` at half way
            _control = 2f * mid - (from + to) * 0.5f;
            _size = size;
            _kind = kind;
            _lines = lines;
            _landed = landed;
            _start = Clock();
            _landedAt = -1f;
            _comet.Clear();
            _comet.style.display = MascotPresence.Comet(kind) ? DisplayStyle.Flex : DisplayStyle.None;
            _figure.style.width = size;
            _figure.style.height = size * 1.35f;
            _figure.style.display = DisplayStyle.Flex;
            BringToFront();
            _tick.Resume();
            Step();
        }

        // End now: landed, nothing left on the screen
        public void Finish()
        {
            if (_kind == MascotJump.None) return;
            var landed = _landedAt < 0f ? _landed : null;
            _kind = MascotJump.None;
            _landed = null;
            _tick.Pause();
            _comet.Clear();
            _figure.style.display = DisplayStyle.None;
            _marks.MarkDirtyRepaint();
            landed?.Invoke();
        }

        private void Step()
        {
            if (_kind == MascotJump.None) return;
            float now = Clock(), t = now - _start, length = MascotPresence.Duration(_kind);
            if (_landedAt < 0f)
            {
                float u = Mathf.Clamp01(t / length);
                Pose(u);
                if (u >= 1f)
                {
                    _landedAt = now;
                    _figure.style.display = DisplayStyle.None;
                    var landed = _landed;
                    _landed = null;
                    landed?.Invoke();
                }
            }
            else
            {
                // - after the landing: the comet fades out (0.25 s), the dust settles (0.2 s); then nothing stays
                float after = now - _landedAt;
                _comet.Fade = 1f - Mathf.Clamp01(after / MascotPresence.TrailFadeS);
                if (after >= Mathf.Max(MascotPresence.TrailFadeS, MascotPresence.DustS)) { Finish(); return; }
            }
            _marks.MarkDirtyRepaint();
        }

        // The figure at `u` (0..1) of the jump: the arc (in-out) or the fade (out at the start, in at the end)
        private void Pose(float u)
        {
            Vector2 at;
            float scale, alpha;
            if (_kind == MascotJump.Fade)
            {
                bool second = u >= 0.5f;
                at = second ? _to : _from;
                scale = 1f;
                alpha = second ? (u - 0.5f) * 2f : 1f - u * 2f;
            }
            else
            {
                float e = u < 0.5f ? 4f * u * u * u : 1f - Mathf.Pow(-2f * u + 2f, 3f) * 0.5f;
                at = Bezier(e);
                scale = e < 0.5f ? Mathf.Lerp(1f, MascotPresence.MidScale, e * 2f) : Mathf.Lerp(MascotPresence.MidScale, 0.3f, (e - 0.5f) * 2f);
                alpha = e < 0.8f ? 1f : 1f - (e - 0.8f) / 0.2f;
                _comet.Add(at);
            }
            _figure.style.left = at.x - _size * 0.5f;
            _figure.style.top = at.y - _size * 0.675f;
            var size = new Scale(new Vector3(scale, scale, 1f));
            _figure.style.scale = size;
            _figure.style.opacity = Mathf.Clamp01(alpha);
        }

        private Vector2 Bezier(float e)
        {
            float a = 1f - e;
            return a * a * _from + 2f * a * e * _control + e * e * _to;
        }

        // Playful: 3 motion lines under the take-off and a dust puff, then the same at the landing; each 0.2 s
        private void PaintMarks(MeshGenerationContext mgc)
        {
            if (!_lines || _kind != MascotJump.Arc || !ThemeController.TryResolverFor(this, out var theme) || !theme.TryColour("--ts-ink", out var ink)) return;
            float now = Clock(), sinceStart = now - _start, sinceLand = _landedAt < 0f ? -1f : now - _landedAt;
            var p = mgc.painter2D;
            if (sinceStart < MascotPresence.DustS) Puff(p, _from, ink, 1f - sinceStart / MascotPresence.DustS);
            if (sinceLand >= 0f && sinceLand < MascotPresence.DustS) Puff(p, _to, ink, 1f - sinceLand / MascotPresence.DustS);
        }

        private void Puff(Painter2D p, Vector2 at, Color ink, float k)
        {
            var c = ink;
            c.a = 0.55f * k;
            p.lineCap = LineCap.Round;
            p.lineWidth = 2f;
            p.strokeColor = c;
            float bottom = at.y + _size * 0.6f;
            for (int i = 0; i < MascotPresence.MotionLines; i++)
            {
                float x = at.x + (i - 1) * LineGap;
                p.BeginPath();
                p.MoveTo(new Vector2(x, bottom + 2f));
                p.LineTo(new Vector2(x, bottom + 2f + LineLen * (i == 1 ? 1f : 0.7f)));
                p.Stroke();
            }
            c.a = 0.25f * k;
            p.fillColor = c;
            float spread = DustSpread * (1.6f - k * 0.6f);
            for (int i = -1; i <= 1; i++)
            {
                p.BeginPath();
                p.Arc(new Vector2(at.x + i * spread, bottom + LineLen + 4f), DustR * (i == 0 ? 1.3f : 1f), 0f, 360f);
                p.Fill();
            }
        }
    }
}
