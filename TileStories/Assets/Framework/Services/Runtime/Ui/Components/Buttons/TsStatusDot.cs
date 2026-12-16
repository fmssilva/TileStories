// The kit's one round mark: a status on a disc's corner, the wall's gold dot, a family's dot, a notice's dot.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The kit's one status dot (U-CL K5; Messages.uss paints it). Kind status (the AR button's, ArStatusRule): colour, shape, mark
    // and motion say the state (ok, look, limited, gone, error, off; chosen, a Sub-row kind md-22: the accent with its check).
    // Kind wall: the wall's gold mark in the light ring (a media tile's corner, md-02/md-28); Size s on the dense grid, xs inline
    // in words without the ring (the dock's count line). Kind family: a story family's dot (Tone = the family: a part's chip).
    // Kind notice: a notice's dot (Tone = info, warn or ok). Corner: on its holder's top trailing corner (a disc, a badge).
    // Kind stop (AT-174; the Sub-row's period and zoom stops, md-22): the hollow stop on a track; On: the chosen, the accent with its
    // soft halo; Moment: the wall's gold ring round it. Kind event (AT-174; TsTimeline's points, md-11): the accent dot; On: the Now
    // point, a larger hollow ring.
    [UxmlElement]
    public partial class TsStatusDot : VisualElement
    {
        public const string Block = "ts-status-dot";
        public const string BeatClass = Block + "--beat";
        public const string BeatToken = "--ts-duration-pulse";
        public static readonly string[] Kinds = { "status", "wall", "family", "notice", "stop", "event", "record" };
        public static readonly string[] Statuses = { "ok", "look", "limited", "gone", "error", "off", "chosen" };
        public static readonly string[] Sizes = { "m", "s", "xs" };
        public static readonly string[] Families = { "stories", "media", "play", "guides", "visit", "community" };
        public static readonly string[] NoticeTones = { "info", "warn", "ok" };

        private readonly VisualElement _half = new() { name = "half", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _mark = new() { name = "mark", pickingMode = PickingMode.Ignore };
        private IVisualElementScheduledItem _tick;
        private string _status = "", _kind = "status", _size = "m", _tone = "";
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
            }
        }

        // The family (kind family) or the notice's status (kind notice): its colour
        [UxmlAttribute]
        public string Tone
        {
            get => _tone;
            set
            {
                string[] tones = _kind == "family" ? Families : _kind == "notice" ? NoticeTones : Array.Empty<string>();
                _tone = Array.IndexOf(tones, value) >= 0 ? value : _kind == "notice" ? "info" : "";
                foreach (var t in Families) RemoveFromClassList(Block + "--tone-" + t);
                foreach (var t in NoticeTones) RemoveFromClassList(Block + "--tone-" + t);
                if (_tone != "") AddToClassList(Block + "--tone-" + _tone);
            }
        }

        // m: its kind's size; s: the wall's dot on a dense grid; xs: the wall's dot inline in words, no ring
        [UxmlAttribute]
        public string Size { get => _size; set { _size = Array.IndexOf(Sizes, value) >= 0 ? value : "m"; TsParts.Modifier(this, Block, Sizes, _size == "m" ? "" : _size); } }

        // Kinds stop and event: the chosen stop, the Now point
        [UxmlAttribute] public bool On { get => ClassListContains(Block + "--on"); set => EnableInClassList(Block + "--on", value); }

        // Kind stop: the wall's gold ring round it (a moment's stop)
        [UxmlAttribute] public bool Moment { get => ClassListContains(Block + "--moment"); set => EnableInClassList(Block + "--moment", value); }

        // On its holder's top trailing corner (an icon button's disc, the AR panel's badge)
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
                _mark.Key = _status == "gone" ? "info" : _status == "error" ? "close" : _status == "chosen" ? "check" : "";
                _mark.style.display = _mark.Key != "" ? DisplayStyle.Flex : DisplayStyle.None;
                _mark.style.rotate = _status == "gone" ? new Rotate(180f) : new Rotate(0f);
                Retime();
            }
        }

        private bool Moves => _status == "ok" || _status == "look" || _status == "gone";

        private void Retime()
        {
            float beat = 0f;
            if (panel == null || !Moves || TsParts.LoopsStill(this) || !ThemeController.TryResolverFor(this, out var theme) || !theme.TryNumber(BeatToken, out beat) || beat <= 0f)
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
