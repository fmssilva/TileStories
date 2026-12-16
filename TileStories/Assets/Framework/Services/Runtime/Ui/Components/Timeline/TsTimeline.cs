using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Timeline (MD-06): one element for Media's lanes and the Stories block's dated events.
    // The Timeline (MD-06, 21, 337, 339, 600; App tab 1.2.4 Components): one element, two looks, never the wall's time (its clients read it).
    //   - lanes (Media, md-11): a rail at the left with one ring per lane; a closed lane = one pill row "<label> <name . N>"; the now lane
    //     = the open card (the accent ring, the same title line, its Content: the client's tiles), its ring filled. The dashed now line
    //     and its tag (NowLine) sit at a fixed height of the client's scroll viewport (--ts-timeline-now-at); the lane under it is the now
    //     lane (TimelineNowRule). Use(scroll) hands the one ScrollView: a visitor's scroll raises Scrolled and, when the lane under the
    //     line changes, NowPicked (the anchor keeps that lane where it was while the lanes above close); ScrollToLane glides there
    //     (--timeline-glide-ms, the theme's --ts-timeline-glide-ms; Reduce Motion = a jump) and never raises NowPicked. A tap on a closed lane = a visitor's pick.
    //   - events (the Stories block): a dot on one line per event, its date, title and the client's Body; vertical down the card,
    //     horizontal side by side in Track (a swipe strip, its events' widths the client's); the rail runs to the next dot, none after the last.
    [UxmlElement]
    public partial class TsTimeline : VisualElement
    {
        public const string Block = "ts-timeline";
        public const string Lanes = "lanes", Events = "events";
        public const string Vertical = "vertical", Horizontal = "horizontal";
        public static readonly string[] Looks = { Lanes, Events };
        public static readonly string[] Directions = { Vertical, Horizontal };
        private static readonly CustomStyleProperty<float> GlideToken = new("--timeline-glide-ms");
        private static readonly CustomStyleProperty<float> DashToken = new("--timeline-dash-step");
        private static readonly CustomStyleProperty<float> GapToken = new("--timeline-dash-gap-step");
        private static readonly CustomStyleProperty<float> WidthToken = new("--timeline-dash-width");

        public sealed class Lane
        {
            public VisualElement Box, Ring, Card, Head, Content;
            public TsText Label, Name;
            public bool IsNow;
        }

        public sealed class Event
        {
            public VisualElement Box, Rail, Body;
            public TsStatusDot Dot;
            public TsText Date, Title;
            public bool IsNow;
        }

        private string _look = Lanes;
        private string _direction = Vertical;
        private readonly List<Lane> _lanes = new();
        private readonly List<Event> _events = new();
        private readonly List<Event> _spare = new();
        private ScrollView _scroll;
        private float _glideMs, _dash, _gap, _dashWidth;
        private EffectHandle _glide;
        // The glide's curve (the Lab's ease-out-cubic, EffectCurveRule's)
        private const string GlideEase = "ease-out-cubic";
        private bool _driving;
        private int _anchorLane = -1;
        private float _anchorAt;
        private int _pending = -1;
        private bool _pendingAnimate;
        // The lane the timeline brought under the line (ScrollToLane), held there while the glide's own layout settles (ReachFrames after
        // the last drive: the now line placed by its client, the page or dock laid out again) (U-CL A5 defect 2: the line had landed on its words)
        private int _held = -1;
        // A glide waits this many frames at most for the room under the last lane to be laid out (the scroll would clamp short of the lane
        // and its clamp would read as a visitor's scroll, picking the lane above: U-CL A5 defect 2); then it goes as far as it can
        private const int ReachFrames = 10;
        private int _reachTries, _drivenFrame;

        // A visitor's scroll (the scroll's y) and a visitor's new now lane (its index)
        public event Action<float> Scrolled;
        public event Action<int> NowPicked;

        public TsTimeline() : this(Lanes) { }

        public TsTimeline(string look, string direction = Vertical)
        {
            AddToClassList(Block);
            Rail = new TsDivider(TsDivider.Rail, true) { name = "rail" };
            Rail.AddToClassList(Block + "__rail");
            Lead = new VisualElement { name = "lead", pickingMode = PickingMode.Ignore };
            Lead.AddToClassList(Block + "__lead");
            Track = new ScrollView(ScrollViewMode.Horizontal)
            {
                name = "track",
                horizontalScrollerVisibility = ScrollerVisibility.Hidden,
                verticalScrollerVisibility = ScrollerVisibility.Hidden,
            };
            Track.AddToClassList(Block + "__track");
            Track.contentContainer.AddToClassList(Block + "__track-content");
            NowLine = new VisualElement { name = "now-line", pickingMode = PickingMode.Ignore };
            NowLine.AddToClassList(Block + "__now");
            var dash = new VisualElement { name = "dash", pickingMode = PickingMode.Ignore };
            dash.AddToClassList(Block + "__now-dash");
            dash.generateVisualContent += PaintDash;
            dash.RegisterCallback<CustomStyleResolvedEvent>(e =>
            {
                _dash = e.customStyle.TryGetValue(DashToken, out float d) ? d : 0f;
                _gap = e.customStyle.TryGetValue(GapToken, out float g) ? g : 0f;
                _dashWidth = e.customStyle.TryGetValue(WidthToken, out float w) ? w : 0f;
                dash.MarkDirtyRepaint();
            });
            NowLine.Add(dash);
            NowTag = new TsBadge("", "strong") { name = "now-tag", Tight = true };
            NowTag.AddToClassList(Block + "__now-tag");
            NowLine.Add(NowTag);
            Look = look;
            Direction = direction;
            RegisterCallback<CustomStyleResolvedEvent>(e => _glideMs = e.customStyle.TryGetValue(GlideToken, out float ms) ? ms : 0f);
            RegisterCallback<GeometryChangedEvent>(_ => Settle());
            NowLine.RegisterCallback<GeometryChangedEvent>(_ => Settle());
        }

        [UxmlAttribute]
        public string Look
        {
            get => _look;
            set
            {
                _look = Array.IndexOf(Looks, value) >= 0 ? value : Lanes;
                TsParts.Modifier(this, Block, Looks, _look);
                Place();
            }
        }

        [UxmlAttribute]
        public string Direction
        {
            get => _direction;
            set
            {
                _direction = Array.IndexOf(Directions, value) >= 0 ? value : Vertical;
                TsParts.Modifier(this, Block, Directions, _direction);
                foreach (var e in _events) ShowRail(e);
                Place();
            }
        }

        // The client's Reduce Motion (ORed with the root's motion: TsParts.MotionOf, C2-13)
        public bool ReduceMotion { get; set; }
        public VisualElement Rail { get; }
        // The room above the first lane a ScrollToLane needs when the lane sits under the line at the scroll's top
        public VisualElement Lead { get; }
        // The events' swipe strip (the horizontal look)
        public ScrollView Track { get; }
        // The dashed now line and its tag: the client lays it over its scroll viewport
        public VisualElement NowLine { get; }
        public TsBadge NowTag { get; }
        public IReadOnlyList<Lane> LaneList => _lanes;
        public IReadOnlyList<Event> EventList => _events;
        public int Now { get; private set; } = -1;

        private void Place()
        {
            bool lanes = _look == Lanes;
            if (lanes) { Insert(0, Lead); Insert(0, Rail); } else { Rail.RemoveFromHierarchy(); Lead.RemoveFromHierarchy(); }
            if (!lanes && _direction == Horizontal) Add(Track); else Track.RemoveFromHierarchy();
            var host = EventHost;
            foreach (var e in _events) host.Add(e.Box);
        }

        private VisualElement EventHost => _direction == Horizontal ? Track.contentContainer : this;

        // ---- lanes ----

        public Lane AddLane(string label, string name)
        {
            var lane = new Lane
            {
                Box = new VisualElement { name = "lane" }, Ring = new VisualElement { pickingMode = PickingMode.Ignore },
                Card = new VisualElement(), Head = new VisualElement { pickingMode = PickingMode.Ignore }, Content = new VisualElement(),
                Label = new TsText(label, "label") { pickingMode = PickingMode.Ignore }, Name = new TsText(name, "caption") { pickingMode = PickingMode.Ignore, Ellipsis = true },
            };
            lane.Box.AddToClassList(Block + "__lane");
            var marker = new VisualElement { pickingMode = PickingMode.Ignore };
            marker.AddToClassList(Block + "__lane-marker");
            lane.Ring.AddToClassList(Block + "__ring");
            marker.Add(lane.Ring);
            lane.Card.AddToClassList(Block + "__card");
            TsSurface.Wear(lane.Card, "card", "s");
            lane.Head.AddToClassList(Block + "__head");
            lane.Label.AddToClassList(Block + "__label");
            lane.Name.AddToClassList(Block + "__name");
            lane.Content.AddToClassList(Block + "__content");
            lane.Head.Add(lane.Label);
            lane.Head.Add(lane.Name);
            lane.Card.Add(lane.Head);
            lane.Card.Add(lane.Content);
            lane.Box.Add(marker);
            lane.Box.Add(lane.Card);
            int index = _lanes.Count;
            lane.Box.EnableInClassList(Block + "__lane--first", index == 0);
            lane.Card.RegisterCallback<ClickEvent>(_ => { if (!_lanes[index].IsNow) Pick(index); });
            _lanes.Add(lane);
            Add(lane.Box);
            SetNow(Now);
            return lane;
        }

        public void ClearLanes()
        {
            StopGlide();
            foreach (var lane in _lanes) lane.Box.RemoveFromHierarchy();
            _lanes.Clear();
            Now = -1;
            _pending = -1;
            _held = -1;
            _anchorLane = -1;
            Lead.style.height = StyleKeyword.Null;
        }

        // Open lane `index` (only the now lane opens, TimelineNowRule.Collapsed); -1 = none
        public void SetNow(int index)
        {
            Now = index >= 0 && index < _lanes.Count ? index : -1;
            for (int i = 0; i < _lanes.Count; i++)
            {
                bool now = !TimelineNowRule.Collapsed(i, Now);
                _lanes[i].IsNow = now;
                _lanes[i].Box.EnableInClassList(Block + "__lane--now", now);
                _lanes[i].Content.style.display = now ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        // The scroll the lanes live in (the client's one ScrollView); null lets it go
        public void Use(ScrollView scroll)
        {
            if (_scroll != null) _scroll.verticalScroller.valueChanged -= OnScroll;
            _scroll = scroll;
            if (_scroll != null) _scroll.verticalScroller.valueChanged += OnScroll;
        }

        // The lane under the now line at the scroll's y (TimelineNowRule over the lanes' boxes in the scroll's content)
        public int LaneUnderLine()
        {
            if (_scroll == null || _lanes.Count == 0 || float.IsNaN(NowLine.worldBound.height)) return -1;
            var tops = new List<float>();
            var heights = new List<float>();
            foreach (var lane in _lanes)
            {
                tops.Add(TopOf(lane));
                heights.Add(lane.Box.worldBound.height);
            }
            return TimelineNowRule.NowLane(tops, heights, _scroll.scrollOffset.y, LineY());
        }

        // Bring lane `index` under the now line: a glide, or a jump with Reduce Motion (or animate false); no NowPicked
        public void ScrollToLane(int index, bool animate)
        {
            if (index < 0 || index >= _lanes.Count) return;
            StopGlide();
            SetNow(index);
            if (_scroll == null) return;
            schedule.Execute(() => Glide(index, animate));
        }

        private void Glide(int index, bool animate)
        {
            if (_scroll == null || index >= _lanes.Count) return;
            if (!LaidOut(_lanes[index]))
            {
                (_pending, _pendingAnimate) = (index, animate);
                return;
            }
            _pending = -1;
            _held = index;
            float target = TopOf(_lanes[index]) + _lanes[index].Box.resolvedStyle.paddingTop * 0.5f - LineY();
            if (target < 0f)
            {
                Lead.style.height = Lead.resolvedStyle.height - target;
                target = 0f;
            }
            if (target > _scroll.verticalScroller.highValue + 0.5f && _reachTries++ < ReachFrames)
            {
                schedule.Execute(() => Glide(index, animate));
                return;
            }
            _reachTries = 0;
            float from = _scroll.scrollOffset.y;
            if (!animate || ReduceMotion || TsParts.MotionOf(this).Reduce || _glideMs <= 0f || Mathf.Abs(target - from) < 0.5f)
            {
                Drive(target);
                return;
            }
            // - the effects' driver plays it (U-CL K10, C2-12: one player, one clock): a rest pose, the scroll written each tick
            StopGlide();
            _glide = UiEffects.Driver.Play(_scroll, EffectSlot.Motion, _glideMs / 1000.0, 0, _ => EffectPose.Rest,
                extra: t => Drive(Mathf.Lerp(from, target, (float)EffectCurveRule.Ease(GlideEase, t))), finish: () => { _glide = null; Settle(); });
        }

        public bool Gliding => _glide != null;

        private void StopGlide()
        {
            if (_glide != null) UiEffects.Driver.Cancel(_scroll, EffectSlot.Motion);
            _glide = null;
        }

        private void Drive(float y)
        {
            if (_scroll == null) return;
            _driving = true;
            _scroll.scrollOffset = new Vector2(_scroll.scrollOffset.x, y);
            _driving = false;
            _drivenFrame = Time.frameCount;
        }

        private void OnScroll(float y)
        {
            if (_driving) return;
            // - a jump to the scroll's end just after a glide is the page's layout clamping it (its room laid out again), not a visitor:
            //   the held lane goes back under the line (U-CL A5 defect 2)
            var bar = _scroll.verticalScroller;
            if (_held >= 0 && Time.frameCount - _drivenFrame <= ReachFrames && (y <= bar.lowValue + 0.5f || y >= bar.highValue - 0.5f))
            {
                int held = _held;
                schedule.Execute(() => { if (_held == held) Glide(held, false); });
                return;
            }
            StopGlide();
            _held = -1;
            Scrolled?.Invoke(y);
            int lane = LaneUnderLine();
            if (lane < 0 || lane == Now) return;
            Pick(lane);
        }

        // A visitor's new now lane: it opens where it is (the anchor holds it while the lanes above close), then NowPicked
        private void Pick(int lane)
        {
            if (_scroll != null)
            {
                _anchorLane = lane;
                _anchorAt = TopOf(_lanes[lane]) - _scroll.scrollOffset.y;
            }
            SetNow(lane);
            NowPicked?.Invoke(lane);
        }

        // After the lanes' sizes change: the anchored lane back where it was, the room under the last lane so it can reach the line
        private void Settle()
        {
            if (_scroll == null || _look != Lanes || _lanes.Count == 0 || !LaidOut(_lanes[0])) return;
            float tail = Mathf.Max(0f, _scroll.contentViewport.layout.height - LineY());
            if (Mathf.Abs(resolvedStyle.paddingBottom - tail) > 0.5f) style.paddingBottom = tail;
            Rail.style.top = Lead.layout.height;
            Rail.style.bottom = tail;
            if (_pending >= 0 && _pending < _lanes.Count)
            {
                Glide(_pending, _pendingAnimate);
                return;
            }
            // - the held lane, only while the glide's own layout settles (a later layout, e.g. the filters opening, keeps the page still)
            if (_held >= 0 && _held < _lanes.Count && _anchorLane < 0)
            {
                if (Time.frameCount - _drivenFrame <= ReachFrames)
                {
                    if (_glide == null) Glide(_held, false);
                    return;
                }
                if (_glide == null) _held = -1;
            }
            if (_anchorLane < 0 || _anchorLane >= _lanes.Count) return;
            int lane = _anchorLane;
            _anchorLane = -1;
            Drive(TopOf(_lanes[lane]) - _anchorAt);
        }

        private bool LaidOut(Lane lane) => NowLine.panel != null && !float.IsNaN(NowLine.worldBound.height) && NowLine.worldBound.height > 0f
            && lane.Box.layout.height > 0f && _scroll.contentViewport.layout.height > 0f && lane.Box.resolvedStyle.display == DisplayStyle.Flex
            && resolvedStyle.display == DisplayStyle.Flex;

        private float TopOf(Lane lane) => lane.Box.worldBound.y - _scroll.contentContainer.worldBound.y;

        private float LineY() => NowLine.panel == null ? 0f : NowLine.worldBound.center.y - _scroll.contentViewport.worldBound.y;

        private void PaintDash(MeshGenerationContext mgc)
        {
            var el = mgc.visualElement;
            var r = el.contentRect;
            float dash = _dash, gap = _gap;
            if (r.width <= 0f || r.height <= 0f || dash <= 0f) return;
            var p = mgc.painter2D;
            p.strokeColor = el.resolvedStyle.color;
            p.lineWidth = _dashWidth;
            p.lineCap = LineCap.Butt;
            float y = r.y + r.height * 0.5f;
            for (float x = r.x; x < r.xMax; x += dash + gap)
            {
                p.BeginPath();
                p.MoveTo(new Vector2(x, y));
                p.LineTo(new Vector2(Mathf.Min(x + dash, r.xMax), y));
                p.Stroke();
            }
        }

        // ---- events ----

        public Event AddEvent(string date, string title, bool isNow)
        {
            Event e;
            if (_spare.Count > 0)
            {
                e = _spare[_spare.Count - 1];
                _spare.RemoveAt(_spare.Count - 1);
            }
            else e = NewEvent();
            e.IsNow = isNow;
            e.Box.EnableInClassList(Block + "__event--now", isNow);
            e.Dot.On = isNow;
            e.Date.Role = isNow ? "heading" : "caption";
            e.Date.text = date ?? "";
            e.Title.text = title ?? "";
            e.Title.style.display = e.Title.text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            if (_events.Count > 0) _events[_events.Count - 1].Rail.style.visibility = Visibility.Visible;
            e.Rail.style.visibility = Visibility.Hidden;
            ShowRail(e);
            _events.Add(e);
            EventHost.Add(e.Box);
            return e;
        }

        public void ClearEvents()
        {
            foreach (var e in _events)
            {
                e.Box.style.width = StyleKeyword.Null;
                e.Box.RemoveFromHierarchy();
                _spare.Add(e);
            }
            _events.Clear();
            Track.scrollOffset = Vector2.zero;
        }

        // An event's rail runs down to the next dot, or across on the horizontal track
        private void ShowRail(Event e) { if (e.Rail is TsDivider rail) rail.Down = _direction != Horizontal; }

        private static Event NewEvent()
        {
            var e = new Event
            {
                Box = new VisualElement(), Dot = new TsStatusDot("event"), Rail = new TsDivider(TsDivider.Rail, true), Body = new VisualElement(), Date = new TsText("", "caption") { UnityBox = true, Weight = "bold" },
                Title = new TsText("", "label") { UnityBox = true },
            };
            e.Box.AddToClassList(Block + "__event");
            var marker = new VisualElement();
            marker.AddToClassList(Block + "__event-marker");
            e.Dot.AddToClassList(Block + "__dot");
            e.Rail.AddToClassList(Block + "__event-rail");
            marker.Add(e.Dot);
            marker.Add(e.Rail);
            e.Body.AddToClassList(Block + "__event-body");
            e.Date.AddToClassList(Block + "__date");
            e.Title.AddToClassList(Block + "__title");
            e.Body.Add(e.Date);
            e.Body.Add(e.Title);
            e.Box.Add(marker);
            e.Box.Add(e.Body);
            return e;
        }
    }
}
