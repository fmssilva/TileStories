// The one evidence-path helper: a domain's render lands in TestEvidence/<domain>/, next to Assets/.
// An open round's render goes to the repo's TestEvidence/rounds/<id>/; a closed round's (no round file) stays git-ignored.
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace TileStories.Tests
{
    [Category("TestKit")]
    public class TestEvidenceTests
    {
        [Test]
        public void PathFor_IsOutsideAssets_UnderTheProjectsTestEvidenceFolder_AndItsFolderExists()
        {
            string path = TestEvidence.PathFor("EvidenceProbe", "probe.png");
            try
            {
                string project = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
                string assets = Path.GetFullPath(Application.dataPath);
                Assert.AreEqual(Path.Combine(project, "TestEvidence", "EvidenceProbe", "probe.png"), Path.GetFullPath(path));
                Assert.IsFalse(Path.GetFullPath(path).StartsWith(assets), "a render is never inside Assets/");
                Assert.IsTrue(Directory.Exists(Path.GetDirectoryName(path)), "the domain folder is created");
            }
            finally
            {
                string dir = Path.GetDirectoryName(path);
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void PathFor_AnOpenRound_IsTheReposEvidence_AClosedRound_StaysOutOfGit()
        {
            const string id = "EvidenceProbeRound";
            string roundFile = Path.Combine(TestEvidence.RoundFiles, id + ".md");
            try
            {
                File.WriteAllText(roundFile, "# probe\n");
                string open = TestEvidence.PathFor(TestEvidence.Rounds + id + "/raw", "probe.png");
                Assert.AreEqual(Path.Combine(TestEvidence.RepoRoot, "rounds", id, "raw", "probe.png"), Path.GetFullPath(open), "an open round writes its committed evidence");
                File.Delete(roundFile);
                string closed = TestEvidence.PathFor(TestEvidence.Rounds + id, "probe.png");
                Assert.AreEqual(Path.Combine(TestEvidence.Root, "rounds", id, "probe.png"), Path.GetFullPath(closed), "a closed round never rewrites its committed evidence");
            }
            finally
            {
                if (File.Exists(roundFile)) File.Delete(roundFile);
                foreach (string root in new[] { TestEvidence.RepoRoot, TestEvidence.Root })
                {
                    string dir = Path.Combine(root, "rounds", id);
                    if (Directory.Exists(dir)) Directory.Delete(dir, true);
                }
            }
        }
    }
}
