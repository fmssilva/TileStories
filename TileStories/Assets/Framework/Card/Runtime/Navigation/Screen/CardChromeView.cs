// Shows and hides the card's chrome as CardChromeRule decides (_3.2 section 4.3).
// The top row (the head's filter row: hidden keeps its place and height), the bottom area (footer + bottom slot), the footer alone;
// re-decided on a stop, a scroll or a size change; keeps the scroll's memory and the end in view when the area comes back.
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;

namespace TileStories.Card
{
    public sealed class CardChromeView
    {
        public const string TopHiddenClass = "poi-card__nav-top--hidden";
        public const string BottomHiddenClass = "poi-card__bottom--hidden";
        public const string BottomNavHiddenClass = "poi-card__nav-bottom--hidden";
        public const string FooterHiddenClass = "poi-card__footer--hidden";
        public const string InstantClass = "poi-card--chrome-instant";
        public const string TopShownClass = "poi-card--nav-top-shown";

        public bool TopShown { get; private set; }
        public bool BottomShown { get; private set; }
        public bool BottomNavShown { get; private set; }
        public bool FooterShown { get; private set; }
        public CardChromeRule.ScrollState Scroll { get; private set; }

        private readonly PoiCardSheetView _sheet;
        private CardNavigationSettings _nav;
        private float _lastOffset;
        private bool _keepTheEnd;
        private bool _fingerOnStack;
        private float _endToKeepFrom = float.NaN;

        public CardChromeView(PoiCardSheetView sheet)
        {
            _sheet = sheet;
            var stack = sheet.Stack;
            stack.Scroll.verticalScroller.valueChanged += OnScrolled;
            foreach (var part in new[] { stack.HeaderSlot, sheet.Slots.Top, stack.Footer, sheet.Slots.Bottom, stack.Scroll.contentContainer })
                part.RegisterCallback<GeometryChangedEvent>(_ => Apply());
            stack.Scroll.contentViewport.RegisterCallback<GeometryChangedEvent>(OnViewportResized);
            stack.Scroll.RegisterCallback<PointerDownEvent>(_ =>
            {
                _fingerOnStack = true;
                StopGliding();
            }, TrickleDown.TrickleDown);
            _glide = stack.Scroll.schedule.Execute(Glide).Every(16);
            _glide.Pause();
            stack.Scroll.RegisterCallback<PointerUpEvent>(_ => FingerLifted(), TrickleDown.TrickleDown);
            stack.Scroll.RegisterCallback<PointerCancelEvent>(_ => FingerLifted(), TrickleDown.TrickleDown);
        }

        public void Bind(CardNavigationSettings nav, bool reduceMotion)
        {
            _nav = nav;
            Scroll = default;
            StopGliding();
            _keepTheEnd = false;
            _endToKeepFrom = float.NaN;
            _lastOffset = _sheet.Stack.Scroll.scrollOffset.y;
            _sheet.Root.EnableInClassList(InstantClass, reduceMotion);
            Apply();
        }

        public void Unbind()
        {
            _nav = null;
            Scroll = default;
            StopGliding();
            _keepTheEnd = false;
            _endToKeepFrom = float.NaN;
            _lastOffset = 0f;
            Apply();
        }

        public void Apply()
        {
            var stack = _sheet.Stack;
            var header = stack.HeaderSlot;
            var input = new CardChromeRule.Input
            {
                Stop = _sheet.Stop,
                ShowAt = _nav?.show_at,
                HasTop = _sheet.Slots.TopView != null,
                HasFooter = stack.Footer.childCount > 0,
                HasBottomNav = _sheet.Slots.BottomView != null,
                ScrollHidesBottom = Scroll.BottomHidden && !_sheet.GuideOver,
                SheetHeight = _sheet.Stops.HeightOf(_sheet.Stop),
                HeaderHeight = header.layout.yMax + header.resolvedStyle.marginBottom,
                TopHeight = _sheet.Slots.Top.layout.height,
                FooterHeight = stack.Footer.layout.height,
                BottomNavHeight = _sheet.Slots.Bottom.layout.height,
                ContentHeight = stack.Scroll.contentContainer.layout.height - stack.Scroll.contentContainer.resolvedStyle.paddingTop,
                HeroBottom = stack.HeaderView?.HeroBottom() ?? float.NaN,
                ScrollOffset = stack.Scroll.scrollOffset.y,
                TopFloats = true,
                TopAlways = BarOn && NavBarRule.Show(_nav.bar) == CardOptions.NavBarShowAlways,
                TopHidesOnScroll = BarOn && NavBarRule.HideOnScroll(_nav.bar) == CardOptions.NavBarHideDown,
                BottomNavAfterHero = BarOn && NavBarRule.Show(_nav.bar) == CardOptions.NavBarShowAfterHero,
                BottomNavFloats = BarOn && NavBarRule.AtBottom(_nav.bar),
            };
            var chrome = CardChromeRule.Decide(input);
            var scroll = stack.Scroll;
            if (chrome.Bottom && !BottomShown && CardChromeRule.AtEnd(input.ScrollOffset, scroll.contentContainer.layout.height, scroll.contentViewport.layout.height))
                _keepTheEnd = true;
            TopShown = chrome.Top;
            BottomShown = chrome.Bottom;
            BottomNavShown = chrome.BottomNav;
            FooterShown = chrome.Footer;
            _sheet.Slots.Top.EnableInClassList(TopHiddenClass, !chrome.Top);
            _sheet.Slots.TopHidden = !chrome.Top;
            _sheet.Root.EnableInClassList(TopShownClass, chrome.Top);
            _sheet.BottomArea.EnableInClassList(BottomHiddenClass, !chrome.Bottom);
            _sheet.Slots.Bottom.EnableInClassList(BottomNavHiddenClass, chrome.Bottom && !chrome.BottomNav);
            stack.Footer.EnableInClassList(FooterHiddenClass, chrome.Bottom && !chrome.Footer);
            _sheet.PlaceGuide();
        }

