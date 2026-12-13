using TileStories.Services;

namespace TileStories.Card
{
    // The card's five states and how one goes to another (WP-110; the Lab's card/chrome.js CARD_TOP_ACT, card/mini-player.js,
    // world/card-wall.js; plan U-DC1). Two senses never mixed: the chevrons are the size (Mini Up Half Up Full, Full Down Half Down Mini), the
    // Screen | Wall toggle is where (Screen = the sheet, Wall = the tablet + Mini). Half is the common point: the toggle with NEITHER chosen
    // (NB-02), Down and X, no Up (Screen does it). Full: X, the toggle with Screen chosen, Down. The Mini (with or without the tablet): X and Up
    // (a tap on it too), Up always to Half. X closes everything in every state. Entries: On tap > About -> Half, On tap > Guide -> Tablet.
    // Pure; the host (PoiCardHost) holds the state as the sheet's stop and whether the card stands on the wall.
    public static class CardFlowRule
    {
        public enum Place { Closed, Half, Full, Tablet, Mini }

        public enum Move { Screen, Wall, Up, Down, Close }

        // Where `move` takes the card from `now` (a move the state does not offer keeps it where it is)
        // `oneStop`: the side sheet held sideways (LY-09) has no Half: Down from Full goes to the Mini
        public static Place Next(Place now, Move move, bool oneStop = false)
        {
            if (oneStop && now == Place.Full && move == Move.Down) return Place.Mini;
            if (now == Place.Closed) return Place.Closed;
            if (move == Move.Close) return Place.Closed;
            switch (now)
            {
                case Place.Half:
                    return move == Move.Screen ? Place.Full : move == Move.Wall ? Place.Tablet : move == Move.Down ? Place.Mini : now;
                case Place.Full:
                    return move == Move.Down ? Place.Half : move == Move.Wall ? Place.Tablet : now;
                default:
                    return move == Move.Up ? Place.Half : now;
            }
        }

        // The state the card is in: closed, the sheet's stop on the screen, or the Mini at the foot with (Tablet) or without (Mini) the card on the wall
        public static Place Of(SheetStopRule.Stop stop, bool onWall) => stop switch
        {
            SheetStopRule.Stop.Half => Place.Half,
            SheetStopRule.Stop.Full => Place.Full,
            SheetStopRule.Stop.Peek => onWall ? Place.Tablet : Place.Mini,
            _ => Place.Closed,
        };

        // The sheet's stop for a state (Tablet and Mini: Peek, the Mini holds it)
        public static SheetStopRule.Stop StopOf(Place place) => place switch
        {
            Place.Half => SheetStopRule.Stop.Half,
            Place.Full => SheetStopRule.Stop.Full,
            Place.Tablet or Place.Mini => SheetStopRule.Stop.Peek,
            _ => SheetStopRule.Stop.Dismissed,
        };

        public static bool OnWall(Place place) => place == Place.Tablet;

        // The card's header (Half, Full): the toggle and Down; the Mini (Tablet, Mini): Up
        public static bool ToggleShown(Place place) => place == Place.Half || place == Place.Full;
        public static bool DownShown(Place place) => place == Place.Half || place == Place.Full;
        // Off the path's root (a card reached from another page) ‹ stands where Down stood (AP1b): one page back
        public static bool DownShown(Place place, bool isRoot) => DownShown(place) && isRoot;
        public static bool BackShown(Place place, bool isRoot) => DownShown(place) && !isRoot;
        public static bool UpShown(Place place) => place == Place.Tablet || place == Place.Mini;
        // The section bar on the sheet: at Full only, never at Half (WP-114, as the Lab)
        public static bool SectionBarShown(Place place) => place == Place.Full;

        // The floating Guide button (DC-44, DC-13): at Half, and at Full only where the card shows no bar (the bar's Guide item is it
        // there) -- and only while the head of the card's guide panel is out of view (the head is the guide then)
        public static bool GuideFloats(SheetStopRule.Stop stop, bool barShown, bool panelHeadInView = false) =>
            !panelHeadInView && (stop == SheetStopRule.Stop.Half || stop == SheetStopRule.Stop.Full && !barShown);

        // The toggle's chosen segment: 0 Screen at Full, none (-1) at Half (NB-02: never a default pick)
        public const int ScreenSegment = 0, WallSegment = 1, NoSegment = -1;
        public static int ToggleChosen(Place place) => place == Place.Full ? ScreenSegment : NoSegment;

        // On tap's entries: About opens the card at Half, the guide on the wall (it explains the tablet)
        public const string EntryAbout = "card", EntryGuide = "guide";
        public static Place Entry(string action) => action == EntryGuide ? Place.Tablet : Place.Half;
    }
}
