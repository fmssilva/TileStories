// Where every test render is written: TileStories/TestEvidence/<domain>/, git-ignored.
// An OPEN round's evidence (domain "rounds/<id>/...", its proj_guides/rounds/<id>.md still there) goes to the repo's TestEvidence/rounds/<id>/;
// a closed round's goes to the git-ignored root, so a later walk never rewrites committed evidence. TestEvidenceTests guards both.
using System.IO;
using UnityEngine;

namespace TileStories.Tests
{
    public static class TestEvidence
    {
        public const string Rounds = "rounds/";

        public static string Root => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "TestEvidence"));

        public static string RepoRoot => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence"));

        public static bool IsOn(string domain, string switchName) => File.Exists(Path.Combine(Root, domain, switchName));

        public static string RoundFiles => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "proj_guides", "rounds"));

        public static bool IsOpenRound(string domain)
        {
            if (!domain.StartsWith(Rounds)) return false;
            string id = domain.Substring(Rounds.Length).Split('/')[0];
            return id.Length > 0 && File.Exists(Path.Combine(RoundFiles, id + ".md"));
        }

        public static string PathFor(string domain, string fileName)
        {
            string dir = IsOpenRound(domain) ? Path.Combine(RepoRoot, domain) : Path.Combine(Root, domain);
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, fileName);
        }
    }
}