        private bool BarOn => NavBarRule.Enabled(_nav);

        private string HideOnScroll() =>
            BarOn ? (NavBarRule.HideOnScroll(_nav.bar) == CardOptions.NavBarHideDown ? CardOptions.HideOnScrollDown : CardOptions.HideOnScrollNever)
                : _nav?.hide_on_scroll;

        private void OnScrolled(float offset)
        {
            float delta = offset - _lastOffset;
            _lastOffset = offset;
            var scroll = _sheet.Stack.Scroll;
            float area = BottomShown ? _sheet.BottomArea.layout.height : 0f;
            Scroll = CardChromeRule.Next(Scroll, CardChromeRule.ReaderDelta(delta, _sheet.Nav.IsJumping), CardChromeRule.AtTop(offset),
                CardChromeRule.AtEnd(offset, scroll.contentContainer.layout.height, scroll.contentViewport.layout.height, area), HideOnScroll());
            Apply();
        }

        private void OnViewportResized(GeometryChangedEvent evt)
        {
            if (!_keepTheEnd) return;
            _keepTheEnd = false;
            if (_fingerOnStack) _endToKeepFrom = evt.oldRect.height;
            else KeepTheEnd(evt.oldRect.height);
        }

        private void FingerLifted()
        {
            _fingerOnStack = false;
            if (float.IsNaN(_endToKeepFrom)) return;
            float from = _endToKeepFrom;
            _endToKeepFrom = float.NaN;
            _sheet.Stack.Scroll.schedule.Execute(() => KeepTheEnd(from));
        }

        private void KeepTheEnd(float viewportBefore)
        {
            var scroll = _sheet.Stack.Scroll;
            float viewport = scroll.contentViewport.layout.height;
            float from = scroll.scrollOffset.y;
            float kept = CardChromeRule.KeepTheEnd(from, scroll.contentContainer.layout.height, viewportBefore, viewport);
            if (Mathf.Approximately(kept, from)) return;
            _glideFrom = from;
            _glideTo = kept;
            _glideStart = Clock();
            _glideDuration = AreaDuration();
            Glide();
            if (!float.IsNaN(_glideTo)) _glide.Resume();
        }

        public System.Func<float> Clock { get; set; } = () => Time.realtimeSinceStartup;
        public bool Gliding => !float.IsNaN(_glideTo);

        private float _glideFrom, _glideTo = float.NaN, _glideStart, _glideDuration;
        private IVisualElementScheduledItem _glide;

        private void Glide()
        {
            if (float.IsNaN(_glideTo)) return;
            var scroll = _sheet.Stack.Scroll;
            float offset = CardChromeRule.GlideOffset(_glideFrom, _glideTo, Clock() - _glideStart, _glideDuration);
            scroll.scrollOffset = new Vector2(scroll.scrollOffset.x, offset);
            if (offset == _glideTo) StopGliding();
        }

        private void StopGliding()
        {
            _glideTo = float.NaN;
            _glide?.Pause();
        }

        private float AreaDuration()
        {
            var durations = _sheet.BottomArea.resolvedStyle.transitionDuration;
            if (durations == null) return 0f;
            foreach (var d in durations) return d.unit == TimeUnit.Millisecond ? d.value / 1000f : d.value;
            return 0f;
        }
    }
}
