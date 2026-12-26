// Azu's jump between two places: path and timing; the kit draws it.
// Its trail is asked of Helpers.Show(Trail): the comet and, Playful, its puffs.
// DC-191/192: azJump 0.576 s, 60 pt lift, figure 1 → 0.75 → 0.3; comet ≤ 60 pt; puffs 0.2 s; Reduce Motion: a fade, no trail; Flying holds the rim's comet (DC-199).
using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Guide
{
    public sealed class MascotJumpView
    {
        public const string Block = "mascot-jump";
        private const long FrameMs = 16;

        private readonly MascotFigureView _figure = new() { name = "mascot-jump-figure" };
        private readonly TsComet _comet;
        private readonly IVisualElementScheduledItem _tick;
        private Vector2 _from, _to, _control;
        private float _size, _start, _landedAt = -1f;
        private MascotJump _kind;
        private bool _lines;
        private Action _landed;

        public MascotJumpView()
        {
            Host = new VisualElement { name = Block, pickingMode = PickingMode.Ignore };
            Host.StretchToParentSize();
            _comet = Helpers.Show(HelperKind.Trail, HelperTarget.On(Host, "mascot-jump-comet"), this).Part<TsComet>();
            _comet.Length = MascotPresence.TrailPt;
            _figure.style.position = Position.Absolute;
            _figure.style.display = DisplayStyle.None;
            Host.Add(_figure);
            _tick = Host.schedule.Execute(Step).Every(FrameMs);
            _tick.Pause();
        }

        public VisualElement Host { get; }
        public bool Flying => _kind != MascotJump.None && _landedAt < 0f;
        public bool Playing => _kind != MascotJump.None;
        public MascotJump Kind => _kind;
        public TsComet Comet => _comet;
        public VisualElement Figure => _figure;
        public Func<float> Clock { get; set; } = () => Time.realtimeSinceStartup;

        public void Play(Vector2 from, Vector2 to, float size, MascotJump kind, bool lines, Action landed)
        {
            Finish();
            if (kind == MascotJump.None) { landed?.Invoke(); return; }
            _from = from;
            _to = to;
            var mid = (from + to) * 0.5f + Vector2.down * MascotPresence.ArcLift;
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
            Host.BringToFront();
            _tick.Resume();
            Step();
        }

        public void Finish()
        {
            if (_kind == MascotJump.None) return;
            var landed = _landedAt < 0f ? _landed : null;
            _kind = MascotJump.None;
            _landed = null;
            _tick.Pause();
            _comet.Clear();
            _figure.style.display = DisplayStyle.None;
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
                float after = now - _landedAt;
                if (_comet.Settle(after) && after >= MascotPresence.DustS) { Finish(); return; }
            }
            Puff(now);
        }

        private void Puff(float now)
        {
            if (!_lines || _kind != MascotJump.Arc) return;
            float sinceStart = now - _start, sinceLand = _landedAt < 0f ? -1f : now - _landedAt;
            if (sinceStart < MascotPresence.DustS) _comet.Puff(Foot(_from), 1f - sinceStart / MascotPresence.DustS);
            else if (sinceLand >= 0f && sinceLand < MascotPresence.DustS) _comet.Puff(Foot(_to), 1f - sinceLand / MascotPresence.DustS);
            else if (_comet.Puffing > 0f) _comet.Puff(_to, 0f);
        }

        private Vector2 Foot(Vector2 at) => new(at.x, at.y + _size * 0.6f);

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
    }
}
