// The world container's door for the kit's skeletons (IWorldStage, WorldStage, WorldGround, IWorldSight).
// Services never sees the wall, the composition root hands its layer in. A place's state (§12) decides its children; Hold makes the wall inert; ReturnLaid (‹) and Return (a page left) fly laid pieces back; Ground stands behind a full page;
// Sees/SeeThrough lay an item translucent on its place (U-WC2-6b); Takes/Lay put an item page's item in the world (U-MD10): WorldAsk names it, IWorldLaid is the laid piece (its bar, live picture, Away while full, Closed). Current: null before a wall runs.
using System;
using UnityEngine;

namespace TileStories.Services
{
    public enum PlaceState { Rest, OnTap, Inside, Placing, WallAnimating, Lost, Handling }

    public enum WorldGround { Camera, Photo }

    public interface IWorldSight : IDisposable
    {
        float Amount { get; set; }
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

    public interface IWorldLaid : IDisposable
    {
        TsCommandRows Bar { get; }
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
    }

    public static class WorldStage
    {
        public static IWorldStage Current { get; private set; }

        public static void Use(IWorldStage stage) => Current = stage;

        public static void ResetStaticState() => Current = null;
    }
}
