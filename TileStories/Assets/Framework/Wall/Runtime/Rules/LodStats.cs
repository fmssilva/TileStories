// What the last LOD evaluation decided, counted for a developer
// The POI Editor's live LOD readout: markers shown, how many each rule hid, the clusters and each band's share.
// Pure: built from the pipeline's final visual units, so it cannot disagree with what the scene shows.
using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.Wall
{
    public class LodStats
    {
        public readonly struct Band
        {
            public readonly float MaxDistanceM;
            public readonly int MaxVisibleCount;
            public readonly int InBand;
            public readonly int Shown;

            public Band(float maxDistanceM, int maxVisibleCount, int inBand, int shown)
            {
                MaxDistanceM = maxDistanceM;
                MaxVisibleCount = maxVisibleCount;
                InBand = inBand;
                Shown = shown;
            }
        }

        public int Markers;
        public int OutOfView;
        public int Shown;
        public int Shrunk;
        public int HiddenByCrowding;
        public int HiddenByMaxMarkers;
        public int Clusters;
        public int InClusters;
        public List<Band> Bands = new();

        public static LodStats From(IReadOnlyList<VisualUnit> units, IReadOnlyList<LodBandEntry> bands)
        {
            var stats = new LodStats();
            int bandCount = bands?.Count ?? 0;
            var inBand = new int[bandCount];
            var shownInBand = new int[bandCount];

            foreach (var u in units)
            {
                if (u == null) continue;
                bool inRange = u.band.Index >= 0 && u.band.Index < bandCount;

                if (u.clusterMembers != null)
                {
                    int members = u.clusterMembers.Count;
                    stats.Markers += members;
                    if (inRange) inBand[u.band.Index]++;
                    if (!u.isVisible) { stats.HiddenByMaxMarkers += members; continue; }
                    stats.Clusters++;
                    stats.InClusters += members;
                    if (inRange) shownInBand[u.band.Index]++;
                    continue;
                }

                stats.Markers++;
                if (!u.inView) { stats.OutOfView++; continue; }
                if (inRange) inBand[u.band.Index]++;
                if (u.isVisible)
                {
                    stats.Shown++;
                    if (u.shrinkScale < 0.999f) stats.Shrunk++;
                    if (inRange) shownInBand[u.band.Index]++;
                }
                else if (u.densityState == DensityState.Clustered) stats.HiddenByCrowding++;
                else stats.HiddenByMaxMarkers++;
            }

            for (int i = 0; i < bandCount; i++)
                stats.Bands.Add(new Band(bands[i].max_distance_m, bands[i].max_visible_count, inBand[i], shownInBand[i]));
            return stats;
        }
    }
}
