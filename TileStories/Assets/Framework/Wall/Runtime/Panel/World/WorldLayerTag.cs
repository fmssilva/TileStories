// A world drawer's layer row and the seat it was given.
// WorldLayers.Seat writes it; WorldLayerCensusTests asks every world renderer and canvas for its own tag and checks its order (Order) and its distance from the wall (Cm).
using UnityEngine;

namespace TileStories.Wall
{
    public struct LayerSeat
    {
        public bool Set, Under;
        public float Cm;
        public int Rank;
    }

    public sealed class WorldLayerTag : MonoBehaviour
    {
        public WorldLayerId Layer;
        public LayerSeat OfRenderer, OfCanvas;

        public int Order(LayerSeat s) => WorldStackRule.Order(Layer, s.Cm, s.Rank) - (s.Under ? 1 : 0);
    }
}
