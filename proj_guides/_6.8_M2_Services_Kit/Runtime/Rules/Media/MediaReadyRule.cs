using System.Collections.Generic;

namespace TileStories.Services
{
    // What keeps a record from visitors (the Lab's mediaProblems `what`)
    public enum MediaProblemKind
    {
        // In a pack, not approved
        Approval,
        // It moves, and has no still
        Still,
        // Made by AI from inputs whose rights are unknown
        Rights,
        // A moving wall file (video, layers, sprite) with no code twin
        Twin,
        // A reconstruction with no How we know
        How,
        // Its box lies outside the wall
        Box,
        // Made from inputs for the prototype only (a shipped build only)
        Prototype,
    }

    // Where the check runs: the Editor, the Lab's publish and a development build (Authoring), or a build for visitors (Shipped:
    // the Lab's python build.py --published), which also refuses the prototype's records
    public enum MediaStage
    {
        Authoring,
        Shipped,
    }

    // The wall's size in its units (the Lab's D.wall.plane {w, h}): a box must lie inside it
    public readonly struct WallPlane
    {
        public readonly float W;
        public readonly float H;

        public WallPlane(float w, float h)
        {
            W = w;
            H = h;
        }
    }

    // One problem: the record and what is wrong, and its Editor line, which names the record ("Azulejo arch (a stand-in): In review,
    // not approved"), never its id
    public sealed class MediaProblem
    {
        public readonly string Id;
        public readonly string Name;
        public readonly MediaProblemKind Kind;
        public readonly string Line;

        public MediaProblem(string id, string name, MediaProblemKind kind, string line)
        {
            Id = id;
            Name = name;
            Kind = kind;
            Line = line;
        }
    }

    // Media validation (the Lab's core/media.js mediaProblems and mediaProtoOnly; tools/media_check.js; Unity's MediaReadyRule, the
    // Editor's Ready for visitors line on 5.1 and the build check): only approved records with their stills ship. A record in no pack is
    // never a problem. The Editor warns; a build for visitors fails on any. Pure: the records, the library, the wall and the stage are
    // arguments.
    public static class MediaReadyRule
    {
        // The problems of `records`, in order ([] = ready). `library` is every record of the wall (a still or an input may live in
        // another home); `plane` is the wall's size, or null to skip the box check
        public static List<MediaProblem> Problems(IReadOnlyList<MediaRecord> records, IReadOnlyList<MediaRecord> library, WallPlane? plane,
            MediaStage stage)
        {
            var result = new List<MediaProblem>();
            library = library ?? records;
            foreach (var r in records ?? new MediaRecord[0])
            {
                if (r == null || r.tier == MediaVocabulary.TierNone) continue;
                void Add(MediaProblemKind kind, string line) => result.Add(new MediaProblem(r.id, r.name, kind, r.name + ": " + line));
                if (r.review != MediaVocabulary.Approved)
                    Add(MediaProblemKind.Approval, (IsReviewState(r.review) ? MediaVocabulary.WordOf(MediaVocabulary.Review, r.review) : "Not reviewed") + ", not approved");
                if (r.moves && MediaLibraryRule.Find(library, r.still) == null)
                    Add(MediaProblemKind.Still, "it moves, and has no still");
                if (MediaLabelRule.Ai(r).Used && r.input_rights == MediaVocabulary.RightsUnknown)
                    Add(MediaProblemKind.Rights, "made by AI from inputs whose rights are unknown");
                if (r.moves && Contains(MediaVocabulary.TwinKinds, r.kind) && string.IsNullOrEmpty(r.fallback))
                    Add(MediaProblemKind.Twin, "it moves on the wall and has no code twin");
                if (MediaLabelRule.IsReconstruction(r) && MediaCreditRule.Blank(r.evidence.how))
                    Add(MediaProblemKind.How, "a reconstruction with no How we know");
                if (plane.HasValue && OutsideWall(r.fits?.box, plane.Value))
                    Add(MediaProblemKind.Box, "its box lies outside the wall");
                if (stage == MediaStage.Shipped && ProtoOnly(r, library))
                    Add(MediaProblemKind.Prototype, "made from inputs for the prototype only (an open licence the shipped wall does not use: the museum's own photos replace them)");
            }
            return result;
        }

        public static List<MediaProblem> Problems(IReadOnlyList<MediaRecord> records, WallPlane? plane, MediaStage stage) =>
            Problems(records, records, plane, stage);

        // For the prototype only (call 117 b): its own inputs' rights say so, or a record it was made from does (one step: a record
        // named in its make.inputs)
        public static bool ProtoOnly(MediaRecord r, IReadOnlyList<MediaRecord> library)
        {
            if (r == null) return false;
            if (r.input_rights == MediaVocabulary.RightsPrototype) return true;
            foreach (var input in r.make?.inputs ?? new List<string>())
            {
                var q = MediaLibraryRule.Find(library, input);
                if (q != null && q != r && q.input_rights == MediaVocabulary.RightsPrototype) return true;
            }
            return false;
        }

        // A box of four numbers outside the wall, or empty or inverted; a box with fewer than four numbers is no box (the Lab's)
        private static bool OutsideWall(List<float> b, WallPlane p) =>
            b != null && b.Count >= 4 && (b[0] < 0 || b[1] < 0 || b[2] > p.W || b[3] > p.H || b[2] <= b[0] || b[3] <= b[1]);

        private static bool IsReviewState(string review)
        {
            foreach (var x in MediaVocabulary.Review)
                if (x.Id == review) return true;
            return false;
        }

        private static bool Contains(IReadOnlyList<string> list, string v)
        {
            foreach (var x in list)
                if (x == v) return true;
            return false;
        }
    }
}
