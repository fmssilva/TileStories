// The kit's one round mark: a status dot on a corner.
// point: a place on a line in ink; On marks this place, accent ringed.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsStatusDot : VisualElement
    {
        public const string Block = "ts-status-dot";
        public const string BeatClass = Block + "--beat";
        public const string BeatToken = "--ts-duration-pulse";
        public static readonly string[] Kinds = { "status", "wall", "family", "notice", "stop", "event", "record", "disc", "sample", "point" };
        public static readonly string[] Statuses = { "ok", "look", "limited", "gone", "error", "off", "chosen" };
        public static readonly string[] Sizes = { "m", "s" };
        public static readonly string[] Families = { "stories", "media", "play", "guides", "visit", "community" };
        public static readonly string[] NoticeTones = { "info", "warn", "ok" };

        private readonly VisualElement _half = new() { name = "half", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _mark = new() { name = "mark", pickingMode = PickingMode.Ignore };
        private IVisualElementScheduledItem _tick;
        private string _status = "", _kind = "status", _size = "m", _tone = "", _icon = "";
        private long _beatMs = -1;

        public bool Beating { get; private set; }

        public TsStatusDot() : this("status") { }

        public TsStatusDot(string kind, string tone = "")
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            _half.AddToClassList(Block + "__half");
            _mark.AddToClassList(Block + "__mark");
            Add(_half);
            Add(_mark);
            Kind = kind;
            Tone = tone;
            Size = "m";
            RegisterCallback<CustomStyleResolvedEvent>(_ => Retime());
            RegisterCallback<AttachToPanelEvent>(_ => schedule.Execute(Retime));
            RegisterCallback<DetachFromPanelEvent>(_ => Stop());
            UiMotion.Follow(this, Retime);
            ButtonStates.Hook(this, Wear);
        }

        public const string Pick = ButtonStateRule.PickPrefix + "dot", DiscPick = ButtonStateRule.PickPrefix + "status-disc";

        [UxmlAttribute] public bool Cta { get => ClassListContains(Block + "--cta"); set { EnableInClassList(Block + "--cta", value); Wear(); } }

        private void Wear()
        {
            if (_kind == "disc")
            {
                ButtonStates.Wear(this, this, DiscPick, _tone);
                return;
            }
            // a stop wears the dot's pick like an event (the one glass raised; chosen when on), never a face of its own
            if (_kind != "event" && _kind != "stop") return;
            var more = (On ? LineMark.Chosen : LineMark.None) | (Cta ? LineMark.Cta : LineMark.None);
            ButtonStates.Wear(this, this, Pick, null, null, more, "round", On);
        }

        [UxmlAttribute]
        public string Kind
        {
            get => _kind;
            set
            {
                _kind = Array.IndexOf(Kinds, value) >= 0 ? value : "status";
                TsParts.Modifier(this, Block, Kinds, _kind);
                if (_kind == "stop" && this.Q<TsHalo>() == null)
                {
                    Add(new TsHalo { Soft = true });
                    Add(new TsRing());
                }
                Status = _kind == "status" ? _status : "";
                ShowIcon();
                Wear();
            }
        }

        [UxmlAttribute] public string Icon { get => _icon; set { _icon = value ?? ""; ShowIcon(); } }

        private void ShowIcon()
        {
            if (_kind != "disc") return;
            _mark.Key = _icon;
            _mark.style.display = _icon != "" ? DisplayStyle.Flex : DisplayStyle.None;
        }

        [UxmlAttribute]
        public string Tone
        {
            get => _tone;
            set
            {
                string[] tones = _kind == "family" ? Families : _kind is "notice" or "disc" ? NoticeTones : Array.Empty<string>();
                _tone = Array.IndexOf(tones, value) >= 0 ? value : _kind is "notice" or "disc" ? "info" : "";
                foreach (var t in Families) RemoveFromClassList(Block + "--tone-" + t);
                foreach (var t in NoticeTones) RemoveFromClassList(Block + "--tone-" + t);
                if (_tone != "") AddToClassList(Block + "--tone-" + _tone);
                Wear();
            }
        }

        [UxmlAttribute]
        public string Size { get => _size; set { _size = Array.IndexOf(Sizes, value) >= 0 ? value : "m"; TsParts.Modifier(this, Block, Sizes, _size == "m" ? "" : _size); } }

        [UxmlAttribute] public bool On { get => ClassListContains(Block + "--on"); set { EnableInClassList(Block + "--on", value); Wear(); } }

        [UxmlAttribute] public bool Moment { get => ClassListContains(Block + "--moment"); set => EnableInClassList(Block + "--moment", value); }

        [UxmlAttribute] public bool Marked { get => ClassListContains(Block + "--marked"); set => EnableInClassList(Block + "--marked", value); }

        public UnityEngine.Color? Sample { get => _sample; set { _sample = value; TsSurface.RoleFace(this, value); } }
        private UnityEngine.Color? _sample;

        [UxmlAttribute] public bool Corner { get => ClassListContains(Block + "--corner"); set => EnableInClassList(Block + "--corner", value); }

        [UxmlAttribute]
        public string Status
        {
            get => _status;
            set
            {
                _status = _kind == "status" && Array.IndexOf(Statuses, value) >= 0 ? value : "";
                style.display = _kind == "status" && _status == "" ? new StyleEnum<DisplayStyle>(DisplayStyle.None) : new StyleEnum<DisplayStyle>(StyleKeyword.Null);
                TsParts.Modifier(this, Block, Statuses, _status);
                _half.style.display = _status == "look" || _status == "limited" ? DisplayStyle.Flex : DisplayStyle.None;
                _mark.Function = _status == "gone" ? TsIcons.Info : _status == "error" ? TsIcons.Close : _status == "chosen" ? TsIcons.Check : "";
                _mark.style.display = _mark.Function != "" ? DisplayStyle.Flex : DisplayStyle.None;
                _mark.style.rotate = _status == "gone" ? new Rotate(180f) : new Rotate(0f);
                Retime();
            }
        }

        private bool Moves => _status == "ok" || _status == "look" || _status == "gone";

        private void Retime()
        {
            float beat = 0f;
            if (panel == null || !Moves || !UiMotion.Plays(this, MotionRule.AmbientLoop) || !ThemeController.TryResolverFor(this, out var theme) || !theme.TryNumber(BeatToken, out beat) || beat <= 0f)
            {
                Stop();
                return;
            }
            float k = _status == "ok" ? 0.8f : _status == "look" ? 0.6f : 0.3f;
            long ms = (long)(beat * k * 1000f);
            if (Beating && ms == _beatMs) return;
            Stop();
            _beatMs = ms;
            Beating = true;
            _tick = schedule.Execute(() => EnableInClassList(BeatClass, !ClassListContains(BeatClass))).Every(ms);
        }

        private void Stop()
        {
            Beating = false;
            _beatMs = -1;
            _tick?.Pause();
            _tick = null;
            RemoveFromClassList(BeatClass);
        }
    }
}
