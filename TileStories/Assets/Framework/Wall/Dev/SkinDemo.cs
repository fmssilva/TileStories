// The skin stage: each world-container look staged where its value shows.
// 1.2.8 › Skin's ▶ per token (U-WC2-7) and the skin option prints: the frames (FrameCase: the place's own snapped + 2 floats, one chosen, no placeholders, FrameM across), the ghost through the wall and the shadow 60 cm out (45°), the move arrows, the panel's chevron at the edge (EdgeOffM off screen) and squeezed (SqueezeOffM), See through framed on its spot (SpotShare of the width), a flight's trail, the figure's light (the visitor figure, way left).
// Dev only: Show(part) one part over the place in view (WorldStatesDemo, SeeThroughDemo); nothing written to the wall's data.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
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

        public static readonly WorldStatesDemo.AtOnceCase FrameCase = new("skin-frame", 2, true);
        public const float CloseM = 0.7f, FrameM = 0.8f, EdgeOffM = 1f, SqueezeOffM = 3.6f, SpotShare = 0.55f, SpotFallbackM = 0.2f;

        public static int At { get; private set; } = -1;

        public static Part Next(WallSession session)
        {
            At = (At + 1) % Parts.Length;
            Show(session, Parts[At].Part);
            return Parts[At].Part;
        }

        public static List<WorldPiece> Show(WallSession session, Part part, string poiId = null)
        {
            SeeThroughDemo.Close();
            WorldLayer.Of(session)?.Chosen.Clear();
            if (WorldStatesDemo.TurnedAway) WorldStatesDemo.TurnAway(session, false);
            WorldStatesDemo.Reset(session);
            poiId ??= WorldStatesDemo.PlaceOf(session);
            var laid = new List<WorldPiece>();
            var layer = WorldLayer.Of(session);
            if (layer == null || poiId == null) return laid;
            switch (part)
            {
                case Part.Frame:
                    WorldStatesDemo.AtOnce(session, FrameCase, poiId, DemoView.Front);
                    WorldStatesDemo.Look(session, layer.Place(poiId), poiId, DemoView.Front, widthM: FrameM);
                    laid.AddRange(WorldStatesDemo.AtOncePieces);
                    break;
                case Part.Ghost:
                    laid.Add(WorldStatesDemo.Handling(session, DemoView.Left45, true, poiId, DemoDepth.Through));
                    break;
                case Part.Shadow:
                    laid.Add(WorldStatesDemo.Handling(session, DemoView.Left45, true, poiId, DemoDepth.Front));
                    break;
                case Part.Arrows:
                    laid.Add(WorldStatesDemo.Handling(session, DemoView.Front, false, poiId, DemoDepth.Front, arrows: true));
                    break;
                case Part.Edge:
                case Part.Squeeze:
                    layer.Place(poiId).Open(WorldClasses.Panel, null, WallPanelDemo.Card(session, poiId));
                    WorldStatesDemo.Look(session, layer.Place(poiId), poiId, DemoView.Front, widthM: CloseM * 2f, slideM: CloseM + (part == Part.Edge ? EdgeOffM : SqueezeOffM));
                    break;
                case Part.SeeThrough:
                    SeeThroughDemo.Show(session, poiId);
                    var spot = layer.Sights.LastOrDefault()?.Corners;
                    float spotM = spot != null && spot.Length > 1 ? Vector3.Distance(spot[0], spot[1]) : SpotFallbackM;
                    WorldStatesDemo.Look(session, layer.Place(poiId), poiId, DemoView.Front, widthM: spotM / SpotShare);
                    break;
                case Part.Trail:
                    laid.Add(WorldStatesDemo.Placing(session, poiId));
                    WorldStatesDemo.Look(session, layer.Place(poiId), poiId, DemoView.Front, widthM: CloseM);
                    break;
                case Part.Figure:
                    laid.AddRange(WorldStatesDemo.Walk(session, WorldStatesDemo.VisitorStep.Left, poiId) ?? new List<WorldPiece>());
                    break;
            }
            laid.RemoveAll(p => p == null);
            return laid;
        }

        public static Part Of(string token) => Parts.First(p => p.Tokens.Contains(token)).Part;
    }
}
