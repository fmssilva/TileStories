// The one driver of moving inside the open card.
// Every nav element jumps through it and follows its scroll-spy; the maths is NavScrollRule's.
// A jump with no sheet transition holds its landing a page beat (TsScroll.PageToken) while the card relayouts.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class NavController
    {
        private readonly BlockStackView _stack;
        private readonly Action _raiseToFull;
        private readonly List<float> _runTops = new();
        private readonly List<int> _runSections = new();
        private readonly List<float> _targetTops = new();
        private BlockBindContext _context;
        private string _currentKey;

        private string _jumpBlock;
        private int _jumpSection = -1;
        private int _jumpTarget = -1;
        private float _jumpSeconds, _jumpHold;
        private int _jumpRun;
        private EffectHandle _glide;

        public CardNavModel Model { get; private set; }

        public bool HasCurrentModel => Model != null && !_rebinding;
        private bool _rebinding;

        public void Rebinding() => _rebinding = true;

        public int Current { get; private set; } = -1;
        public CardNavModel.Section CurrentSection => Model != null && Current >= 0 && Current < Model.Sections.Count ? Model.Sections[Current] : null;
        public event Action<int> CurrentChanged;

        public string CurrentBlock { get; private set; }
        public event Action<string> CurrentBlockChanged;

        public event Action Scrolled;

        public bool InSections
        {
            get
            {
                if (Model == null || Model.Targets.Count == 0) return false;
                var slot = ScrollingSlot(Model.Targets[0]);
                return slot != null && NavScrollRule.Reached(_stack.LandingTop(slot), Scroll.scrollOffset.y,
                    Scroll.contentContainer.layout.height, Scroll.contentViewport.layout.height);
            }
        }

        public bool IsJumping => _jumpBlock != null;

        public event Action Jumped;

        public event Action Bound;

        public string HeadingOf(string blockKey) => _stack.HeadingOfBlock(blockKey);

        public bool TryGetEntry(string blockKey, out BlockStackBuilder.Entry entry) => _stack.TryGetEntryOfBlock(blockKey, out entry);

        public CompactRowRule.Row RowOf(string blockKey) =>
            _stack.RowOfBlock(blockKey, (_context?.At ?? WordAt.Author), _context?.Strings != null ? _context.Strings.Get : null);

        public event Action<string> TargetViewed;
        private readonly HashSet<string> _viewed = new();

        public bool HasViewed(string blockKey) => blockKey != null && _viewed.Contains(blockKey);

        internal CardLayoutView Layout { get; set; }

        public float Duration { get; internal set; }

        private ScrollView Scroll => _stack.Scroll;
        private CardNavigationSettings Settings => _context?.Settings?.navigation;

        public NavController(BlockStackView stack, Action raiseToFull)
        {
            _stack = stack;
            _raiseToFull = raiseToFull;
            Scroll.verticalScroller.valueChanged += _ => { UpdateSpy(); Scrolled?.Invoke(); };
            Scroll.contentContainer.RegisterCallback<GeometryChangedEvent>(_ => UpdateSpy());
            Scroll.contentViewport.RegisterCallback<GeometryChangedEvent>(_ => UpdateSpy());
        }

        public void Bind(CardNavModel model, BlockBindContext context)
        {
            if (!ReferenceEquals(context, _context))
            {
                EndJump();
                _viewed.Clear();
            }
            bool samePoint = context?.Poi?.id == _context?.Poi?.id;
            string kept = samePoint ? _currentKey : null;
            string keptBlockKey = samePoint ? CurrentBlock : null;
            Model = model;
            _context = context;
            _rebinding = false;
            var jumpSlot = IsJumping ? ScrollingSlot(_jumpBlock) : null;
            if (jumpSlot != null)
            {
                int section = SectionOfBlock(_jumpBlock);
                _jumpSection = section >= 0 ? section : SectionAtOffset(Landing(jumpSlot));
                _jumpTarget = TargetFrozenFor(_jumpBlock, jumpSlot);
                SetCurrent(_jumpSection);
                SetCurrentBlock(_jumpTarget);
                Glide();
                Bound?.Invoke();
                return;
            }
            EndJump();
            int keptIndex = IndexOfSection(kept);
            int start = keptIndex >= 0 ? keptIndex : Model.Sections.Count > 0 ? 0 : -1;
            bool follows = NavScrollRule.FollowsScroll(Settings);
            SetCurrent(NavScrollRule.Spy(follows, -1, MeasuredSection(), start));
            int keptBlock = keptBlockKey != null ? IndexOfTarget(keptBlockKey) : -1;
            SetCurrentBlock(NavScrollRule.Spy(follows, -1, MeasuredTarget(), keptBlock >= 0 ? keptBlock : FirstTargetToRead()));
            Bound?.Invoke();
        }

        private int FirstTargetToRead()
        {
            int shown = IndexOfTarget(Layout?.SpyBlock(null));
            return shown >= 0 ? shown : Model.Targets.Count > 0 ? 0 : -1;
        }

        public void Unbind()
        {
            EndJump();
            Model = null;
            _context = null;
            _rebinding = false;
            _viewed.Clear();
            SetCurrent(-1);
            SetCurrentBlock(-1);
        }

        public bool JumpTo(int sectionIndex, string elementKey, bool landsAtOnce = false)
        {
            if (Model == null || sectionIndex < 0 || sectionIndex >= Model.Sections.Count) return false;
            var section = Model.Sections[sectionIndex];
            return Jump(section.Targets[0], sectionIndex, section.Key, elementKey, landsAtOnce);
        }

        public bool JumpToBlock(string blockKey, string elementKey, Func<float, float> secondsFor = null)
        {
            if (Model == null) return false;
            int section = SectionOfBlock(blockKey);
            return Jump(blockKey, section, section >= 0 ? Model.Sections[section].Key : "", elementKey, false, secondsFor);
        }

        private bool Jump(string blockKey, int sectionIndex, string sectionKey, string elementKey, bool landsAtOnce = false,
            Func<float, float> secondsFor = null)
        {
            Layout?.PrepareJump(blockKey, sectionIndex);
            if (ScrollingSlot(blockKey) == null) return false;
            EndJump();
            bool raises = NavScrollRule.RaisesToFull(Settings);
            if (raises) _raiseToFull?.Invoke();
            _jumpHold = Duration > 0f ? Duration : (float)EnterExitPresetRule.Seconds(UiMotion.TokenReader(Scroll)(TsScroll.PageToken));
            _jumpBlock = blockKey;
            _jumpSeconds = landsAtOnce || NavScrollRule.IsInstant(Settings) ? 0f
                : secondsFor != null ? secondsFor(Mathf.Abs(Landing(ScrollingSlot(blockKey)) - Scroll.scrollOffset.y)) : Duration;
            _jumpSection = sectionIndex >= 0 ? sectionIndex : SectionAtOffset(Landing(ScrollingSlot(blockKey)));
            _jumpTarget = TargetFrozenFor(blockKey, ScrollingSlot(blockKey));
            SetCurrent(_jumpSection);
            SetCurrentBlock(_jumpTarget, announceAgain: true);
            Report(blockKey, sectionKey, elementKey);
            Jumped?.Invoke();
            Glide();
            return true;
        }

        private void Glide()
        {
            int run = ++_jumpRun;
            _glide = null;
            _glide = TsScroll.GlideTo(Scroll, JumpLanding, finish: () => { if (run == _jumpRun) EndJump(); }, seconds: _jumpSeconds,
                hold: _jumpHold);
        }

        private float JumpLanding()
        {
            var slot = IsJumping ? ScrollingSlot(_jumpBlock) : null;
            if (slot != null) return Landing(slot);
            int run = _jumpRun;
            Scroll.schedule.Execute(() => { if (run == _jumpRun) EndJump(); });
            return Scroll.scrollOffset.y;
        }

        private void EndJump()
        {
            if (!IsJumping) return;
            _jumpBlock = null;
            _jumpSection = -1;
            _jumpTarget = -1;
            _jumpRun++;
            var glide = _glide;
            _glide = null;
            if (glide != null && UiEffects.Driver.HandleOf(Scroll, EffectSlot.Motion) == glide) UiEffects.Driver.Cancel(Scroll, EffectSlot.Motion);
            UpdateSpy();
        }

        private float Landing(VisualElement slot) =>
            NavScrollRule.TargetOffset(_stack.LandingTop(slot), Scroll.contentContainer.layout.height, Scroll.contentViewport.layout.height);

        private void UpdateSpy()
        {
            if (Model == null) return;
            bool follows = NavScrollRule.FollowsScroll(Settings);
            SetCurrent(NavScrollRule.Spy(follows, _jumpSection, MeasuredSection(), Current));
            SetCurrentBlock(NavScrollRule.Spy(follows, _jumpTarget, MeasuredTarget(), IndexOfTarget(CurrentBlock)));
            if (!IsJumping) RaiseViewed();
        }

        private void RaiseViewed()
        {
            float offset = Scroll.scrollOffset.y;
            float content = Scroll.contentContainer.layout.height;
            float viewport = Scroll.contentViewport.layout.height;
            foreach (string target in Model.Targets)
            {
                if (_viewed.Contains(target)) continue;
                if (ScrollingSlot(target) == null || !_stack.TryGetReadablePart(target, out bool shown, out float top, out float bottom)) continue;
                if (!NavScrollRule.HasViewed(shown, top, bottom, offset, content, viewport)) continue;
                _viewed.Add(target);
                TargetViewed?.Invoke(target);
            }
        }

        private int MeasuredSection()
        {
            int measured = SectionAtOffset(Scroll.scrollOffset.y);
            return Layout != null ? Layout.SpySection(measured) : measured;
        }

        private int MeasuredTarget()
        {
            int measured = TargetAtOffset(Scroll.scrollOffset.y);
            if (Layout == null) return measured;
            return IndexOfTarget(Layout.SpyBlock(measured >= 0 ? Model.Targets[measured] : null));
        }

        private int TargetAtOffset(float offset)
        {
            _targetTops.Clear();
            foreach (string target in Model.Targets)
            {
                var slot = ScrollingSlot(target);
                float top = slot != null ? _stack.LandingTop(slot) : float.NaN;
                _targetTops.Add(float.IsNaN(top) ? float.PositiveInfinity : top);
            }
            return NavScrollRule.CurrentSection(_targetTops, offset, Scroll.contentContainer.layout.height, Scroll.contentViewport.layout.height);
        }

        private int TargetFrozenFor(string blockKey, VisualElement slot)
        {
            int index = IndexOfTarget(blockKey);
            return index >= 0 || slot == null ? index : TargetAtOffset(Landing(slot));
        }

        private int IndexOfTarget(string blockKey)
        {
            if (blockKey == null || Model == null) return -1;
            for (int i = 0; i < Model.Targets.Count; i++)
                if (Model.Targets[i] == blockKey) return i;
            return -1;
        }

        private void SetCurrentBlock(int index, bool announceAgain = false)
        {
            string key = Model != null && index >= 0 && index < Model.Targets.Count ? Model.Targets[index] : null;
            if (key == CurrentBlock && !(announceAgain && key != null)) return;
            CurrentBlock = key;
            CurrentBlockChanged?.Invoke(key);
        }

        private int SectionAtOffset(float offset)
        {
            _runTops.Clear();
            _runSections.Clear();
            foreach (var run in Model.Runs)
            {
                var slot = ScrollingSlot(run.FirstTarget);
                float top = slot != null ? _stack.LandingTop(slot) : float.NaN;
                _runTops.Add(float.IsNaN(top) ? float.PositiveInfinity : top);
                _runSections.Add(run.Section);
            }
            return NavScrollRule.SectionAt(_runTops, _runSections, offset, Scroll.contentContainer.layout.height, Scroll.contentViewport.layout.height);
        }

        private VisualElement ScrollingSlot(string blockKey)
        {
            var slot = _stack.SlotOfBlock(blockKey);
            return slot != null && _stack.IsInScroll(slot) && slot.style.display.value != DisplayStyle.None ? slot : null;
        }

        private int SectionOfBlock(string blockKey)
        {
            for (int i = 0; i < Model.Sections.Count; i++)
                foreach (string target in Model.Sections[i].Targets)
                    if (target == blockKey) return i;
            return -1;
        }

        private int IndexOfSection(string key)
        {
            if (key == null || Model == null) return -1;
            for (int i = 0; i < Model.Sections.Count; i++)
                if (Model.Sections[i].Key == key) return i;
            return -1;
        }

        private void SetCurrent(int index)
        {
            string key = Model != null && index >= 0 && index < Model.Sections.Count ? Model.Sections[index].Key : null;
            if (index == Current && key == _currentKey) return;
            Current = index;
            _currentKey = key;
            CurrentChanged?.Invoke(index);
        }

        private void Report(string blockKey, string sectionKey, string elementKey)
        {
            string wallId = _context?.State?.WallId ?? _context?.Taxonomy?.wall_id ?? "";
            _context?.Events?.Raise(new CardEvent(CardEventKinds.NavJump, wallId, _context.Poi?.id, blockKey, elementKey ?? "", sectionKey));
        }
    }
}
