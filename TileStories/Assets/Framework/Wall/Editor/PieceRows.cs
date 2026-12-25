// A record's size and frame in the world, and its one play.
// Size: width_cm (empty greyed = ArrangeShares.DefaultCm; a piece fitting its place reads «From its place»; a floating one «Place it» in the Scene, WorldSpotScene, writes only width_cm); Frame: By kind (greyed On or Off) · On · Off.
// Play: the ▶ lays the record on the running wall as its verb says (WorldStatesDemo.Record: fits = Placing at its spot, else floating); picks ride on Inherit.PickForTest, LayForTest takes the ▶; the Size branch is fixed at Layout.
using System;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    public static class PieceRows
    {
        public const string SizeRow = "library.all-media.size-in-the-world", FrameRow = "library.all-media.frame-in-the-world";
        public const string SizeLabel = "Size in the world (cm)", FrameLabel = "Frame in the world", FromPlace = "From its place";
        public const string LayWords = "▶ Show it on the Game view";
        public static readonly string[] FrameKeys = { MediaFrames.On, MediaFrames.Off }, FrameNames = { "On", "Off" };

        internal static Func<MediaRecord, bool> LayForTest;

        public static bool Shown(MediaRecord r)
        {
            string verb = r.world?.verb ?? "";
            return verb == "" || verb == MediaWorldVerbs.Fit || verb == MediaWorldVerbs.Float;
        }

        private static bool Fits(MediaRecord r) =>
            WorldSpotRows.AtLayout("size" + MediaRecordRows.KeyOf(r), (r.world?.verb ?? "") != MediaWorldVerbs.Float && WorldMediaRule.Spot(r.world) != null);

        public static string ByKind(MediaRecord r) => WorldMediaRule.Framed(new MediaWorld(), r?.kind == MediaRecordKinds.Model) ? "On" : "Off";

        [EditorRow(SizeRow)]
        private static void DrawSize(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(ctx.Item is MediaRecord r) || !Shown(r)) return;
            r.world ??= new MediaWorld();
            if (Fits(r))
            {
                EditorRowDrawers.Passive(row, FromPlace);
                return;
            }
            var range = row.Range;
            float own = r.world.width_cm > 0 ? r.world.width_cm : WorldCell.Empty;
            float got = Inherit.Number(SizeLabel, own, ArrangeShares.DefaultCm, "the App tab (1.2.8)",
                (float)(range?.Min ?? 3), (float)(range?.Max ?? 500), (float)(range?.Step ?? 1), row.Help);
            if (got != own) r.world.width_cm = WorldCell.IsSet(got) ? got : -1f;
            using (new EditorGUI.IndentLevelScope())
                WorldSpotRows.Modes(r, ctx.Documents?.Config, StandingRows.PictureOf(r, ctx.Documents?.Config));
        }

        [EditorRow(FrameRow)]
        private static void DrawFrame(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(ctx.Item is MediaRecord r) || !Shown(r)) return;
            r.world ??= new MediaWorld();
            string inherited = ByKind(r) == "On" ? MediaFrames.On : MediaFrames.Off;
            string got = Inherit.Choice(FrameLabel, r.world.frame ?? "", inherited, "by its kind", FrameKeys, FrameNames, row.Help);
            if (got != (r.world.frame ?? "")) r.world.frame = got;
        }

        public static void Play(EditorPartContext ctx, EditorIndex.Row row, MediaRecord r)
        {
            if (r == null || !WorldSpotRows.AtLayout("play" + MediaRecordRows.KeyOf(r), Shown(r))) return;
            bool playing = WorldRows.PlayingForTest?.Invoke() ?? Application.isPlaying;
            bool go;
            using (new EditorGUI.IndentLevelScope())
            using (new EditorGUI.DisabledScope(!playing))
                go = EditorRowDrawers.Press(row, playing ? LayWords : WorldRows.PlayFirst, "");
            if (!go || !playing) return;
            if (LayForTest != null) { LayForTest(r); return; }
            var picture = StandingRows.PictureOf(r, ctx.Documents?.Config);
            WorldStatesDemo.Record(UnityEngine.Object.FindFirstObjectByType<WallSession>(), r.world, picture,
                r.kind == MediaRecordKinds.Model ? MediaKind.Model : r.kind == MediaRecordKinds.Video ? MediaKind.Video : MediaKind.Image,
                null, WorldSpotScene.ModelBox(r, ctx.Documents?.Config));
        }
    }
}
