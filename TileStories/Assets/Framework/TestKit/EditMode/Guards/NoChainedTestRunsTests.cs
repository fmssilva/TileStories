using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    // No code starts a test run from inside the Editor.
    // A chained TestRunnerApi.Execute replaces the active scene and Unity asks
    // "Scene(s) Have Been Modified" (a modal that freezes the Editor and the MCP). Runs start only through the MCP's run_tests.
    // Registering callbacks (TestRunRecorderHooks) is fine: the guard looks for a file that names TestRunnerApi AND calls .Execute(.
    [Category("TestKit")]
    public class NoChainedTestRunsTests
    {
        private static readonly Regex Execute = new Regex(@"\.\s*Execute\s*\(");

        // Pure: the files that name TestRunnerApi and call .Execute( (comments stripped)
        public static List<string> Offenders(IEnumerable<string> files)
        {
            var offenders = new List<string>();
            foreach (string file in files)
            {
                string code = string.Join("\n", File.ReadAllLines(file).Select(l => Regex.Replace(l, @"//.*$", "")));
                if (code.Contains("TestRunnerApi") && Execute.IsMatch(code)) offenders.Add(file.Replace('\\', '/'));
            }
            return offenders;
        }

        // Every .cs under a root (the guard's own file says the two words in strings: left out)
        private static List<string> SourcesUnder(string root) =>
            Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/'))
                .Where(p => !p.EndsWith("/NoChainedTestRunsTests.cs")).ToList();

        [Test]
        public void NoCodeUnderAssets_ChainsATestRun()
        {
            var files = SourcesUnder("Assets");
            Assert.Greater(files.Count, 200, "not vacuous: every source under Assets/ was scanned");
            Assert.IsTrue(files.Any(f => f.EndsWith("/TestRunRecorderHooks.cs")), "precondition: the callbacks' file was scanned");
            var offenders = Offenders(files);
            Assert.IsEmpty(offenders, "start runs through the MCP's run_tests, never TestRunnerApi.Execute: " + string.Join(", ", offenders));
        }

        // A planted chained run in a temp folder is reported; registering callbacks is not
        [Test]
        public void APlantedChainedRun_IsReported()
        {
            string dir = Path.Combine(Path.GetFullPath("Temp"), "__NoChainedTestRunsTests");
            Directory.CreateDirectory(dir);
            try
            {
                string chained = Path.Combine(dir, "Chained.cs");
                string callbacks = Path.Combine(dir, "Callbacks.cs");
                File.WriteAllText(chained, "class C { void F() { UnityEngine.ScriptableObject.CreateInstance<TestRunnerApi>().Execute(new ExecutionSettings()); } }\n");
                File.WriteAllText(callbacks, "class K { void F() { UnityEngine.ScriptableObject.CreateInstance<TestRunnerApi>().RegisterCallbacks(null); } }\n");
                CollectionAssert.AreEqual(new[] { chained.Replace('\\', '/') }, Offenders(SourcesUnder(dir)));
            }
            finally { Directory.Delete(dir, true); }
        }
    }
}
