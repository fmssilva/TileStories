namespace TileStories.Services
{
    // The ladder's rungs: the file, its code twin, its still, or nothing (the Lab's mediaRung "file" | "twin" | "still" | "hidden")
    public enum MediaRungKind
    {
        File,
        Twin,
        Still,
        Hidden,
    }

    // What a use's moment knows (the Lab's mediaRung ctx). The motion comes from the profile: Reduce and Calm are
    // MotionRule.LevelOf(resolved) == Reduced / Calm, never decided by the view
    public sealed class MediaRungContext
    {
        // The Editor's review plays a take that is not approved yet
        public bool Preview;
        // The phone's tier (0 = a tier 0 phone: the code look)
        public int Tier = 2;
        public bool Calm;
        public bool Reduce;
        // The file did not load
        public bool Failed;
        // The file is loading
        public bool Loading;
        // Another video is playing (one decoder at a time)
        public bool Busy;
    }

    // What plays, and why (the Lab's {rung, why, twin, still}): never silent, the use's line says which rung plays and why
    public readonly struct MediaRung
    {
        public readonly MediaRungKind Kind;
        // The Editor's line ("Calm: its code look, calm")
        public readonly string Why;
        // The record's code twin ("look:<id>") and still, for the player
        public readonly string Twin;
        public readonly string Still;

        public MediaRung(MediaRungKind kind, string why, string twin, string still)
        {
            Kind = kind;
            Why = why;
            Twin = twin;
            Still = still;
        }
    }

    // The ladder (the Lab's core/media.js mediaRung; study _4.4 section 4.7, call 115 g; Unity's MediaLadderRule): what plays for a use
    // that names a file. The file, else its code twin (a Draft, Calm, a tier 0 phone, a load failure, another video playing), else its
    // still (Reduce Motion, loading), else nothing. A record that does not move by itself (depth layers: the visitor's own move makes
    // their parallax) keeps its file under Reduce Motion. A build for visitors never plays a Draft; only the Editor's preview does. Pure.
    public static class MediaLadderRule
    {
        public static MediaRung Rung(MediaRecord r, MediaRungContext ctx)
        {
            ctx = ctx ?? new MediaRungContext();
            MediaRungKind want;
            string why;
            if (r == null) { want = MediaRungKind.Twin; why = "no file: its code look"; }
            else if (r.review != MediaVocabulary.Approved && !ctx.Preview) { want = MediaRungKind.Twin; why = "the file is still " + (r.review == MediaVocabulary.InReview ? "in review" : "a Draft"); }
            else if (ctx.Reduce && r.moves) { want = MediaRungKind.Still; why = "Reduce Motion: its still"; }
            else if (ctx.Calm) { want = MediaRungKind.Twin; why = "Calm: its code look, calm"; }
            else if (ctx.Tier == 0) { want = MediaRungKind.Twin; why = "a tier 0 phone: its code look"; }
            else if (ctx.Failed) { want = MediaRungKind.Twin; why = "the file did not load: its code look"; }
            else if (ctx.Busy) { want = MediaRungKind.Twin; why = "another video is playing (one decoder at a time): its code look"; }
            else if (ctx.Loading) { want = MediaRungKind.Still; why = "loading: its still until the file is ready"; }
            else { want = MediaRungKind.File; why = r.review == MediaVocabulary.Approved ? "the approved file" : "a take under review"; }
            string twin = r?.fallback ?? "", still = r?.still ?? "";
            if (want == MediaRungKind.Twin && r != null && twin == "") { want = MediaRungKind.Still; why += " (it has no code twin: its still)"; }
            if (want == MediaRungKind.Still && still == "") { want = MediaRungKind.Hidden; why += " (no still: nothing plays)"; }
            return new MediaRung(want, why, twin, still);
        }
    }
}
