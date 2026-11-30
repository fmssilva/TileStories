using System.Collections.Generic;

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

    // What On tap reads of a place: whether it has a card, whether it is coming soon, and which media its card has (the Lab's
    // compareBlockOf, galleryPics, modelBlockOf, panoBlockOf on its card)
    public sealed class OnTapPlace
    {
        public string Id = "";
        public bool Card;
        public bool Soon;
        public bool HasThenNow;
        public bool HasGallery;
        public bool HasModel;
        public bool HasPano;
    }

    // One button of the On-tap row: its action (the router's key), its icon and its word key (the Lab's TAP_BUTTONS, TAP_MEDIA)
    public sealed class TapButton
    {
        public readonly string Action;
        public readonly string Icon;
        public readonly string Word;
        public readonly bool Media;

        public TapButton(string action, string icon, string word, bool media)
        {
            Action = action;
            Icon = icon;
            Word = word;
            Media = media;
        }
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
