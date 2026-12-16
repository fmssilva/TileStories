// No code reads Button.text off a kit tap part (U-CL K6f): TsPressable's parts (TsButton, TsIconButton, TsChip...) carry their words in a
// TsText (Words), so Button.text is always empty there and a check on it passes or fails on nothing.
// The kit's tap parts are found by reflection; the members typed as one (or as a list of them) by reflection over the app's assemblies
// (a name also declared with another type somewhere is left out: the scan cannot tell them apart); every .cs under Assets/Framework and
// Assets/Apps, runtime and tests, is scanned for <member>.text, <list>...(x => x.text) and a local `var x = new <Part>(...)` read as x.text.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("TestKit")]
    public class PressableTextGuardTests
    {
        private const BindingFlags Members = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

        public sealed class Names
        {
            public readonly HashSet<string> Parts = new(), Single = new(), Lists = new();
        }

        private static bool IsPart(Type t) => t != null && typeof(TsPressable).IsAssignableFrom(t);

        // The element type of a list-like member (T[] or a generic enumerable of T), else null
        private static Type ItemOf(Type t)
        {
            if (t.IsArray) return t.GetElementType();
            if (t == typeof(string) || !t.IsGenericType) return null;
            return t.GetGenericArguments().Length == 1 && typeof(System.Collections.IEnumerable).IsAssignableFrom(t) ? t.GetGenericArguments()[0] : null;
        }

        private Names _names;

        [OneTimeSetUp]
        public void ReadTheAssemblies() => _names = Known();

        // The kit's tap parts and the members typed as one, unambiguous across the app's assemblies
        public static Names Known()
        {
            var names = new Names();
            var other = new HashSet<string>();
            var types = AppDomain.CurrentDomain.GetAssemblies().Where(a => a.GetName().Name.StartsWith("TileStories"))
                .SelectMany(a => { try { return a.GetTypes(); } catch (ReflectionTypeLoadException e) { return e.Types.Where(t => t != null); } }).ToList();
            foreach (var t in types.Where(IsPart)) names.Parts.Add(t.Name);
            foreach (var t in types)
                foreach (var m in t.GetMembers(Members))
                {
                    Type mt = m is FieldInfo f ? f.FieldType : m is PropertyInfo p ? p.PropertyType : null;
                    if (mt == null || m.Name.Contains("<")) continue;
                    string name = m.Name;
                    if (IsPart(mt)) names.Single.Add(name);
                    else if (IsPart(ItemOf(mt) ?? typeof(void))) names.Lists.Add(name);
                    else other.Add(name);
                }
            names.Single.ExceptWith(other);
            names.Lists.ExceptWith(other);
            names.Single.ExceptWith(names.Lists);
            return names;
        }

        // The .text reads off a kit tap part in one file's code (comments never count)
        public static List<string> Hits(string text, Names names)
        {
            string code = LiteralGuardSpec.StripComments(text ?? "", true);
            var hits = new List<string>();
            foreach (Match m in Regex.Matches(code, @"\b(\w+)\s*\.\s*text\b"))
                if (names.Single.Contains(m.Groups[1].Value)) hits.Add(m.Value);
            // - a lambda reading x.text, then the names before it in its statement (anchored on the lambda: a scan from every word would
            //   crawl a long data file)
            foreach (Match m in Regex.Matches(code, @"\(\s*(\w+)\s*=>\s*\1\s*\.\s*text\b"))
            {
                int from = code.LastIndexOfAny(new[] { ';', '{', '}' }, m.Index) + 1;
                if (Regex.Matches(code.Substring(from, m.Index - from), @"\w+").Cast<Match>().Any(w => names.Lists.Contains(w.Value))) hits.Add(m.Value);
            }
            var locals = Regex.Matches(code, @"\b(?:var|\w+)\s+(\w+)\s*=\s*new\s+(\w+)\s*[({]").Cast<Match>()
                .Where(m => names.Parts.Contains(m.Groups[2].Value)).Select(m => m.Groups[1].Value).ToHashSet();
            foreach (Match m in Regex.Matches(code, @"\b(\w+)\s*\.\s*text\b"))
                if (locals.Contains(m.Groups[1].Value) && !names.Single.Contains(m.Groups[1].Value)) hits.Add(m.Value);
            return hits;
        }

        [Test, Category("Core")]
        public void NoCode_ReadsButtonText_OffAKitTapPart()
        {
            var names = _names;
            CollectionAssert.IsSubsetOf(new[] { "TsButton", "TsIconButton", "TsChip" }, names.Parts.ToList(), "precondition: the kit's tap parts were found");
            Assert.Contains("CaptionsButton", names.Single.ToList(), "precondition: a member typed as a kit part was found (VideoPanel.CaptionsButton)");
            var bad = new List<string>();
            int read = 0;
            foreach (string root in new[] { "Assets/Framework", "Assets/Apps" })
                foreach (string f in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
                {
                    string p = f.Replace('\\', '/');
                    if (p.EndsWith("/PressableTextGuardTests.cs")) continue;
                    read++;
                    bad.AddRange(Hits(File.ReadAllText(p), names).Select(h => p + ": " + h));
                }
            Assert.Greater(read, 1000, "precondition: the code and its tests were read");
            Assert.IsEmpty(bad, "a kit tap part's words are its Words (TsText); its Button.text is always empty:\n" + string.Join("\n", bad));
        }

        // The mutation proof: a planted read turns the scan red; a label's, a raw button's and the Words stay green
        [TestCase("Assert.AreEqual(\"Captions\", panel.CaptionsButton.text);", 1)]
        [TestCase("var chip = new TsChip(\"x\"); Assert.AreEqual(\"x\", chip.text);", 1)]
        [TestCase("var words = panel.AskChips.Select(c => c.text).ToList();", 1)]
        [TestCase("Assert.AreEqual(\"Captions\", panel.CaptionsButton.Words);", 0)]
        [TestCase("Assert.AreEqual(\"0:00\", panel.TimeText.text);", 0)]
        [TestCase("var names = panel.ChapterButtons.Select(b => b.text).ToList();", 0)]
        [TestCase("var b = new Button(); b.text = \"x\";", 0)]
        [TestCase("// panel.CaptionsButton.text", 0)]
        public void APlantedRead_IsCounted(string line, int expected)
        {
            Assert.AreEqual(expected, Hits(line, _names).Count, line);
        }
    }
}
