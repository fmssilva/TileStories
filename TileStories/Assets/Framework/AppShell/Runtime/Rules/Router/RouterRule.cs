using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The router's state (the Lab's ui.view, ui.stop, ui.history, ui.overlays; screen/router.js is their only writer): the screen, the card
    // sheet's stop (closed, peek, half, full: one value for the app, kept while another screen shows), the screens to go back to (oldest
    // first; MD-547), the app's path (NB-72: [0] = the base it started at, no address; then one line per page; the last = shown now), the
    // overlays open (bottom first) and, while the guide shows something, the line its show started on (MD-551; -1 = none). Nothing of it
    // is saved (NB-76, MD-543): a relaunch starts at Start (AppFlowRule) with both lists empty.
    public sealed class RouterState
    {
        public string View = "";
        public string Stop = RouterRule.Closed;
        public List<string> Screens = new List<string>();
        public List<PathLine> History = new List<PathLine>();
        public List<string> Overlays = new List<string>();
        public int GuideAt = -1;
    }

    // One line of the app's path (NB-61): a PAGE, never a place, an item or a link. Screen = the screen it shows on; Address = its show path
    // (NB-74: ids, never names; "" on the base line); Kind = card · gallery · item · block · viewer · term · compose · story · game · album ·
    // city (MD-549); Jump = how it was reached ("" a child step, link, guide, place); From = the address it was reached from; State = its
    // owner's state at rest (MD-550: memory only, handed back on return)
    public sealed class PathLine
    {
        public string Screen = "", Address = "", Kind = "", Jump = "", From = "";
        public object State;
    }

    // What the head's path says (NB-79, MD-539), as addresses: the base, the root page, how many pages between the root and the previous one,
    // the previous page ("" when it is the root or there is none) and the pages in the path. The current page is never in it
    public sealed class PathCrumb
    {
        public string BaseScreen = "", Root = "", Previous = "";
        public int Skipped, Pages;
    }

    // One change of what the phone shows (the Lab's screenChanged event: {kind, from, to, stop, was, id, back}): the screen, the sheet's
    // stop, an overlay opened or closed. The metrics' screen events and the views' transitions read it.
    public sealed class RouterChange
    {
        public string Kind = "", From = "", To = "", Stop = "", Was = "", Id = "";
        public bool Back;
        // A "page" change going back (Back, ReturnTo, a loop erased, the path closed): the state the page returns with
        public object State;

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
    //   - Back: the top overlay first, then (a path open, its page on screen) one line back or, on the root, the path closed; with no path
    //     the open sheet; then the screen before; null when there is nothing to go back to (MD-548).
    //   - The path (NB-60..80, MD-547..551): Visit, Keep, ReturnTo, ClosePath, Crumb, List, BeginGuide / EndGuide below.
    public static class RouterRule
    {
        public const string Closed = "closed", Peek = "peek", Half = "half", Full = "full";
        public const string Main = "main", Explore = "explore", Start = "start", You = "you";
        // NB-76: the path's one framework constant (no Editor value): 20 pages, the root pinned (MD-517)
        public const int MaxLines = 20;
        // PathLine.Jump: how a page was reached ("" = a child step)
        public const string Link = PathJump.Link, Guide = PathJump.Guide, PlaceJump = PathJump.Place;
        // A RouterChange's kind for a page of the path
        public const string PageChange = "page";

        public static List<RouterChange> Go(RouterState s, string screen, ScreenRegistry screens, string stop = null, bool reset = false)
        {
            if (screens?.Find(screen) == null) throw new ArgumentException("router: no screen \"" + screen + "\" (ScreenRegistry)");
            string from = s.View, was = s.Stop;
            if (from != screen)
            {
                int i = s.Screens.IndexOf(screen);
                if (i >= 0) s.Screens.RemoveRange(i, s.Screens.Count - i);
                else if (from != "" && screens.Find(from) != null) s.Screens.Add(from);
                s.View = screen;
            }
            // - a bar switch never touches the path (NB-66); a relaunch clears both lists (MD-547)
            if (reset)
            {
                s.Screens.Clear();
                s.History.Clear();
                s.GuideAt = -1;
            }
            if (stop != null) s.Stop = stop;
            var result = new List<RouterChange>();
            if (from != screen || was != s.Stop)
                result.Add(new RouterChange { Kind = from != screen ? "screen" : "stop", From = from, To = screen, Stop = s.Stop, Was = was });
            return result;
        }

        public static List<RouterChange> SheetTo(RouterState s, string stop, bool wallPictureOn, ScreenRegistry screens)
        {
            if (stop == s.Stop) return new List<RouterChange>();
            // - with a path open, ClosePath decides where the closing card goes (NB-71); without one, today's rule
            if (stop == Closed && s.View == Main && !wallPictureOn && s.History.Count == 0)
                return Go(s, s.Screens.Count > 0 ? s.Screens[s.Screens.Count - 1] : Explore, screens, Closed);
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
            // - a path whose page is on screen (not left waiting behind a bar switch, NB-66): one line back, the root closes the path
            if (s.History.Count >= 2 && s.View == s.History[s.History.Count - 1].Screen)
            {
                if (s.History.Count >= 3)
                {
                    BackLine(s, changes);
                    return PageChange;
                }
                changes.AddRange(ClosePath(s, wallPictureOn, screens));
                return PageChange;
            }
            if (s.View == Main && s.Stop != Closed)
            {
                changes.AddRange(SheetTo(s, Closed, wallPictureOn, screens));
                return "sheet";
            }
            if (s.Screens.Count == 0) return null;
            string from = s.View, to = s.Screens[s.Screens.Count - 1];
            s.Screens.RemoveAt(s.Screens.Count - 1);
            s.View = to;
            changes.Add(new RouterChange { Kind = "screen", From = from, To = to, Stop = s.Stop, Was = s.Stop, Back = true });
            return from;
        }

        // ---------------- the path (NB-60..80; MD-516..517, 547..551) ----------------

        // A page opened (NB-73: its owner calls it): `start` (a base's own control: a marker, an Explore or You row) or an empty path starts a
        // new one [base, page] (the base = the screen now when it is one, else the wall); a page already in the path is returned to: the
        // lines above it go (the loop erased, MD-516) and `state`, when given, replaces its own; the page shown now again = nothing; else
        // the page is added, from the page shown now. While the guide shows (BeginGuide) `start` is ignored and the pages its hand passes
        // through are replaced by the newest: one landing line (Jump guide, NB-67). Past MaxLines pages the oldest after the root leaves
        public static List<RouterChange> Visit(RouterState s, string address, string kind, string jump = "", bool start = false, object state = null)
        {
            var changes = new List<RouterChange>();
            if (string.IsNullOrEmpty(address)) return changes;
            bool guiding = s.GuideAt >= 0;
            string from = s.History.Count > 0 ? s.History[s.History.Count - 1].Address : "";
            int at = IndexOf(s, address);
            if (s.History.Count == 0 || start && !guiding && at != s.History.Count - 1)
            {
                s.History.Clear();
                s.History.Add(new PathLine { Screen = BaseOf(s.View) });
                if (guiding) s.GuideAt = 0;
                s.History.Add(new PathLine { Screen = s.View, Address = address, Kind = kind ?? "", Jump = guiding ? Guide : jump ?? "", State = state });
                changes.Add(new RouterChange { Kind = PageChange, From = from, To = address, Stop = s.Stop, Id = kind ?? "" });
                return changes;
            }
            if (at > 0)
            {
                if (state != null) s.History[at].State = state;
                if (at == s.History.Count - 1) return changes;
                s.History.RemoveRange(at + 1, s.History.Count - at - 1);
                if (s.GuideAt > at) s.GuideAt = at;
                changes.Add(new RouterChange { Kind = PageChange, From = from, To = address, Stop = s.Stop, Id = kind ?? "", Back = true, State = s.History[at].State });
                return changes;
            }
            if (guiding && s.History.Count - 1 > s.GuideAt) s.History.RemoveRange(s.GuideAt + 1, s.History.Count - s.GuideAt - 1);
            var last = s.History[s.History.Count - 1];
            s.History.Add(new PathLine
            {
                Screen = s.View, Address = address, Kind = kind ?? "", Jump = guiding ? Guide : jump ?? "", From = last.Address, State = state,
            });
            // - the root pinned: the 21st page takes the oldest after it (MD-517)
            while (s.History.Count - 1 > MaxLines)
            {
                s.History.RemoveAt(2);
                if (s.GuideAt >= 2) s.GuideAt--;
            }
            changes.Add(new RouterChange { Kind = PageChange, From = from, To = address, Stop = s.Stop, Id = kind ?? "" });
            return changes;
        }

        // The owner's state at rest, kept on the line of `address` (MD-550; null keeps the one it has); `now` (optional): the line's page now shows another address
        // (the next item of a carousel, the next sibling page: still one line, its address follows, Q3). False when no line has it
        public static bool Keep(RouterState s, string address, object state, string now = null)
        {
            int at = IndexOf(s, address);
            if (at < 1) return false;
            if (state != null) s.History[at].State = state;
            if (!string.IsNullOrEmpty(now) && now != address && IndexOf(s, now) < 0) s.History[at].Address = now;
            return true;
        }

        // ‹ / Back inside the path: the page shown leaves; the one before shows again with its state (the change carries it, Back = true)
        public static PathLine BackLine(RouterState s, List<RouterChange> changes)
        {
            if (s.History.Count < 3) return null;
            var left = s.History[s.History.Count - 1];
            s.History.RemoveAt(s.History.Count - 1);
            var shown = s.History[s.History.Count - 1];
            if (s.GuideAt >= s.History.Count - 1) s.GuideAt = s.History.Count - 2;
            string view = s.View;
            if (shown.Screen != "" && shown.Screen != view)
            {
                s.View = shown.Screen;
                changes.Add(new RouterChange { Kind = "screen", From = view, To = shown.Screen, Stop = s.Stop, Was = s.Stop, Back = true });
            }
            changes.Add(new RouterChange { Kind = PageChange, From = left.Address, To = shown.Address, Stop = s.Stop, Id = shown.Kind, Back = true, State = shown.State });
            return shown;
        }

        // A row of the path's list: back to that page, the pages above it leave (nothing when it is the page shown or not in the path)
        public static List<RouterChange> ReturnTo(RouterState s, string address)
        {
            var changes = new List<RouterChange>();
            int at = IndexOf(s, address);
            if (at < 1 || at == s.History.Count - 1) return changes;
            string from = s.History[s.History.Count - 1].Address;
            s.History.RemoveRange(at + 1, s.History.Count - at - 1);
            if (s.GuideAt > at) s.GuideAt = at;
            var shown = s.History[at];
            changes.Add(new RouterChange { Kind = PageChange, From = from, To = shown.Address, Stop = s.Stop, Id = shown.Kind, Back = true, State = shown.State });
            return changes;
        }

        // ✕ (NB-71): the path empties, the card's sheet closes and the base the path started at shows (the wall; without its picture
        // today's rule: the screen before, else Explore). The page change goes first (To "" = the base: every page owner closes its pages)
        public static List<RouterChange> ClosePath(RouterState s, bool wallPictureOn, ScreenRegistry screens)
        {
            var changes = new List<RouterChange>();
            if (s.History.Count == 0) return changes;
            string from = s.History[s.History.Count - 1].Address, home = s.History[0].Screen;
            s.History.Clear();
            s.GuideAt = -1;
            changes.Add(new RouterChange { Kind = PageChange, From = from, To = "", Stop = s.Stop, Back = true });
            if (home == "" || screens?.Find(home) == null) home = Main;
            if (home == Main && !wallPictureOn) home = s.Screens.Count > 0 ? s.Screens[s.Screens.Count - 1] : Explore;
            changes.AddRange(Go(s, home, screens, Closed));
            return changes;
        }

        // The head's path (NB-79): null on a base (no page); the previous page is "" when it is the root (MD-539: «start › previous»
        // with the previous the start = the start only)
        public static PathCrumb Crumb(RouterState s)
        {
            if (s.History.Count < 2) return null;
            int n = s.History.Count;
            string root = s.History[1].Address, previous = n >= 3 ? s.History[n - 2].Address : "";
            if (previous == root) previous = "";
            return new PathCrumb { BaseScreen = s.History[0].Screen, Root = root, Previous = previous, Skipped = Math.Max(0, n - 4), Pages = n - 1 };
        }

        // The path's list (MD-515/540): newest first, the page shown first, the base left out
        public static IReadOnlyList<PathLine> List(RouterState s)
        {
            var rows = new List<PathLine>();
            for (int i = s.History.Count - 1; i >= 1; i--) rows.Add(s.History[i]);
            return rows;
        }

        // The guide shows something (MD-551): the pages its hand opens until EndGuide become one landing line above the page shown now
        public static void BeginGuide(RouterState s) => s.GuideAt = Math.Max(0, s.History.Count - 1);

        public static void EndGuide(RouterState s) => s.GuideAt = -1;

        // The line of `address` (its last one), -1 when none; the base line (index 0) has no address
        public static int IndexOf(RouterState s, string address)
        {
            if (string.IsNullOrEmpty(address)) return -1;
            for (int i = s.History.Count - 1; i >= 1; i--)
                if (s.History[i].Address == address) return i;
            return -1;
        }

        // The base a new path starts at (NB-64): the screen now when it is a base, else the wall
        public static string BaseOf(string view) => view == Explore || view == You || view == Main ? view : Main;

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
