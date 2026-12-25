// See through's ▶ (1.2.8): a picture seen through on a spot.
// U-WC2-6b: Show lends the layer a stand-in record (a picture, w:<place>, the place's box) and opens the sight at the first value on whatever ground the wall shows
// (live the stand-in camera stands before the place, ShotWidthM across; on the flat wall the photo is framed on the spot); each press steps the amount (Steps: the token's First, then Then), the last closes it and gives the layer its own records back.
using System;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public static class SeeThroughDemo
    {
        public const string Id = "demo-see-through";
        public static readonly float[] Then = { 0.2f, 0.8f };
        public const float ShotWidthM = 1.4f;

        public static float First
        {
            get
            {
                float first = KitTheme.Number(ItemSeeThroughRule.FirstToken);
                return first > 0f ? first : ItemSeeThroughRule.FirstDefault;
            }
        }

        public static float[] Steps => new[] { First, Then[0], Then[1] };

        public static IWorldSight Open { get; private set; }
        public static int Step { get; private set; } = -1;

        private static Func<string, MediaRecord> _own;
        private static WorldLayer _layer;

        public static MediaRecord Record(string place) =>
            new MediaRecord { id = Id, kind = MediaRecordKinds.Picture, world = new MediaWorld { w = WorldMediaRule.SpotPrefix + place } };

        public static IWorldSight Show(WallSession session, string poiId = null, float amount = -1f, Texture picture = null)
        {
            Close();
            var layer = WorldLayer.Of(session);
            string place = WorldStatesDemo.PlaceOf(session, poiId);
            if (layer == null || place == null) return null;
            var record = Record(place);
            _layer = layer;
            _own = layer.Records;
            var own = _own;
            layer.Records = id => id == Id ? record : own?.Invoke(id);
            if (picture == null)
            {
                var pictures = WorldStatesDemo.Pictures(session);
                picture = pictures.Count > 0 ? pictures[0] : Texture2D.grayTexture;
            }
            WorldStatesDemo.Look(session, layer.Place(place), place, DemoView.Front, 1f, 0f, ShotWidthM);
            Open = layer.SeeThrough(Id, picture, amount >= 0f ? amount : First);
            return Open;
        }

        public static bool Next(WallSession session)
        {
            var steps = Steps;
            Step = Open == null ? 0 : Step + 1;
            if (Step >= steps.Length) { Close(); return false; }
            if (Open == null) return Show(session, null, steps[Step]) != null;
            Open.Amount = steps[Step];
            return true;
        }

        public static void Close()
        {
            Open?.Dispose();
            Open = null;
            if (Step >= Then.Length + 1) Step = -1;
            if (_layer != null) _layer.Records = _own;
            _layer = null;
            _own = null;
        }
    }
}
