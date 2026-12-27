// One page on the app's path: every page skeleton composes one (U-KIT-PAGE).
// Open visits its line (the page on top kept first) and grows from its button; a line of its own handed back is restored; a line that
// left its own off the path lets it go back into that button; one its owner reopens later keeps its state. Off the path only the motion; Shut flies its laid pieces back (WorldStage.Return); a shown page off the path still takes ‹ inside first.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public interface IPagePart
    {
        void Save(PageState state);
        void Load(PageState state);
    }

    public sealed class PageState
    {
        public string Owner = "";
        public string Address = "";
        public float Scroll = float.NaN;
        public object Own;
    }

    public sealed class ScrollPart : IPagePart
    {
        private readonly ScrollView _scroll;
        private float _held = float.NaN;
        private int _passes;

        public ScrollPart(ScrollView scroll)
        {
            _scroll = scroll ?? throw new ArgumentNullException(nameof(scroll));
            scroll.contentContainer.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                _passes++;
                Hold();
            });
            scroll.RegisterCallback<PointerDownEvent>(_ => _held = float.NaN, TrickleDown.TrickleDown);
            scroll.RegisterCallback<WheelEvent>(_ => _held = float.NaN, TrickleDown.TrickleDown);
        }

        public void Save(PageState state)
        {
            if (_scroll.panel != null) state.Scroll = _scroll.scrollOffset.y;
        }

        public void Load(PageState state)
        {
            _held = state.Scroll;
            _passes = 0;
            Hold();
        }

        public bool Holding => !float.IsNaN(_held);

        public static float Next(float held, float now, int passes) =>
            float.IsNaN(held) || Mathf.Abs(now - held) < 0.5f || passes >= 4 ? float.NaN : held;

        private void Hold()
        {
            if (float.IsNaN(_held) || _scroll.panel == null) return;
            _scroll.scrollOffset = new Vector2(_scroll.scrollOffset.x, _held);
            _held = Next(_held, _scroll.scrollOffset.y, _passes);
        }
    }

    public sealed class PathPage
    {
        private static readonly List<PathPage> _live = new();
        private static readonly List<PathPage> _attached = new();

        public static bool Replaying { get; private set; }

        private readonly VisualElement _root;
        private readonly List<IPagePart> _parts = new();
        private IScreenRouter _hooked;
        private string _base = "";
        private string _address = "";
        private PageState _pending;
        private EffectHandle _closing;
        private int _closingVersion;
        private int _shown;

        public PathPage(string owner, VisualElement root)
        {
            Owner = owner ?? "";
            _root = root ?? throw new ArgumentNullException(nameof(root));
            root.RegisterCallback<AttachToPanelEvent>(_ => { Hook(); if (!_attached.Contains(this)) _attached.Add(this); });
            root.RegisterCallback<DetachFromPanelEvent>(_ => { Unhook(); _attached.Remove(this); });
            if (root.panel != null) { Hook(); _attached.Add(this); }
        }

        public string Owner { get; }
        public string Address => _address;
        public VisualElement Origin { get; private set; }
        public Func<IScreenRouter> Router { get; set; } = () => ScreenRouter.Current;
        public Func<object> Capture { get; set; }
        public Action<PageState> Restore { get; set; }
        public Action Lost { get; set; }
        public Func<bool> BackInside { get; set; }
        public Func<bool> BackLast { get; set; }
        public Func<bool> ToScreen { get; set; }
        public Action Hide { get; set; }
        public bool Motion { get; set; } = true;

        public bool IsHere
        {
            get
            {
                var router = Live;
                return router != null && Address != "" && router.Here == Address;
            }
        }

        private IScreenRouter Live => Router?.Invoke();

        private bool Shown => _root.panel != null && _root.resolvedStyle.display != DisplayStyle.None && _root.worldBound.width > 0;

        public void Add(IPagePart part)
        {
            if (part != null && !_parts.Contains(part)) _parts.Add(part);
        }

        public void Open(string address, string kind, VisualElement origin = null, string jump = "", bool start = false, string baseAddress = "")
        {
            StopClosing();
            Origin = origin;
            var router = Live;
            if (router != null && !Replaying && !string.IsNullOrEmpty(address))
                foreach (var page in _live.ToArray())
                    if (page.Address == router.Here) page.Keep();
            _address = address ?? "";
            _base = baseAddress ?? "";
            if (Address != "" && !_live.Contains(this)) _live.Add(this);
            Hook();
            var pending = _pending != null && _pending.Address == Address ? _pending : null;
            _pending = null;
            if (!Replaying)
                foreach (var part in _parts) part.Load(pending ?? new PageState { Owner = Owner, Address = Address });
            if (router != null && !Replaying && Address != "") router.Visit(Address, kind, jump, start, Fresh());
            if (Motion) UiEffects.OpenFromOriginWhenLaidOut(_root, origin);
        }

        public void Enter(string address, string kind, VisualElement origin = null, string baseAddress = "")
        {
            _shown++;
            _root.style.display = DisplayStyle.Flex;
            Open(address, kind, origin, "", false, baseAddress);
        }

        public void Leave()
        {
            int shown = _shown;
            void Gone()
            {
                if (_shown == shown) _root.style.display = DisplayStyle.None;
            }
            if (!CloseToOrigin(Gone)) Gone();
        }

        public void Show(string address)
        {
            string was = Address;
            if (was == "" || string.IsNullOrEmpty(address) || address == was) return;
            _address = address;
            foreach (var part in _parts) part.Load(new PageState { Owner = Owner, Address = address });
            var router = Live;
            if (router != null && !Replaying && router.Here == was) router.Keep(was, Fresh(), address);
        }

        public void Keep()
        {
            var router = Live;
            if (router == null || Replaying || Address == "") return;
            router.Keep(Address, Envelope());
        }

        public void Back()
        {
            if (BackInside?.Invoke() == true) return;
            if (IsHere) Live.Back();
            else Close();
        }

        public void Previous()
        {
            var router = Live;
            var rows = router?.List();
            if (rows != null && rows.Count >= 2) router.ReturnTo(rows[1].Address);
        }

        public static bool BackLastHere()
        {
            foreach (var page in _live.ToArray())
                if (page.IsHere && page.BackLast?.Invoke() == true) return true;
            return false;
        }

        public static bool BackLastShown()
        {
            foreach (var page in _attached.ToArray())
                if (page.Shown && page.BackLast?.Invoke() == true) return true;
            return false;
        }

        public static bool BackInsideHere()
        {
            foreach (var page in _live.ToArray())
                if (page.IsHere && page.BackInside?.Invoke() == true) return true;
            foreach (var page in _attached.ToArray())
                if (page.Address == "" && page.Shown && page.BackInside?.Invoke() == true) return true;
            return false;
        }

        public static bool ToScreenHere()
        {
            foreach (var page in _live.ToArray())
                if (page.ToScreen?.Invoke() == true) return true;
            return false;
        }

        public void Close()
        {
            var router = Live;
            bool online = IsHere && _base != "";
            string under = _base;
            Hide?.Invoke();
            Shut();
            if (online) Replay(() => router.ReturnTo(under));
        }

        public void End()
        {
            if (IsHere) Live.ClosePath();
            else Close();
        }

        public void Shut()
        {
            if (_address == "") return;
            if (IsHere) Keep();
            WorldStage.Current?.Return(_address);
            _address = "";
            _base = "";
            _live.Remove(this);
        }

        public bool CloseToOrigin(Action done)
        {
            StopClosing();
            if (_root.panel == null || _root.resolvedStyle.display == DisplayStyle.None || !(_root.worldBound.width > 0)) return false;
            var origin = Origin;
            _closing = UiEffects.CloseToOrigin(_root, origin, origin?.panel != null, done: done);
            _closingVersion = _closing?.Version ?? 0;
            return _closing != null;
        }

        public static void ResetStaticState()
        {
            Replaying = false;
            _live.Clear();
            _attached.Clear();
        }

        private PageState Fresh() => new() { Owner = Owner, Address = Address, Own = Capture?.Invoke() };

        private bool OnPath(IScreenRouter router)
        {
            foreach (var row in router.List())
                if (row.Address == Address) return true;
            return false;
        }

        private PageState Envelope()
        {
            var state = new PageState { Owner = Owner, Address = Address, Own = Capture?.Invoke() };
            foreach (var part in _parts) part.Save(state);
            return state;
        }

        private void StopClosing()
        {
            if (_closing != null && _closing.Playing && _closing.Version == _closingVersion) UiEffects.Driver.Cancel(_closing.Element, _closing.Slot);
            _closing = null;
        }

        private void Hook()
        {
            var router = Live ?? ScreenRouter.Current;
            if (router == _hooked) return;
            Unhook();
            _hooked = router;
            if (_hooked != null) _hooked.PageReturned += OnReturned;
        }

        private void Unhook()
        {
            if (_hooked != null) _hooked.PageReturned -= OnReturned;
            _hooked = null;
        }

        private void OnReturned(string address, object state)
        {
            if (Replaying || Live == null || Live != _hooked) return;
            _pending = null;
            if (Owner != "" && state is PageState own && own.Owner == Owner)
            {
                own.Address = address ?? "";
                Replay(() =>
                {
                    Restore?.Invoke(own);
                    if (Address != own.Address)
                    {
                        if (!_live.Exists(p => p != this && p.Owner == Owner && p.Address == own.Address)) _pending = own;
                        return;
                    }
                    foreach (var part in _parts) part.Load(own);
                });
            }
            else if (Address != "" && !OnPath(_hooked))
                Replay(() =>
                {
                    (Lost ?? Hide)?.Invoke();
                    Shut();
                });
        }

        private static void Replay(Action step)
        {
            bool was = Replaying;
            Replaying = true;
            try { step(); }
            finally { Replaying = was; }
        }
    }
}
