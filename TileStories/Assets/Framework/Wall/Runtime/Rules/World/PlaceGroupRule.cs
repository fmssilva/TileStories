// A place's state decides what each of its children shows.
// A place's state decides what each of its children shows (_world-container.md §12; §19 R7: a lost wall keeps the page, freezes the active piece, fades the rest). Kept = stays as the state before left it; Inert = the wall's taps do nothing (WorldLayer.Hold).
// Pure: PlaceWorldGroup applies it, the Editor's 1.2.8 › Place states reads it. AzuOf: the Azu's role from the state (Kept = as before; U-CL-GUIDE-WORLD); AzuRank: who holds him when several places ask (hidden first).
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Wall
{
    public enum PlaceSeen { None, Shown, Chosen, Kept, Hidden, Inert, GiveWay, Dimmed, Leaves, Dock, Item, Arriving, Overlay, Frozen, Outline, Home, Beside, BesidePiece, LooksAtSpot }

    public enum AzuRole { Home, Look, Beside, BesidePiece, Shown, Hidden }

    public readonly struct PlaceView
    {
        public readonly PlaceSeen Identity, Region, OnTap, Page, Laid, Azu, Others;
        public readonly bool Inert;

        public PlaceView(PlaceSeen identity, PlaceSeen region, PlaceSeen onTap, PlaceSeen page, PlaceSeen laid, PlaceSeen azu, PlaceSeen others, bool inert)
        {
            (Identity, Region, OnTap, Page, Laid, Azu, Others, Inert) = (identity, region, onTap, page, laid, azu, others, inert);
        }
    }

    public static class PlaceGroupRule
    {
        public static readonly IReadOnlyList<PlaceState> States = (PlaceState[])Enum.GetValues(typeof(PlaceState));

        public static readonly IReadOnlyList<string> Children = new[] { "Identity", "Region", "On tap", "Page pieces", "Laid media", "Azu", "Other places" };

        public static PlaceView Of(PlaceState s) => s switch
        {
            PlaceState.OnTap => new PlaceView(PlaceSeen.Chosen, PlaceSeen.Shown, PlaceSeen.Shown, PlaceSeen.None, PlaceSeen.None, PlaceSeen.Beside, PlaceSeen.GiveWay, false),
            PlaceState.Inside => new PlaceView(PlaceSeen.Chosen, PlaceSeen.Shown, PlaceSeen.Leaves, PlaceSeen.Shown, PlaceSeen.Item, PlaceSeen.BesidePiece, PlaceSeen.Dimmed, false),
            PlaceState.Placing => new PlaceView(PlaceSeen.Shown, PlaceSeen.Outline, PlaceSeen.None, PlaceSeen.Dock, PlaceSeen.Arriving, PlaceSeen.LooksAtSpot, PlaceSeen.Inert, true),
            PlaceState.WallAnimating => new PlaceView(PlaceSeen.Hidden, PlaceSeen.None, PlaceSeen.None, PlaceSeen.Dock, PlaceSeen.Overlay, PlaceSeen.None, PlaceSeen.Hidden, false),
            PlaceState.Lost => new PlaceView(PlaceSeen.Kept, PlaceSeen.None, PlaceSeen.Frozen, PlaceSeen.Frozen, PlaceSeen.Frozen, PlaceSeen.None, PlaceSeen.Kept, false),
            PlaceState.Handling => new PlaceView(PlaceSeen.Inert, PlaceSeen.Kept, PlaceSeen.Kept, PlaceSeen.Kept, PlaceSeen.Kept, PlaceSeen.Kept, PlaceSeen.Inert, true),
            _ => new PlaceView(PlaceSeen.Shown, PlaceSeen.None, PlaceSeen.None, PlaceSeen.None, PlaceSeen.None, PlaceSeen.Home, PlaceSeen.Shown, false),
        };

        public static IReadOnlyList<PlaceSeen> Row(PlaceView v) => new[] { v.Identity, v.Region, v.OnTap, v.Page, v.Laid, v.Azu, v.Others };

        public static AzuRole AzuOf(PlaceSeen azu, AzuRole before) => azu switch
        {
            PlaceSeen.Beside => AzuRole.Beside,
            PlaceSeen.BesidePiece => AzuRole.BesidePiece,
            PlaceSeen.LooksAtSpot => AzuRole.Look,
            PlaceSeen.Kept => before,
            PlaceSeen.None => AzuRole.Hidden,
            _ => AzuRole.Home,
        };

        public static int AzuRank(AzuRole r) => (int)r;

        public static bool HoldsAPanel(PlaceState s) => s == PlaceState.OnTap || s == PlaceState.Inside;

        public static string Name(PlaceState s) => s switch
        {
            PlaceState.OnTap => "On tap",
            PlaceState.Inside => "Inside (page in the world)",
            PlaceState.Placing => "Placing",
            PlaceState.WallAnimating => "Wall animating",
            PlaceState.Lost => "Wall lost",
            PlaceState.Handling => "Handling a piece",
            _ => "Rest",
        };

        public static string Name(PlaceSeen s) => s switch
        {
            PlaceSeen.None => "-",
            PlaceSeen.GiveWay => "give way",
            PlaceSeen.BesidePiece => "beside the piece",
            PlaceSeen.LooksAtSpot => "looks at the spot",
            PlaceSeen.Outline => "spot outline",
            PlaceSeen.Arriving => "arriving",
            PlaceSeen.Frozen => "the active one frozen on the glass, the rest fade",
            _ => s.ToString().ToLowerInvariant(),
        };
    }
}
