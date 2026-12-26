// The skin stage: each world-container look staged like its mockup cell.
// 1.2.8 › Skin's ▶ per token and the skin option prints (U-WC2-7, staged again U-WC2-7b): the place's item page open in the world (Media's own page, PagePlace.World; its head and panel are the layer's Top and Dock rows) over the wall, the part framed on the free area's centre at its mockup's share (Shares; DemoViewRule.Frame; on the flat wall its Look, then a few pans, as Toward's Aim: one pan is not exact); the panel's chevron at the edge and squeezed stay the wall panel's (EdgeGuideRule serves no piece).
// Ghost, shadow and arrows: the piece square to the wall, 30 cm behind it or 60 cm before it (Out), framed again on the seated piece's own size (a place's real box can be smaller), as m8/m7. Dev only: Show(part) on the place in view, Painting first (the mockups' place); Close puts the page and its rows away; nothing written to the wall's data. The paged parts stand on a place holding a picture (the one with most printed wall around it), framed again once the page's rows lay out (Reframe); edge and squeeze slide on the flat photo, never past it (FlatSlide).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Wall
{
    public static class SkinDemo
    {
        public enum Part { Frame, Ghost, Shadow, Arrows, Edge, Squeeze, SeeThrough, Trail, Figure }

        public static readonly (Part Part, string Name, string[] Tokens)[] Parts =
        {
            (Part.Frame, "Frame in the world", new[] { PieceFrameRule.RimToken, PieceFrameRule.UnderToken, PieceFrameRule.RunToken, PieceFrameRule.RunChosenToken, PieceFrameRule.LapToken, PieceFrameRule.LapChosenToken, PieceFrameRule.HaloToken, ShowFrameRule.PieceRimChosenToken }),
            (Part.Ghost, "Ghost through the wall", new[] { WorldPiece.GhostToken }),
            (Part.Shadow, "Shadow with depth", new[] { PieceTransformRule.ShadowGrowToken }),
            (Part.Arrows, "Move arrows", new[] { WorldPiece.GizmoAlphaToken }),
            (Part.Edge, "Chevron at the edge", new[] { EdgeGuideRule.EdgeChevronToken }),
            (Part.Squeeze, "Panel squeezed at the edge", new[] { EdgeGuideRule.SqueezeMinToken }),
            (Part.SeeThrough, "See through", new[] { ItemSeeThroughRule.FirstToken }),
            (Part.Trail, "Flight trail", new[] { "--ts-comet-glow-alpha", "--ts-comet-glow-width" }),
            (Part.Figure, "Figure's light", new[] { HelperBody.LightToken }),
        };

        public static readonly IReadOnlyDictionary<Part, float> Shares = new Dictionary<Part, float>
        {
            [Part.Frame] = 0.8f, [Part.Ghost] = 0.45f, [Part.Shadow] = 0.8f, [Part.Arrows] = 0.62f, [Part.SeeThrough] = 0.6f, [Part.Trail] = 0.45f,
        };

        public static readonly WorldStatesDemo.AtOnceCase FrameCase = new("skin-frame", 2, true);
        public const string Painting = "painting";
        private const int PanSteps = 6;
        public const float CloseM = 0.7f, EdgeOffM = 1f, SqueezeOffM = 3.6f, SpotFallbackM = 0.2f, GalleryWidths = 2.4f;

        public static int At { get; private set; } = -1;
        public static TsItemPage Page { get; private set; }
        private static readonly List<Action> Rows = new();
        private static string _place;

        public static Part Next(WallSession session)
        {
            At = (At + 1) % Parts.Length;
            Show(session, Parts[At].Part);
            return Parts[At].Part;
        }

        public static bool Paged(Part part) => part != Part.Edge && part != Part.Squeeze;

        public static List<WorldPiece> Show(WallSession session, Part part, string poiId = null)
        {
            Close(session);
            WorldLayer.Of(session)?.Chosen.Clear();
            if (WorldStatesDemo.TurnedAway) WorldStatesDemo.TurnAway(session, false);
            WorldStatesDemo.Reset(session);
            poiId ??= WorldStatesDemo.PlaceOf(session, Painting);
            var laid = new List<WorldPiece>();
            var layer = WorldLayer.Of(session);
            if (layer == null || poiId == null) return laid;
            var shown = Paged(part) ? PictureOf(session, layer, poiId) : null;
            if (shown != null) poiId = shown.Value.Place;
            _place = poiId;
            var group = layer.Place(poiId);
            if (shown != null) OpenPage(session, layer, shown.Value.Set, shown.Value.Item);
            switch (part)
            {
                case Part.Frame:
                    WorldStatesDemo.AtOnce(session, FrameCase, poiId, DemoView.Front);
                    laid.AddRange(WorldStatesDemo.AtOncePieces);
                    break;
                case Part.Ghost:
                    laid.Add(Out(WorldStatesDemo.Handling(session, DemoView.Front, false, poiId), DemoViewRule.BehindM, false, p => Frame(session, layer, group, poiId, part, Shares[part], p.Item?.SizeM)));
                    break;
                case Part.Shadow:
                    laid.Add(Out(WorldStatesDemo.Handling(session, DemoView.Front, false, poiId), DemoViewRule.FrontM, false, p => Frame(session, layer, group, poiId, part, Shares[part], p.Item?.SizeM)));
                    break;
                case Part.Arrows:
                    laid.Add(Out(WorldStatesDemo.Handling(session, DemoView.Front, false, poiId), DemoViewRule.FrontM, true, p => Frame(session, layer, group, poiId, part, Shares[part], p.Item?.SizeM)));
                    break;
                case Part.Edge:
                case Part.Squeeze:
                    group.Open(WorldClasses.Panel, null, WallPanelDemo.Card(session, poiId));
                    float slideM = CloseM + (part == Part.Edge ? EdgeOffM : SqueezeOffM);
                    if (Flat() is FlatWallView flatWall && SpotOf(group, poiId) is var (at, right, up)) FlatSlide(flatWall, at, right, up, CloseM * 2f / DemoViewRule.Fill, slideM);
                    else WorldStatesDemo.Look(session, group, poiId, DemoView.Front, widthM: CloseM * 2f, slideM: slideM);
                    break;
                case Part.SeeThrough:
                    SeeThroughDemo.Show(session, poiId);
                    break;
                case Part.Trail:
                    laid.Add(WorldStatesDemo.Placing(session, poiId));
                    break;
                case Part.Figure:
                    laid.AddRange(WorldStatesDemo.Walk(session, WorldStatesDemo.VisitorStep.Left, poiId) ?? new List<WorldPiece>());
                    break;
            }
            if (WorldStatesDemo.DemoDock != null && Page != null) WorldStatesDemo.DemoDock.style.visibility = Visibility.Hidden;
            if (Shares.TryGetValue(part, out float share)) Frame(session, layer, group, poiId, part, share);
            laid.RemoveAll(p => p == null);
            return laid;
        }

        private static WorldPiece Out(WorldPiece piece, float depthM, bool arrows, Action<WorldPiece> seated)
        {
            if (piece == null) return null;
            void Seat(WorldPiece p)
            {
                p.Snapped -= Seat;
                p.SetPose(PiecePose.Auto.With(depth: depthM));
                if (arrows) p.OpenGizmo();
                seated(p);
            }
            piece.Snapped += Seat;
            return piece;
        }

        private static void Frame(WallSession session, WorldLayer layer, PlaceWorldGroup group, string poiId, Part part, float share, Vector2? sizeM = null)
        {
            var cam = Camera.main;
            if (cam == null) return;
            var f = ScreenFrame.Of(cam);
            var area = layer.FreeArea(f);
            var free = new Rect((float)(area.L / f.W), (float)(area.T / f.H), (float)(area.W / f.W), (float)(area.H / f.H));
            float widthM = (float)WorldItem.DefaultWidthM, aspect = 0.75f;
            var target = SpotOf(group, poiId);
            if (part == Part.SeeThrough && (SeeThroughDemo.Open as SeeThroughView ?? layer.Sights.LastOrDefault())?.Corners is Vector3[] spot && spot.Length > 3)
            {
                target = ((spot[0] + spot[1] + spot[2] + spot[3]) / 4f, (spot[1] - spot[0]).normalized, (spot[0] - spot[3]).normalized);
                widthM = Vector3.Distance(spot[0], spot[1]);
                aspect = Vector3.Distance(spot[1], spot[2]) / Mathf.Max(1e-4f, widthM);
            }
            else if (part == Part.Frame) widthM *= GalleryWidths;
            else if (sizeM is Vector2 own && own.x > 0f) (widthM, aspect) = (own.x, own.y / own.x);
            var (fill, raise) = DemoViewRule.Frame(free, share, aspect, (float)(f.W / f.H));
            if (Flat() is not FlatWallView flat)
            {
                float depthM = part == Part.Shadow || part == Part.Arrows ? DemoViewRule.FrontM : 0f;
                WorldStatesDemo.Look(session, group, poiId, DemoView.Front, 1f, depthM, widthM, 0f, fill, raise, fillWall: true);
                return;
            }
            if (target is not var (centre, right, up)) return;
            FlatLook(flat, centre, right, up, widthM / fill);
            var want = new Vector2((free.x + free.width / 2f) * Screen.width, (1f - free.y - free.height / 2f) * Screen.height);
            for (int i = 0; i < PanSteps; i++) flat.Pan(want - (Vector2)cam.WorldToScreenPoint(centre));
        }

        private static FlatWallView Flat() => Camera.main != null && Camera.main.orthographic ? UnityEngine.Object.FindFirstObjectByType<FlatWallView>() : null;

        private static (Vector3 Centre, Vector3 Right, Vector3 Up)? SpotOf(PlaceWorldGroup group, string poiId)
        {
            var spot = group.Spot(poiId, Vector2.one * (float)WorldItem.DefaultWidthM)?.Invoke();
            if (spot == null || spot.Length < 4) return null;
            return ((spot[0] + spot[1] + spot[2] + spot[3]) / 4f, (spot[1] - spot[0]).normalized, (spot[0] - spot[3]).normalized);
        }

        private static void FlatSlide(FlatWallView flat, Vector3 at, Vector3 right, Vector3 up, float seenM, float slideM)
        {
            var photo = flat.Photo;
            var root = flat.transform.parent;
            if (photo == null || root == null) { FlatLook(flat, at - right * slideM, right, up, seenM); return; }
            var b = photo.localBounds;
            var lo = new Vector2(float.MaxValue, float.MaxValue);
            var hi = new Vector2(float.MinValue, float.MinValue);
            foreach (var c in new[] { b.min, b.max, new Vector3(b.min.x, b.max.y, 0f), new Vector3(b.max.x, b.min.y, 0f) })
            {
                var q = (Vector2)root.InverseTransformPoint(photo.transform.TransformPoint(c));
                lo = Vector2.Min(lo, q);
                hi = Vector2.Max(hi, q);
            }
            var a = (Vector3)root.InverseTransformPoint(at);
            float dir = -Mathf.Sign(root.InverseTransformDirection(right).x);
            float Room(float d) => d < 0 ? a.x - lo.x : hi.x - a.x;
            float off = slideM - seenM / 2f, least = seenM / FlatWallRule.MaxZoom;
            if (Room(dir) < off + least && Room(-dir) > Room(dir)) dir = -dir;
            float aspect = flat.ViewCamera != null ? flat.ViewCamera.aspect : 0.5f;
            float seen = Mathf.Max(least, Mathf.Min(seenM, Room(dir) - off, (hi.y - lo.y) * aspect));
            float halfH = seen / aspect / 2f;
            var centre = new Vector3(a.x + dir * (off + seen / 2f), Mathf.Clamp(a.y, lo.y + halfH, hi.y - halfH), a.z);
            FlatLook(flat, root.TransformPoint(centre), right, up, seen);
        }

        private static void FlatLook(FlatWallView flat, Vector3 centre, Vector3 right, Vector3 up, float seenWidthM)
        {
            float half = seenWidthM * FlatWallRule.SpotShare / 2f;
            flat.Look(new[] { centre - right * half + up * 0.01f, centre + right * half + up * 0.01f, centre + right * half - up * 0.01f, centre - right * half - up * 0.01f });
        }

        private static (string Place, MediaSet Set, MediaRecord Item)? PictureOf(WallSession session, WorldLayer layer, string poiId)
        {
            var media = MediaService.Of(session);
            if (media == null || MediaPageMount.Current == null) return null;
            (string, MediaSet, MediaRecord)? best = null;
            float room = float.MinValue;
            foreach (var place in new[] { poiId }.Concat(session.SpawnedMarkers.Where(m => m != null).Select(m => m.PoiId)).Distinct())
            {
                var set = media.SetOf(MediaSet.PlacePrefix + place);
                var item = set?.Items.FirstOrDefault(r => r != null && r.kind == MediaRecordKinds.Picture);
                if (item == null) continue;
                if (place == poiId) return (place, set, item);
                float around = SpotOf(layer.Place(place), place) is var (at, _, _) && WorldStatesDemo.PrintedSpan(at) is var (top, bottom) ? Mathf.Min(top, bottom) : 0f;
                if (best == null || around > room) (best, room) = ((place, set, item), around);
            }
            return best;
        }

        private static void OpenPage(WallSession session, WorldLayer layer, MediaSet set, MediaRecord item)
        {
            var media = MediaService.Of(session);
            if (!media.Open(set, item.id, new MediaOrigin(set.Subject))) return;
            Page = MediaPageMount.Current.Page?.Item;
            if (Page == null) return;
            Page.LayItem = _ => new Nothing();
            Page.SetPlace(PagePlace.World);
            var page = Page;
            Rows.Add(layer.Add(WorldRow.Top, () => ScreenFrame.RectOf(page.View.Bar)));
            Rows.Add(layer.Add(WorldRow.Dock, () => Union(page.Panel.Root, page.Commands, page.ItemBar)));
        }

        private static ScreenRect? Union(params VisualElement[] parts)
        {
            double l = double.MaxValue, t = double.MaxValue, r = double.MinValue, b = double.MinValue;
            foreach (var part in parts)
            {
                if (part == null || part.resolvedStyle.display == DisplayStyle.None || ScreenFrame.RectOf(part) is not ScreenRect rect || rect.W <= 0 || rect.H <= 0) continue;
                l = Math.Min(l, rect.L);
                t = Math.Min(t, rect.T);
                r = Math.Max(r, rect.L + rect.W);
                b = Math.Max(b, rect.T + rect.H);
            }
            return r > l && b > t ? new ScreenRect(l, t, r - l, b - t) : null;
        }

        public static void Reframe(WallSession session, Part part, string poiId = null)
        {
            var layer = WorldLayer.Of(session);
            poiId ??= _place ?? WorldStatesDemo.PlaceOf(session, Painting);
            if (layer != null && poiId != null && Shares.TryGetValue(part, out float share)) Frame(session, layer, layer.Place(poiId), poiId, part, share);
        }

        public static void Close(WallSession session)
        {
            SeeThroughDemo.Close();
            foreach (var undo in Rows) undo?.Invoke();
            Rows.Clear();
            if (Page != null)
            {
                Page.LayItem = null;
                Page = null;
                var media = MediaService.Of(session);
                if (media != null && media.IsOpen) media.Close();
            }
        }

        public static Part Of(string token) => Parts.First(p => p.Tokens.Contains(token)).Part;

        private sealed class Nothing : IDisposable
        {
            public void Dispose() { }
        }
    }
}
