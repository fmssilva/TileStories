// The status dot on an icon button: ok, look, limited, gone, error, off or chosen.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The status dot on an icon button's disc (the AR button): colour, shape, mark and motion say the state; chosen (a
    // Sub-row kind, md-22): the accent with its check.
    [UxmlElement]
    public partial class TsStatusDot : VisualElement
    {
        public const string Block = "ts-ibtn__dot";
        public const string BeatClass = Block + "--beat";
        public const string BeatToken = "--ts-duration-pulse";
        public static readonly string[] Statuses = { "ok", "look", "limited", "gone", "error", "off", "chosen" };

        private readonly VisualElement _half = new() { name = "half", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _mark = new() { name = "mark", pickingMode = PickingMode.Ignore };
        private IVisualElementScheduledItem _tick;
        private string _status = "";
        private long _beatMs = -1;

        public bool Beating { get; private set; }

        public TsStatusDot()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            _half.AddToClassList(Block + "-half");
            _mark.AddToClassList(Block + "-mark");
            Add(_half);
            Add(_mark);
            Status = "";
            RegisterCallback<CustomStyleResolvedEvent>(_ => Retime());
            RegisterCallback<AttachToPanelEvent>(_ => schedule.Execute(Retime));
            RegisterCallback<DetachFromPanelEvent>(_ => Stop());
        }

        [UxmlAttribute]
        public string Status
        {
            get => _status;
            set
            {
                _status = Array.IndexOf(Statuses, value) >= 0 ? value : "";
                style.display = _status == "" ? DisplayStyle.None : DisplayStyle.Flex;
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
