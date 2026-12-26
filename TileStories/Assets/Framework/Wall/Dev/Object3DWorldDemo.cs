// 3D in the world ▶: a model's item page on the wall.
// Each press a step (Steps): floating on its ring, snapped by 3 points (the 4th pair's error: ErrorCm), turned 120° by the visitor, Full, Reduce motion (no fly, no spin), closed.
// The stand-ins are the framework arch (`default:azulejo_arch`) at the place, Media's records lent for the run and given back at Closed; the page is put in the world by its skeleton.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Wall
{
    public static class Object3DWorldDemo
    {
        public static readonly string[] Steps = { "Floating on its ring", "Snapped by 3 points", "Turned 120°", "Full", "Reduce motion", "Closed" };
        public const string Arch = "default:azulejo_arch", Floats = "m_arch-floats", Snaps = "m_arch-snaps";
        public const float TurnDeg = 120f, FourthOffM = 0.004f;
        public const int Reduced = 4;
        public static int Step { get; private set; } = -1;
        public static double? ErrorCm { get; private set; }
        public static TsItemPage Page => MediaPageMount.Current?.Page?.Item;

        private static List<MediaRecord> _own;
        private static MediaSet _set;
        private static string _place;
        private static MotionLevel? _motionWas;

        public static string Next(WallSession session)
        {
            int next = Step + 1 >= Steps.Length ? 0 : Step + 1;
            return Show(session, next) ? Steps[Step] : "";
        }

        public static bool Show(WallSession session, int step)
        {
            var media = MediaService.Of(session);
            if (media == null || MediaPageMount.Current == null) return false;
            Step = step;
            Unreduce();
            switch (step)
            {
                case 0: return Open(session, media, Floats);
                case 1: return Open(session, media, Snaps);
                case 2:
                    var piece = WorldLayer.Of(session)?.PieceOf(Snaps);
                    if (piece == null) return false;
                    piece.SetPose(PiecePose.Auto.With(tilt: Quaternion.AngleAxis(TurnDeg, Vector3.up)));
                    return true;
                case 3:
                    if (Page == null) return false;
                    Page.LeaveState();
                    Page.ToggleFull();
                    return true;
                case Reduced:
                    Page?.LeaveState();
                    _motionWas = ThemeController.Motion;
                    ThemeController.SetMotion(MotionLevel.Reduced, ThemeController.ReduceCut);
                    return Open(session, media, Floats);
                default:
                    Close(session);
                    return true;
            }
        }

        public static void Close(WallSession session)
        {
            Unreduce();
            var media = MediaService.Of(session);
            if (media != null && media.IsOpen) media.Close();
            if (media != null && _own != null) media.UseRecords(_own);
            _own = null;
            _set = null;
            _place = null;
            ErrorCm = null;
            Step = -1;
        }

        private static void Unreduce()
        {
            if (_motionWas is not MotionLevel was) return;
            ThemeController.SetMotion(was, ThemeController.ReduceCut);
            _motionWas = null;
        }

        private static bool Open(WallSession session, MediaService media, string id)
        {
            if (_set == null && !Stage(session, media)) return false;
            if (media.IsOpen) media.Close();
            if (!media.Open(_set, id, new MediaOrigin("poi:" + _place))) return false;
            Page?.SetPlace(PagePlace.World);
            return Page != null && Page.Place == PagePlace.World;
        }

        private static bool Stage(WallSession session, MediaService media)
        {
            _place = WorldStatesDemo.PlaceOf(session);
            var poi = session.Config?.pois?.Find(p => p != null && p.id == _place);
            var models = WorldLayer.Of(session)?.Models?.Invoke();
            if (poi?.position == null || models == null) return false;
            var prefab = models.Load<GameObject>(Arch);
            var box = Object3DContent.BoundsOf(prefab);
            if (prefab != null) models.Release(Arch);
            if (box is not Bounds b) return false;
            var snaps = Record(Snaps, new MediaWorld { verb = MediaWorldVerbs.Fit, w = WorldMediaRule.Address(_place), match = Pairs(poi, b) });
            ErrorCm = WorldMatchRule.ErrorCm(snaps.world.match, 1);
            var standIns = new List<MediaRecord> { Record(Floats, new MediaWorld { verb = MediaWorldVerbs.Float }), snaps };
            _own = media.Records.ToList();
            media.UseRecords(_own.Concat(standIns).ToList());
            _set = new MediaSet(MediaSet.PlacePrefix + _place, standIns);
            return true;
        }

        private static MediaRecord Record(string id, MediaWorld world) => new()
        {
            id = id, kind = MediaRecordKinds.Model, file = Arch, name = "The tiled arch", world = world, model = new MediaModel { size_m = 0.5f },
        };

        // The arch's back face on the place, upright, half a metre on its largest side; 3 corners solve, a 4th 4 mm off only measures
        private static List<MediaMatch> Pairs(POIData poi, Bounds b)
        {
            float s = 0.5f / Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
            var at = new Vector3(poi.position.x, poi.position.y, poi.position.z);
            var m = new WorldMatch(at - new Vector3(b.center.x, b.center.y, b.max.z) * s, Quaternion.identity, s);
            Vector3 lo = b.min, hi = b.max;
            var pairs = new List<MediaMatch>();
            foreach (var p in new[] { new Vector3(lo.x, lo.y, hi.z), new Vector3(hi.x, lo.y, hi.z), new Vector3(lo.x, hi.y, hi.z) })
                pairs.Add(Pair(p, m.Apply(p)));
            var fourth = new Vector3(hi.x, hi.y, hi.z);
            pairs.Add(Pair(fourth, m.Apply(fourth) + new Vector3(FourthOffM, 0f, 0f)));
            return pairs;
        }

        private static MediaMatch Pair(Vector3 item, Vector3 wall) => new() { item = new[] { item.x, item.y, item.z }, wall = new[] { wall.x, wall.y, wall.z } };
    }
}
