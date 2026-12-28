// The node-number guard (ED-13): code names an Editor node by id.
// Its number is a label the tab order may change; a value that only looks like a node number is allow-listed with why.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("TestKit")]
    public class NodeNumberGuardTests
    {
        private static readonly Dictionary<string, string> Allowed = new()
        {
            ["Assets/Framework/Wall/Runtime/Rules/OnTap/OnTapIdleRule.cs :: \"2.4\""] = "the Bob's period in seconds, a value",
            ["Assets/Framework/Wall/Runtime/Rules/OnTap/OnTapIdleRule.cs :: \"3.2\""] = "the Sway's period in seconds, a value",
            ["Assets/Framework/Wall/Runtime/Rules/OnTap/OnTapIdleRule.cs :: \"1.5\""] = "the Sway's calm value, a value",
            ["Assets/Framework/Services/Runtime/Ui/Theme/Rules/ScreenFormatRule.cs :: \"1.2\""] = "a tablet's type scale, a value",
            ["Assets/Framework/Services/Runtime/Settings/ServicesSettings.cs :: \"0.8\""] = "the music's volume default (22 Dec), a value",
            ["Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryTapLooks.cs :: \"0.3\""] = "a demo volume step, a value",
            ["Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryTapLooks.cs :: \"0.6\""] = "a demo volume step, a value",
            ["Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryStudy.cs :: \"0.1\""] = "the ring line's bolder option (U-CL-CARD-3 f23), a value",
        };

        private static readonly Regex Literal = new(@"""(\d+(?:\.\d+)+)""");
        private static readonly Regex Comment = new(@"/\*.*?\*/|//[^\r\n]*", RegexOptions.Singleline);

        private static HashSet<string> Numbers() => new(EditorIndex.Shared.AllNodes().Select(n => n.Number).Where(n => n.Contains('.')));

        public static List<string> Findings(string path, string text, HashSet<string> numbers) =>
            Literal.Matches(Comment.Replace(text, "")).Cast<Match>().Where(m => numbers.Contains(m.Groups[1].Value))
                .Select(m => path + " :: \"" + m.Groups[1].Value + "\"").Distinct().ToList();

        private static bool Code(string path) =>
            path.EndsWith(".cs") && !path.Contains("/Tests/") && !path.Contains("/TestKit/");

        [Test]
        public void NoCodeNamesAnEditorNodeByItsNumber()
        {
            var numbers = Numbers();
            Assert.Greater(numbers.Count, 60, "precondition: the index's node numbers were read");
            var found = new List<string>();
            int files = 0;
            foreach (string root in new[] { "Assets/Framework", "Assets/Apps" })
                foreach (string f in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
                {
                    string p = f.Replace('\\', '/');
                    if (!Code(p)) continue;
                    files++;
                    found.AddRange(Findings(p, File.ReadAllText(p), numbers));
                }
            Assert.Greater(files, 500, "precondition: the code was scanned");
            var fresh = found.Where(x => !Allowed.ContainsKey(x)).ToList();
            var stale = Allowed.Keys.Where(k => !found.Contains(k)).ToList();
            Assert.IsEmpty(fresh, "name the node by its id (EditorIndex.Find(id); NumberOf(id) for a label):\n" + string.Join("\n", fresh));
            Assert.IsEmpty(stale, "fixed: take these lines off the allow-list:\n" + string.Join("\n", stale));
        }

        [Test]
        public void OnePlantedNumber_TurnsTheGuardRed()
        {
            var numbers = Numbers();
            const string path = "Assets/Framework/Media/Editor/MediaRecordRows.cs";
            string text = File.ReadAllText(path);
            int before = Findings(path, text, numbers).Count;
            Assert.AreEqual(before + 1, Findings(path, text + "\nclass X { void Y(EditorPartContext c) => c.SelectNode(\"5.1\"); }\n", numbers).Count);
            Assert.AreEqual(before, Findings(path, text + "\n// c.SelectNode(\"5.1\")\n", numbers).Count, "a comment is not code");
        }

        [Test]
        public void EveryNodeTheCodeNames_IsAnIdOfTheIndex()
        {
            var index = EditorIndex.Shared;
            var named = new List<(string What, string Id)>();
            named.AddRange(AppUnprompted.Build().All.Select(d => ("unprompted " + d.Id, d.Node)));
            named.AddRange(EffectKinds.All.Select(k => ("effect kind " + k.Name, k.HomeId)));
            named.AddRange(MediaKitRows.Clients.Select(c => ("media kit client " + c.Name, c.Node)));
            named.Add(("Publish content", ContentTabRows.Group));
            named.Add(("Publish data checks", DataChecksRows.Group));
            named.Add(("Publish before a build", BeforeABuildRows.Group));
            named.Add(("the records' node", MediaRecordRows.RecordsNode));
            Assert.Greater(named.Count, 30, "precondition: the registries were composed");
            var broken = named.Where(x => index.Find(x.Id).Node == null).Select(x => x.What + " -> " + x.Id).ToList();
            Assert.IsEmpty(broken, "these name no node id of the index:\n" + string.Join("\n", broken));
        }
    }
}
