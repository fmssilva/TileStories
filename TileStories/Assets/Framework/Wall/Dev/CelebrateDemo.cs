// The celebrations on the running wall (1.2.7 Celebration, one press a form).
// A snap form lays a piece on a place (WorldStatesDemo.Placing), waits for its snap, then asks Helpers.Celebrate on the piece's own target (its corners on the wall);
// a goal form asks it on the Screen UI row (WorldLayers.Root); Next or Clear takes it away. Forms: Rim, Re-snap, Seal, Burst, Stars 3, Stars 1, Medal, Confetti.
using System.Collections;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Wall
{
    public static class CelebrateDemo
    {
        public const string Owner = "celebrate-demo", Name = "celebrate-demo";
        public const float SnapWaitS = 3f;

        public static readonly (string Name, CelebrateKind Kind, string Form, int Stars)[] Forms =
        {
            ("Rim", CelebrateKind.Snap, CelebrateRule.Rim, 0), ("Re-snap", CelebrateKind.Resnap, CelebrateRule.Rim, 0),
            ("Seal", CelebrateKind.Snap, CelebrateRule.Seal, 0), ("Burst", CelebrateKind.Snap, CelebrateRule.Burst, 0),
            ("Stars 3", CelebrateKind.Goal, CelebrateRule.Stars, 3), ("Stars 1", CelebrateKind.Goal, CelebrateRule.Stars, 1),
            ("Medal", CelebrateKind.Route, CelebrateRule.Medal, 0), ("Confetti", CelebrateKind.Goal, CelebrateRule.Confetti, 0),
        };

        public static HelperHandle Shown { get; private set; }
        public static WorldPiece Piece { get; private set; }

        public static int Of(string name) => System.Array.FindIndex(Forms, f => f.Name == name);

        public static void Play(WallSession session, int at)
        {
            Clear();
            var form = Forms[at];
            if (form.Kind is CelebrateKind.Snap or CelebrateKind.Resnap) session.StartCoroutine(Snapped(session, form.Kind, form.Form));
            else Goal(session, form.Kind, form.Form, form.Stars);
        }

        public static HelperHandle Goal(WallSession session, CelebrateKind kind, string form, int stars)
        {
            Clear();
            var root = WorldLayers.Root(WorldLayer.Of(session), WorldLayerId.ScreenUi);
            if (root == null) return null;
            var target = HelperTarget.On(root, Name);
            target.Form = form;
            target.Stars = stars;
            target.Next = Clear;
            Shown = Helpers.Celebrate(kind, target, Owner);
            return Shown;
        }

        public static HelperHandle On(WorldPiece piece, CelebrateKind kind, string form)
        {
            Clear();
            piece.View.Party?.Dispose();
            var target = piece.CelebrateTarget(Camera.main);
            target.Host = piece.View.Host;
            target.Name = Name;
            target.Form = form;
            Shown = Helpers.Celebrate(kind, target, Owner);
            return Shown;
        }

        private static IEnumerator Snapped(WallSession session, CelebrateKind kind, string form)
        {
            Piece = Piece != null && Piece.IsSnapped ? Piece : WorldStatesDemo.Placing(session);
            if (Piece == null) yield break;
            float t = Time.realtimeSinceStartup;
            while (Piece != null && !Piece.IsSnapped && Time.realtimeSinceStartup - t < SnapWaitS) yield return null;
            if (Piece != null && Piece.IsSnapped) On(Piece, kind, form);
        }

        public static void Clear()
        {
            Shown?.Dispose();
            Shown = null;
        }
    }
}
