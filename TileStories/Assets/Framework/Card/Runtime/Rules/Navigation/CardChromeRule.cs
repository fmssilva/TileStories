// What chrome the open card shows now, pure; CardChromeView applies it.
// Chrome = the top strip and the bottom area (footer + bottom bar, one area): hidden by the stop, the scroll (Hide While Scrolling)
// and the floor (never less than a heading and lines of content); the kept end when the area comes back (_3.2 section 4.3).
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public static class CardChromeRule
    {
        public const float HideAfterTravel = 24f;

        public const float ShowAfterTravel = 8f;

        public const float MinStackViewport = 72f;

        public const float MinStackViewportUnderFooter = 24f;

        public readonly struct ScrollState
        {
            public readonly float Travel;
            public readonly bool BottomHidden;

            public ScrollState(float travel, bool bottomHidden)
            {
                Travel = travel;
                BottomHidden = bottomHidden;
            }
        }

        public struct Input
        {
            public SheetStopRule.Stop Stop;
            public string ShowAt;
            public bool HasTop;
            public bool HasFooter;
            public bool HasBottomNav;
            public bool ScrollHidesBottom;
            public float SheetHeight;
            public float HeaderHeight;
            public float TopHeight;
            public float FooterHeight;
            public float BottomNavHeight;
            public float ContentHeight;
            public float HeroBottom;
            public float ScrollOffset;
            public bool TopFloats;
            public bool TopAlways;
            public bool TopHidesOnScroll;
            public bool BottomNavAfterHero;
            public bool BottomNavFloats;
        }

        public readonly struct Chrome
        {
            public readonly bool Top;
            public readonly bool Bottom;
            public readonly bool BottomNav;
            public readonly bool Footer;

            public Chrome(bool top, bool bottom, bool bottomNav, bool footer = true)
            {
                Top = top;
                Bottom = bottom;
                BottomNav = bottom && bottomNav;
                Footer = bottom && footer;
            }
        }

        public static ScrollState Next(ScrollState state, float delta, bool atTop, bool atEnd, string hideOnScroll)
        {
            if (!HidesOnScroll(hideOnScroll)) return default;
            float travel = state.Travel;
            if (!float.IsNaN(delta) && delta != 0f)
                travel = travel == 0f || Mathf.Sign(delta) == Mathf.Sign(travel) ? travel + delta : delta;
            bool hidden = state.BottomHidden;
            if (atTop || atEnd) hidden = false;
            else if (travel > HideAfterTravel) hidden = true;
            else if (travel < -ShowAfterTravel) hidden = false;
            return new ScrollState(travel, hidden);
        }

        public static float ReaderDelta(float delta, bool jumping) => jumping ? 0f : delta;

        public static Chrome Decide(Input input)
        {
            bool top = input.HasTop && NavShownAt(input.Stop, input.ShowAt);
            bool nav = input.HasBottomNav && NavShownAt(input.Stop, input.ShowAt);
            float heroSeen = HeroRule.VisiblePart(input.ScrollOffset, input.HeroBottom);
            float room0 = input.SheetHeight - input.HeaderHeight;
            if (input.TopFloats && top)
                top = (input.TopAlways || float.IsNaN(room0) || heroSeen <= room0 - input.TopHeight) && !(input.TopHidesOnScroll && input.ScrollHidesBottom);
            if (input.BottomNavAfterHero && nav && !float.IsNaN(room0)) nav = heroSeen <= room0 - input.BottomNavHeight;
            bool footer = input.HasFooter && heroSeen <= 0f;
            bool bottom = (footer || nav) && IsAboveTheTitle(input.Stop) && !input.ScrollHidesBottom;
            float bottomHeight = BottomHeight(input, footer, nav);
            float room = input.SheetHeight - input.HeaderHeight;
            if (float.IsNaN(room)) return new Chrome(top, bottom, nav, footer);
            if (top && !input.TopFloats && room - input.TopHeight - (bottom ? bottomHeight : 0f) < Need(input.ContentHeight, Mathf.Max(MinStackViewport, heroSeen))) top = false;
            bool takesRoom = footer || nav && !input.BottomNavFloats;
            if (bottom && takesRoom && room - bottomHeight < Need(input.ContentHeight, Mathf.Max(MinStackViewportUnderFooter, heroSeen))) bottom = false;
            return new Chrome(top, bottom, nav, footer);
        }

        public static float Viewport(Input input, Chrome chrome) =>
            input.SheetHeight - input.HeaderHeight - (chrome.Top ? input.TopHeight : 0f) - (chrome.Bottom ? BottomHeight(input, chrome.Footer, chrome.BottomNav) : 0f);

        public static float BottomHeight(Input input, bool withNav) => BottomHeight(input, true, withNav);

        public static float BottomHeight(Input input, bool withFooter, bool withNav) =>
            (withFooter && input.HasFooter ? input.FooterHeight : 0f) + (withNav && !input.BottomNavFloats ? input.BottomNavHeight : 0f);

        public static bool NavShownAt(SheetStopRule.Stop stop, string showAt) =>
            stop == SheetStopRule.Stop.Full || (stop == SheetStopRule.Stop.Half && showAt != CardOptions.ShowNavFullOnly);

        public static bool HidesOnScroll(string hideOnScroll) => hideOnScroll != CardOptions.HideOnScrollNever;

        public static bool AtTop(float offset) => offset <= NavScrollRule.EndTolerance;

        public static bool AtEnd(float offset, float contentHeight, float viewportHeight, float bottomShown = 0f)
        {
            float range = NavScrollRule.Range(contentHeight, viewportHeight + bottomShown);
            return range > 0f && offset >= range - NavScrollRule.EndTolerance;
        }

        public static float KeepTheEnd(float offset, float contentHeight, float viewportBefore, float viewportAfter)
        {
            if (!(viewportAfter < viewportBefore)) return offset;
            float before = NavScrollRule.Range(contentHeight, viewportBefore);
            if (!(before > 0f) || offset < before - NavScrollRule.EndTolerance) return offset;
            return NavScrollRule.Range(contentHeight, viewportAfter);
        }

        private static float Need(float contentHeight, float floor) =>
            float.IsNaN(contentHeight) || contentHeight < 0f ? floor : Mathf.Min(floor, contentHeight);

        private static bool IsAboveTheTitle(SheetStopRule.Stop stop) => stop == SheetStopRule.Stop.Half || stop == SheetStopRule.Stop.Full;
    }
}
