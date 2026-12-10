using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;

namespace TileStories.Card
{
    // A picture's named detail as a rectangle (DC-212; the Lab's guide/focus.js cueAt): x, y, w, h as fractions 0-1 of the natural picture.
    //   - A drag from one corner to the other gives the box between them, inside the picture, at least MinSide on each side, rounded to
    //     3 decimals (the Lab's draw: press, drag, let go).
    //   - A box moved or resized stays inside the picture and keeps the minimum.
    //   - A new detail's id: "d" + 6 hex, never one the picture had (a deleted detail's id is never given again, so a cue that still names
    //     it stays "missing" instead of landing on another detail).
    //   - Where a detail of the natural picture shows on its frame: the card fills a frame by scale-and-crop, centred (Media.uss
    //     .card-image__picture), so the part of the picture outside the frame is cut.
    // Pure.
    public static class RegionRectRule
    {
        public const float MinSide = 0.04f;
        public const int Decimals = 3;
        public const string IdPrefix = "d";

        // The box between two points of the picture (0-1), clamped, at least MinSide, rounded
        public static Rect FromDrag(Vector2 from, Vector2 to)
        {
            float x0 = Mathf.Clamp01(from.x), y0 = Mathf.Clamp01(from.y), x1 = Mathf.Clamp01(to.x), y1 = Mathf.Clamp01(to.y);
            return Clean(new Rect(Mathf.Min(x0, x1), Mathf.Min(y0, y1), Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)));
        }

        // A box kept inside the picture: each side at least MinSide (at most 1), moved back inside, rounded
        public static Rect Clean(Rect r)
        {
            float w = Mathf.Clamp(Round(r.width), MinSide, 1f), h = Mathf.Clamp(Round(r.height), MinSide, 1f);
            float x = Mathf.Clamp(Round(r.x), 0f, 1f - w), y = Mathf.Clamp(Round(r.y), 0f, 1f - h);
            return new Rect(Round(x), Round(y), w, h);
        }

        public static float Round(float v) => (float)Math.Round(v, Decimals, MidpointRounding.AwayFromZero);

        // A region's stored rect as a Rect (a missing or short one: the whole picture), and back
        public static Rect Of(MediaRegion region)
        {
            var r = region?.rect;
            return r != null && r.Length >= 4 ? new Rect(r[0], r[1], r[2], r[3]) : new Rect(0f, 0f, 1f, 1f);
        }

        public static float[] Stored(Rect r)
        {
            var c = Clean(r);
            return new[] { c.x, c.y, c.width, c.height };
        }

        // A new detail's id: none of the given ones (`random` is the source of the hex: tests hand a fixed one)
        public static string NewId(IEnumerable<string> taken, Func<string> random = null)
        {
            var used = new HashSet<string>(taken ?? Array.Empty<string>());
            random ??= () => Guid.NewGuid().ToString("N");
            for (int i = 0; i < 64; i++)
            {
                string id = IdPrefix + random().Substring(0, 6);
                if (!used.Contains(id)) return id;
            }
            throw new InvalidOperationException("no free detail id");
        }

        // Where a detail of the natural picture sits on a frame the picture fills by scale-and-crop, centred (0-1 of the frame; the
        // part outside the frame is cut, so the box may reach past 0-1). pictureAspect, frameAspect: width / height
        public static Rect InFrame(Rect natural, float pictureAspect, float frameAspect)
        {
            if (pictureAspect <= 0f || frameAspect <= 0f) return natural;
            float shownW = 1f, shownH = 1f;
            // - a picture wider than its frame shows the middle of its width, a taller one the middle of its height
            if (pictureAspect > frameAspect) shownW = frameAspect / pictureAspect;
            else shownH = pictureAspect / frameAspect;
            float offX = (1f - shownW) / 2f, offY = (1f - shownH) / 2f;
            return new Rect((natural.x - offX) / shownW, (natural.y - offY) / shownH, natural.width / shownW, natural.height / shownH);
        }
    }
}
