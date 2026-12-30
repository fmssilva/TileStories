// The Wall life kit's one entry: Play(recipe, target, cue).
// Returns a handle; content only, never a look. Every client (the wall's templates, Markers' «em destaque», Media, Guide, Time, Stories, Compose, the 1.2.7 demo) calls this; the look is the tokens'.
// The handle joins its session's director clock (EffectDirector.Life); a wall-bound target waits while the wall is lost, an item or a photo plays on.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public static class WallLife
    {
        public const double OriginTop = 0.15;

        public static LifeHandle Play(string recipe, LifeTarget target, string cue = "")
        {
            var r = LifeRecipeRule.Of(recipe);
            if (r == null || target.Session == null || !r.On(target.Kind)) return null;
            var director = EffectDirector.Of(target.Session);
            var shapes = LifeShapes.Of(target.Session);
            var parent = target.WallBound ? target.Session.MarkerSpawnRoot : target.Host;
            if (parent == null) return null;
            var look = LifeLook.Read();
            var h = new LifeHandle(r, target, cue ?? "", parent);
            h.Length = Build(h, shapes, look);
            director.Life.Add(h, director.LastFrame.Motion, look);
            return h;
        }

        public static LifeHandle Play(EffectUse use, string place, WallSession session)
        {
            if (use == null || session == null) return null;
            var r = LifeRecipeRule.Of(use.look) ?? LifeRecipeRule.OfSeed(use.look);
            return r == null ? null : Play(r.Id, TargetOf(use, place, session), use.cue);
        }

        public static LifeTarget TargetOf(EffectUse use, string place, WallSession session)
        {
            string anchor = use?.placement?.anchor ?? "";
            var shapes = LifeShapes.Of(session);
            if (anchor != "" && shapes.Zones.Any(z => z.key == anchor)) return LifeTarget.Zone(session, anchor);
            return string.IsNullOrEmpty(place) ? LifeTarget.Wall(session) : LifeTarget.Place(session, place);
        }

        // R2's light sweep crosses once the reveal is half done
        private const double SweepAtReveal = 0.5;
        // A lamp's pool lies a halo below it, seen from the front half as deep as wide
        private const double PoolDepth = 0.5;

        private static double Build(LifeHandle h, LifeShapes shapes, LifeLook look)
        {
            var t = h.Target;
            var feather = look.EdgeCm;
            var outline = RegionMaskRule.Smooth(shapes.OutlineCm(t), feather);
            if (outline.Count < 3) return 0;
            var box = LifeShapes.Bounds(outline);
            switch (h.Recipe.Id)
            {
                case LifeRecipeRule.Colour:
                {
                    var origin = Origin(box, 0.5);
                    foreach (var (f, region) in Regions(h, outline, feather)) h.Pieces.Add(new SurfacePiece(h, f, region, LifeSurfaceMode.Reveal, origin));
                    foreach (var (shape, cm) in shapes.Roles(t, Painted))
                        foreach (var (f, region) in Regions(h, RegionMaskRule.Clip(RegionMaskRule.Smooth(cm, feather), box.X0, box.Y0, box.X1, box.Y1), feather))
                            h.Pieces.Add(new SurfacePiece(h, f, region, LifeSurfaceMode.Reveal, origin, shape.role));
                    Dust(h, outline, feather, ParticlePiece.Kind.Dust);
                    return look.RevealS;
                }
                case LifeRecipeRule.PaintVivid:
                case LifeRecipeRule.PaintPhoto:
                case LifeRecipeRule.PaintArt:
                    bool plate = h.Recipe.Id != LifeRecipeRule.PaintVivid && t.Plate != null;
                    var top = Origin(box, OriginTop);
                    foreach (var (f, region) in Regions(h, outline, feather))
                    {
                        h.Pieces.Add(new SurfacePiece(h, f, region, plate ? LifeSurfaceMode.Plate : LifeSurfaceMode.Reveal, top, plate ? "" : LifeLook.Vivid, t.Plate));
                        if (!plate) h.Pieces.Add(new LightPiece(h, f, TsLight.WorldShape.Sweep, (region.X0 + region.X1) / 2, (region.Y0 + region.Y1) / 2, region.Width, region.Height, 0, look.RevealS * SweepAtReveal));
                    }
                    return look.RevealS + (plate ? 0 : look.SweepS);
                case LifeRecipeRule.Highlight:
                case LifeRecipeRule.Out:
                {
                    var part = h.Recipe.Id == LifeRecipeRule.Out ? shapes.Roles(t, new[] { LifeRecipeRule.Piece }).Select(x => RegionMaskRule.Smooth(x.Cm, feather)).FirstOrDefault() ?? outline : outline;
                    var pb = LifeShapes.Bounds(part);
                    var f = Frame(h, (pb.X0 + pb.X1) / 2);
                    if (!f.HasPicture && t.WallBound) return 0;
                    var region = RegionMaskRule.Of(part, feather);
                    h.Pieces.Add(new ReliefPiece(h, f, region, RegionMaskRule.Of(part, look.ShadowCm)));
                    if (h.Recipe.Id == LifeRecipeRule.Highlight)
                        h.Pieces.Add(new LightPiece(h, f, TsLight.WorldShape.Sweep, (pb.X0 + pb.X1) / 2, (pb.Y0 + pb.Y1) / 2, pb.X1 - pb.X0, pb.Y1 - pb.Y0, 0, look.EnterS));
                    h.Pieces.Add(new ParticlePiece(h, f, region, ParticlePiece.Kind.Dust));
                    return look.EnterS + look.SweepS;
                }
                case LifeRecipeRule.Lights:
                    foreach (var (f, region) in Regions(h, outline, feather)) h.Pieces.Add(new SurfacePiece(h, f, region, LifeSurfaceMode.Dusk, Origin(box, 0.5)));
                    return Lamps(h, shapes, look, 0);
                case LifeRecipeRule.River:
                {
                    int n = 0;
                    foreach (var (_, cm) in shapes.Roles(t, new[] { LifeRecipeRule.RiverRole, LifeRecipeRule.Sky }))
                        foreach (var (f, region) in Regions(h, RegionMaskRule.Smooth(cm, feather), feather)) { h.Pieces.Add(new SurfacePiece(h, f, region, LifeSurfaceMode.Flow, Origin(box, 0.5))); n++; }
                    return n > 0 ? look.EnterS : 0;
                }
                case LifeRecipeRule.Wind:
                {
                    int n = 0;
                    var roles = shapes.Roles(t, new[] { LifeRecipeRule.Tree, LifeRecipeRule.Sail }).ToList();
                    int trees = roles.Count(r => r.Shape.role == LifeRecipeRule.Tree);
                    foreach (var (shape, raw) in roles)
                    {
                        var cm = RegionMaskRule.Smooth(raw, feather);
                        foreach (var (f, region) in Regions(h, cm, feather)) h.Pieces.Add(new SwayPiece(h, f, region, n++ * GustPhase));
                        if (shape.role == LifeRecipeRule.Tree) Dust(h, cm, feather, ParticlePiece.Kind.Leaves, trees);
                    }
                    return n > 0 ? look.EnterS : 0;
                }
                case LifeRecipeRule.Quake:
                    foreach (var (f, region) in Regions(h, outline, feather)) h.Pieces.Add(new CrackPiece(h, f, region, Origin(box, 0.5)));
                    Dust(h, outline, feather, ParticlePiece.Kind.Dust);
                    Dust(h, outline, feather, ParticlePiece.Kind.Shards);
                    return look.CrackS + look.EnterS;
                case LifeRecipeRule.Dusk:
                    foreach (var (f, region) in Regions(h, outline, feather)) h.Pieces.Add(new SurfacePiece(h, f, region, LifeSurfaceMode.Dusk, Origin(box, 0.5)));
                    return look.EnterS;
                case LifeRecipeRule.Day:
                    foreach (var (f, region) in Regions(h, outline, feather)) h.Pieces.Add(new SurfacePiece(h, f, region, LifeSurfaceMode.Dusk, Origin(box, 0.5)));
                    return look.EnterS + Lamps(h, shapes, look, look.EnterS);
                case LifeRecipeRule.Celebrate:
                    Dust(h, outline, feather, ParticlePiece.Kind.Gold);
                    Dust(h, outline, feather, ParticlePiece.Kind.Shards);
                    return look.EnterS * 2;
            }
            return 0;
        }

        // Each tree or sail sways 1.3 rad after the one before: never in step
        private const float GustPhase = 1.3f;

        // Windows and lamps closer than a halo's width share one halo (its width their span): never more than 2 additive layers a pixel (a halo and a lamp's pool)
        private static double Lamps(LifeHandle h, LifeShapes shapes, LifeLook look, double start)
        {
            var points = new List<(WallPoint P, bool Lamp)>();
            foreach (var (shape, cm) in shapes.Roles(h.Target, new[] { LifeRecipeRule.Window, LifeRecipeRule.Lamp }))
                foreach (var p in cm) points.Add((p, shape.role == LifeRecipeRule.Lamp));
            int i = 0;
            foreach (var group in Groups(points, look.HaloCm * 2))
            {
                var b = LifeShapes.Bounds(group.Select(g => g.P).ToList());
                double x = (b.X0 + b.X1) / 2, y = (b.Y0 + b.Y1) / 2;
                var f = Frame(h, x);
                h.Pieces.Add(new LightPiece(h, f, TsLight.WorldShape.Halo, x, y, b.X1 - b.X0 + look.HaloCm * 2, b.Y1 - b.Y0 + look.HaloCm * 2, i, start));
                if (group.Any(g => g.Lamp))
                    h.Pieces.Add(new LightPiece(h, f, TsLight.WorldShape.Pool, x, b.Y1 + look.HaloCm, Math.Max(look.PoolCm, b.X1 - b.X0), look.PoolCm * PoolDepth, i, start));
                i++;
            }
            return i == 0 ? 0 : i * LifeRecipeRule.StepS(look.LampStepS) + look.EnterS;
        }

        // Single link: a point joins every group it comes within reach of
        public static List<List<(WallPoint P, bool Lamp)>> Groups(List<(WallPoint P, bool Lamp)> points, double reach)
        {
            var groups = new List<List<(WallPoint P, bool Lamp)>>();
            foreach (var p in points)
            {
                var near = groups.Where(g => g.Any(q => Math.Abs(q.P.X - p.P.X) < reach && Math.Abs(q.P.Y - p.P.Y) < reach)).ToList();
                var joined = new List<(WallPoint P, bool Lamp)> { p };
                foreach (var g in near) { joined.AddRange(g); groups.Remove(g); }
                groups.Add(joined);
            }
            return groups.OrderBy(g => g.Min(q => q.P.X)).ToList();
        }

        private static void Dust(LifeHandle h, List<WallPoint> outline, double feather, ParticlePiece.Kind kind, int share = 1)
        {
            var b = LifeShapes.Bounds(outline);
            var f = Frame(h, (b.X0 + b.X1) / 2);
            h.Pieces.Add(new ParticlePiece(h, f, RegionMaskRule.Of(outline, feather), kind, share));
        }

        public static readonly string[] Painted = { LifeRecipeRule.RiverRole, LifeRecipeRule.Sky, LifeRecipeRule.Tree };

        public static Vector4 Origin((double X0, double Y0, double X1, double Y1) box, double fromTop)
        {
            double x = (box.X0 + box.X1) / 2, y = box.Y0 + (box.Y1 - box.Y0) * fromTop;
            double far = Math.Sqrt(Math.Pow(Math.Max(x - box.X0, box.X1 - x), 2) + Math.Pow(Math.Max(y - box.Y0, box.Y1 - y), 2));
            return new Vector4((float)x, (float)y, (float)far, 0f);
        }

        public static LifeFrame Frame(LifeHandle h, double xCm)
        {
            var t = h.Target;
            var f = new LifeFrame { Target = t };
            if (t.WallBound)
            {
                f.Frame = t.Session.Faces.At(xCm);
                var pictures = LifePictures.Of(t.Session);
                f.HasPicture = pictures.Find(xCm, out f.Picture);
            }
            else
            {
                f.Frame = t.Host;
                f.HasPicture = t.Picture != null;
            }
            return f;
        }

        // A region over several pictures: one piece a picture, each cut to its picture with the region's own edges (Clip), overlapping by the feather
        public static IEnumerable<(LifeFrame Frame, RegionMesh Region)> Regions(LifeHandle h, List<WallPoint> outline, double feather)
        {
            if (outline == null || outline.Count < 3) yield break;
            var b = LifeShapes.Bounds(outline);
            if (!h.Target.WallBound)
            {
                yield return (Frame(h, 0), RegionMaskRule.Of(outline, feather));
                yield break;
            }
            var pictures = LifePictures.Of(h.Target.Session);
            var cuts = new SortedSet<double> { b.X0, b.X1 };
            foreach (var p in pictures.Pieces)
            {
                if (p.X0Cm > b.X0 && p.X0Cm < b.X1) cuts.Add(p.X0Cm);
                if (p.X0Cm + p.WCm > b.X0 && p.X0Cm + p.WCm < b.X1) cuts.Add(p.X0Cm + p.WCm);
            }
            var xs = cuts.ToList();
            if (xs.Count == 2)
            {
                var f = Frame(h, (b.X0 + b.X1) / 2);
                if (f.HasPicture) yield return (f, RegionMaskRule.Of(outline, feather));
                yield break;
            }
            for (int i = 0; i + 1 < xs.Count; i++)
            {
                double a = xs[i], c = xs[i + 1];
                var f = Frame(h, (a + c) / 2);
                if (!f.HasPicture) continue;
                double lo = i == 0 ? a : a - feather / 2, hi = i + 2 == xs.Count ? c : c + feather / 2;
                var cut = RegionMaskRule.Clip(outline, lo, b.Y0, hi, b.Y1);
                if (cut.Count >= 3) yield return (f, RegionMaskRule.Of(cut, feather));
            }
        }
    }

    public sealed class LifeClock
    {
        private readonly List<LifeHandle> _handles = new List<LifeHandle>();

        public IReadOnlyList<LifeHandle> Handles => _handles;

        public void Add(LifeHandle h, MotionResolved motion, LifeLook look)
        {
            _handles.Add(h);
            h.Begin(motion, look);
        }

        public void Step(WallLifeFrame frame)
        {
            _handles.RemoveAll(x => x == null || x.Stopped);
            if (_handles.Count == 0) return;
            var look = LifeLook.Read();
            bool lost = !string.IsNullOrEmpty(frame.Suspend);
            foreach (var h in _handles.ToArray())
                if (!lost || !h.WallBound) h.Step(frame.Dt, frame.Motion, look);
        }

        public void StopAll()
        {
            foreach (var h in _handles.ToArray()) h.Stop();
            _handles.Clear();
        }
    }
}
