// On tap records: tap candidates, hits, outcomes, buttons and the spot
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Wall
{
    // How a place shows at rest (the Lab's placePresence: its own, else its level's layers): a point, a region, or both
    public enum TapPresence
    {
        Point,
        Region,
        Both,
    }

    // One place a tap may hit, as the host sees it this frame: only places shown now (the scope's tags, and not faded out by the
    // wall's time: the Lab's hid() when its alpha is under 0.5). Its point on the screen (px), when it shows a point and is in front of
    // the camera; its closed region outlines in wall units (WallShapeRule.Outline)
    public sealed class TapCandidate
    {
        public string Id = "";
        public TapPresence Presence = TapPresence.Point;
        public bool OnScreen;
        public double ScreenX;
        public double ScreenY;
        public List<List<WallPoint>> Regions = new List<List<WallPoint>>();
    }

    // What a tap on the wall does (the Lab's click handler in src/world/world.js)
    public enum WallTapKind
    {
        // nothing happens (a tour plays, or nothing was hit and nothing is open)
        Nothing,
        // a feature answered first (a route's stop is a jump, another place a detour, a bead of the route's line Continue)
        Handled,
        // the place's On-tap look opens
        Open,
        // the open On-tap look closes (a tap on the empty wall)
        Close,
    }

    public readonly struct WallTap
    {
        public readonly WallTapKind Kind;
        public readonly string Place;

        public WallTap(WallTapKind kind, string place = "")
        {
            Kind = kind;
            Place = place ?? "";
        }
    }

    // What On tap reads of a place: whether it has a card, whether it is coming soon, and the facts its host knows for the actions'
    // offers (the media its card has: "then_now", "gallery", "model", "pano"; "walkable" for Take me there). On tap never names a
    // medium itself: each action's Offers reads these (the Lab's offers(p) on its card)
    public sealed class OnTapPlace
    {
        public string Id = "";
        public bool Card;
        public bool Soon;
        public List<string> Facts = new List<string>();

        // The action registry's context for this place, On tap's host
        public ActionContext Context() => new ActionContext { Place = Id ?? "", Card = Card ? Id ?? "" : "", Host = "on tap", Why = "tap", Facts = Facts ?? new List<string>() };
    }

    // One button of a row as On tap shows it: its action, icon and words (the item's over the action's), whether it keeps On tap open;
    // the media slot (Slot) is either its one medium's own button or Media with the place's media for its small chooser (Media)
    public sealed class TapButton
    {
        public readonly string Action;
        public readonly string Icon;
        public readonly string Word;
        public readonly bool Stays;
        public readonly bool Slot;
        public readonly IReadOnlyList<TapButton> Media;

        public TapButton(string action, string icon, string word, bool stays = false, bool slot = false, IReadOnlyList<TapButton> media = null)
        {
            Action = action ?? "";
            Icon = icon ?? "";
            Word = word ?? "";
            Stays = stays;
            Slot = slot;
            Media = media;
        }

        public static TapButton Of(ShownItem s, bool slot = false, IReadOnlyList<TapButton> media = null) =>
            new TapButton(s.Action, s.Icon, s.Word, s.Stays, slot, media);
    }

    // A row resolved: its buttons (one row, at most OnTapRule.RowMax), the ones past the cap, and every problem (an unknown action, the
    // cap): never dropped silently
    public sealed class OnTapRow
    {
        public readonly List<TapButton> Buttons = new List<TapButton>();
        public readonly List<TapButton> Hidden = new List<TapButton>();
        public readonly List<ItemProblem> Problems = new List<ItemProblem>();
    }

    // Where the float stands in the world (the composer's Facing part, App › 1.3.5 › Compose): laid on the wall's plane (the default),
    // or at the same spot facing the phone
    public enum TapFloatPlacement
    {
        Wall,
        Phone,
    }

    // How the line enters with the float (the look's form, effectGate): drawn from the marker; shown (Calm, Still, a Spring's coil, a
    // Pencil's dashes); a fade (Reduced); no line
    public enum TapLineEntrance
    {
        Draw,
        Shown,
        Fade,
        None,
    }

    // One tag component an On-tap look picks (the Lab's TAP_TAGS): its kind and what it shows
    public sealed class TapTag
    {
        public readonly string Key;
        public readonly string Name;
        public readonly string Kind;
        public readonly bool Category;
        public readonly bool Summary;
        public readonly bool Buttons;

        public TapTag(string key, string name, string kind, bool category, bool summary, bool buttons)
        {
            Key = key;
            Name = name;
            Kind = kind;
            Category = category;
            Summary = summary;
            Buttons = buttons;
        }
    }

    // One button group an On-tap look picks (the Lab's TAP_ACTS)
    public sealed class TapActs
    {
        public readonly string Key;
        public readonly string Name;
        public readonly string Kind;

        public TapActs(string key, string name, string kind)
        {
            Key = key;
            Name = name;
            Kind = kind;
        }
    }

    // Where the On-tap card sits: anchored at its place, or docked at the screen's foot while a place picked in the search is off the
    // screen (the Lab's tapDocked; PROPOSED OnTapView Placement)
    public enum TapPlacement
    {
        Anchored,
        Docked,
    }
}
