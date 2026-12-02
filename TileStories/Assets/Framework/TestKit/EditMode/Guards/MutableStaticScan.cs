using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace TileStories.Editor.Tests
{
    // The one mutable-static detector of the source guards (StaticStateGuardTests, RulePurityTests).
    // A MUTABLE STATIC is a static field that is neither const nor readonly, a static auto-property with a setter, a static event, or
    // a static readonly collection created empty (filled later, so it is state). Comments and string literals are not code and are
    // blanked first (the same blanking as RenderTargetGuardTests). Each static is named "Type.member" by its innermost enclosing type.
    public static class MutableStaticScan
    {
        // Comments, then string / char literals, blanked in ONE left-to-right pass (a "//" inside a string is not a comment)
        public static readonly Regex NotCode = new(
            @"//[^\n]*|/\*.*?\*/|@""(?:[^""]|"""")*""|""(?:[^""\\\n]|\\.)*""|'(?:[^'\\\n]|\\.)'", RegexOptions.Singleline);

        private static readonly Regex TypeHeader = new(@"\b(?:class|struct|record|interface|enum)\s+(?<name>[A-Za-z_]\w*)");

        // A static member's declaration up to what follows its name: "=>" a computed property, "=" or ";" a field or event, "{" a property
        private static readonly Regex Declaration = new(
            @"(?<![\w.])static\s+(?:(?:public|private|internal|protected|new|volatile|unsafe)\s+)*(?<event>event\s+)?(?<readonly>readonly\s+)?"
            + @"(?<type>(?:[\w<>\[\],.?]|\s|(?<=[<,\s])\([^()]*\))+?)\s+(?<name>[A-Za-z_]\w*)\s*(?<tail>=>|=|;|\{)");

        private static readonly Regex AutoSetter = new(
            @"^\{\s*(?:(?:public|private|internal|protected)\s+)?get\s*;\s*(?:(?:public|private|internal|protected)\s+)?set\s*;");

        private static readonly Regex MutableCollection = new(@"^(?:Dictionary|List|HashSet|Queue|Stack|SortedDictionary|SortedSet|LinkedList)\s*<");

        private static readonly Regex EmptyNew = new(@"^\s*new\s*(?:[\w<>,.\s\[\]()]*?)?\(\s*[^)]*\)\s*;");

        private static readonly HashSet<string> NotAType = new() { "class", "struct", "record", "interface", "enum", "void" };

        // A source with its comments and literals blanked to spaces (positions kept)
        public static string Blank(string source) => NotCode.Replace(source, m => new string(' ', m.Length));

        // The mutable statics of every .cs under the folders, as "Type.member", distinct and in ordinal order
        public static List<string> Scan(IEnumerable<string> folders, out int filesScanned)
        {
            var found = new List<string>();
            filesScanned = 0;
            foreach (string folder in folders)
                foreach (string file in Directory.GetFiles(folder, "*.cs", SearchOption.AllDirectories))
                {
                    filesScanned++;
                    found.AddRange(MutableStatics(Blank(File.ReadAllText(file))));
                }
            return found.Distinct().OrderBy(s => s, System.StringComparer.Ordinal).ToList();
        }

        // The mutable statics one blanked source declares, each named by its innermost enclosing type
        public static IEnumerable<string> MutableStatics(string code)
        {
            // - each type's body: from its header's "{" to the matching "}"
            var bodies = new List<(int Start, int End, string Name)>();
            foreach (Match header in TypeHeader.Matches(code))
            {
                int open = code.IndexOf('{', header.Index), semicolon = code.IndexOf(';', header.Index);
                if (open < 0 || (semicolon >= 0 && semicolon < open)) continue;
                int depth = 0, close = open;
                for (; close < code.Length; close++)
                {
                    if (code[close] == '{') depth++;
                    else if (code[close] == '}' && --depth == 0) break;
                }
                bodies.Add((open, close, header.Groups["name"].Value));
            }
            foreach (Match d in Declaration.Matches(code))
            {
                string type = d.Groups["type"].Value.Trim(), name = d.Groups["name"].Value, tail = d.Groups["tail"].Value;
                if (NotAType.Contains(type) || name == "operator" || type.EndsWith("operator") || tail == "=>") continue;
                bool mutable;
                if (d.Groups["event"].Success) mutable = tail != "{";   // an event with its own add / remove keeps a field the scan sees
                else if (tail == "{") mutable = AutoSetter.IsMatch(code.Substring(d.Index + d.Length - 1));
                else if (d.Groups["readonly"].Success)
                    mutable = MutableCollection.IsMatch(type) && tail == "=" && EmptyNew.IsMatch(code.Substring(d.Index + d.Length));
                else mutable = true;
                if (!mutable) continue;
                string owner = bodies.Where(b => b.Start < d.Index && d.Index < b.End).OrderByDescending(b => b.Start)
                    .Select(b => b.Name).FirstOrDefault() ?? "?";
                yield return owner + "." + name;
            }
        }
    }
}
