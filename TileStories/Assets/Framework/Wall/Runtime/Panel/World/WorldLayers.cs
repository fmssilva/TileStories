// The one door for depth and draw order in the world.
// Seat writes a row's number (WorldStackRule.Order; under: the shadow just below its body) on a renderer or canvas only when it differs and tags it with its seat (WorldLayerTag: row, cm, rank; the census reads it); an Opaque row is tagged only.
// Root gives the screen rows their host (World's screen layer: WorldRoot; Screen UI: the top screen document); Place stands a point off the wall (WorldDepth.Off).
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Wall
{
    public static class WorldLayers
    {
        public static int Seat(Renderer r, WorldLayerId id, float cm = 0f, int rank = 0, bool under = false)
        {
            if (r == null) return 0;
            var tag = Tag(r.gameObject, id);
            tag.OfRenderer = new LayerSeat { Set = true, Cm = cm, Rank = rank, Under = under };
            if (!WorldStackRule.Numbered(id)) return r.sortingOrder;
            int order = tag.Order(tag.OfRenderer);
            if (r.sortingOrder != order) r.sortingOrder = order;
            return order;
        }

        public static int Seat(Canvas c, WorldLayerId id, float cm = 0f, int rank = 0)
        {
            if (c == null) return 0;
            var tag = Tag(c.gameObject, id);
            tag.OfCanvas = new LayerSeat { Set = true, Cm = cm, Rank = rank };
            if (!WorldStackRule.Numbered(id)) return c.sortingOrder;
            int order = tag.Order(tag.OfCanvas);
            if (c.sortingOrder != order) c.sortingOrder = order;
            return order;
        }

        public static WorldLayerTag Tag(GameObject go, WorldLayerId id)
        {
            if (WorldStackRule.Row(id).By == LayerBy.Screen) throw new System.ArgumentException(id + " is a screen row: its host is WorldLayers.Root");
            if (!go.TryGetComponent(out WorldLayerTag tag)) tag = go.AddComponent<WorldLayerTag>();
            tag.Layer = id;
            return tag;
        }

        public static VisualElement Root(WorldLayer layer, WorldLayerId id)
        {
            if (layer == null) return null;
            if (id == WorldLayerId.WorldScreen) return layer.WorldRoot();
            if (id == WorldLayerId.ScreenUi) return layer.ScreenRoot();
            throw new System.ArgumentException(id + " has no screen host");
        }

        public static Vector3 Place(Transform wall, Vector3 onWall, float cm) => onWall + WorldDepth.Off(wall.forward, cm);
    }
}
