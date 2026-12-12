using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // A record's points with a link (MD-403, 424), pure: every point of a record = its picture's regions ∪ its 360's points ∪ its 3D's
    // points, in that order (All); the address prefix by home (a region → d:, a 360 or 3D point → p:); where a point sits (Where: a box,
    // a moment or span, a direction, a part, a place in the model, or nowhere: a label only); its box and its time; a new id never used.
    public static class MediaPointRule
    {
        public enum Home { Regions, Panorama, Model }
        public enum Place { None, Rect, Time, Direction, Part, At }

        public const string PointIdPrefix = "p";

        // Every point of a record with its home, regions first, then the 360's, then the 3D's (null points left out)
        public static List<(MediaPoint Point, Home Home)> All(MediaRecord record)
        {
            var list = new List<(MediaPoint, Home)>();
            if (record == null) return list;
            foreach (var r in record.regions ?? new List<MediaRegion>()) if (r != null) list.Add((r, Home.Regions));
            foreach (var p in record.panorama?.points ?? new List<MediaPoint>()) if (p != null) list.Add((p, Home.Panorama));
            foreach (var p in record.model?.points ?? new List<MediaPoint>()) if (p != null) list.Add((p, Home.Model));
            return list;
        }

        // The address prefix of a point by its home: a picture's region d:, a 360's or 3D's point p:
        public static string PrefixOf(Home home) => home == Home.Regions ? ShowTarget.Detail : ShowTarget.Point;

        // A record's point by its address prefix and id (null: none)
        public static MediaPoint Find(MediaRecord record, string prefix, string id) =>
            string.IsNullOrEmpty(id) ? null : All(record).FirstOrDefault(x => x.Point.id == id && PrefixOf(x.Home) == prefix).Point;

        // Where a point sits, the first that is set: a box, a moment or span, a part, a place in the model, a direction (a 360's point
        // has yaw and pitch, zero included, so its home decides it), else nowhere (a label only)
        public static Place Where(MediaPoint p, Home home)
        {
            if (p == null) return Place.None;
            if (p.rect != null && p.rect.Length >= 4) return Place.Rect;
            if (p.time != null && p.time.Length >= 1) return Place.Time;
            if (!string.IsNullOrEmpty(p.part)) return Place.Part;
            if (p.at != null && p.at.Length >= 3) return Place.At;
            if (home == Home.Panorama) return Place.Direction;
            return Place.None;
        }

        // A point's box as a Rect (a missing or short one: the whole picture)
        public static Rect RectOf(MediaPoint p)
        {
            var r = p?.rect;
            return r != null && r.Length >= 4 ? new Rect(r[0], r[1], r[2], r[3]) : new Rect(0f, 0f, 1f, 1f);
        }

        // A point's time: (t, t) for a moment, (from, to) for a span (in order), null for none
        public static (float From, float To)? Time(MediaPoint p)
        {
            var t = p?.time;
            if (t == null || t.Length == 0) return null;
            if (t.Length == 1) return (t[0], t[0]);
            return (Mathf.Min(t[0], t[1]), Mathf.Max(t[0], t[1]));
        }

        // A 360's point on its equirectangular picture (the same convention as Card's EquirectRule: the middle of the picture is yaw 0 /
        // pitch 0, a picture twice as wide as it is tall): the direction a picture point (x left to right, y TOP to bottom, both 0-1)
        // looks at, in degrees to 1 decimal, and back
        public static (float Yaw, float Pitch) DirectionOf(Vector2 uv)
        {
            var (yaw, pitch) = Angles(uv);
            return (Round1(yaw), Round1(pitch));
        }

        // The same, unrounded (MD-473): the one core of the equirectangular maths; Card's EquirectRule reads it with y flipped (its v is bottom to top)
        public static (float Yaw, float Pitch) Angles(Vector2 uv) =>
            ((Mathf.Clamp01(uv.x) - 0.5f) * 360f, (0.5f - Mathf.Clamp01(uv.y)) * 180f);

        public static Vector2 UvOf(float yaw, float pitch) =>
            new Vector2(Mathf.Repeat(yaw / 360f + 0.5f, 1f), Mathf.Clamp01(0.5f - pitch / 180f));

        private static float Round1(float v) => Mathf.Round(v * 10f) / 10f;

        // A new 3D/360 point's id: "p" + 6 hex, none of the record's point ids nor an id any of its opens names (a deleted point's id
        // is never given again, so a link that still names it stays broken instead of landing on another point)
        public static string NewId(MediaRecord record, Func<string> random = null)
        {
            var taken = All(record).Select(x => x.Point.id).ToList();
            foreach (string opens in Opens(record))
                foreach (var s in ShowTarget.Parse(opens) ?? new List<ShowTarget.Segment>()) taken.Add(s.Id);
            return FreeId(taken, PointIdPrefix, random);
        }

        // An id of `prefix` + 6 hex that none of `taken` is (`random` is the source of the hex: tests hand a fixed one)
        public static string FreeId(IEnumerable<string> taken, string prefix, Func<string> random = null)
        {
            var used = new HashSet<string>(taken ?? Array.Empty<string>());
            random ??= () => Guid.NewGuid().ToString("N");
            for (int i = 0; i < 64; i++)
            {
                string id = prefix + random().Substring(0, 6);
                if (!used.Contains(id)) return id;
            }
            throw new InvalidOperationException("no free point id");
        }

        // Every non-empty opens of a record with the point (or part) id that holds it: its points', then its 3D parts'
        public static List<(string Point, string Opens)> Links(MediaRecord record)
        {
            var list = new List<(string, string)>();
            if (record == null) return list;
            foreach (var x in All(record))
                if (!string.IsNullOrWhiteSpace(x.Point.opens)) list.Add((x.Point.id, x.Point.opens.Trim()));
            foreach (var part in record.model?.parts ?? new List<MediaPart>())
                if (part != null && !string.IsNullOrWhiteSpace(part.opens)) list.Add((part.id, part.opens.Trim()));
            return list;
        }

        private static IEnumerable<string> Opens(MediaRecord record) => Links(record).Select(l => l.Opens);
    }
}
