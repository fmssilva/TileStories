using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The router's state (the Lab's ui.view, ui.stop, ui.history, ui.overlays; screen/router.js is their only writer): the screen, the card
    // sheet's stop (closed, peek, half, full: one value for the app, kept while another screen shows), the screens to go back to (oldest
    // first) and the overlays open (bottom first). Nothing of it is saved: a relaunch starts at Start (AppFlowRule).
    public sealed class RouterState
    {
        public string View = "";
        public string Stop = RouterRule.Closed;
        public List<string> History = new List<string>();
        public List<string> Overlays = new List<string>();
    }

    // One change of what the phone shows (the Lab's screenChanged event: {kind, from, to, stop, was, id, back}): the screen, the sheet's
    // stop, an overlay opened or closed. The metrics' screen events and the views' transitions read it.
    public sealed class RouterChange
    {
        public string Kind = "", From = "", To = "", Stop = "", Was = "", Id = "";
        public bool Back;

        // The Lab's line: kind:from:to:stop:was:id:back
        public override string ToString() => string.Join(":", Kind, From, To, Stop, Was, Id, Back ? "back" : "");
    }

    // The screen router's pure rule: screens, the card's stop, overlays, back.
    // The screen router (the Lab's screen/router.js, M2b's AppShell router over UI Toolkit: one UIDocument per screen and a stack of panels
    // over it). Pure: the state, the registries and the camera's answer are arguments; each call returns the changes it made, in order.
    //   - Go: to a screen (an unknown one is an error naming it); one already in the history is returned to (the screens above it leave
    //     the history, so it never loops); a reset starts a new history (the app's home); a stop moves the card sheet in the same change;
    //   - SheetTo: the card sheet's stop; without the wall's picture (no camera) closing the card goes back to the screen it came from
    //     (Explore when there is none): the card has no closed stop there;
    //   - Open / Close / CloseAll: overlays stack in the order they opened (one key once); CloseAll closes from the top;
    //   - Back: the top overlay first, then the open sheet, then the screen before; null when there is nothing to go back to.
    public static class RouterRule
    {
        public const string Closed = "closed", Peek = "peek", Half = "half", Full = "full";
        public const string Main = "main", Explore = "explore", Start = "start", You = "you";

        public static List<RouterChange> Go(RouterState s, string screen, ScreenRegistry screens, string stop = null, bool reset = false)
        {
            if (screens?.Find(screen) == null) throw new ArgumentException("router: no screen \"" + screen + "\" (ScreenRegistry)");
            string from = s.View, was = s.Stop;
            if (from != screen)
            {
                int i = s.History.IndexOf(screen);
                if (i >= 0) s.History.RemoveRange(i, s.History.Count - i);
                else if (from != "" && screens.Find(from) != null) s.History.Add(from);
                s.View = screen;
            }
            if (reset) s.History.Clear();
            if (stop != null) s.Stop = stop;
            var result = new List<RouterChange>();
            if (from != screen || was != s.Stop)
                result.Add(new RouterChange { Kind = from != screen ? "screen" : "stop", From = from, To = screen, Stop = s.Stop, Was = was });
            return result;
        }

        public static List<RouterChange> SheetTo(RouterState s, string stop, bool wallPictureOn, ScreenRegistry screens)
        {
            if (stop == s.Stop) return new List<RouterChange>();
            if (stop == Closed && s.View == Main && !wallPictureOn)
                return Go(s, s.History.Count > 0 ? s.History[s.History.Count - 1] : Explore, screens, Closed);
            string was = s.Stop;
            s.Stop = stop;
            return new List<RouterChange> { new RouterChange { Kind = "stop", From = s.View, To = s.View, Stop = stop, Was = was } };
        }

        public static bool IsOpen(RouterState s, string overlay) => s.Overlays.Contains(overlay);

        // An overlay opened or closed; returns its state now (an unknown overlay is an error naming it)
        public static bool SetOverlay(RouterState s, string overlay, bool on, OverlayRegistry overlays, List<RouterChange> changes = null)
        {
            if (overlays?.Find(overlay) == null) throw new ArgumentException("router: no overlay \"" + overlay + "\" (OverlayRegistry)");
            int i = s.Overlays.IndexOf(overlay);
            if (on == (i >= 0)) return on;
            if (on) s.Overlays.Add(overlay);
            else s.Overlays.RemoveAt(i);
            changes?.Add(new RouterChange { Kind = on ? "open" : "close", Id = overlay, From = s.View, To = s.View, Stop = s.Stop });
            return on;
        }

        public static List<RouterChange> CloseAll(RouterState s, OverlayRegistry overlays)
        {
            var changes = new List<RouterChange>();
            foreach (string o in s.Overlays.AsEnumerable().Reverse().ToList()) SetOverlay(s, o, false, overlays, changes);
            return changes;
        }

        // What Back would close: the top overlay, else "sheet" when the card is open on the main screen, else null
        public static string Top(RouterState s) =>
            s.Overlays.Count > 0 ? s.Overlays[s.Overlays.Count - 1] : s.View == Main && s.Stop != Closed ? "sheet" : null;

        // Back (Android's back, the views' ‹): what it closed or left ("sheet" for the card), or null; the changes in `changes`
        public static string Back(RouterState s, bool wallPictureOn, ScreenRegistry screens, OverlayRegistry overlays, List<RouterChange> changes = null)
        {
            changes = changes ?? new List<RouterChange>();
            if (s.Overlays.Count > 0)
            {
                string t = s.Overlays[s.Overlays.Count - 1];
                SetOverlay(s, t, false, overlays, changes);
                return t;
            }
            if (s.View == Main && s.Stop != Closed)
            {
                changes.AddRange(SheetTo(s, Closed, wallPictureOn, screens));
                return "sheet";
            }
            if (s.History.Count == 0) return null;
            string from = s.View, to = s.History[s.History.Count - 1];
            s.History.RemoveAt(s.History.Count - 1);
            s.View = to;
            changes.Add(new RouterChange { Kind = "screen", From = from, To = to, Stop = s.Stop, Was = s.Stop, Back = true });
            return from;
        }

        // The card's opening stop: the author's (App › 4 › Opens at) with the camera, Full without it (the Lab's actionDef("card"))
        public static string CardStop(bool cameraOn, string openAt) => cameraOn ? openAt : Full;

        // The app's home: the wall (the camera's picture, or since L3g the wall's flat photo under a mark while the camera is not on), Explore
        // only when there is no camera at all, or a phone without AR / a camera not on is set to Explore (AppFlowRule.CameraOn decides)
        public static string Home(bool cameraOn) => cameraOn ? Main : Explore;

        // The screens Settings draws over (the Lab's settingsHost): the main screen and You
        public static bool SettingsHost(string view) => view == Main || view == You;

        // The main screen's chrome shows (the Lab's main.js mainOn: the search, the mini-map, the action bar): the main screen, the card
        // closed, the camera on, the phone (not the Lab's Scene view), no tour, no place's On tap open, no overlay that covers it
        public static bool ChromeShows(RouterState s, bool cameraOn, bool tourOn, bool tapOpen, OverlayRegistry overlays, bool sceneView = false) =>
            s.View == Main && s.Stop == Closed && cameraOn && !sceneView && !tourOn && !tapOpen && !s.Overlays.Any(o => overlays?.Find(o)?.HidesChrome == true);
    }

    // The main screen's action bar (the Lab's main.js mainBar, MAIN_BAR_MAX, mainBarHasGuide; App › 1.3.4 › Action bar): its buttons are
    // the item list resolved by Services.Ui's ItemListRule (scope App, cap Max); fewer than two and no bar shows; the guide's ✦ ("menu")
    // stands in its raised middle slot while the bar shows on the chrome
    public static class ActionBarRule
    {
        public const int Max = 5, Least = 2;
        public const string GuideKey = TileStories.Guide.GuideActions.Panel;

        public static bool Shows(int shownCount) => shownCount >= Least;

        public static bool GuideInBar(IReadOnlyList<string> shownKeys, bool chromeShows) =>
            chromeShows && Shows(shownKeys?.Count ?? 0) && shownKeys.Contains(GuideKey);

        public const string MiniInBar = "bar", MiniAbove = "above";

        // `besideCard`: a tablet held sideways keeps the bar beside the card's side sheet (LY-19), as with no card
        public static bool BarShows(RouterState s, bool cameraOn, bool tourOn, OverlayRegistry overlays, bool besideCard = false) =>
            s.View == RouterRule.Main && (s.Stop == RouterRule.Closed || s.Stop == RouterRule.Peek || besideCard && (s.Stop == RouterRule.Half || s.Stop == RouterRule.Full))
            && cameraOn && (!tourOn || s.Stop == RouterRule.Peek)
            && !s.Overlays.Any(o => overlays?.Find(o)?.HidesChrome == true);

        // The top line (search, gear, AR) stays while the guide talks (WP-115): only the bar gives way to the tour; the card at Half leaves
        // it in view, the card at Full covers it (WP-126) -- on a tablet (`wide`) it stays at Full too: the card leaves it room (LY-18)
        public static bool TopShows(RouterState s, bool cameraOn, bool tapOpen, OverlayRegistry overlays, bool wide = false) =>
            s.View == RouterRule.Main && (s.Stop == RouterRule.Closed || s.Stop == RouterRule.Peek || s.Stop == RouterRule.Half || wide && s.Stop == RouterRule.Full) && cameraOn && !tapOpen
            && !s.Overlays.Any(o => overlays?.Find(o)?.HidesChrome == true);

        public static bool MiniShows(string stop, bool cardOnWall) => stop == RouterRule.Peek || cardOnWall;

        public static bool MiniReplacesBar(string stop, bool cardOnWall, string miniPlace) =>
            MiniShows(stop, cardOnWall) && (cardOnWall || miniPlace != MiniAbove);
    }
}
