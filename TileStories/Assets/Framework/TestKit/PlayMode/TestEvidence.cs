// Where every test render is written: TileStories/TestEvidence/<domain>/, git-ignored.
// A round's evidence (domain "rounds/<id>/...") goes to the repo's TestEvidence/rounds/<id>/, where the round's context.md and
// round_check read it. TestEvidenceTests fails the build if a private copy of the old path appears.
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

        public static string PathFor(string domain, string fileName)
        {
            string dir = domain.StartsWith(Rounds) ? Path.Combine(RepoRoot, domain) : Path.Combine(Root, domain);
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, fileName);
        }
    }
}
