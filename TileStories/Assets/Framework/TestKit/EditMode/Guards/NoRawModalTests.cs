using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // No modal outside the two wrappers, EditorDecision and EditorFilePicker.
    // Every .cs under Assets/Framework and Assets/Apps (test code and Plugins left out) is scanned
    // for Unity's waiting dialogs, file panels, scene-save prompts and anchored popups. Only Popups/EditorDecision.cs (the questions,
    // answered by EditorAutomation when unattended) and Popups/EditorFilePicker.cs (the file panels) may call them.
    [Category("TestKit")]
    public class NoRawModalTests
    {
        public static readonly string[] Allowed = { "/Popups/EditorDecision.cs", "/Popups/EditorFilePicker.cs" };

        private static readonly Regex Modal = new Regex(
            @"\bDisplayDialog(Complex)?\s*\(|\bDisplayCancelableProgressBar\b|\bOpen(File|Folder)Panel\b|\bSave(File|Folder)Panel\b"
            + @"|\bSaveCurrentModifiedScenesIfUserWantsTo\b|\bSaveModifiedSceneIfUserWantsTo\b|\bShowModal|\bPopupWindow\s*\.\s*Show\b|:\s*PopupWindowContent\b");

        // Pure: the offending lines ("file:line") of these files, comments stripped; the allowed files are skipped
        public static List<string> Offenders(IEnumerable<string> files)
        {
            var offenders = new List<string>();
            foreach (string file in files)
            {
                string path = file.Replace('\\', '/');
                if (Allowed.Any(a => path.EndsWith(a, StringComparison.Ordinal))) continue;
                string[] lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                    if (Modal.IsMatch(Regex.Replace(lines[i], @"//.*$", ""))) offenders.Add(path + ":" + (i + 1));
            }
            return offenders;
        }

        // Every .cs under these roots, test code (/Tests/, /TestKit/) and Plugins left out
        public static List<string> SourcesUnder(params string[] roots) =>
            roots.Where(Directory.Exists).SelectMany(r => Directory.GetFiles(r, "*.cs", SearchOption.AllDirectories))
                .Select(p => p.Replace('\\', '/'))
                .Where(p => !p.Contains("/Tests/") && !p.Contains("/TestKit/") && !p.Contains("/Plugins/")).ToList();

        [Test]
        public void TheFrameworkAndTheWalls_CallNoModalOutsideTheTwoWrappers()
        {
            var files = SourcesUnder(FrameworkPaths.Framework, FrameworkPaths.Apps);
            Assert.Greater(files.Count, 200, "not vacuous: the framework's and the walls' sources were scanned");
            var offenders = Offenders(files);
            Assert.IsEmpty(offenders, "ask with EditorDecision, pick files with EditorFilePicker, show the rest with EditorPopup: " + string.Join(", ", offenders));
        }

        // The two wrappers really hold the calls (the allow-list is not hiding an empty file)
        [Test]
        public void TheTwoWrappers_HoldTheCalls()
        {
            var files = SourcesUnder(FrameworkPaths.Framework);
            foreach (string allowed in Allowed)
            {
                string file = files.Single(p => p.EndsWith(allowed, StringComparison.Ordinal));
                Assert.IsTrue(File.ReadAllLines(file).Any(l => Modal.IsMatch(Regex.Replace(l, @"//.*$", ""))), allowed + " calls a modal");
            }
        }

        // A planted file in a temp folder is reported, a comment is not
        [Test]
        public void APlantedModal_IsReported()
        {
            string dir = Path.Combine(Path.GetFullPath("Temp"), "__NoRawModalTests");
            Directory.CreateDirectory(dir);
            try
            {
                string planted = Path.Combine(dir, "Planted.cs");
                File.WriteAllText(planted, "class P { void F() {\n// EditorUtility.DisplayDialog(\"a\", \"b\", \"c\") in a comment\nUnityEditor.EditorUtility.DisplayDialog(\"a\", \"b\", \"c\");\n} }\n");
                var offenders = Offenders(SourcesUnder(dir));
                CollectionAssert.AreEqual(new[] { planted.Replace('\\', '/') + ":3" }, offenders, "the call is named, the comment is not");
            }
            finally { Directory.Delete(dir, true); }
        }
    }
}
