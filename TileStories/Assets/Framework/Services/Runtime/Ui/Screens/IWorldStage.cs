// The world container's door for the kit's skeletons (IWorldStage, WorldStage, WorldGround, IWorldSight).
// Services never sees the wall, the composition root hands its layer in. A place's state (§12) decides its children; Hold makes the wall inert; ReturnLaid (‹) and Return (a page left) fly laid pieces back; Ground stands behind a full page;
// Sees/SeeThrough lay an item translucent on its place (U-WC2-6b; Tapped: a tap on the piece seen there, U-CL-WALL-WORLD); Takes/Lay put an item page's item in the world (U-MD10): WorldAsk names it, IWorldLaid the laid piece (bar, Over box, live picture, Away, Closed); Print (U-MD11): a page's slots leave its dock past its Line (WorldPrintAsk, IWorldPrint: Use re-lists, Tapped). Current: null before a wall runs.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public enum PlaceState { Rest, OnTap, Inside, Placing, WallAnimating, Lost, Handling }

    public enum WorldGround { Camera, Photo }

    public interface IWorldSight : IDisposable
    {
        float Amount { get; set; }
        event Action Tapped;
    }

    public sealed class WorldAsk
    {
        public string ItemId = "";
        public string PlaceId = "";
        public string Owner = "";
        public Texture Picture;
        public Rect? Origin;
        public Func<ScreenRect?> Top;
        public Func<ScreenRect?> Dock;
    }

    public sealed class WorldSlot
    {
        public string ItemId = "";
        public Texture Picture;
        public Func<ScreenRect?> Slot;
    }

    public sealed class WorldPrintAsk
    {
        public string Owner = "";
        public string PlaceId = "";
        public Func<double?> Line;
        public bool Across;
        public int Lead;
        public Func<ScreenRect?> Dock;
    }

    public interface IWorldPrint : IDisposable
    {
        void Use(IReadOnlyList<WorldSlot> slots);
        event Action<string> Tapped;
    }

    public interface IWorldLaid : IDisposable
    {
        TsCommandRows Bar { get; }
        VisualElement Over { get; }
        Texture Picture { set; }
        bool Away { set; }
        event Action Closed;
    }

    public interface IWorldStage
    {
        bool Inert { get; }
        IDisposable Hold();
        PlaceState StateOf(string placeId);
        void Enter(string placeId, PlaceState state);
        bool ReturnLaid();
        void Return(string owner);
        WorldGround Ground { get; }
        bool Sees(string itemId);
        IWorldSight SeeThrough(string itemId, Texture picture, float amount);
        bool Takes(string itemId);
        IWorldLaid Lay(WorldAsk ask);
        IWorldPrint Print(WorldPrintAsk ask);
    }

    public static class WorldStage
    {
        public static IWorldStage Current { get; private set; }

        public static void Use(IWorldStage stage) => Current = stage;

        public static void ResetStaticState() => Current = null;
    }
}
