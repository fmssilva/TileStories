// The Voice recorder: veil, tap plate, hold pill and gestures.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsVoiceRecorder : VisualElement
    {
        public const string Block = "ts-vrec";
        public const int WaveBarsMin = TsVoiceWave.Bars;
        private const float WavePitchTargets = 0.2f;
        private const long TickMs = 80;
        private const float CancelTargets = 2f, LockTargets = 1.5f;

        private readonly TsVeil _veil = new() { name = "veil", pickingMode = PickingMode.Ignore };
        private readonly TsHalo _glow = new() { name = "glow" };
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
        private readonly TsIcon _pillIcon = new(TsIcons.Back) { name = "pill-icon" };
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
            _play = Tool(TsIcons.Play, "glass", "play", () => Apply(VoiceRecorderRule.Play(_step)));
            _delete = Tool(TsIcons.Trash, "glass", "delete", () => Apply(VoiceRecorderRule.Delete(_step, Clock())));
            _delete.Tone = "danger";
            _center = Tool(TsIcons.Pause, "glass", "center", () => Apply(_step.Mode == RecorderMode.Recording ? VoiceRecorderRule.Pause(_step, Clock()) : VoiceRecorderRule.Resume(_step, Clock())));
            _send = Tool(TsIcons.Send, "main", "send", () => Apply(VoiceRecorderRule.Send(_step, Clock())));
            _held = Tool(TsIcons.Mic, "glass", "held", null);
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
            TsSurface.Wear(_plate, "stack", "l");
            TsSurface.Wear(_pill, "stack", "l");
            TsSurface.Wear(_lock, "stack", "l");
            _lock.Add(new TsIcon(TsIcons.Lock));
            _lock.Add(TsChevron.Glyph(TsChevron.Up));
            _glow.AddToClassList(Block + "__glow");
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

        public Func<float> Clock { get; set; }
        public IVoiceCapture Capture { get => _capture ??= new PatternVoiceCapture(TsVoiceWave.Level, () => Clock()); set => _capture = value; }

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

        public void Begin(IPointerEvent e)
        {
            if (_step.Mode != RecorderMode.Idle) return;
            _from = e.position;
            _pointer = e.pointerId;
            _levels.Clear();
            Apply(VoiceRecorderRule.Down(_step, Clock()));
            this.CapturePointer(_pointer);
        }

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

        public static float BlurPx => KitTheme.Number("--ts-recorder-blur");
        private static float GlowQuiet => KitTheme.Number("--ts-recorder-glow-quiet");
        private static float GlowLoud => KitTheme.Number("--ts-recorder-glow-loud");
        public static Func<bool> Saving { get; set; } = SavingNow;

        private static bool SavingNow() => LiveStateRule.Saving(UiMotion.MotionNow(), AppDevice.Tier);

        public static void ResetStaticState() => Saving = SavingNow;

        public float GlowLevel { get => _glowLevel; set { _glowLevel = Mathf.Clamp01(value); _glow.Strength = Mathf.Lerp(GlowQuiet, GlowLoud, _glowLevel); } }
        private float _glowLevel;
        public TsHalo Glow => _glow;
        public bool Blurred { get; private set; }

        private void PlaceGlow()
        {
            var a = Avatar.layout;
            if (float.IsNaN(a.width) || a.width <= 0f) return;
            _glow.style.position = Position.Absolute;
            _glow.style.width = a.width;
            _glow.style.height = a.height;
            _glow.style.left = a.x;
            _glow.style.top = a.y;
        }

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
            _play.Icon = m == RecorderMode.Previewing ? TsIcons.Pause : TsIcons.Play;
            _time.PlaceInFront(paused ? _wave : _dot);
            _wave.Levels = TsVoiceWave.Fit(_levels, WaveCount, paused);
            _wave.Played = paused ? _played : 1f;
            _center.Icon = paused ? TsIcons.Mic : TsIcons.Pause;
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
            _pillIcon.Function = cancel ? TsIcons.Trash : TsIcons.Back;
            _pillIcon.Filled = cancel;
            _pillIcon.style.display = m == RecorderMode.HoldLocked ? DisplayStyle.None : DisplayStyle.Flex;
            _pillWords.text = Word(VoiceRecorderRule.PillWord(m));
            _held.Icon = m == RecorderMode.HoldLocked ? TsIcons.Lock : TsIcons.Mic;
            _held.Cta = !cancel;
        }

        public int WaveCount
        {
            get
            {
                float w = _wave.contentRect.width;
                return float.IsNaN(w) || w <= 0f ? WaveBarsMin : Mathf.Max(WaveBarsMin, Mathf.FloorToInt(w / (Target() * WavePitchTargets)));
            }
        }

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

        private static TsStatusDot Dot()
        {
            var dot = new TsStatusDot("record") { name = "dot" };
            dot.AddToClassList(Block + "__dot");
            return dot;
        }

        private static string Word(string key) => string.IsNullOrEmpty(key) ? "" : AppWords.Get(key);
    }
}
