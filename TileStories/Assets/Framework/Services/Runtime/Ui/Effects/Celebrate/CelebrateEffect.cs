// The celebrations' one drawing: snap Rim, Seal, Burst; goal Stars, Medal, Confetti.
// Helpers.Celebrate asks Play: a layer over the client's host, timed by CelebrateRule, its pieces from ConfettiRule; Premium gold sparks, Playful stars and confetti in the
// role colours; the rim and the wave follow the spot's corners on the wall; still = the still glow and check, the still stars, the still medal. Snaps leave at their end, goals stay until Next or Back.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class CelebrateEffect
    {
        public const string Block = "ts-celebrate";
        public const int Seed = 7;
        public const string MedalToken = "--ts-cmp-celebrate-medal", RaysToken = "--ts-cmp-celebrate-rays", SparkToken = "--ts-cmp-celebrate-spark",
            SparkGoalToken = "--ts-cmp-celebrate-spark-goal", RunToken = "--ts-cmp-celebrate-run", HaloToken = "--ts-cmp-celebrate-halo", HaloAlphaToken = "--ts-cmp-celebrate-halo-a";
        private static readonly string[] Roles = { ButtonStateRule.Story, ButtonStateRule.Guide, ButtonStateRule.Media, ButtonStateRule.Save, ButtonStateRule.Play };

        public static Layer Play(CelebrateKind kind, string form, HelperTarget target, bool still, Action done = null)
        {
            if (target.Host == null) throw new ArgumentNullException(nameof(target), "a celebration needs its host");
            var layer = new Layer(kind, form, target, still);
            target.Host.Add(layer);
            layer.Start(done);
            return layer;
        }

        public static EffectHandle Door(VisualElement el, string pick, MotionForm motion, Action done)
        {
            if (el == null) throw new ArgumentNullException(nameof(el));
            UiEffects.Feedback(el, UiCueRule.Snapped);
            string form = pick == ConfettiRule.GoldSeal ? CelebrateRule.Seal : pick == ConfettiRule.ConfettiPop ? CelebrateRule.Burst
                : pick == EffectLibraryDefaults.CelebrateOff ? CelebrateRule.Off : Helpers.SnapForm;
            var layer = Play(CelebrateKind.Snap, form, HelperTarget.On(el), motion != MotionForm.Play, done);
            return layer.Playing;
        }

        public static Layer LayerOf(VisualElement el) => el.Q<Layer>(className: Block);

        public sealed class Layer : VisualElement
        {
            private readonly HelperTarget _target;
            private bool _playful;
            private readonly List<(ConfettiRule.Piece Piece, int From)> _pieces = new();
            private readonly Color[] _colours = new Color[ConfettiRule.RoleColours];
            private readonly Vector2[] _quad = new Vector2[4], _wave = new Vector2[4];
            private readonly VisualElement _check, _medal, _group;
            private readonly TsHalo _glow;
            private readonly TsPanel _panel;
            private Color _gold, _shine, _onGold;
            private float _wavePart, _waveAlpha, _run = -1f, _rays;
            private IVisualElementScheduledItem _turn;
            private bool _pinned;

            public CelebrateKind Kind { get; }
            public string Form { get; }
            public bool Still { get; }
            public float Seconds { get; private set; }
            public float Duration { get; }
            public int PiecesShown { get; private set; }
            public int PiecesPeak { get; private set; }
            public EffectHandle Playing { get; private set; }
            public bool Snap => Kind is CelebrateKind.Snap or CelebrateKind.Resnap;
            public float Run => _run;
            public float WaveGrow => _wavePart;
            public float GlowStrength => _glow?.Strength ?? 0f;
            public float CheckScale { get; private set; }
            public float MedalTurn { get; private set; } = 1f;
            public float Stroke => Still || Form != CelebrateRule.Seal ? 0f : ConfettiRule.SealStroke(Seconds);
            public IReadOnlyList<Vector2> Quad => _quad;
            public TsHalo Glow => _glow;
            public VisualElement Check => _check;
            public VisualElement Medal => _medal;
            public TsPanel Panel => _panel;
            public VisualElement Catch => (VisualElement)_panel ?? _group;
            public bool Closed { get; private set; }
            public TsStars Stars { get; }
            public TsButton Next { get; }
            public Label Words { get; }
            public float RayTurn => _rays;
            public bool Rays => Form is CelebrateRule.Stars or CelebrateRule.Medal;

            public Layer(CelebrateKind kind, string form, HelperTarget target, bool still)
            {
                Kind = kind;
                Form = form;
                Still = still;
                _target = target;
                Duration = CelebrateRule.Seconds(kind, form);
                _playful = UiEffects.StyleOf(target.Host) == EffectLibraryDefaults.Balloons;
                AddToClassList(Block);
                AddToClassList(Block + "--" + form);
                EnableInClassList(Block + "--still", still);
                EnableInClassList(Block + "--goal", !Snap);
                pickingMode = PickingMode.Ignore;
                style.position = Position.Absolute;
                style.left = style.top = style.right = style.bottom = 0;
                if (!string.IsNullOrEmpty(target.Name)) name = target.Name;
                if (Snap && (form == CelebrateRule.Rim || form == CelebrateRule.Seal))
                {
                    _glow = new TsHalo { Shape = TsHalo.Box, name = "glow", Strength = 0f };
                    _glow.style.position = Position.Absolute;
                    Add(_glow);
                }
                if (Snap && form == CelebrateRule.Rim)
                {
                    _check = new VisualElement { name = "check", pickingMode = PickingMode.Ignore };
                    _check.AddToClassList(Block + "__check");
                    _check.Add(new TsIcon(TsIcons.Check) { name = "check-mark", pickingMode = PickingMode.Ignore });
                    Add(_check);
                }
                if (Snap && form == CelebrateRule.Seal) Words = AddChip(AppWords.Get("celebrate_in_place"));
                if (Snap && form == CelebrateRule.Burst)
                {
                    var stamp = new TsText(AppWords.Get("celebrate_yes"), "title") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore, Weight = "role" };
                    stamp.AddToClassList(Block + "__stamp");
                    Add(stamp);
                    Words = stamp;
                }
                if (form == CelebrateRule.Stars)
                {
                    _panel = new TsPanel("glass") { name = "goal-panel", pickingMode = PickingMode.Position, Pick = ComponentPicks.Search };
                    _panel.AddToClassList(Block + "__panel");
                    var title = new TsText(AppWords.Get("celebrate_goal"), "title") { name = "goal-words", pickingMode = PickingMode.Ignore };
                    Words = title;
                    _panel.Add(title);
                    Stars = new TsStars { name = "goal-stars", Count = CelebrateRule.StarsOf(target.Stars) };
                    Stars.AddToClassList(Block + "__stars");
                    _panel.Add(Stars);
                    Next = NextOf(target);
                    _panel.Add(Next);
                    Add(_panel);
                }
                if (form is CelebrateRule.Medal or CelebrateRule.Confetti)
                {
                    _group = new VisualElement { name = "goal-group", pickingMode = PickingMode.Position };
                    _group.AddToClassList(Block + "__group");
                    if (form == CelebrateRule.Medal)
                    {
                        _medal = new VisualElement { name = "medal", pickingMode = PickingMode.Ignore };
                        _medal.AddToClassList(Block + "__medal");
                        _medal.generateVisualContent += DrawMedal;
                        _group.Add(_medal);
                    }
                    var chip = new TsBadge(AppWords.Get(form == CelebrateRule.Medal ? "celebrate_route" : "celebrate_goal"), "tag") { name = "chip", Glass = true, pickingMode = PickingMode.Ignore };
                    chip.AddToClassList(Block + "__chip");
                    _group.Add(chip);
                    Words = chip.Text;
                    Next = NextOf(target);
                    Next.AddToClassList(Block + "__next--alone");
                    _group.Add(Next);
                    Add(_group);
                }
                if (!still) Burst();
                generateVisualContent += Draw;
                RegisterCallback<CustomStyleResolvedEvent>(_ => ReadColours());
                RegisterCallback<AttachToPanelEvent>(_ => ReadColours());
                RegisterCallback<GeometryChangedEvent>(_ => At(Seconds));
                RegisterCallback<DetachFromPanelEvent>(_ => _turn?.Pause());
                ReadColours();
            }

            private TsButton NextOf(HelperTarget target)
            {
                var next = new TsButton(target.NextWords ?? AppWords.Get("celebrate_next"), "cta", clicked: () =>
                {
                    _target.Next?.Invoke();
                    Close();
                }) { name = "goal-next" };
                next.AddToClassList(Block + "__next");
                next.style.display = target.Next != null ? DisplayStyle.Flex : DisplayStyle.None;
                return next;
            }

            public void Close()
            {
                if (Closed) return;
                Closed = true;
                Leave();
            }

            private Label AddChip(string words)
            {
                var chip = new TsBadge(words, "wall") { name = "chip", pickingMode = PickingMode.Ignore };
                chip.AddToClassList(Block + "__chip");
                if (Snap) chip.style.position = Position.Absolute;
                Add(chip);
                return chip.Text;
            }

            private void Burst()
            {
                _pieces.Clear();
                int n = CelebrateRule.Particles(Kind, Form, _playful, _target.Stars);
                if (n == 0) return;
                bool sparks = Form is CelebrateRule.Rim or CelebrateRule.Seal || Form == CelebrateRule.Medal && !_playful;
                if (Form == CelebrateRule.Stars)
                {
                    for (int s = 0; s < CelebrateRule.StarsOf(_target.Stars); s++)
                        foreach (var p in ConfettiRule.Burst(ConfettiRule.GoldSeal, Seed + s, CelebrateRule.SparksPerStar)) _pieces.Add((p, s));
                    return;
                }
                foreach (var p in ConfettiRule.Burst(sparks ? ConfettiRule.GoldSeal : ConfettiRule.ConfettiPop, Seed, n)) _pieces.Add((p, -1));
            }

            internal void Start(Action done)
            {
                if (Duration <= 0f)
                {
                    RemoveFromHierarchy();
                    done?.Invoke();
                    return;
                }
                if (Rays && !Still) _turn = schedule.Execute(() => { _rays = CelebrateRule.RayTurn(Time.unscaledTimeAsDouble); MarkDirtyRepaint(); }).Every(33);
                At(0f);
                float seconds = Duration;
                Playing = UiEffects.Driver.Play(this, EffectSlot.Attention, seconds, 0, _ => EffectPose.Rest, extra: t => At((float)t * seconds),
                    finish: () => { if (!_pinned && !CelebrateRule.Stays(Kind)) Leave(); }, done: done);
            }

            public void Pin(float seconds)
            {
                _pinned = true;
                UiEffects.Driver.Cancel(this, EffectSlot.Attention);
                _turn?.Pause();
                _rays = CelebrateRule.RayTurn(seconds);
                At(seconds);
            }

            internal void Leave()
            {
                Closed = true;
                _pinned = true;
                UiEffects.Driver.Cancel(this, EffectSlot.Attention);
                _turn?.Pause();
                _target.Settle?.Invoke(1f);
                RemoveFromHierarchy();
            }

            public void At(float seconds)
            {
                Seconds = seconds;
                Place();
                if (Kind == CelebrateKind.Snap && Form == CelebrateRule.Rim && !Still) _target.Settle?.Invoke(CelebrateRule.Settle(seconds));
                if (_glow != null) _glow.Strength = Kind == CelebrateKind.Resnap ? 0f : Still ? 1f : CelebrateRule.Glow(seconds, Duration);
                _run = Form == CelebrateRule.Rim && !Still ? CelebrateRule.Run(seconds, CelebrateRule.RunAt(Kind)) : -1f;
                (_wavePart, _waveAlpha) = Kind == CelebrateKind.Snap && Form == CelebrateRule.Rim && !Still ? CelebrateRule.Wave(seconds) : (0f, 0f);
                if (_check != null)
                {
                    CheckScale = Still ? 1f : CelebrateRule.CheckPop(Kind, seconds) * CelebrateRule.Fade(seconds, Duration);
                    _check.style.scale = Sized(CheckScale, CheckScale);
                }
                if (Stars != null)
                {
                    for (int i = 0; i < CelebrateRule.MaxStars; i++) Stars.Pop(i, Still || i >= Stars.Count ? 1f : CelebrateRule.StarPop(i, seconds));
                    float a = Still ? 1f : CelebrateRule.PanelIn(seconds);
                    _panel.style.opacity = a;
                    _panel.style.scale = Sized(CelebrateRule.PanelScale(a), CelebrateRule.PanelScale(a));
                }
                if (_medal != null)
                {
                    var (turn, scale) = Still ? (1f, 1f) : CelebrateRule.Spin(seconds);
                    MedalTurn = turn;
                    _medal.style.scale = Sized(turn * scale, scale);
                }
                PiecesShown = 0;
                foreach (var (piece, from) in _pieces)
                    if (ConfettiRule.At(piece, seconds - Delay(from), ConfettiRule.Gravity).Alpha > 0f) PiecesShown++;
                PiecesPeak = Math.Max(PiecesPeak, PiecesShown);
                MarkDirtyRepaint();
            }

            private float Delay(int from) => from >= 0 ? CelebrateRule.StarAt(from) : Form == CelebrateRule.Rim ? CelebrateRule.SparksAt : 0f;

            private void Place()
            {
                var box = contentRect;
                if (_target.Corners != null && _target.ToPt != null && _target.Corners.Count >= 4)
                {
                    var c = Vector3.zero;
                    for (int i = 0; i < 4; i++) c += _target.Corners[i];
                    c *= 0.25f;
                    for (int i = 0; i < 4; i++)
                    {
                        _quad[i] = _target.ToPt(_target.Corners[i]);
                        _wave[i] = _target.ToPt(c + (_target.Corners[i] - c) * (1f + _wavePart));
                    }
                }
                else
                {
                    var r = _target.Anchor ?? box;
                    _quad[0] = new Vector2(r.xMin, r.yMin);
                    _quad[1] = new Vector2(r.xMax, r.yMin);
                    _quad[2] = new Vector2(r.xMax, r.yMax);
                    _quad[3] = new Vector2(r.xMin, r.yMax);
                    var mid = r.center;
                    for (int i = 0; i < 4; i++) _wave[i] = mid + (_quad[i] - mid) * (1f + _wavePart);
                }
                var b = Bounds(_quad);
                if (_glow != null)
                {
                    _glow.style.left = b.x;
                    _glow.style.top = b.y;
                    _glow.style.width = b.width;
                    _glow.style.height = b.height;
                }
                if (Words != null && Snap)
                {
                    var words = Words.parent is TsBadge chip ? (VisualElement)chip : Words;
                    float w = words.resolvedStyle.width, h = words.resolvedStyle.height;
                    if (!float.IsNaN(w) && !float.IsNaN(h))
                    {
                        words.style.position = Position.Absolute;
                        words.style.left = b.center.x - w * 0.5f;
                        words.style.top = words == Words ? b.yMin - h * 0.5f : b.yMax - h - Line * 2f;
                    }
                }
                if (_medal != null)
                {
                    float side = Mathf.Min(box.width, box.height) * KitTheme.Number(MedalToken);
                    _medal.style.width = _medal.style.height = side;
                }
                if (_check != null)
                {
                    float half = _check.resolvedStyle.width * 0.5f;
                    var corner = TopRight(_quad);
                    _check.style.left = corner.x - (float.IsNaN(half) ? 0f : half);
                    _check.style.top = corner.y - (float.IsNaN(half) ? 0f : half);
                }
            }

            public Rect Drawn
            {
                get
                {
                    var b = Snap ? Bounds(_wavePart > 0f ? _wave : _quad) : _panel?.layout ?? _medal?.layout ?? contentRect;
                    var centre = Origin(-1);
                    foreach (var (piece, from) in _pieces)
                    {
                        var at = ConfettiRule.At(piece, Seconds - Delay(from), ConfettiRule.Gravity);
                        if (at.Alpha <= 0f) continue;
                        var o = (from >= 0 ? Origin(from) : centre) + new Vector2(at.X, at.Y);
                        b = Rect.MinMaxRect(Mathf.Min(b.xMin, o.x), Mathf.Min(b.yMin, o.y), Mathf.Max(b.xMax, o.x), Mathf.Max(b.yMax, o.y));
                    }
                    if (Rays && _panel != null) b = Rect.MinMaxRect(b.xMin - b.width * 0.25f, b.yMin - b.height * 0.25f, b.xMax + b.width * 0.25f, b.yMax + b.height * 0.25f);
                    return b;
                }
            }

            private static Rect Bounds(Vector2[] q)
            {
                float x0 = Mathf.Min(Mathf.Min(q[0].x, q[1].x), Mathf.Min(q[2].x, q[3].x)), x1 = Mathf.Max(Mathf.Max(q[0].x, q[1].x), Mathf.Max(q[2].x, q[3].x));
                float y0 = Mathf.Min(Mathf.Min(q[0].y, q[1].y), Mathf.Min(q[2].y, q[3].y)), y1 = Mathf.Max(Mathf.Max(q[0].y, q[1].y), Mathf.Max(q[2].y, q[3].y));
                return Rect.MinMaxRect(x0, y0, x1, y1);
            }

            private static Vector2 TopRight(Vector2[] q)
            {
                var best = q[0];
                foreach (var v in q)
                    if (v.x - v.y > best.x - best.y) best = v;
                return best;
            }

            private void ReadColours()
            {
                bool playful = UiEffects.StyleOf(_target.Host ?? this) == EffectLibraryDefaults.Balloons;
                if (playful != _playful)
                {
                    _playful = playful;
                    if (!Still) Burst();
                }
                if (!ThemeController.TryResolverFor(_target.Host ?? this, out var theme)) return;
                theme.TryColour("--ts-wall-mark", out _gold);
                theme.TryColour("--ts-shine", out _shine);
                theme.TryColour("--ts-on-wall-mark", out _onGold);
                for (int i = 0; i < _colours.Length; i++)
                {
                    string role = Roles[i % Roles.Length];
                    theme.TryColour("--ts-el-role-" + role + "-lip", out var lip);
                    _colours[i] = ButtonStateRule.Carries(lip) ? lip : ButtonStateRule.StrongOf(ButtonStateRule.RoleHue(role).Value);
                }
                MarkDirtyRepaint();
                _medal?.MarkDirtyRepaint();
            }

            private Vector2 Origin(int from)
            {
                if (from >= 0 && Stars != null)
                {
                    var star = Stars.StarAt(from);
                    return this.WorldToLocal(star.worldBound.center);
                }
                if (_medal != null) return new Vector2(contentRect.center.x, contentRect.yMin);
                if (_panel != null) return this.WorldToLocal(_panel.worldBound.center);
                return Snap ? Bounds(_quad).center : contentRect.center;
            }

            private void Draw(MeshGenerationContext mgc)
            {
                var r = contentRect;
                if (r.width <= 0f || r.height <= 0f) return;
                var p = mgc.painter2D;
                if (Rays) DrawRays(mgc);
                if (Form == CelebrateRule.Seal) DrawSheen(p, Bounds(_quad));
                if (Still) return;
                if (Form == CelebrateRule.Seal) DrawSeal(p);
                if (_waveAlpha > 0f) DrawWave(p);
                if (_run >= 0f) DrawRun(p);
                DrawPieces(p);
            }

            private float Line => resolvedStyle.borderTopWidth > 0f ? resolvedStyle.borderTopWidth : 2f;

            private void Outline(Painter2D p, Vector2[] q, float upTo)
            {
                float total = 0f;
                for (int i = 0; i < 4; i++) total += Vector2.Distance(q[i], q[(i + 1) % 4]);
                float left = total * upTo;
                p.BeginPath();
                p.MoveTo(q[0]);
                for (int i = 1; i <= 4 && left > 0f; i++)
                {
                    var a = q[i - 1];
                    var b = q[i % 4];
                    float side = Vector2.Distance(a, b);
                    p.LineTo(side <= left ? b : Vector2.Lerp(a, b, left / side));
                    left -= side;
                }
                p.Stroke();
            }

            private void DrawSeal(Painter2D p)
            {
                float stroke = Stroke;
                if (stroke <= 0f) return;
                p.strokeColor = _gold;
                p.lineWidth = Line;
                p.lineCap = LineCap.Round;
                Outline(p, _quad, stroke);
            }

            private void DrawWave(Painter2D p)
            {
                var c = _gold;
                c.a *= _waveAlpha;
                p.strokeColor = c;
                p.lineWidth = Line * KitTheme.Number(RunToken);
                p.lineJoin = LineJoin.Round;
                Outline(p, _wave, 1f);
            }

            private Vector2 OnEdge(float u)
            {
                float total = 0f;
                for (int i = 0; i < 4; i++) total += Vector2.Distance(_quad[i], _quad[(i + 1) % 4]);
                float at = Mathf.Repeat(u, 1f) * total;
                for (int i = 0; i < 4; i++)
                {
                    var a = _quad[i];
                    var b = _quad[(i + 1) % 4];
                    float side = Vector2.Distance(a, b);
                    if (at <= side) return Vector2.Lerp(a, b, side > 0f ? at / side : 0f);
                    at -= side;
                }
                return _quad[0];
            }

            internal static Scale Sized(float x, float y) => new(new Vector3(x, y, 1f));

            private void DrawRun(Painter2D p)
            {
                int steps = CelebrateRule.RunTrail;
                float tail = CelebrateRule.RunTail;
                p.lineCap = LineCap.Round;
                for (int k = 0; k < steps; k++)
                {
                    float u0 = _run - tail * (k + 1) / steps, u1 = _run - tail * k / steps;
                    if (u1 < 0f) break;
                    var c = k == 0 ? _shine : _gold;
                    c.a *= 1f - (float)k / steps;
                    var from = OnEdge(Mathf.Max(0f, u0));
                    var to = OnEdge(u1);
                    var soft = _gold;
                    soft.a *= KitTheme.Number(HaloAlphaToken) * (1f - (float)k / steps);
                    p.strokeColor = soft;
                    p.lineWidth = Line * KitTheme.Number(RunToken) * KitTheme.Number(HaloToken);
                    p.BeginPath();
                    p.MoveTo(from);
                    p.LineTo(to);
                    p.Stroke();
                    p.strokeColor = c;
                    p.lineWidth = Line * KitTheme.Number(RunToken) * (k == 0 ? 1f : 0.75f);
                    p.BeginPath();
                    p.MoveTo(from);
                    p.LineTo(to);
                    p.Stroke();
                }
            }

            private void DrawSheen(Painter2D p, Rect r)
            {
                float u = Still ? 0.5f : Mathf.Clamp01(Seconds / Mathf.Max(0.0001f, Duration));
                float band = r.width * 0.25f, x = Mathf.Lerp(r.xMin - band, r.xMax, u);
                var c = _shine;
                c.a *= Still ? 1f : Mathf.Sin(u * Mathf.PI);
                p.fillColor = c;
                p.BeginPath();
                p.MoveTo(new Vector2(Mathf.Max(r.xMin, x), r.yMax));
                p.LineTo(new Vector2(Mathf.Min(r.xMax, x + band * 0.5f), r.yMin));
                p.LineTo(new Vector2(Mathf.Min(r.xMax, x + band * 1.5f), r.yMin));
                p.LineTo(new Vector2(Mathf.Min(r.xMax, x + band), r.yMax));
                p.ClosePath();
                p.Fill();
            }

            private void DrawRays(MeshGenerationContext mgc)
            {
                var host = _panel != null ? (VisualElement)_panel : _medal;
                if (host == null) return;
                var box = this.WorldToLocal(host.worldBound);
                if (float.IsNaN(box.width) || box.width <= 0f) return;
                var c = box.center;
                float reach = Mathf.Max(box.width, box.height) * 0.8f, half = 180f / CelebrateRule.Rays * 0.45f;
                var fill = _gold;
                fill.a *= KitTheme.Number(RaysToken);
                for (int i = 0; i < CelebrateRule.Rays; i++)
                {
                    float a = _rays + i * 360f / CelebrateRule.Rays;
                    SoftFill.Wedge(mgc, c, a - half, a + half, RayNear(box, a), reach, fill);
                }
            }

            public static float RayNear(Rect box, float deg)
            {
                var d = SoftFill.Dir(deg);
                float tx = Mathf.Abs(d.x) > 1e-5f ? box.width / 2f / Mathf.Abs(d.x) : float.MaxValue;
                float ty = Mathf.Abs(d.y) > 1e-5f ? box.height / 2f / Mathf.Abs(d.y) : float.MaxValue;
                return Mathf.Min(tx, ty);
            }

            private void DrawPieces(Painter2D p)
            {
                if (_pieces.Count == 0) return;
                var b = Snap ? Bounds(_quad) : contentRect;
                float size = Mathf.Max(Line * KitTheme.Number(RunToken), Mathf.Min(b.width, b.height) * KitTheme.Number(Snap ? SparkToken : SparkGoalToken));
                var centre = Origin(-1);
                bool confetti = Form is CelebrateRule.Burst or CelebrateRule.Confetti || Form == CelebrateRule.Medal && _playful;
                bool stars = _playful && !confetti;
                for (int i = 0; i < _pieces.Count; i++)
                {
                    var (piece, from) = _pieces[i];
                    var at = ConfettiRule.At(piece, Seconds - Delay(from), ConfettiRule.Gravity);
                    if (at.Alpha <= 0f) continue;
                    var o = (from >= 0 ? Origin(from) : Form == CelebrateRule.Rim ? OnEdge((float)i / _pieces.Count) : centre) + new Vector2(at.X, at.Y);
                    var c = confetti || stars ? _colours[piece.ColourIndex % _colours.Length] : _gold;
                    c.a *= at.Alpha;
                    p.fillColor = c;
                    p.BeginPath();
                    if (confetti) Confetto(p, o, size, at.Angle);
                    else if (stars) TsStars.StarPath(p, o, size);
                    else
                    {
                        var soft = c;
                        soft.a *= KitTheme.Number(HaloAlphaToken);
                        p.fillColor = soft;
                        p.Arc(o, size * KitTheme.Number(HaloToken) * 0.5f, 0f, 360f);
                        p.Fill();
                        p.fillColor = c;
                        p.BeginPath();
                        p.Arc(o, size * 0.5f, 0f, 360f);
                    }
                    p.Fill();
                }
            }

            private static void Confetto(Painter2D p, Vector2 o, float size, float angle)
            {
                float a = angle * Mathf.Deg2Rad, cs = Mathf.Cos(a) * size, sn = Mathf.Sin(a) * size;
                p.MoveTo(o + new Vector2(-cs + sn * 0.5f, -sn - cs * 0.5f));
                p.LineTo(o + new Vector2(cs + sn * 0.5f, sn - cs * 0.5f));
                p.LineTo(o + new Vector2(cs - sn * 0.5f, sn + cs * 0.5f));
                p.LineTo(o + new Vector2(-cs - sn * 0.5f, -sn + cs * 0.5f));
                p.ClosePath();
            }

            private void DrawMedal(MeshGenerationContext mgc)
            {
                var r = _medal.contentRect;
                if (r.width <= 0f || r.height <= 0f) return;
                var p = mgc.painter2D;
                var c = r.center;
                float rad = Mathf.Min(r.width, r.height) * 0.5f;
                p.fillColor = _onGold;
                p.BeginPath();
                p.Arc(c, rad, 0f, 360f);
                p.Fill();
                p.fillColor = _gold;
                p.BeginPath();
                p.Arc(c, rad - Line * KitTheme.Number(RunToken), 0f, 360f);
                p.Fill();
                var ring = _onGold;
                ring.a *= KitTheme.Number(HaloAlphaToken);
                p.strokeColor = ring;
                p.lineWidth = Line;
                p.BeginPath();
                p.Arc(c, rad * 0.72f, 0f, 360f);
                p.Stroke();
                p.fillColor = _onGold;
                TsStars.StarPath(p, c, rad * 0.42f);
                p.Fill();
                var shine = _shine;
                shine.a *= KitTheme.Number(HaloAlphaToken);
                p.fillColor = shine;
                p.BeginPath();
                p.Arc(c + new Vector2(-rad * 0.3f, -rad * 0.35f), rad * 0.22f, 0f, 360f);
                p.Fill();
            }
        }
    }
}
