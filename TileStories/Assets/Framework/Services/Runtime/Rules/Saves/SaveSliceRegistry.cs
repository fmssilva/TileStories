using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // What New visitor / Forget does to a slice (the Lab's forget "clear" | "keep")
    public enum ForgetKind
    {
        Clear,
        // packs: a download is never deleted; study: the session files leave with Export sessions and are erased by id on request (M13)
        Keep,
    }

    // One save slice: one file in persistentDataPath (_6.0 §3), its owner domain, its version, the keys its domain declares, what New
    // visitor does to it, the block that builds it, its named partial clears (guidance's "tips": Show me tips and questions again), why
    // it is kept (the Editor's "What the app remembers" line)
    public sealed class SaveSliceDecl
    {
        public readonly string Id;
        public readonly string Owner;
        public readonly int Version;
        public readonly IReadOnlyList<string> Keys;
        public readonly ForgetKind Forget;
        public readonly string Block;
        public readonly IReadOnlyList<string> Parts;
        public readonly string Why;

        public SaveSliceDecl(string id, string owner, IReadOnlyList<string> keys, ForgetKind forget = ForgetKind.Clear, string block = "",
            IReadOnlyList<string> parts = null, int version = 1, string why = "")
        {
            Id = id ?? "";
            Owner = owner ?? "";
            Keys = keys ?? Array.Empty<string>();
            Forget = forget;
            Block = block ?? "";
            Parts = parts ?? Array.Empty<string>();
            Version = version;
            Why = why ?? "";
        }
    }

    // What one Forget does (the Lab's forgetVisitor, round L2e), in this order: the open session ends first (`session end`, what =
    // EndWhy, while the Yes still holds: StudyEventRule.MayEnd), then the slices it clears (the kept ones stay: packs, study), the visit's
    // memory reset, the session file closed; consent is asked again because the consent slice is cleared (a new anonymous id now, a new
    // session id at the next Yes)
    public sealed class ForgetPlan
    {
        public bool EndSessionFirst = true;
        public string EndWhy = StudyEventRule.EndNewVisitor;
        public IReadOnlyList<string> Clear = Array.Empty<string>();
        public IReadOnlyList<string> Keep = Array.Empty<string>();
        public bool ResetVisitMemory = true;
        public bool CloseSessionFile = true;
        public bool NewSessionId = true;
        public bool ConsentAskedAgain;
    }

    // The visitor's state as save slices (the Lab's services/slices.js SAVE_SLICES, sliceOf, forgetVisitor, forgetPart and
    // check_structure.js's unsliced; _6.0 §3's table). An instance composed at boot from each domain's Registrations (the one registry
    // idiom, 10 §1.4): every slice registered once, every key declared by exactly one slice. Pure: no file is read or written here.
    public sealed class SaveSliceRegistry
    {
        private readonly List<SaveSliceDecl> slices = new List<SaveSliceDecl>();

        public IReadOnlyList<SaveSliceDecl> All => slices;

        // A slice id twice, or a key two slices declare, is a boot error (the Lab's build fails on it)
        public void Register(SaveSliceDecl slice)
        {
            if (slice == null || slice.Id == "") throw new ArgumentException("a save slice needs an id");
            if (Of(slice.Id) != null) throw new ArgumentException("save slice registered twice: " + slice.Id);
            foreach (var k in slice.Keys)
            {
                var other = slices.FirstOrDefault(s => s.Keys.Contains(k));
                if (other != null) throw new ArgumentException("key " + k + " declared by " + other.Id + " and " + slice.Id);
            }
            slices.Add(slice);
        }

        public SaveSliceDecl Of(string id) => slices.FirstOrDefault(s => s.Id == id);

        // The slice that declares a key: the key itself or a key under it ("P.myRoute.ids" under "P.myRoute"); a store prefix
        // ("tilestories.routePlace.") covers every key that starts with it. The most specific declaration wins: prefs' "P.gdVisitor.prefs"
        // inside guidance's "P.gdVisitor" (the Lab's own nesting) is prefs'
        public SaveSliceDecl OwnerOf(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            SaveSliceDecl best = null;
            int len = -1;
            foreach (var s in slices)
                foreach (var k in s.Keys)
                    if (Covers(k, key) && k.Length > len)
                    {
                        best = s;
                        len = k.Length;
                    }
            return best;
        }

        // The keys no slice declares (the Lab's unsliced, Unity's guard over every saved key)
        public IReadOnlyList<string> Undeclared(IEnumerable<string> keys, IEnumerable<string> sessionOnly = null)
        {
            var session = new HashSet<string>(sessionOnly ?? Array.Empty<string>());
            return (keys ?? Array.Empty<string>()).Where(k => !session.Contains(k) && OwnerOf(k) == null).Distinct().ToList();
        }

        // New visitor / Forget: every slice but the kept ones (packs, study), in registration order
        public ForgetPlan Forget()
        {
            var clear = slices.Where(s => s.Forget == ForgetKind.Clear).Select(s => s.Id).ToList();
            return new ForgetPlan
            {
                Clear = clear,
                Keep = slices.Where(s => s.Forget == ForgetKind.Keep).Select(s => s.Id).ToList(),
                ConsentAskedAgain = clear.Contains(SaveSlices.Consent),
            };
        }

        // A named partial clear (the Lab's forgetPart): the slice has it
        public bool HasPart(string id, string part) => Of(id)?.Parts.Contains(part) ?? false;

        private static bool Covers(string declared, string key)
        {
            if (declared == key) return true;
            if (declared.EndsWith(".")) return key.StartsWith(declared, StringComparison.Ordinal);
            return key.StartsWith(declared + ".", StringComparison.Ordinal);
        }
    }

    // THE FROZEN REFERENCE of _6.0 §3's table (the Lab's services/slices.js SAVE_SLICES, round L2e): the slices, their owners, the Lab keys
    // each holds (the migration map), what New visitor does, the block that builds each. Never composed at boot: each owner registers its
    // own slice with its own Unity keys in its Registrations (AppSaveSlices.Build; _6.0 §5: no static list of another domain's keys), and a
    // test compares the composed registry with this table (Differences). P.suggest (the visit's memory) is session only: never saved,
    // reset by Forget.
    public static class SaveSlices
    {
        public const string Profile = "profile", Prefs = "prefs", Consent = "consent", Packs = "packs", Study = "study";

        public static readonly IReadOnlyList<string> SessionOnly = new[] { "P.suggest" };

        public static IReadOnlyList<SaveSliceDecl> V1 => new[]
        {
            new SaveSliceDecl(Profile, "Services", new[] { "P.profile" }, block: "M2a"),
            new SaveSliceDecl(Prefs, "Services", new[] { "P.prefs", "P.vis", "P.gdVisitor.prefs" }, block: "M2a"),
            new SaveSliceDecl(Consent, "Services", new[] { "P.fb" }, block: "M2a"),
            new SaveSliceDecl(Packs, "Services", new[] { "P.packs" }, ForgetKind.Keep, "M2a"),
            new SaveSliceDecl(Study, "Services", new[] { "tilestories.session." }, ForgetKind.Keep, "M2a",
                why: "the study's session files: they leave with Export sessions and are erased by id on request (M13), never by New visitor"),
            new SaveSliceDecl("card", "Card", new[] { "P.storyRead", "P.lens", "ui.kq", "ui.chosen" }, block: "M2a"),
            new SaveSliceDecl("guide", "Guide", new[] { "P.guide", "P.introSeen", "P.asksDone", "tilestories.tourPlace." }, block: "M5a"),
            new SaveSliceDecl("guidance", "Guide", new[] { "P.gdVisitor" }, block: "M5c", parts: new[] { "tips" }),
            new SaveSliceDecl("stories", "Stories", new[] { "P.stories" }, block: "M6"),
            new SaveSliceDecl("geo", "Geo", new[] { "P.cityLater" }, block: "M9"),
            new SaveSliceDecl("routes", "Routes", new[] { "P.favourites", "P.myRoute", "P.routeTime", "tilestories.routePlace." }, block: "M10"),
            new SaveSliceDecl("find", "Find", new[] { "P.findRecent" }, block: "M10"),
            new SaveSliceDecl("album", "Album", new[] { "P.found" }, block: "M11"),
        };

        // A registry holding v1 (tests and the Lab comparison; boot composes its own from each domain's Registrations)
        public static SaveSliceRegistry Registry(IEnumerable<SaveSliceDecl> slices = null)
        {
            var r = new SaveSliceRegistry();
            foreach (var s in slices ?? V1) r.Register(s);
            return r;
        }

        // The composed registry against the reference (ids, owners, what New visitor does; the keys are each owner's own): a composed
        // slice the reference lacks or names otherwise, and a slice of a built block that nobody registered. Empty: the parity guard holds
        public static List<string> Differences(SaveSliceRegistry composed, IEnumerable<SaveSliceDecl> reference, IEnumerable<string> builtBlocks)
        {
            var r = new List<string>();
            var refs = (reference ?? V1).ToList();
            var built = new HashSet<string>(builtBlocks ?? Array.Empty<string>());
            foreach (var c in composed?.All ?? Array.Empty<SaveSliceDecl>())
            {
                var d = refs.FirstOrDefault(x => x.Id == c.Id);
                if (d == null) r.Add(c.Id + ": not in the reference");
                else
                {
                    if (c.Owner != d.Owner) r.Add(c.Id + ": owner " + c.Owner + ", the reference " + d.Owner);
                    if (c.Forget != d.Forget) r.Add(c.Id + ": " + c.Forget + " by New visitor, the reference " + d.Forget);
                }
            }
            foreach (var d in refs.Where(x => built.Contains(x.Block) && composed?.Of(x.Id) == null)) r.Add(d.Id + ": not registered (" + d.Owner + ", " + d.Block + ")");
            return r;
        }
    }

    // What the store does with a slice's file at load (_6.0 §3: format + version, a migration per bump)
    public enum SaveFileAction
    {
        // no file: the slice starts as a new visitor's
        Fresh,
        Current,
        // migrate from the file's version, one step at a time
        Migrate,
        // unreadable, another format, a newer version, or a step with no migration: start fresh (the store logs why)
        Reset,
    }

    public static class SaveFileRule
    {
        public const string Format = "slice";

        // One file per slice in persistentDataPath
        public static string FileName(string sliceId) => sliceId + ".json";

        // stored: the file's format and version (null format: no file); hasStep(v): a migration from v to v + 1 exists
        public static SaveFileAction Action(string storedFormat, int storedVersion, int current, Func<int, bool> hasStep, out string why)
        {
            why = "";
            if (storedFormat == null) return SaveFileAction.Fresh;
            if (storedFormat != Format)
            {
                why = "not a save slice";
                return SaveFileAction.Reset;
            }
            if (storedVersion == current) return SaveFileAction.Current;
            if (storedVersion > current)
            {
                why = "written by a newer app (" + storedVersion + " > " + current + ")";
                return SaveFileAction.Reset;
            }
            for (int v = Math.Max(0, storedVersion); v < current; v++)
                if (hasStep == null || !hasStep(v))
                {
                    why = "no migration from version " + v;
                    return SaveFileAction.Reset;
                }
            return SaveFileAction.Migrate;
        }
    }
}
