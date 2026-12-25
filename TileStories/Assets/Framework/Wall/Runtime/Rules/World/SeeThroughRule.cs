// See through, pure: who offers it, where a point falls.
// U-WC2-6b (_world-container.md §19 R10): only the kinds that fit their place (a picture, then and now, an animation; never video, audio, 3D, 360) and only with a spot (w:);
// the piece is drawn on its spot's corners (the 3-point fit, WorldMatchRule), so a point [u, v] of the item lands where the bilinear of those corners says.
using System.Collections.Generic;
using TileStories.Data;
using UnityEngine;

namespace TileStories.Wall
{
    public static class SeeThroughRule
    {
        public static bool Fits(string kind) => string.IsNullOrEmpty(kind) || kind == MediaRecordKinds.Picture || kind == MediaRecordKinds.Animation;

        public static bool Offers(MediaRecord record) =>
            record != null && Fits(record.kind) && WorldMediaRule.Spot(record.world) != null && WorldMediaRule.Verb(record.world) == WorldVerb.Snap;

        public static Vector3 At(IReadOnlyList<Vector3> corners, float u, float v)
        {
            if (corners == null || corners.Count < 4) return Vector3.zero;
            var top = Vector3.Lerp(corners[0], corners[1], u);
            var bottom = Vector3.Lerp(corners[3], corners[2], u);
            return Vector3.Lerp(top, bottom, v);
        }
    }
}
