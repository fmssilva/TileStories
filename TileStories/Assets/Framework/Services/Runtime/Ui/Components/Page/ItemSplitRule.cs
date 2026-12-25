// The item page's divider, pure (U-KIT-ITEM, _media.md §6 22 Dez).
// The panel under the item block, in pt, never over the block's minimum.
// Release: flick up = Max, down = Hidden; under the hide line = Hidden; near the natural base = Rest (hidden if no room); else Free.
using UnityEngine;

namespace TileStories.Services
{
    public static class ItemSplitRule
    {
        public const string Rest = "rest", Free = "free", Max = "max", Hidden = "hidden";

        public readonly struct Room
        {
            public readonly float Available;
            public readonly float Natural;
            public readonly float BlockMin;
            public readonly float Hide;
            public readonly float Magnet;

            public Room(float available, float natural, float blockMin, float hide, float magnet)
            {
                Available = Mathf.Max(0f, available);
                BlockMin = Mathf.Max(0f, blockMin);
                Natural = Mathf.Max(0f, natural);
                Hide = Mathf.Max(0f, hide);
                Magnet = Mathf.Max(0f, magnet);
            }

            public float MaxPanel => Mathf.Max(0f, Available - BlockMin);
            public float RestPanel => Mathf.Clamp(Available - Mathf.Max(Natural, BlockMin), 0f, MaxPanel);
            public bool RestHides => Available > 0f && RestPanel < Hide;
        }

        public static float Clamp(Room room, float panel) => Mathf.Clamp(panel, 0f, room.MaxPanel);

        public static float HeightOf(Room room, string mode, float free) => mode switch
        {
            Hidden => 0f,
            Max => room.MaxPanel,
            Free => Clamp(room, free),
            _ => room.RestHides ? 0f : room.RestPanel,
        };

        public static (string Mode, float Panel) Release(Room room, float panel, float velocity)
        {
            bool flick = room.Available > 0f && Mathf.Abs(velocity) >= SheetStopRule.FlickHeightsPerSecond * room.Available;
            if (flick) return velocity > 0f ? (Max, room.MaxPanel) : (Hidden, 0f);
            panel = Clamp(room, panel);
            if (panel < room.Hide) return (Hidden, 0f);
            if (Mathf.Abs(panel - room.RestPanel) <= room.Magnet) return (Rest, room.RestPanel);
            if (room.MaxPanel - panel <= room.Magnet / 2f) return (Max, room.MaxPanel);
            return (Free, panel);
        }

        public static float StageRoom(Room room, float panel, float gap) => Mathf.Max(0f, room.Available - panel - (panel > 0f ? gap : 0f));
    }
}
