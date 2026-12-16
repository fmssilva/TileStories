// The Voice recorder: the veil over its panel, the tap plate, the hold pill, its gestures.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The App tab's Voice recorder (1.2.4; DC-78, DC-84, DC-92, DC-99; dc3 d04, h01-h03): it fills the panel its client puts it in. A
    // touch on the client's mic hands the finger over (Begin): the veil darkens the panel ("Listening..."), the guide's Avatar button
    // listens (the client dresses its face). Tapped: the plate records (dot, time, wave; delete, pause, send); paused it plays the take
    // back (play, wave, time; delete, record more, send). Held: the pill under the finger (slide left to cancel, up to the lock; lifting
    // sends). VoiceRecorderRule decides every step; the capture (IVoiceCapture) only takes sound; the take goes out by Sent. Recording is
    // the CTA gold (the pause, mic and lock lit by TsHalo; the dot and wave in --ts-gold-ink); red only on delete and "Let go to cancel".
    [UxmlElement]
    public partial class TsVoiceRecorder : VisualElement
    {
        public const string Block = "ts-vrec";
        // The wave: one bar per a fifth of a finger target (36 on a phone; as many as fit on a tablet, never fatter), the levels taken a
        // second, and the cancel and lock lines in finger targets
        public const int WaveBarsMin = TsVoiceWave.Bars;
        private const float WavePitchTargets = 0.2f;
        private const long TickMs = 80;
        private const float CancelTargets = 2f, LockTargets = 1.5f;

        private readonly TsVeil _veil = new() { name = "veil", pickingMode = PickingMode.Ignore };
        // DC-155: the gold light breathing behind the guide's button with the voice
        private readonly VisualElement _glow = Part("glow");
        private readonly VisualElement _head = Part("head");
        private readonly TsText _title = new("", "heading") { UnityBox = true, name = "title", Align = "center" };
        private readonly TsText _hint = new("", "label") { UnityBox = true, name = "hint", Align = "center" };
        private readonly VisualElement _plate = Part("plate");
        private readonly VisualElement _plateTop = Part("plate-top");
        private readonly VisualElement _plateFoot = Part("plate-foot");
        private readonly TsStatusDot _dot = Dot();
        private readonly TsText _time = new("", "label") { UnityBox = true, name = "time" };
        private readonly TsVoiceWave _wave = new() { name = "wave" };
        private readonly TsIconButton _play, _delete, _center, _send, _held;
        private readonly VisualElement _pill = Part("pill");
        private readonly TsStatusDot _pillDot = Dot();
        private readonly TsText _pillTime = new("", "label") { UnityBox = true, name = "pill-time" };
        private readonly TsIcon _pillIcon = new("back") { name = "pill-icon" };
        private readonly TsText _pillWords = new("", "label") { UnityBox = true, name = "pill-words" };
        private readonly VisualElement _lock = Part("lock");
        private readonly List<float> _levels = new();
        private readonly IVisualElementScheduledItem _tick;
        private RecorderStep _step = RecorderStep.Idle;
        private Vector2 _from;
        private int _pointer = -1;
        private float _previewFrom, _played;
        private IVoiceCapture _capture;

        public TsVoiceRecorder()
        {
            AddToClassList(Block);
            Clock = () => Time.realtimeSinceStartup;
            Avatar = new TsAvatarButton(AvatarBadgeRule.L) { name = "avatar", pickingMode = PickingMode.Ignore };
            _play = Tool("play", "glass", "play", () => Apply(VoiceRecorderRule.Play(_step)));
            _delete = Tool("trash", "glass", "delete", () => Apply(VoiceRecorderRule.Delete(_step, Clock())));
            _delete.Tone = "danger";
            _center = Tool("pause", "glass", "center", () => Apply(_step.Mode == RecorderMode.Recording ? VoiceRecorderRule.Pause(_step, Clock()) : VoiceRecorderRule.Resume(_step, Clock())));
            _send = Tool("send", "main", "send", () => Apply(VoiceRecorderRule.Send(_step, Clock())));
            _held = Tool("mic", "glass", "held", null);
            _held.pickingMode = PickingMode.Ignore;
            _center.Cta = true;
            _held.Cta = true;
            _title.AddToClassList(Block + "__title");
            _hint.AddToClassList(Block + "__hint");
            _time.AddToClassList(Block + "__time");
            _pillTime.AddToClassList(Block + "__time");
            _wave.AddToClassList(Block + "__wave");
            _pillIcon.AddToClassList(Block + "__pill-icon");
            _pillWords.AddToClassList(Block + "__pill-words");
            _pillDot.AddToClassList(Block + "__dot");
            _plate.Add(TsParts.Frame());
            TsParts.Volume(_plate);
            _pill.Add(TsParts.Frame());
            TsParts.Volume(_pill);
            _lock.Add(TsParts.Frame());
            _lock.Add(new TsIcon("lock"));
            _lock.Add(TsChevron.Glyph(TsChevron.Up));
            _glow.pickingMode = PickingMode.Ignore;
            _glow.generateVisualContent += PaintGlow;
            _head.Add(_glow);
            _head.Add(Avatar);
            Avatar.RegisterCallback<GeometryChangedEvent>(_ => PlaceGlow());
            _head.Add(_title);
            _head.Add(_hint);
            _plateTop.Add(_dot);
            _plateTop.Add(_play);
            _plateTop.Add(_time);
            _plateTop.Add(_wave);
            _plateFoot.Add(_delete);
            _plateFoot.Add(_center);
            _plateFoot.Add(_send);
            _plate.Add(_plateTop);
            _plate.Add(_plateFoot);
            _pill.Add(_pillDot);
            _pill.Add(_pillTime);
            _pill.Add(_pillIcon);
            _pill.Add(_pillWords);
            _veil.AddToClassList(Block + "__veil");
            Add(_veil);
            Add(_head);
            Add(_plate);
            Add(_pill);
            Add(_lock);
            Add(_held);
            RegisterCallback<PointerMoveEvent>(OnMove);
            RegisterCallback<PointerUpEvent>(OnUp);
            RegisterCallback<PointerCaptureOutEvent>(_ => { if (_step.Mode == RecorderMode.Pressed || VoiceRecorderRule.IsHold(_step.Mode)) Apply(VoiceRecorderRule.Up(_step, Clock())); });
            _wave.RegisterCallback<GeometryChangedEvent>(e => { if (!Mathf.Approximately(e.oldRect.width, e.newRect.width)) Show(); });
            _tick = schedule.Execute(Tick).Every(TickMs);
            _tick.Pause();
            Show();
        }

        // The client's clock (seconds) and sound source; the tests set both
        public Func<float> Clock { get; set; }
        public IVoiceCapture Capture { get => _capture ??= new PatternVoiceCapture(TsVoiceWave.Level, () => Clock()); set => _capture = value; }

        // The guide's Avatar button on the veil: the client dresses its face
        public TsAvatarButton Avatar { get; }
        public RecorderMode Mode => _step.Mode;
        public RecorderOutcome Outcome => _step.Outcome;
        public float Elapsed => VoiceRecorderRule.Elapsed(_step, Clock());
        public IReadOnlyList<float> Levels => _levels;
        public float Played => _played;

        public VisualElement Veil => _veil;
        public VisualElement Plate => _plate;
        public VisualElement Pill => _pill;
        public VisualElement Lock => _lock;
        public Label Title => _title;
        public Label Hint => _hint;
        public Label TimeLabel => _time;
        public Label PillWords => _pillWords;
        public TsVoiceWave Wave => _wave;
        public TsIconButton PlayButton => _play;
        public TsIconButton DeleteButton => _delete;
        public TsIconButton CenterButton => _center;
        public TsIconButton SendButton => _send;
        public TsIconButton HeldButton => _held;

        public event Action<VoiceTake> Sent;
        public event Action Cancelled;

        // The finger that touched the client's mic: the take starts now, this recorder follows the finger until it lifts
        public void Begin(IPointerEvent e)
        {
            if (_step.Mode != RecorderMode.Idle) return;
            _from = e.position;
            _pointer = e.pointerId;
            _levels.Clear();
            Apply(VoiceRecorderRule.Down(_step, Clock()));
            this.CapturePointer(_pointer);
        }

        // Stands the recorder in `mode` with `seconds` recorded and the take's `levels` (a gallery print, an Editor demo): no sound, no cue
        public void Pose(RecorderMode mode, float seconds, IReadOnlyList<float> levels, float played = 1f)
        {
            float now = Clock();
            bool running = VoiceRecorderRule.IsRecording(mode);
            _step = new RecorderStep(mode, running ? now - seconds : now, running ? 0f : seconds, now - seconds);
            _levels.Clear();
            if (levels != null) _levels.AddRange(levels);
            _played = Mathf.Clamp01(played);
            Show();
            if (mode != RecorderMode.Idle) _tick.Pause();
        }

        private void OnMove(PointerMoveEvent e)
        {
            if (e.pointerId != _pointer) return;
            Vector2 d = (Vector2)e.position - _from;
            float target = Target();
            Apply(VoiceRecorderRule.Move(_step, d.x, d.y, target * CancelTargets, target * LockTargets));
        }

        private void OnUp(PointerUpEvent e)
        {
            if (e.pointerId != _pointer) return;
            Apply(VoiceRecorderRule.Up(_step, Clock()));
            if (_pointer >= 0 && this.HasPointerCapture(_pointer)) this.ReleasePointer(_pointer);
            _pointer = -1;
        }

        private void Tick()
        {
            float now = Clock();
            if (VoiceRecorderRule.IsRecording(_step.Mode))
            {
                _levels.Add(Capture.Level);
                GlowLevel = Capture.Level;
            }
            if (_step.Mode == RecorderMode.Previewing)
            {
                float length = Mathf.Max(0.01f, _step.Banked);
                _played = Mathf.Clamp01((now - _previewFrom) / length);
                if (_played >= 1f) { Apply(VoiceRecorderRule.Play(_step)); return; }
            }
            Apply(VoiceRecorderRule.Tick(_step, now));
        }

        private void Apply(RecorderStep next)
        {
            var before = _step.Mode;
            _step = next;
            if (next.Cue != "") UiEffects.Feedback(this, next.Cue);
            if (before == RecorderMode.Idle && next.Mode == RecorderMode.Pressed) Capture.Begin();
            if (before == RecorderMode.Recording && next.Mode == RecorderMode.Paused) Capture.Pause();
            if ((before == RecorderMode.Paused || before == RecorderMode.Previewing) && next.Mode == RecorderMode.Recording) Capture.Resume();
            if (next.Mode == RecorderMode.Previewing && before != RecorderMode.Previewing) { _previewFrom = Clock(); _played = 0f; }
            if (next.Mode == RecorderMode.Paused) _played = before == RecorderMode.Previewing && _played < 1f ? _played : 1f;
            if (before != RecorderMode.Idle && next.Mode == RecorderMode.Idle)
            {
                if (_pointer >= 0 && this.HasPointerCapture(_pointer)) this.ReleasePointer(_pointer);
                _pointer = -1;
                bool sent = next.Outcome == RecorderOutcome.Sent;
                var clip = Capture.End(sent);
                if (sent) Sent?.Invoke(new VoiceTake(next.Banked, _levels.ToArray(), clip));
                else Cancelled?.Invoke();
            }
            Show();
        }

        // ---- the living veil (DC-155): the mode's glass over the panel's blurred body, the gold light behind the button ----

        // The panel under the veil blurs this much while it shows (none while saving: the glass alone, DC-154)
        public static float BlurPx => KitTheme.Number("--ts-recorder-blur");
        // The light's size as times the button's, and its strength at silence and at the loudest
        private static float GlowSize => KitTheme.Number("--ts-recorder-glow-size");
        private static float GlowQuiet => KitTheme.Number("--ts-recorder-glow-quiet");
        private static float GlowLoud => KitTheme.Number("--ts-recorder-glow-loud");
        private static float GlowBand => KitTheme.Number("--ts-recorder-glow-band");
        private const int GlowBands = 10;
        public static Func<bool> Saving { get; set; } = SavingNow;

        private static bool SavingNow() => LiveStateRule.Saving(UiMotion.MotionNow(), AppDevice.Tier);

        // Back to a fresh domain (StaticState.ResetAll): the app's own reading of Saving
        public static void ResetStaticState() => Saving = SavingNow;

        // The voice now 0..1 (the take's level while recording): the light behind the button follows it
        public float GlowLevel { get => _glowLevel; set { _glowLevel = Mathf.Clamp01(value); _glow.MarkDirtyRepaint(); } }
        private float _glowLevel;
        public VisualElement Glow => _glow;
        // Whether the panel under the veil is blurred now (the tests read it)
        public bool Blurred { get; private set; }

        private void PlaceGlow()
        {
            var a = Avatar.layout;
            if (float.IsNaN(a.width) || a.width <= 0f) return;
            float size = a.width * GlowSize;
            _glow.style.position = Position.Absolute;
            _glow.style.width = _glow.style.height = size;
            _glow.style.left = a.center.x - size * 0.5f;
            _glow.style.top = a.center.y - size * 0.5f;
        }

        // Soft gold discs, densest at the centre (a radial light: UI Toolkit has no radial gradient)
        private void PaintGlow(MeshGenerationContext mgc)
        {
            var r = _glow.contentRect;
            if (r.width <= 1f || !ThemeController.TryResolverFor(this, out var theme) || !theme.TryColour("--ts-wall-mark", out var gold)) return;
            float strength = Mathf.Lerp(GlowQuiet, GlowLoud, _glowLevel);
            var p = mgc.painter2D;
            for (int i = 0; i < GlowBands; i++)
            {
                float t = 1f - (float)i / GlowBands;
                var c = gold;
                c.a = strength * GlowBand;
                p.fillColor = c;
                p.BeginPath();
                p.Arc(r.center, r.width * 0.5f * t, 0f, 360f);
                p.Fill();
            }
        }

        // Blur the panel's body under the veil (its siblings: this recorder is the panel's last child), or put it back
        private void BlurUnder(bool on)
        {
            on = on && !Saving();
            if (on == Blurred || hierarchy.parent == null) { if (!on) Blurred = false; return; }
            Blurred = on;
            var blur = new FilterFunction(FilterFunctionType.Blur);
            blur.AddParameter(new FilterParameter(BlurPx));
            var list = new StyleList<FilterFunction>(new List<FilterFunction> { blur });
            foreach (var sibling in hierarchy.parent.hierarchy.Children())
                if (sibling != this && !Decor(sibling)) sibling.style.filter = on ? list : new StyleList<FilterFunction>(StyleKeyword.Null);
        }

        // The panel's own edge, light and frame stay crisp (only its words and pieces blur)
        private static bool Decor(VisualElement e) =>
            e is TsRoughFrame || e is TsHalo || e is TsVolume || e.ClassListContains("ts-frame") || e.ClassListContains(TsLight.LightsClass) || e.ClassListContains(TsLight.RimClass)
            || e.ClassListContains(TsLight.StarClass);

        private void Show()
        {
            var m = _step.Mode;
            bool shown = VoiceRecorderRule.Shown(m);
            BlurUnder(shown);
            style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            pickingMode = shown ? PickingMode.Position : PickingMode.Ignore;
            if (shown) _tick.Resume(); else _tick.Pause();
            foreach (RecorderMode each in Enum.GetValues(typeof(RecorderMode))) RemoveFromClassList(Block + "--" + each.ToString().ToLowerInvariant());
            AddToClassList(Block + "--" + m.ToString().ToLowerInvariant());
            string plate = VoiceRecorderRule.Plate(m);
            bool paused = plate == "paused";
            _plate.style.display = plate == "tap" || paused ? DisplayStyle.Flex : DisplayStyle.None;
            _pill.style.display = plate == "hold" ? DisplayStyle.Flex : DisplayStyle.None;
            _held.style.display = plate == "hold" ? DisplayStyle.Flex : DisplayStyle.None;
            _lock.style.display = plate == "hold" && m != RecorderMode.HoldLocked && m != RecorderMode.HoldCancel ? DisplayStyle.Flex : DisplayStyle.None;
            Avatar.State = paused ? AvatarState.Pause : AvatarState.Listen;
            _title.text = Word(VoiceRecorderRule.Title(m));
            _hint.text = Word(VoiceRecorderRule.Hint(m));
            _hint.style.display = _hint.text != "" ? DisplayStyle.Flex : DisplayStyle.None;
            string clock = VoiceRecorderRule.Clock(Elapsed);
            _time.text = clock;
            _pillTime.text = clock;
            _dot.style.display = paused ? DisplayStyle.None : DisplayStyle.Flex;
            _play.style.display = paused ? DisplayStyle.Flex : DisplayStyle.None;
            _play.Icon = m == RecorderMode.Previewing ? "pause" : "play";
            _time.PlaceInFront(paused ? _wave : _dot);
            _wave.Levels = TsVoiceWave.Fit(_levels, WaveCount, paused);
            _wave.Played = paused ? _played : 1f;
            _center.Icon = paused ? "mic" : "pause";
            _center.Glyph.Filled = !paused;
            _play.Glyph.Filled = true;
            _center.tooltip = Word(paused ? "vrec_resume" : "vrec_pause");
            _play.tooltip = Word("vrec_play");
            _delete.tooltip = Word("vrec_delete");
            _send.tooltip = Word("vrec_send");
            bool cancel = m == RecorderMode.HoldCancel;
            _pill.EnableInClassList(Block + "__pill--cancel", cancel);
            _pillDot.style.display = cancel ? DisplayStyle.None : DisplayStyle.Flex;
            _pillTime.style.display = cancel || m == RecorderMode.HoldLocked ? DisplayStyle.None : DisplayStyle.Flex;
            _pillIcon.Key = cancel ? "trash" : "back";
            _pillIcon.Filled = cancel;
            _pillIcon.style.display = m == RecorderMode.HoldLocked ? DisplayStyle.None : DisplayStyle.Flex;
            _pillWords.text = Word(VoiceRecorderRule.PillWord(m));
            _held.Icon = m == RecorderMode.HoldLocked ? "lock" : "mic";
            _held.Cta = !cancel;
        }

        // The bars the wave draws now: as many as its width holds at the pitch
        public int WaveCount
        {
            get
            {
                float w = _wave.contentRect.width;
                return float.IsNaN(w) || w <= 0f ? WaveBarsMin : Mathf.Max(WaveBarsMin, Mathf.FloorToInt(w / (Target() * WavePitchTargets)));
            }
        }

        // A finger target in this recorder's points (the theme's --ts-touch-target)
        private float Target() =>
            ThemeController.TryResolverFor(this, out var theme) && theme.TryPixels("--ts-touch-target", out float px) ? px : AvatarBadgeRule.TargetFloor;

        private TsIconButton Tool(string icon, string kind, string part, Action clicked)
        {
            var b = new TsIconButton(icon, kind, "l", clicked) { name = part };
            b.AddToClassList(Block + "__" + part);
            return b;
        }

        private static VisualElement Part(string part)
        {
            var e = new VisualElement { name = part, pickingMode = PickingMode.Ignore };
            e.AddToClassList(Block + "__" + part);
            return e;
        }

        // The recording's dot: the kit's mark, kind record (U-CL K10, C2-21 c)
        private static TsStatusDot Dot()
        {
            var dot = new TsStatusDot("record") { name = "dot" };
            dot.AddToClassList(Block + "__dot");
            return dot;
        }

        private static string Word(string key) => string.IsNullOrEmpty(key) ? "" : AppWords.Get(key);
    }
}
