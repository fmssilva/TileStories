// The place float: what a place opens on the wall (On tap).
// Level 4 (U-CL-WALL). Panel: the picture face with its readable ramp, eyebrow + marked title + subtitle, labelled keys, a Sub-row; Bunch: the Full
// balloon body with the words, key balloons on ties with tapes, the portrait balloon, the knot, the Scroll Sub-row. The client brings words, keys, kinds, ramp, layout.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class PlaceFloatWords
    {
        public string Eyebrow = "";
        public Sprite EyebrowIcon;
        public string Title = "";
        public string Subtitle = "";
        public Texture2D Picture;
    }

    public sealed class PlaceFloatKey
    {
        public string Action = "", Icon = "", Word = "", Role = "";
        public bool Cta;
    }

    public sealed class PlaceFloatBunch
    {
        public Vector2[] Slots = { Vector2.zero };
        public Vector2 PictureSlot;
        public float KnotGap, TurnCapDeg;
    }

    public sealed class PlaceFloatRampAsk
    {
        public IReadOnlyList<int[]> Samples;
        public bool Dark;
        public IReadOnlyList<double[]> Inks;
        public double WordsTop, Height;
    }

    public sealed class PlaceFloatRamp
    {
        public int[] Tone = { 0, 0, 0 };
        public double Alpha;
        public bool Met;
        public double[] Alphas = new double[0];
    }

    public sealed class TsPlaceFloat : VisualElement
    {
        public const string Block = "ts-place-float";
        public const string HeldGlowName = "place-float-held", PictureEdgeClass = "ts-surface-edge--picture";
        public const string WordsName = "place-float-words", RowName = "place-float-row", KindsName = "place-float-kinds";
        public const string InkToken = "--ts-ink", Ink2Token = "--ts-ink-2", GroundToken = "--ts-surf-glass-panel", MainLineToken = "--ts-balloon-string";
        public const string KnotFaceToken = "--ts-mat-balloon", KnotEdgeToken = "--ts-line-ink", UnrollDuration = "--ts-duration-pop";
        public const string RadiusToken = "--ts-radius-l", BodyWToken = "--ts-ontap-balloon-w";
        private const string T = "--ts-cmp-place-float-";
        private const string EyebrowJoin = " \u00b7 ", SubJoin = ", ";
        private const int RampSize = 128, SampleCols = 20, SampleRows = 10;
        private const float BakeK = 2.5f, UnrollFrom = 0.06f;

        public static float PictureTop => KitTheme.Number(T + "picture-top");
        public static float FaceRadius => KitTheme.Number(RadiusToken);
        public static float BodyW => KitTheme.Number(BodyWToken);
        public static float BodyH => KitTheme.Number(T + "body-h");
        public static float BodyCapDeg => KitTheme.Number(T + "body-cap");
        public static float LinePx => KitTheme.Number(MainLineToken);
        public static Vector2 Centre => new(KitTheme.Number(T + "centre-x"), KitTheme.Number(T + "centre-y"));
        public static float TieFoot => KitTheme.Number(T + "tie-foot");
        public static float ScrollOverMedia => KitTheme.Number(T + "scroll-over");

        private readonly PlaceFloatWords _words;
        private readonly PlaceFloatBunch _layout;
        private readonly List<TsIconButton> _keys = new();
        private readonly List<string> _actions = new();
        private readonly List<FullBalloonView> _ties = new();
        private readonly VisualElement _stack, _knot, _row;
        private readonly Image _face;
        private TsText _eyebrow, _sub;
        private int _eyebrowParts, _subParts;
        private FullBalloonView _main, _picBalloon;
        private Texture2D _rampTex, _portraitTex;
        private Image _portrait;
        private float _width, _rampAt = -1, _rampH = -1;
        private Vector2 _split;
        private string _kindsKey;

        public TsPlaceFloat(PlaceFloatWords words, IReadOnlyList<PlaceFloatKey> keys, IReadOnlyList<PlaceFloatKey> kinds, bool bunch, PlaceFloatBunch layout = null)
        {
            _words = words ?? new PlaceFloatWords();
            _layout = layout ?? new PlaceFloatBunch();
            Bunch = bunch;
            _width = PanelW();
            AddToClassList(Block);
            AddToClassList(Block + (bunch ? "--bunch" : "--panel"));
            pickingMode = PickingMode.Ignore;
            Kinds = new SubRowView { Layout = bunch ? "scroll" : "row", name = KindsName };
            foreach (var k in kinds ?? new PlaceFloatKey[0])
            {
                string action = k.Action;
                Kinds.AddKind(k.Word, k.Icon, () => Pressed?.Invoke(action));
            }
            Kinds.Closed += () => { OpenKinds(false); KindsClosed?.Invoke(); };
            DesignSize = new Vector2(bunch ? KitTheme.Number(T + "bunch-w") : _width, KitTheme.Number(T + "height"));
            if (bunch)
            {
                _knot = new VisualElement { name = "place-float-knot", pickingMode = PickingMode.Ignore };
                _knot.AddToClassList(Block + "__knot");
                _knot.generateVisualContent += PaintKnot;
                BuildBunch(keys);
            }
            else
            {
                _face = new Image { name = "place-float-face", scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Position };
                _stack = new VisualElement { name = "place-float-stack", pickingMode = PickingMode.Ignore };
                _row = new VisualElement { name = RowName, pickingMode = PickingMode.Ignore };
                BuildPanel(keys);
                TsTap.Hook(_face, () => BodyTapped?.Invoke());
            }
            ButtonStates.Hook(this, () => { _rampAt = -1; schedule.Execute(Lay); });
            RegisterCallback<AttachToPanelEvent>(_ =>
            {
                if (_portrait != null && _portraitTex == null) _portrait.image = _portraitTex = Round(_words.Picture);
                _rampAt = -1;
                schedule.Execute(Lay);
            });
            RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                if (_portrait != null) _portrait.image = null;
                if (_face != null) _face.image = null;
                Free(_portraitTex);
                Free(_rampTex);
                (_portraitTex, _rampTex, _rampAt) = (null, null, -1);
            });
        }

        public bool Bunch { get; }
        public SubRowView Kinds { get; }
        public IReadOnlyList<TsIconButton> Keys => _keys;
        public FullBalloonView Main => _main;
        public IReadOnlyList<FullBalloonView> Ties => _ties;
        public Vector2 Split => _split;
        public float Width => _width;
        public bool KindsOpen => Kinds.Shown;
        public Vector2 DesignSize { get; private set; }
        public Rect? Body { get; private set; }
        public double RampAlpha { get; private set; }
        public bool RampMet { get; private set; }
        public string HeldShape => Bunch ? TsHalo.Balloon : TsHalo.Box;
        public float HeldRadius => Px(RadiusToken);
        public Func<PlaceFloatRampAsk, PlaceFloatRamp> Ramp { get; set; }
        public TsText EyebrowText => _eyebrow;

        public event Action<string> Pressed;
        public event Action BodyTapped, KindsClosed;
        public event Action<Vector2, Rect?> Resized;

        public TsIconButton Key(string action) { int i = _actions.IndexOf(action); return i >= 0 ? _keys[i] : null; }

        private float Px(string token) => ThemeController.TryResolverFor(this, out var theme) && theme.TryPixels(token, out float v) ? v : KitTheme.Number(token);

        public float PanelW() => ThemeController.TryResolverFor(this, out var theme) && theme.TryPixels(ScreenFormats.OnTapPanel, out float w) ? w : KitTheme.Number(ScreenFormats.OnTapPanel);

        public float MainLineWidth() => ThemeController.TryResolverFor(this, out var theme) && theme.TryPixels(MainLineToken, out float w) ? w : KitTheme.Number(MainLineToken);

        public void FitWidth(float atMost)
        {
            if (Bunch) return;
            _width = Mathf.Min(PanelW(), atMost);
            Lay();
        }

        public void TouchFloor(float floor)
        {
            foreach (var b in _keys) if (Math.Abs(b.HitFloor - floor) > 0.25f) b.HitFloor = floor;
            foreach (var k in Kinds.Kinds.Append(Kinds.Chevron.Button)) if (k != null && Math.Abs(k.HitFloor - floor) > 0.25f) k.HitFloor = floor;
        }

        public bool SplitAlong(IReadOnlyList<Vector2> linePoints)
        {
            if (!Bunch || _main == null) return false;
            var at = linePoints != null && linePoints.Count >= 2 ? FullBalloonRule.Along(linePoints, _layout.KnotGap) : Centre + new Vector2(0, BodyH / 2 + _layout.KnotGap);
            if ((at - _split).sqrMagnitude < 0.25f) return false;
            _split = at;
            Lay();
            return true;
        }

        public void Part(float pictureDx, float keysDx)
        {
            var pic = Bunch ? (VisualElement)_picBalloon : _face;
            if (pic != null) pic.style.translate = Across(pictureDx);
            if (Bunch) foreach (var t in _ties) t.style.translate = Across(keysDx);
            else _row.style.translate = Across(keysDx);
        }

        public void LightHeld(bool held)
        {
            if (!Bunch) return;
            var faces = new List<(VisualElement face, string shape)> { (_main.Face, TsHalo.Balloon) };
            foreach (var t in _ties) faces.Add((t.Face, TsHalo.Balloon));
            if (_picBalloon != null) faces.Add((_picBalloon.Face, TsHalo.Disc));
            foreach (var (face, shape) in faces)
            {
                var glow = face.Q<TsHalo>(HeldGlowName);
                if (!held) { glow?.RemoveFromHierarchy(); continue; }
                if (glow == null) face.Insert(0, glow = new TsHalo { name = HeldGlowName });
                glow.Shape = shape;
            }
        }

        public void OpenKinds(bool open, string fromKey = null)
        {
            bool was = Kinds.Shown;
            Kinds.Shown = open;
            if (Bunch && open && !was && UiMotion.Plays(Kinds, MotionRule.Transition))
            {
                Kinds.style.transitionDuration = new List<TimeValue> { new(0f) };
                Kinds.style.scale = Rolled(UnrollFrom);
                Kinds.schedule.Execute(() =>
                {
                    Kinds.style.transitionProperty = new List<StylePropertyName> { new("scale") };
                    Kinds.style.transitionDuration = new List<TimeValue> { new((float)EnterExitPresetRule.Seconds(UiMotion.TokenReader(Kinds)(UnrollDuration))) };
                    Kinds.style.scale = Rolled(1f);
                }).ExecuteLater(UiMotion.FrameMs);
            }
            if (fromKey != null) _kindsKey = fromKey;
            var from = _kindsKey != null ? Key(_kindsKey) : null;
            if (from != null) from.Strong = open;
            if (!Bunch)
            {
                Kinds.Tab.RemoveFromHierarchy();
                if (open && from != null) from.Add(Kinds.Tab);
                if (open && !was) UiEffects.Enter(Kinds, EffectRoles.EnterPanel, pivot: new Vector2(0.5f, 0f));
            }
            Lay();
        }

        public void ShowKey(string action, string word, bool filled, string role)
        {
            var b = Key(action);
            if (b == null) return;
            var icon = b.Q<TsIcon>();
            if (icon != null) icon.Filled = filled;
            b.Role = role;
            int i = _keys.IndexOf(b);
            if (!Bunch) b.Label = word;
            else if (i >= 0 && i < _ties.Count) _ties[i].Tape = word;
        }

        private TsIconButton MakeKey(PlaceFloatKey k)
        {
            string action = k.Action;
            var btn = new TsIconButton(k.Icon, clicked: () => Pressed?.Invoke(action)) { Role = k.Role, name = "place-float-" + action, Cta = k.Cta };
            _keys.Add(btn);
            _actions.Add(action);
            return btn;
        }

        private void BuildPanel(IReadOnlyList<PlaceFloatKey> keys)
        {
            _face.AddToClassList(Block + "__plate");
            _face.AddToClassList(PictureEdgeClass);
            _face.Add(new TsVolume { name = "volume" });
            Add(_face);
            _stack.AddToClassList(Block + "__stack");
            var room = new VisualElement { pickingMode = PickingMode.Ignore };
            room.style.height = _words.Picture != null ? PictureTop : 0;
            _stack.Add(room);
            var words = new VisualElement { name = WordsName, pickingMode = PickingMode.Ignore };
            words.AddToClassList(Block + "__words");
            AddWords(words);
            words.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
            _stack.Add(words);
            _row.AddToClassList(Block + "__row");
            foreach (var k in keys ?? new PlaceFloatKey[0])
            {
                var btn = MakeKey(k);
                btn.Label = k.Word;
                btn.Named = true;
                _row.Add(btn);
            }
            _stack.Add(_row);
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
                if (_words.EyebrowIcon != null)
                {
                    var icon = new TsIcon { name = "place-float-category", Sprite = _words.EyebrowIcon };
                    icon.AddToClassList(Block + "__category");
                    icon.AddToClassList(TsText.QuietClass);
                    eb.Add(icon);
                }
                _eyebrowParts = EyebrowParts().Length;
                _eyebrow = new TsText(Eyebrow(_eyebrowParts), "eyebrow") { name = "place-float-eyebrow" };
                _eyebrow.RegisterCallback<GeometryChangedEvent>(_ => FitEyebrow());
                eb.Add(_eyebrow);
                if (Bunch) eb.style.maxWidth = KitTheme.Number(T + "eyebrow-share") * BodyW;
                into.Add(eb);
            }
            var mark = new TsMark(_words.Title ?? "", "display") { name = "place-float-mark", pickingMode = PickingMode.Ignore };
            mark.AddToClassList(Block + "__mark");
            mark.Text.name = "place-float-title";
            mark.Text.AddToClassList(Block + "__title");
            into.Add(mark);
            if (!string.IsNullOrEmpty(_words.Subtitle))
            {
                _subParts = SubParts().Length;
                _sub = new TsText(Subtitle(_subParts), "body") { name = "place-float-subtitle", Quiet = true };
                _sub.AddToClassList(Block + "__subtitle");
                into.Add(_sub);
            }
        }

        private string[] EyebrowParts() => (_words.Eyebrow ?? "").ToUpperInvariant().Split(new[] { EyebrowJoin.Trim() }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).Where(s => s != "").ToArray();

        private string[] SubParts() => (_words.Subtitle ?? "").Split(new[] { SubJoin.Trim() }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).Where(s => s != "").ToArray();

        private string Subtitle(int parts) => string.Join(SubJoin, SubParts().Take(Math.Max(1, parts)));

        private string Eyebrow(int parts) => string.Join(EyebrowJoin, EyebrowParts().Take(Math.Max(1, parts)));

        public int EyebrowLines()
        {
            if (_eyebrow == null) return 0;
            float w = _eyebrow.layout.width, size = _eyebrow.resolvedStyle.fontSize;
            if (float.IsNaN(w) || w < 1f || size <= 0f) return 0;
            float one = _eyebrow.MeasureTextSize("A", w, MeasureMode.AtMost, 0, MeasureMode.Undefined).y;
            float all = _eyebrow.MeasureTextSize(_eyebrow.text, w, MeasureMode.AtMost, 0, MeasureMode.Undefined).y;
            return one > 0f ? Mathf.RoundToInt(all / one) : 0;
        }

        private void FitEyebrow()
        {
            int most = Mathf.Max(1, Mathf.RoundToInt(KitTheme.Number(T + "eyebrow-lines")));
            if (_eyebrowParts <= 1 || EyebrowLines() <= most) return;
            _eyebrowParts--;
            _eyebrow.text = Eyebrow(_eyebrowParts);
        }

        private void BuildBunch(IReadOnlyList<PlaceFloatKey> keys)
        {
            foreach (var k in keys ?? new PlaceFloatKey[0])
            {
                var btn = MakeKey(k);
                btn.HaloShape = TsHalo.Balloon;
                var fb = new FullBalloonView(btn) { Tape = k.Word, CapDeg = _layout.TurnCapDeg, LineWidth = LinePx, name = "place-float-tie-" + k.Action };
                fb.Path = (from, knot) => PlaceFloatRule.TieS(from, fb.Centre, Foot(fb));
                _ties.Add(fb);
                Add(fb);
            }
            if (_words.Picture != null)
            {
                var frame = new VisualElement { name = "place-float-portrait", pickingMode = PickingMode.Position };
                frame.AddToClassList(Block + "__portrait");
                frame.Add(_portrait = new Image { scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore });
                frame.Add(TsParts.Frame());
                _picBalloon = new FullBalloonView(frame) { CapDeg = _layout.TurnCapDeg, LineWidth = LinePx, name = "place-float-portrait-balloon" };
                var pic = _picBalloon;
                _picBalloon.Path = (from, knot) => PlaceFloatRule.TieS(from, pic.Centre, Foot(pic));
                Add(_picBalloon);
                TsTap.Hook(frame, () => BodyTapped?.Invoke());
            }
            var body = FullBalloonView.Body();
            body.name = "place-float-body";
            body.AddToClassList(Block + "__body");
            body.style.width = BodyW;
            body.style.height = BodyH;
            var words = new VisualElement { name = WordsName, pickingMode = PickingMode.Ignore };
            words.AddToClassList(Block + "__words");
            AddWords(words);
            body.Add(words);
            words.RegisterCallback<GeometryChangedEvent>(_ => FitBody(words, body));
            _main = new FullBalloonView(body) { CapDeg = BodyCapDeg, LineWidth = LinePx, name = "place-float-main" };
            Add(_main);
            TsTap.Hook(body, () => BodyTapped?.Invoke());
            Add(_knot);
            var tapes = new VisualElement { name = "place-float-tapes", pickingMode = PickingMode.Ignore };
            tapes.AddToClassList(FullBalloonView.Block);
            foreach (var t in _ties) tapes.Add(t.TapePart);
            Add(tapes);
            Kinds.AddToClassList(Block + "__scroll");
            Add(Kinds);
            _split = Centre + new Vector2(0, BodyH / 2 + _layout.KnotGap);
            Lay();
        }

        public bool SubtitleShown => _sub != null && _sub.resolvedStyle.display != DisplayStyle.None;

        private void FitBody(VisualElement words, VisualElement body)
        {
            if (_sub == null || _sub.style.display == DisplayStyle.None) return;
            float room = body.layout.height, need = words.layout.height;
            if (float.IsNaN(room) || float.IsNaN(need) || room < 1f || need <= room + 0.5f) return;
            if (_subParts > 1) _sub.text = Subtitle(--_subParts);
            else _sub.style.display = DisplayStyle.None;
        }

        private static void Free(Texture2D tex)
        {
            if (tex == null) return;
            if (Application.isPlaying) UnityEngine.Object.Destroy(tex);
            else UnityEngine.Object.DestroyImmediate(tex);
        }

        private float Foot(FullBalloonView fb)
        {
            float h = fb.Face.layout.height;
            return float.IsNaN(h) || h < 1f ? TieFoot : h / 2f;
        }

        private Vector2 Slot(int i) => _layout.Slots.Length > 0 ? _layout.Slots[i % _layout.Slots.Length] : Vector2.zero;

        private void Lay()
        {
            if (Bunch) LayBunch(); else LayPanel();
        }

        private void Resize(Vector2 size, Rect? body)
        {
            DesignSize = size;
            Body = body;
            Resized?.Invoke(size, body);
        }

        private void LayPanel()
        {
            style.width = _width;
            float h = _stack.layout.height;
            if (float.IsNaN(h) || h < 1) return;
            Resize(new Vector2(_width, h), null);
            var words = _stack.Q(WordsName);
            float y0 = words != null ? words.layout.y : 0;
            if (Math.Abs(y0 - _rampAt) > 0.5f || Math.Abs(h - _rampH) > 0.5f) BakeFace(y0, h);
        }

        private void BakeFace(float y0, float h)
        {
            if (!ThemeController.TryResolverFor(this, out var theme)) return;
            (_rampAt, _rampH) = (y0, h);
            theme.TryColour(InkToken, out var ink);
            theme.TryColour(Ink2Token, out var ink2);
            // no picture: the plate is the one glass (its volume, seen at its token), the ramp reads the glass tint under the words
            bool glass = _words.Picture == null;
            if (!SurfaceRule.TryGlass(theme, SurfaceRule.GlassTint, out var ground)) theme.TryColour(GroundToken, out ground);
            int W = Mathf.Max(8, Mathf.RoundToInt(_width * BakeK)), H = Mathf.Max(8, Mathf.RoundToInt(h * BakeK));
            var px = _words.Picture != null ? Cover(_words.Picture, W, H, _width / h) : Fill(W, H, ground);
            var samples = new List<int[]>();
            for (int j = 0; j < SampleRows; j++)
                for (int i = 0; i < SampleCols; i++)
                {
                    float x = (i + 0.5f) / SampleCols * W, y = (y0 + (j + 0.5f) / SampleRows * (h - y0)) * BakeK;
                    var c = px[Mathf.Clamp(H - 1 - (int)y, 0, H - 1) * W + Mathf.Clamp((int)x, 0, W - 1)];
                    samples.Add(new[] { (int)c.r, (int)c.g, (int)c.b });
                }
            bool lightWords = ink.grayscale > 0.5f; // the look's own ink tells the ramp its mode (light words = a dark look), no branch on the look
            var ramp = Ramp?.Invoke(new PlaceFloatRampAsk { Samples = samples, Dark = lightWords, Inks = new[] { PlaceFloatRule.Rgba(ink), PlaceFloatRule.Rgba(ink2) }, WordsTop = y0, Height = h })
                ?? new PlaceFloatRamp();
            (RampAlpha, RampMet) = (ramp.Alpha, ramp.Met);
            Shade(px, W, H, ramp.Tone, ramp.Alphas, (theme.TryPixels(RadiusToken, out float radius) ? radius : FaceRadius) * BakeK);
            if (_rampTex == null || _rampTex.width != W || _rampTex.height != H)
            {
                Free(_rampTex);
                _rampTex = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "Place float face" };
            }
            _rampTex.SetPixels32(px);
            _rampTex.Apply();
            TsSurface.Glass(_face, glass);
            _face.image = glass ? null : _rampTex;
            _face.MarkDirtyRepaint();
        }

        private void LayBunch()
        {
            bool open = KindsOpen;
            var C = Centre;
            for (int i = 0; i < _ties.Count; i++)
            {
                var at = C + Slot(i);
                var fb = _ties[i];
                fb.TurnToward = PlaceFloatRule.TieS(_split, at, Foot(fb)).Last();
                fb.Tie(at, _split);
            }
            if (_picBalloon != null)
            {
                var at = C + _layout.PictureSlot;
                _picBalloon.TurnToward = PlaceFloatRule.TieS(_split, at, Foot(_picBalloon)).Last();
                _picBalloon.Tie(at, _split);
            }
            _main.CapDeg = open ? _layout.TurnCapDeg : BodyCapDeg;
            _main.TurnToward = open ? _split : (Vector2?)null;
            _main.LineOn = false;
            _main.Tie(C, null);
            float r = KitTheme.Number(T + "knot") + KitTheme.Number(T + "knot-edge");
            _knot.style.left = _split.x - r;
            _knot.style.top = _split.y - r;
            float d = r + r;
            _knot.style.width = d;
            _knot.style.height = d;
            _knot.MarkDirtyRepaint();
            int media = Math.Max(0, _kindsKey != null ? _actions.IndexOf(_kindsKey) : 0);
            float scrollLeft = KitTheme.Number(T + "scroll-left"), my = C.y + Slot(media).y - ScrollOverMedia;
            Kinds.style.transformOrigin = new TransformOrigin(Length.Percent(50), 0);
            Kinds.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;
            Kinds.style.left = C.x + scrollLeft;
            Kinds.style.top = my;
            float scrollH = open ? Kinds.layout.height : 0;
            if (float.IsNaN(scrollH)) scrollH = 0;
            float edge = KitTheme.Number(T + "row-side");
            float w = open ? C.x + scrollLeft + KitTheme.Number(T + "scroll-w") + edge : C.x + KitTheme.Number(T + "closed-w");
            float hh = Mathf.Max(C.y + KitTheme.Number(T + "closed-h"), open ? my + scrollH + edge : 0);
            Resize(new Vector2(w, hh), new Rect(C.x - BodyW / 2, C.y - BodyH / 2, BodyW, BodyH));
        }

        private static Translate Across(float dx) => new(dx, 0);

        private static Scale Rolled(float y) => new(new Vector3(1f, y, 1f));

        private static Color32[] Cover(Texture2D pic, int w, int h, float frameAspect)
        {
            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var prev = RenderTexture.active;
            var scale = PlaceFloatRule.CoverScale((float)pic.width / Mathf.Max(1, pic.height), frameAspect);
            Graphics.Blit(pic, rt, scale, (Vector2.one - scale) / 2f);
            RenderTexture.active = rt;
            var read = new Texture2D(w, h, TextureFormat.RGBA32, false);
            read.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            var px = read.GetPixels32();
            UnityEngine.Object.Destroy(read);
            return px;
        }

        private static Color32[] Fill(int w, int h, Color ground)
        {
            var px = new Color32[w * h];
            var g = (Color32)ThemeColour.Opaque(ground);
            for (int i = 0; i < px.Length; i++) px[i] = g;
            return px;
        }

        private static void Shade(Color32[] px, int w, int h, int[] tone, double[] ramp, float radius)
        {
            var lin = new float[256];
            for (int i = 0; i < 256; i++) lin[i] = Mathf.GammaToLinearSpace(i / 255f);
            float tr = lin[tone[0]], tg = lin[tone[1]], tb = lin[tone[2]];
            for (int y = 0; y < h; y++)
            {
                float down = (h - 1 - y + 0.5f) / h;
                float al = ramp.Length > 0 ? (float)ramp[Mathf.Clamp((int)(down * ramp.Length), 0, ramp.Length - 1)] : 0f;
                for (int x = 0; x < w; x++)
                {
                    int i = y * w + x;
                    var q = px[i];
                    var c = ThemeColour.Rgb(Mathf.LinearToGammaSpace(lin[q.r] + (tr - lin[q.r]) * al), Mathf.LinearToGammaSpace(lin[q.g] + (tg - lin[q.g]) * al),
                        Mathf.LinearToGammaSpace(lin[q.b] + (tb - lin[q.b]) * al));
                    c.a = PlaceFloatRule.CornerAlpha(x + 0.5f, y + 0.5f, w, h, radius);
                    px[i] = c;
                }
            }
        }

        private static Texture2D Round(Texture2D pic)
        {
            int s = Mathf.RoundToInt(KitTheme.Number(T + "portrait") * 2f);
            var rt = RenderTexture.GetTemporary(s, s, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var prev = RenderTexture.active;
            var scale = PlaceFloatRule.CoverScale((float)pic.width / Mathf.Max(1, pic.height), 1f);
            Graphics.Blit(pic, rt, scale, (Vector2.one - scale) / 2f);
            RenderTexture.active = rt;
            var o = new Texture2D(s, s, TextureFormat.RGBA32, false) { name = "Place float portrait", wrapMode = TextureWrapMode.Clamp };
            o.ReadPixels(new Rect(0, 0, s, s), 0, 0);
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            var px = o.GetPixels32();
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    var c = px[y * s + x];
                    c.a = (byte)Mathf.RoundToInt(255f * PlaceFloatRule.CornerAlpha(x + 0.5f, y + 0.5f, s, s, s / 2f));
                    px[y * s + x] = c;
                }
            o.SetPixels32(px);
            o.Apply();
            return o;
        }

        private void PaintKnot(MeshGenerationContext mgc)
        {
            if (!ThemeController.TryResolverFor(this, out var theme) || !theme.TryColour(KnotFaceToken, out var face) || !theme.TryColour(KnotEdgeToken, out var edge)) return;
            float dot = KitTheme.Number(T + "knot"), rim = KitTheme.Number(T + "knot-edge"), r = dot + rim;
            var p = mgc.painter2D;
            p.BeginPath();
            p.Arc(new Vector2(r, r), dot, 0, 360);
            p.fillColor = face;
            p.Fill();
            p.strokeColor = edge;
            p.lineWidth = rim;
            p.Stroke();
        }
    }
}
