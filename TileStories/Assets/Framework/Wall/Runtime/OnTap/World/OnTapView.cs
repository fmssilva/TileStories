using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Wall
{
    // On tap's view: the float a tap on a place opens, as a wall panel's content (Premium's small panel, Playful's balloon bunch).
    // On tap as the world container's client (OT-31, WP-69, plan WC clients 1-2): a UI document the wall panel sizes, places, turns and
    // ties to its marker; this view only fills it, from App tab pieces (OT-24): TsIconButton (ButtonStates: Guide the CTA, OT-12/C3; the
    // open one Selected, OT-26), the Sub-row (Alone, OT-49) and the Full balloon (AT-23/33).
    //   - Premium (Fan-out, OT-01/35/75/80): one glass piece, the picture to its edge, the words on a ramp in the picture's own tone
    //     (OnTapScrimRule: the least alpha for 4.8:1 on the real pixels), sitting at the foot just above the row; the picture fills the
    //     top. Guide · About · Media · Save, compact (icon over word, OT-69). Media raises the Sub-row under the row (OT-71/77) and the
    //     panel grows on the same side (OT-75, D4).
    //   - Playful (Balloon bunch): the main balloon holds the words (OT-61, no tape); the button balloons stand right of it at the OT-79
    //     slots, the picture balloon left of it; every small line leaves the split knot TieGap down the main line from the knot (OT-74),
    //     curving up to its balloon, behind the main balloon; each wears its tape (OT-62). Media unrolls the parchment Sub-row beside
    //     the bunch, Save stepping aside (OT-76).
    //   - Its line's tones are its look's (Playful: the balloon skin, OT-58); its touch floor MinScale (WP-42); its width shrinks so the
    //     class's most (60 % of the screen) keeps that floor (WP-C6).
    // A press is told (Pressed: the button's action); Media opens and closes in place, Save toggles Saved here. The flows are the host's.
    public sealed class OnTapView : VisualElement
    {
        public const string Block = "ts-ontap";
        // The card's action: About (OT-14: the panel's own tap)
        public const string AboutKey = "card";
        // WP-42: On tap is never drawn under 0.92 of its design size (its buttons stay 44 pt)
        public const float MinScale = 0.92f;
        // Premium: the natural width, the picture strip over the words (OT-75), the gap the words keep over the row
        public const float PanelW = 280f, PictureTop = 118f;
        // Playful: the main balloon's centre in the bunch, its body; the split knot down the line (OT-74), the slots (OT-79, from the main
        // balloon's centre), the picture balloon's spot and a balloon's most turn are TAP_DECL.bunch's (OnTapDecl.Bunch); Save's step aside
        // while the scroll is out, the picture balloon's size
        public const float BodyW = 224f, BodyH = 212f;
        public static readonly Vector2 Centre = new(145f, 168f);
        public static readonly Vector2 SaveAside = new(104, 92);
        public const float PictureD = 82f, BodyCapDeg = 8f, ScrollLeft = 121f, ScrollGap = 26f;
        private static TapBunchDecl B => OnTapDecl.Bunch;
        private static float TieGap => (float)B.KnotPt;
        private static float TieCapDeg => (float)B.TurnDeg;
        private static Vector2 Slot(int i) => new((float)B.Slots[i % B.Slots.Length][0], (float)B.Slots[i % B.Slots.Length][1]);
        private static Vector2 PictureAt => new((float)B.PicSlot[0], (float)B.PicSlot[1]);

        private readonly OnTapPlaceWords _words;
        private readonly List<TsIconButton> _buttons = new();
        private readonly List<string> _actions = new();
        private readonly List<FullBalloonView> _ties = new();
        private readonly VisualElement _stack, _knot;
        private readonly Image _face;
        private FullBalloonView _main, _picBalloon;
        private Texture2D _rampTex;
        private float _width = PanelW, _rampAt = -1, _rampH = -1;
        private bool _saved;
        private WallPanelView _panel;
        private Vector2 _split;

        public OnTapView(OnTapPlaceWords words, IReadOnlyList<TapButton> row, IReadOnlyList<TapButton> kinds, bool balloon)
        {
            _words = words ?? new OnTapPlaceWords();
            Balloon = balloon;
            AddToClassList(Block);
            AddToClassList(Block + (balloon ? "--bunch" : "--panel"));
            pickingMode = PickingMode.Ignore;
            Kinds = new SubRowView { Alone = true, Layout = balloon ? "scroll" : "row", name = "ontap-kinds" };
            foreach (var k in kinds ?? new TapButton[0])
            {
                string action = k.Action;
                Kinds.AddKind(AppWords.Get(k.Word), k.Icon, () => Pressed?.Invoke(action));
            }
            Kinds.Closed += () => OpenMedia(false);
            Content = new UiDocumentContent(this, new Vector2(balloon ? 340f : PanelW, 330f)) { MinScale = MinScale };
            if (balloon)
            {
                _knot = new VisualElement { name = "ontap-split", pickingMode = PickingMode.Ignore };
                _knot.generateVisualContent += PaintKnot;
                BuildBunch(row);
            }
            else
            {
                // - the face takes a finger (OT-14: the panel's tap is About); the words and the ramp lie over it
                _face = new Image { name = "ontap-face", scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Position };
                _stack = new VisualElement { name = "ontap-stack", pickingMode = PickingMode.Ignore };
                BuildPanel(row);
            }
            ButtonStates.Hook(this, () => { _rampAt = -1; schedule.Execute(Lay); });
            RegisterCallback<ClickEvent>(OnBodyClick);
        }

        // OT-14: a tap on the picture or the panel (Premium: anywhere on it; Playful: the main balloon or the picture balloon), never on a
        // button or Media's kinds, is About (the card opens)
        private void OnBodyClick(ClickEvent e)
        {
            if (!_actions.Contains(AboutKey)) return;
            bool body = !Balloon;
            for (var x = e.target as VisualElement; x != null && x != this; x = x.parent)
            {
                if (x is TsIconButton || x == Kinds) return;
                if (x == _main || x == _picBalloon) body = true;
            }
            if (body && e.target != this) Pressed?.Invoke(AboutKey);
        }

        public bool Balloon { get; }
        public UiDocumentContent Content { get; }
        public SubRowView Kinds { get; }
        public IReadOnlyList<TsIconButton> Buttons => _buttons;
        public bool MediaOpen => Kinds.Shown;
        public bool Saved => _saved;
        public float Width => _width;
        // Playful: the main balloon and the button balloons; the split knot (bunch px)
        public FullBalloonView Main => _main;
        public IReadOnlyList<FullBalloonView> Ties => _ties;
        public Vector2 Split => _split;
        // Premium: the scrim's alpha met for 4.8:1 (the last ramp baked)
        public double RampAlpha { get; private set; }
        public bool RampMet { get; private set; }

        // A button pressed: its action (the host runs it; Media and Save are also shown here)
        public event Action<string> Pressed;

        public TsIconButton Button(string action) { int i = _actions.IndexOf(action); return i >= 0 ? _buttons[i] : null; }

        // Put into `panel` (made with Content): its width from the class's most (WP-C6) and its split knot on the panel's line each frame
        public void Attach(WallPanelView panel)
        {
            if (_panel != null) _panel.Laid -= OnLaid;
            _panel = panel;
            if (panel == null) return;
            panel.Laid += OnLaid;
            var cam = Camera.main;
            double maxPt = panel.Class?.Max != null && cam != null ? panel.Class.Max.Value.Px(ScreenFrame.Of(cam).W) : double.MaxValue;
            _width = Balloon ? _width : (float)Math.Min(PanelW, Math.Floor(maxPt / MinScale));
            Lay();
        }

        public void OpenMedia(bool open)
        {
            Kinds.Shown = open;
            var m = Button(OnTapRule.MediaSlotKey);
            if (m != null) m.Open = open;
            if (!Balloon)
            {
                Kinds.Tab.RemoveFromHierarchy();
                if (open && m != null) m.Add(Kinds.Tab);
            }
            Lay();
        }

        public void SetSaved(bool saved)
        {
            _saved = saved;
            var b = Button("save");
            if (b == null) return;
            var icon = b.Q<TsIcon>();
            if (icon != null) icon.Filled = saved;
            string word = AppWords.Get(saved ? "tap_saved" : "tap_save");
            int i = _buttons.IndexOf(b);
            if (!Balloon) b.Label = word;
            else if (i >= 0 && i < _ties.Count) _ties[i].Tape = word;
        }

        private void Press(string action)
        {
            if (action == OnTapRule.MediaSlotKey) OpenMedia(!MediaOpen);
            else if (action == "save") SetSaved(!_saved);
            Pressed?.Invoke(action);
        }

        private static string RoleOf(string action) =>
            action == "guide" ? "guide" : action == "card" ? "story" : action == "save" ? "save" : action == OnTapRule.MediaSlotKey ? "media" : "";

        private TsIconButton MakeButton(TapButton b, string size)
        {
            string action = b.Action;
            var btn = new TsIconButton(b.Icon, "glass", size, () => Press(action)) { Role = RoleOf(action), name = "ontap-" + action };
            btn.Cta = action == "guide";
            _buttons.Add(btn);
            _actions.Add(action);
            return btn;
        }

        // ----- Premium: the small panel -----
        private void BuildPanel(IReadOnlyList<TapButton> row)
        {
            _face.AddToClassList(Block + "__picture");
            Add(_face);
            _stack.AddToClassList(Block + "__stack");
            var room = new VisualElement { pickingMode = PickingMode.Ignore };
            room.style.height = _words.Picture != null ? PictureTop : 0;
            _stack.Add(room);
            var words = new VisualElement { name = "ontap-words", pickingMode = PickingMode.Ignore };
            words.AddToClassList(Block + "__words");
            AddWords(words);
            _stack.Add(words);
            var r = new VisualElement { name = "ontap-row" };
            r.AddToClassList(Block + "__row");
            foreach (var b in row ?? new TapButton[0])
            {
                var btn = MakeButton(b, "m");
                btn.Label = AppWords.Get(b.Word);
                r.Add(btn);
            }
            _stack.Add(r);
            Kinds.AddToClassList(Block + "__kinds");
            _stack.Add(Kinds);
            Add(_stack);
            _stack.RegisterCallback<GeometryChangedEvent>(_ => Lay());
            style.width = _width;
        }

        private void AddWords(VisualElement into)
        {
            if (!string.IsNullOrEmpty(_words.Eyebrow))
            {
                var eb = new VisualElement { pickingMode = PickingMode.Ignore };
                eb.AddToClassList(Block + "__eyebrow");
                // - its category's icon, the marker's own (the Lab's tcpWords: the category's symbol)
                if (_words.EyebrowIcon != null)
                {
                    var icon = new VisualElement { name = "ontap-category", pickingMode = PickingMode.Ignore };
                    icon.AddToClassList(Block + "__category");
                    icon.style.backgroundImage = new StyleBackground(_words.EyebrowIcon);
                    eb.Add(icon);
                }
                eb.Add(new TsText(_words.Eyebrow.ToUpperInvariant(), "eyebrow"));
                into.Add(eb);
            }
            var title = new TsText(_words.Title ?? "", "display") { name = "ontap-title" };
            title.AddToClassList(Block + "__title");
            into.Add(title);
            if (!string.IsNullOrEmpty(_words.Subtitle))
            {
                var sub = new TsText(_words.Subtitle, "body") { name = "ontap-subtitle" };
                sub.AddToClassList(Block + "__subtitle");
                into.Add(sub);
            }
        }

        // ----- Playful: the balloon bunch -----
        private void BuildBunch(IReadOnlyList<TapButton> row)
        {
            int n = 0;
            foreach (var b in row ?? new TapButton[0])
            {
                var btn = MakeButton(b, "m");
                var fb = new FullBalloonView(btn) { Tape = AppWords.Get(b.Word), CapDeg = TieCapDeg, LineWidth = 2.9f, name = "ontap-tie-" + b.Action };
                fb.Path = (from, knot) => Curve(from, knot);
                _ties.Add(fb);
                Add(fb);
                n++;
            }
            if (_words.Picture != null)
            {
                var frame = new VisualElement { name = "ontap-picture", pickingMode = PickingMode.Ignore };
                frame.AddToClassList(Block + "__portrait");
                frame.Add(new Image { image = Round(_words.Picture), scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore });
                var ring = new VisualElement { pickingMode = PickingMode.Ignore };
                ring.AddToClassList(Block + "__ring");
                frame.Add(ring);
                _picBalloon = new FullBalloonView(frame) { CapDeg = TieCapDeg, LineWidth = 2.9f, name = "ontap-picture-balloon" };
                _picBalloon.Path = (from, knot) => Curve(from, knot);
                Add(_picBalloon);
            }
            var body = FullBalloonView.Body();
            body.name = "ontap-body";
            body.AddToClassList(Block + "__body");
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.AddToClassList(Block + "__words");
            AddWords(words);
            body.Add(words);
            _main = new FullBalloonView(body) { CapDeg = BodyCapDeg, LineWidth = 3.9f, name = "ontap-main" };
            Add(_main);
            Add(_knot);
            Kinds.AddToClassList(Block + "__scroll");
            Kinds.style.position = Position.Absolute;
            Add(Kinds);
            _split = Centre + new Vector2(0, BodyH / 2 + TieGap);
            Lay();
        }

        // A small line from the split knot up to its balloon (the boards' O.cubic): out toward it, then rising from under it
        private static IReadOnlyList<Vector2> Curve(Vector2 t, Vector2 k)
        {
            float rise = Mathf.Max(30f, (t.y - k.y) * 0.55f);
            Vector2 p1 = new(t.x + (k.x - t.x) * 0.55f, t.y - 8f), p2 = new(k.x, k.y + rise);
            var pts = new List<Vector2>(25);
            for (int i = 0; i <= 24; i++)
            {
                float u = i / 24f, v = 1 - u;
                pts.Add(v * v * v * t + 3 * v * v * u * p1 + 3 * v * u * u * p2 + u * u * u * k);
            }
            return pts;
        }

        // The panel placed this frame: the split knot on its line, TieGap down from the main balloon's knot (the line in bunch px)
        private void OnLaid(WallPanelView p)
        {
            if (!Balloon || _main == null) return;
            var at = Centre + new Vector2(0, BodyH / 2 + TieGap);
            var seen = p.LineSeen;
            if (seen != null && seen.Count >= 2 && p.DesignSize.x > 0)
            {
                double kx = p.Box.W / p.DesignSize.x, ky = p.Box.H / p.DesignSize.y;
                var pts = seen.Select(q => new Vector2((float)((q.X - p.Box.X) / kx), (float)((q.Y - p.Box.Y) / ky))).ToList();
                at = FullBalloonRule.Along(pts, TieGap);
            }
            if ((at - _split).sqrMagnitude < 0.25f) return;
            _split = at;
            Lay();
        }

        private void Lay()
        {
            if (Balloon) LayBunch(); else LayPanel();
        }

        private void LayPanel()
        {
            style.width = _width;
            float h = _stack.layout.height;
            if (float.IsNaN(h) || h < 1) return;
            Content.Resize(new Vector2(_width, h));
            var words = _stack.Q("ontap-words");
            float y0 = words != null ? words.layout.y : 0;
            if (Math.Abs(y0 - _rampAt) > 0.5f || Math.Abs(h - _rampH) > 0.5f) BakeRamp(y0, h);
        }

        // The face: the picture cover-fitted to the panel, the ramp under the words in the picture's own tone (light: paper under dark
        // words; dark: deep under light words) at the least alpha keeping every ink at 4.8:1 over the pixels under the words
        // (OnTapScrimRule, the Lab's 20 x 10 samples; OT-35), eased in from above them, and the panel's round corners: baked into one
        // texture per size (a world-space document clips no rounded corners)
        private void BakeRamp(float y0, float h)
        {
            if (!ThemeController.TryResolverFor(this, out var theme)) return;
            (_rampAt, _rampH) = (y0, h);
            theme.TryColour("--ts-ink", out var ink);
            theme.TryColour("--ts-ink-2", out var ink2);
            theme.TryColour("--ts-glass-read", out var ground);
            bool dark = ButtonStateRule.Luminance(ink) > 0.5f;
            const float K = 2.5f, R = 16f;
            int W = Mathf.Max(8, Mathf.RoundToInt(_width * K)), H = Mathf.Max(8, Mathf.RoundToInt(h * K));
            Color32[] px;
            var pic = _words.Picture;
            if (pic != null)
            {
                var rt = RenderTexture.GetTemporary(W, H, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
                var prev = RenderTexture.active;
                float pa = (float)pic.width / Mathf.Max(1, pic.height), fa = _width / h;
                var scale = pa > fa ? new Vector2(fa / pa, 1f) : new Vector2(1f, pa / fa);
                Graphics.Blit(pic, rt, scale, (Vector2.one - scale) / 2f);
                RenderTexture.active = rt;
                var read = new Texture2D(W, H, TextureFormat.RGBA32, false);
                read.ReadPixels(new Rect(0, 0, W, H), 0, 0);
                RenderTexture.active = prev;
                RenderTexture.ReleaseTemporary(rt);
                px = read.GetPixels32();
                UnityEngine.Object.Destroy(read);
            }
            else
            {
                px = new Color32[W * H];
                var g = (Color32)new Color(ground.r, ground.g, ground.b, 1f);
                for (int i = 0; i < px.Length; i++) px[i] = g;
            }
            // - the pixels under the words (rows run bottom up)
            var samples = new List<int[]>();
            for (int j = 0; j < 10; j++)
                for (int i = 0; i < 20; i++)
                {
                    float x = (i + 0.5f) / 20f * W, y = (y0 + (j + 0.5f) / 10f * (h - y0)) * K;
                    var c = px[Mathf.Clamp(H - 1 - (int)y, 0, H - 1) * W + Mathf.Clamp((int)x, 0, W - 1)];
                    samples.Add(new[] { (int)c.r, (int)c.g, (int)c.b });
                }
            var tone = OnTapScrimRule.Tone(samples, OnTapScrimRule.KindOf(dark ? "dark" : "light"));
            var scrim = OnTapScrimRule.Alpha(samples, tone, new[] { Rgba(ink), Rgba(ink2) });
            (RampAlpha, RampMet) = (scrim.Alpha, scrim.Met);
            var ramp = OnTapScrimRule.Texture(OnTapScrimRule.Stops(y0, h, RampAlpha), h, 128);
            // - blended in linear light, as the rule measured it (OnTapScrimRule.Over)
            var lin = new float[256];
            for (int i = 0; i < 256; i++) lin[i] = Mathf.GammaToLinearSpace(i / 255f);
            float tr = lin[tone[0]], tg = lin[tone[1]], tb = lin[tone[2]];
            float r = R * K;
            for (int y = 0; y < H; y++)
            {
                float down = (H - 1 - y + 0.5f) / H;
                float al = (float)ramp[Mathf.Clamp((int)(down * ramp.Length), 0, ramp.Length - 1)];
                for (int x = 0; x < W; x++)
                {
                    int i = y * W + x;
                    var q = px[i];
                    var c = new Color(Mathf.LinearToGammaSpace(lin[q.r] + (tr - lin[q.r]) * al), Mathf.LinearToGammaSpace(lin[q.g] + (tg - lin[q.g]) * al),
                        Mathf.LinearToGammaSpace(lin[q.b] + (tb - lin[q.b]) * al));
                    // - the round corners
                    float cx = Mathf.Clamp(x + 0.5f, r, W - r), cy = Mathf.Clamp(y + 0.5f, r, H - r);
                    float d = Mathf.Sqrt((x + 0.5f - cx) * (x + 0.5f - cx) + (y + 0.5f - cy) * (y + 0.5f - cy));
                    c.a = Mathf.Clamp01(r - d + 0.5f);
                    px[i] = c;
                }
            }
            if (_rampTex == null || _rampTex.width != W || _rampTex.height != H)
            {
                if (_rampTex != null) UnityEngine.Object.Destroy(_rampTex);
                _rampTex = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "OnTap face" };
            }
            _rampTex.SetPixels32(px);
            _rampTex.Apply();
            _face.image = _rampTex;
            _face.MarkDirtyRepaint();
        }

        private static double[] Rgba(Color c) => new double[] { Mathf.RoundToInt(c.r * 255), Mathf.RoundToInt(c.g * 255), Mathf.RoundToInt(c.b * 255), c.a };

        // The picture's middle square cut round (a world-space document clips no rounded corners): a small copy, clear outside the circle
        private static Texture2D Round(Texture2D pic)
        {
            const int S = 160;
            var rt = RenderTexture.GetTemporary(S, S, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var prev = RenderTexture.active;
            float a = (float)pic.width / Mathf.Max(1, pic.height);
            var scale = a > 1 ? new Vector2(1f / a, 1f) : new Vector2(1f, a);
            Graphics.Blit(pic, rt, scale, (Vector2.one - scale) / 2f);
            RenderTexture.active = rt;
            var o = new Texture2D(S, S, TextureFormat.RGBA32, false) { name = "OnTap portrait", wrapMode = TextureWrapMode.Clamp };
            o.ReadPixels(new Rect(0, 0, S, S), 0, 0);
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            var px = o.GetPixels32();
            float r = S / 2f;
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float d = Mathf.Sqrt((x + 0.5f - r) * (x + 0.5f - r) + (y + 0.5f - r) * (y + 0.5f - r));
                    var c = px[y * S + x];
                    c.a = (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(r - d));
                    px[y * S + x] = c;
                }
            o.SetPixels32(px);
            o.Apply();
            return o;
        }

        private void LayBunch()
        {
            bool open = MediaOpen;
            var C = Centre;
            for (int i = 0; i < _ties.Count; i++)
            {
                var slot = Slot(i);
                if (open && _actions[i] == "save") slot = SaveAside;
                var at = C + slot;
                var fb = _ties[i];
                // - its foot turns toward where its line comes from: under it, a little toward the knot (the curve's last stretch)
                fb.TurnToward = at + new Vector2((_split.x - at.x) * 0.25f, 90f);
                fb.Tie(at, _split);
            }
            if (_picBalloon != null)
            {
                var at = C + PictureAt;
                _picBalloon.TurnToward = at + new Vector2((_split.x - at.x) * 0.25f, 90f);
                _picBalloon.Tie(at, _split);
            }
            _main.TurnToward = null;
            _main.Tie(C, _split);
            _knot.style.left = _split.x - 4;
            _knot.style.top = _split.y - 4;
            _knot.MarkDirtyRepaint();
            // - the scroll beside the bunch, hanging from Media's height, clear of Save and its tape
            int mi = _actions.IndexOf(OnTapRule.MediaSlotKey);
            float my = C.y + (mi >= 0 ? Slot(mi).y : 34) + 28f + ScrollGap;
            // - shown only while open: a world-space document is centred on everything it draws, an idle scroll beside it would shift it
            Kinds.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;
            Kinds.style.left = C.x + ScrollLeft;
            Kinds.style.top = my;
            float scrollH = open ? Kinds.layout.height : 0;
            if (float.IsNaN(scrollH)) scrollH = 0;
            float w = open ? C.x + ScrollLeft + 122f : C.x + 185f;
            float hh = Mathf.Max(C.y + 160f, open ? my + scrollH + 4f : 0);
            var body = new Rect(C.x - BodyW / 2, C.y - BodyH / 2, BodyW, BodyH);
            Content.Resize(new Vector2(w, hh), body);
        }

        // The split knot: a small bead on the line in its skin
        private void PaintKnot(MeshGenerationContext mgc)
        {
            var p = mgc.painter2D;
            var face = _main != null ? _main.resolvedStyle.color : Color.white;
            ThemeController.TryResolverFor(this, out var theme);
            if (theme == null || !theme.TryColour("--ts-mat-balloon", out face)) face = Color.white;
            Color edge = theme != null && theme.TryColour("--ts-outline", out var e) ? e : Color.black;
            p.BeginPath();
            p.Arc(new Vector2(4, 4), 2.6f, 0, 360);
            p.fillColor = face;
            p.Fill();
            p.strokeColor = edge;
            p.lineWidth = 1.4f;
            p.Stroke();
        }
    }

    // A place's words and picture as On tap shows them (its card's header: eyebrow, title, subtitle, picture; the eyebrow's icon: its
    // category's, as its marker shows it)
    public sealed class OnTapPlaceWords
    {
        public string Eyebrow = "";
        public Sprite EyebrowIcon;
        public string Title = "";
        public string Subtitle = "";
        public Texture2D Picture;

        // The place `poiId`'s header in language `lang` (its expert words first), its picture through the wall's media source
        public static OnTapPlaceWords Of(WallSession session, string poiId, string lang = "en")
        {
            var config = session != null ? session.Config : null;
            var poi = config?.pois?.FirstOrDefault(p => p.id == poiId);
            var head = poi?.card?.blocks?.FirstOrDefault(b => b.kind == "header");
            var o = new OnTapPlaceWords();
            if (session != null)
                foreach (var m in session.SpawnedMarkers)
                    if (m != null && m.PoiId == poiId) { o.EyebrowIcon = m.CategoryIcon; break; }
            if (head == null) return o;
            string Text(string key)
            {
                var f = head.fields.FirstOrDefault(x => x.key == key);
                var cell = f?.text.FirstOrDefault(c => c.key == lang + "|expert") ?? f?.text.FirstOrDefault(c => c.key.StartsWith(lang + "|")) ?? f?.text.FirstOrDefault();
                return cell?.value ?? "";
            }
            (o.Eyebrow, o.Title, o.Subtitle) = (Text("eyebrow"), Text("title"), Text("subtitle"));
            var path = head.fields.FirstOrDefault(x => x.key == "image")?.asset;
            if (!string.IsNullOrEmpty(path))
                o.Picture = new ResourcesMediaSource(config.card_settings != null ? config.card_settings.media_resources_path : "").Load<Texture2D>(path);
            return o;
        }
    }
}
