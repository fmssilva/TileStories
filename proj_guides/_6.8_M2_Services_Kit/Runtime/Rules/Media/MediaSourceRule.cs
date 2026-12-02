using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TileStories.Services
{
    public enum MediaSourceKind
    {
        // nothing to load: the block's "media unavailable" state
        Missing,
        // a media record's file in its Addressables group, loaded by its address = the media id
        Addressables,
        // a path under the wall's Resources folder (today's ResourcesMediaSource), until the move
        Resources,
        // a "default:<key>" stock picture (CardMediaLibraryLookup), until 3.1.1's stock becomes records
        DefaultLibrary,
    }

    // Where one media field's value loads from, and the key that source takes (the address, the Resources path without its extension,
    // the default key); the record it names, when it names one
    public readonly struct MediaSourcePick
    {
        public readonly MediaSourceKind Kind;
        public readonly string Key;
        public readonly string RecordId;

        public MediaSourcePick(MediaSourceKind kind, string key, string recordId = "")
        {
            Kind = kind;
            Key = key ?? "";
            RecordId = recordId ?? "";
        }
    }

    // The media move out of Resources (_6.0 §3, M2a): media records + Content/Media/<home>/ + an Addressables media source BESIDE the
    // Resources one, behind the same IMediaSource. One choice per field value, so both sources serve while LivingRoom's 40 files move:
    //   - a value that names a record (media:<id>, or a bare id the library holds) loads from Addressables when the build's catalog has
    //     its address; a record outside the catalog is Missing (the bake's groups are generated from the records);
    //   - "default:<key>" is the stock library's;
    //   - any other value is a legacy path under the wall's Resources root (images/castle_hero.jpg): Resources, until its field holds
    //     the record's id.
    // Pure: the catalog is a function (the host asks Addressables' resource locators once per load).
    public static class MediaSourceRule
    {
        public const string DefaultPrefix = "default:";

        public static MediaSourcePick Pick(string value, IEnumerable<MediaRecord> library, Func<string, bool> inCatalog, string resourcesRoot)
        {
            string v = (value ?? "").Trim();
            if (v == "") return new MediaSourcePick(MediaSourceKind.Missing, "");
            if (v.StartsWith(DefaultPrefix, StringComparison.Ordinal))
                return new MediaSourcePick(MediaSourceKind.DefaultLibrary, v.Substring(DefaultPrefix.Length).Trim());
            var rec = MediaLibraryRule.Find(library, v);
            if (rec != null)
                return inCatalog != null && inCatalog(rec.id)
                    ? new MediaSourcePick(MediaSourceKind.Addressables, rec.id, rec.id)
                    : new MediaSourcePick(MediaSourceKind.Missing, rec.id, rec.id);
            if (v.StartsWith("media:", StringComparison.Ordinal)) return new MediaSourcePick(MediaSourceKind.Missing, v);
            return new MediaSourcePick(MediaSourceKind.Resources, ResourcesPath(resourcesRoot, v));
        }

        // "images/castle_hero.jpg" under "LivingRoom/CardMedia" -> "LivingRoom/CardMedia/images/castle_hero" (Resources paths have no
        // extension: ResourcesMediaSource's Key)
        public static string ResourcesPath(string root, string path)
        {
            string p = (path ?? "").Trim().Replace('\\', '/').Trim('/');
            int dot = p.LastIndexOf('.'), slash = p.LastIndexOf('/');
            if (dot > slash) p = p.Substring(0, dot);
            string r = (root ?? "").Trim().Trim('/');
            return r.Length == 0 ? p : r + "/" + p;
        }
    }

    // One media field of one place, as the move test walks it: where it is (place, block, field, language) and its value
    public readonly struct MediaFieldUse
    {
        public readonly string Where;
        public readonly string Value;

        public MediaFieldUse(string where, string value)
        {
            Where = where ?? "";
            Value = value ?? "";
        }
    }

    public enum MediaMoveProblemKind
    {
        // the field resolved before the move and not after
        Lost,
        // it resolves to other bytes
        Changed,
        // it did not resolve before either (reported, not the move's fault)
        MissingBefore,
        // two legacy files would take one media id
        IdClash,
    }

    public readonly struct MediaMoveProblem
    {
        public readonly MediaMoveProblemKind Kind;
        public readonly string Where;
        public readonly string Detail;

        public MediaMoveProblem(MediaMoveProblemKind kind, string where, string detail)
        {
            Kind = kind;
            Where = where ?? "";
            Detail = detail ?? "";
        }
    }

    // The move test's pure part (_6.0 §3: "every media field of every place resolves to the same bytes before and after") and the
    // move's ids. The host walks every media field of every place (before: the old documents through Resources; after: the migrated ones
    // through the records and Addressables) and hashes what each loads; this rule compares. A clean move is no Lost, Changed or IdClash.
    public static class MediaMoveRule
    {
        // before / after: a field's bytes hash, null when it loads nothing
        public static List<MediaMoveProblem> Compare(IEnumerable<MediaFieldUse> before, IEnumerable<MediaFieldUse> after,
            Func<MediaFieldUse, string> hashBefore, Func<MediaFieldUse, string> hashAfter)
        {
            var problems = new List<MediaMoveProblem>();
            var then = (before ?? Enumerable.Empty<MediaFieldUse>()).GroupBy(u => u.Where).ToDictionary(g => g.Key, g => g.First());
            var now = (after ?? Enumerable.Empty<MediaFieldUse>()).GroupBy(u => u.Where).ToDictionary(g => g.Key, g => g.First());
            foreach (var w in then.Keys.OrderBy(k => k, StringComparer.Ordinal))
            {
                string a = hashBefore(then[w]);
                if (a == null)
                {
                    problems.Add(new MediaMoveProblem(MediaMoveProblemKind.MissingBefore, w, then[w].Value));
                    continue;
                }
                string b = now.TryGetValue(w, out var u) ? hashAfter(u) : null;
                if (b == null) problems.Add(new MediaMoveProblem(MediaMoveProblemKind.Lost, w, then[w].Value + " -> " + (now.ContainsKey(w) ? now[w].Value : "(no field)")));
                else if (b != a) problems.Add(new MediaMoveProblem(MediaMoveProblemKind.Changed, w, then[w].Value + " -> " + u.Value));
            }
            return problems;
        }

        // The media id a legacy file takes (_6.0 §3 rule 3: a lowercase snake slug, unique in the wall, never renamed): its name without
        // folders and extension; a captions file adds "_captions" (its picture or sound keeps the plain id)
        public static string IdOf(string path)
        {
            string p = (path ?? "").Replace('\\', '/');
            string name = p.Substring(p.LastIndexOf('/') + 1);
            string ext = Path.GetExtension(name).TrimStart('.').ToLowerInvariant();
            string stem = ext.Length > 0 ? name.Substring(0, name.Length - ext.Length - 1) : name;
            var s = new StringBuilder();
            foreach (char c in stem.ToLowerInvariant())
                s.Append(c >= 'a' && c <= 'z' || c >= '0' && c <= '9' ? c : '_');
            string id = string.Join("_", s.ToString().Split(new[] { '_' }, StringSplitOptions.RemoveEmptyEntries));
            return ext == "vtt" || ext == "srt" ? id + "_captions" : id;
        }

        // Every legacy file's id; two files on one id are a problem (the move names one of them by hand)
        public static Dictionary<string, string> Ids(IEnumerable<string> paths, List<MediaMoveProblem> problems)
        {
            var byId = new Dictionary<string, string>();
            var result = new Dictionary<string, string>();
            foreach (var path in (paths ?? Enumerable.Empty<string>()).OrderBy(x => x, StringComparer.Ordinal))
            {
                string id = IdOf(path);
                if (byId.TryGetValue(id, out var other))
                {
                    problems?.Add(new MediaMoveProblem(MediaMoveProblemKind.IdClash, path, id + " is also " + other));
                    continue;
                }
                byId[id] = path;
                result[path] = id;
            }
            return result;
        }
    }
}
