// The world container's door for the kit's skeletons (IWorldStage, WorldStage).
// The world container's door for the kit's skeletons: Services never sees the wall, the composition root hands its layer in. A place's state (_world-container.md §12) decides what its children show; Hold makes the wall inert while a piece is handled; ReturnLaid (‹) and Return (a page left) fly laid pieces back to their dock.
// WorldStage.Current: null before a wall runs; a caller that may run then checks it (as ScreenRouter.Current).
using System;

namespace TileStories.Services
{
    public enum PlaceState { Rest, OnTap, Inside, Placing, WallAnimating, Lost, Handling }

    public interface IWorldStage
    {
        bool Inert { get; }
        IDisposable Hold();
        PlaceState StateOf(string placeId);
        void Enter(string placeId, PlaceState state);
        bool ReturnLaid();
        void Return(string owner);
    }

    public static class WorldStage
    {
        public static IWorldStage Current { get; private set; }

        public static void Use(IWorldStage stage) => Current = stage;

        public static void ResetStaticState() => Current = null;
    }
}
