using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // No Editor window opened or focused outside UnityBehind or a [MenuItem] method.
    // Scans Editor code under Assets/Framework and Assets/Apps (Editor and EditMode folders, tests included, Plugins out) for
    // GetWindow, CreateWindow, FocusWindowIfItsOpen, "Window/..." menus and a window's own Show()/Focus(); a menu click has Unity in front already.
    [Category("TestKit")]
    public class NoRawWindowTests
    {
        public static readonly string[] Allowed = { "/Popups/UnityBehind.cs", "/Guards/NoRawWindowTests.cs" };

        private static readonly Regex RawWindow = new Regex(
            @"\bGetWindow(WithRect)?\s*[<(]|\bCreateWindow\s*<|\bFocusWindowIfItsOpen\b|\bExecuteMenuItem\s*\(\s*""Window/"
            + @"|\.(Show|Focus|ShowUtility|ShowAuxWindow|ShowPopup|ShowTab|ShowModalUtility)\s*\(\s*\)");

        private static readonly Regex MemberHead = new Regex(@"^\s*(public|private|internal|protected)\b[^=;]*\(");

        public static List<string> Offenders(IEnumerable<string> files)
        {
            var offenders = new List<string>();
            foreach (string file in files)
            {
                string path = file.Replace('\\', '/');
                if (Allowed.Any(a => path.EndsWith(a, StringComparison.Ordinal))) continue;
                string[] lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                    if (RawWindow.IsMatch(Regex.Replace(lines[i], @"//.*$", "")) && !InMenuMethod(lines, i)) offenders.Add(path + ":" + (i + 1));
            }
            return offenders;
        }

        private static bool InMenuMethod(string[] lines, int at)
        {
            for (int head = at; head >= 0; head--)
            {
                if (!MemberHead.IsMatch(lines[head])) continue;
                for (int a = head - 1; a >= 0 && lines[a].TrimStart().StartsWith("[", StringComparison.Ordinal); a--)
                    if (lines[a].Contains("[MenuItem(")) return true;
                return false;
            }
            return false;
        }

        public static List<string> EditorSourcesUnder(params string[] roots) =>
            roots.Where(Directory.Exists).SelectMany(r => Directory.GetFiles(r, "*.cs", SearchOption.AllDirectories))
                .Select(p => p.Replace('\\', '/'))
                .Where(p => (p.Contains("/Editor/") || p.Contains("/EditMode/")) && !p.Contains("/Plugins/")).ToList();

        [Test]
        public void TheEditorCode_OpensNoWindow_OutsideUnityBehindOrAMenu()
        {
            var files = EditorSourcesUnder(FrameworkPaths.Framework, FrameworkPaths.Apps);
            Assert.Greater(files.Count, 200, "not vacuous: the Editor code and its tests were scanned");
            var offenders = Offenders(files);
            Assert.IsEmpty(offenders, "open and focus windows with UnityBehind (ShowUtility, Focus, ShowGameView): " + string.Join(", ", offenders));
        }

        [Test]
        public void UnityBehind_HoldsTheCalls()
        {
            string file = EditorSourcesUnder(FrameworkPaths.Framework).Single(p => p.EndsWith(Allowed[0], StringComparison.Ordinal));
            Assert.IsTrue(File.ReadAllLines(file).Any(l => RawWindow.IsMatch(Regex.Replace(l, @"//.*$", ""))), Allowed[0] + " opens and focuses windows");
        }

        [Test]
        public void APlantedRawWindow_IsReported_AMenuMethodIsNot()
        {
            string dir = Path.Combine(Path.GetFullPath("Temp"), "__NoRawWindowTests", "Editor");
            Directory.CreateDirectory(dir);
            try
            {
                string planted = Path.Combine(dir, "Planted.cs");
                File.WriteAllText(planted, string.Join("\n",
                    "class P {",
                    "    [MenuItem(\"TileStories/P\")]",
                    "    private static void Menu() { GetWindow<P>().Show(); }",
                    "    private static void Row()",
                    "    {",
                    "        // EditorApplication.ExecuteMenuItem(\"Window/General/Game\") in a comment",
                    "        EditorApplication.ExecuteMenuItem(\"Window/General/Game\");",
                    "        window.Focus();",
                    "    }",
                    "}", ""));
                var offenders = Offenders(EditorSourcesUnder(Path.GetDirectoryName(dir)));
                string at = planted.Replace('\\', '/') + ":";
                CollectionAssert.AreEqual(new[] { at + "7", at + "8" }, offenders, "the two raw calls are named; the menu method and the comment are not");
            }
            finally { Directory.Delete(Path.GetDirectoryName(dir), true); }
        }
    }
}
