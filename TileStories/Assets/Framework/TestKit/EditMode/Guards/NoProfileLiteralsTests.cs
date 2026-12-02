using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Behaviour never reads a profile option's name: no such literal in runtime code.
    // (_6.0 section 3, "Scope model".) No quoted literal equal to a declared style, audience or depth option in the runtime's code
    // outside Data/. The names are read from where they are declared, never typed
    // here: the styles from the theme's `style` knob (Theme.default.asset); audience and depth join when M2 declares them. A look or a
    // text that differs by option is a cell (ProfileValues), never an `if (style == "playful")`. Today's hits = a ratchet list that
    // only shrinks. Comments are blanked; a literal is matched whole, case-insensitively.
    [Category("TestKit")]
    public class NoProfileLiteralsTests
    {
        private const string StyleKnob = "style";

        // - "path relative to Framework/ | literal": the runtime's option-name literals today, each with why (empty: none)
        private static readonly Dictionary<string, string> Ratchet = new();

        private static readonly Regex Comment = new(@"//[^\n]*|/\*.*?\*/", RegexOptions.Singleline);
        private static readonly Regex Literal = new(@"@?""(?<text>(?:[^""\\\n]|\\.)*)""");

        // The declared option names: the theme's style options (audience and depth: M2)
        private static List<string> DeclaredNames()
        {
            var theme = AssetDatabase.LoadAssetAtPath<ThemeAsset>(FrameworkPaths.ThemeDefaultAsset);
            Assert.IsNotNull(theme, "precondition: the shipped theme loads from " + FrameworkPaths.ThemeDefaultAsset);
            return theme.Knobs.Where(k => k.knob == StyleKnob).Select(k => k.option).Where(o => !string.IsNullOrEmpty(o)).Distinct().ToList();
        }

        // "path | literal" for every quoted literal of the sources equal to one of the names (comments blanked)
        public static List<string> Hits(IEnumerable<(string Path, string Source)> sources, ICollection<string> names)
        {
            var lower = new HashSet<string>(names.Select(n => n.ToLowerInvariant()));
            var hits = new List<string>();
            foreach (var (path, source) in sources)
                foreach (Match m in Literal.Matches(Comment.Replace(source, " ")))
                    if (lower.Contains(m.Groups["text"].Value.ToLowerInvariant())) hits.Add(path + " | " + m.Groups["text"].Value);
            return hits.Distinct().OrderBy(h => h, StringComparer.Ordinal).ToList();
        }

        // The runtime's sources outside Data/, as (path relative to Framework/, text)
        private static List<(string, string)> RuntimeSources()
        {
            string root = FrameworkPaths.Framework + "/";
            return Directory.GetDirectories(FrameworkPaths.Framework).Select(d => d.Replace('\\', '/') + "/Runtime").Append(FrameworkPaths.LookKit)
                .Where(Directory.Exists).SelectMany(r => Directory.GetFiles(r, "*.cs", SearchOption.AllDirectories)).Select(p => p.Replace('\\', '/'))
                .Where(p => !p.Contains("/Data/")).Select(p => (p.Substring(root.Length), File.ReadAllText(p))).ToList();
        }

        [Test]
        public void TheRuntime_NamesNoProfileOption_OutsideData_ButTheRatchet()
        {
            var names = DeclaredNames();
            Assert.GreaterOrEqual(names.Count, 2, "precondition: the declared option names were read (" + string.Join(", ", names) + ")");
            var sources = RuntimeSources();
            Assert.Greater(sources.Count, 300, "precondition: the runtime's sources were read");
            var hits = Hits(sources, names);
            var unlisted = hits.Where(h => !Ratchet.ContainsKey(h)).ToList();
            CollectionAssert.IsEmpty(unlisted, "behaviour reads an option's name: make the value a cell (ProfileValues) or a declared trait");
            CollectionAssert.IsEmpty(Ratchet.Keys.Where(k => !hits.Contains(k)).ToList(), "a ratchet line no longer needed: delete it");
        }

        // The check catches what it is for, on handed-in sources: a style name as a literal is red, in a comment or inside a word it is not
        [Test]
        public void APlantedStyleLiteral_IsFound_ButNotInACommentOrAWord()
        {
            var planted = new[]
            {
                ("D/Runtime/Look.cs", "bool Fun(string s) => s == \"Playful\"; // \"premium\" in a comment\nstring k = \"playful_frame\";"),
            };
            CollectionAssert.AreEqual(new[] { "D/Runtime/Look.cs | Playful" }, Hits(planted, new[] { "premium", "playful" }));
        }
    }
}
