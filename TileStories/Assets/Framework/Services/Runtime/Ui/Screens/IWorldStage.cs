// The world container's door for the kit's skeletons (IWorldStage, WorldStage, WorldGround, IWorldSight).
// Services never sees the wall, the composition root hands its layer in. A place's state (_world-container.md §12) decides what its children show; Hold makes the wall inert while a piece is handled or a page is full; ReturnLaid (‹) and Return (a page left) fly laid pieces back to their dock;
// Ground is what stands behind a full page (the camera live, the wall photo flat); Sees and SeeThrough lay an item by its id translucent on its place (U-WC2-6b). WorldStage.Current: null before a wall runs.
using System;

namespace TileStories.Services
{
    public enum PlaceState { Rest, OnTap, Inside, Placing, WallAnimating, Lost, Handling }

    public enum WorldGround { Camera, Photo }

    public interface IWorldSight : IDisposable
    {
        float Amount { get; set; }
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
        IWorldSight SeeThrough(string itemId, UnityEngine.Texture picture, float amount);
    }

    public static class WorldStage
    {
        public static IWorldStage Current { get; private set; }

        public static void Use(IWorldStage stage) => Current = stage;

        public static void ResetStaticState() => Current = null;
    }
}
