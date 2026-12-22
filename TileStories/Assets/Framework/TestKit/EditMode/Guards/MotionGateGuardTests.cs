// Kit parts ask UiMotion.Of and tap through TsTap, nothing own.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    [Category("TestKit")]
    public class MotionGateGuardTests
    {
        private const string Kit = "Assets/Framework/Services/Runtime/Ui";
        private static readonly Regex LineComment = new(@"//[^\n]*");
        private static readonly Regex OwnFlag = new(@"\bbool\s+ReduceMotion\b|\bbool\s+_?reduceMotion\b|\bSetReduceMotion\s*\(|\bThemeController\.Motion\b");
        private static readonly Regex GlobalMotion = new(@"\bUiMotion\.MotionNow\s*\(");
        private static readonly Regex MotionClass = new(@"""ts-motion-");
        private static readonly Regex OwnClick = new(@"\bnew\s+Clickable\s*\(|RegisterCallback\s*<\s*ClickEvent\s*>");
        private static readonly Regex ButtonPart = new(@"class\s+\w+\s*:\s*(?:Button|Toggle)\b");

        private static readonly string[] MotionHomes = { "/Ui/Motion/", "/Ui/Effects/" };

        public static readonly Dictionary<string, string> GlobalMotionAllowed = new()
        {
            ["Components/Surfaces/Light/TsLight.cs"] = "element-less test seams Reduced / Saving (the live light's clock)",
            ["Components/Talk/TsVoiceRecorder.cs"] = "element-less test seam Saving (the blur under the recorder)",
        };

        public static readonly Dictionary<string, string> ClickAllowed = new()
        {
            ["Components/Fields/TsField.cs"] = "the field-as-button adds and removes its press with its kind: next kit round",
            ["Components/Messages/TsNotice.cs"] = "a notice's tap set and cleared by its caller: next kit round",
            ["Path/PathListView.cs"] = "the veil's close tap (a scrim, no cue by design)",
            ["Components/Controls/TsSwitch.cs"] = "Unity's Toggle: its own click, the select cue on the visitor's change",
        };

        private static IEnumerable<(string rel, string code)> KitFiles() =>
            Directory.GetFiles(Kit, "*.cs", SearchOption.AllDirectories)
                .Select(p => p.Replace('\\', '/'))
                .Where(p => !p.EndsWith("Rule.cs"))
                .Select(p => (p.Substring(Kit.Length + 1), LineComment.Replace(File.ReadAllText(p), "")));

        [Test]
        public void NoKitPart_ReadsAMotionFlagOfItsOwn()
        {
            var red = new List<string>();
            foreach (var (rel, code) in KitFiles())
            {
                string path = "/Ui/" + rel;
                bool home = MotionHomes.Any(path.Contains);
                if (OwnFlag.IsMatch(code) && !home) red.Add(rel + ": own motion flag (ask UiMotion.Of(this, kind))");
                if (GlobalMotion.IsMatch(code) && !home && !GlobalMotionAllowed.ContainsKey(rel)) red.Add(rel + ": UiMotion.MotionNow (ask UiMotion.Of(this, kind))");
                if (MotionClass.IsMatch(code) && !path.Contains("/Ui/Motion/") && !path.Contains("/Ui/Theme/")) red.Add(rel + ": a ts-motion- class (UiMotion.ReducedClass / CalmClass)");
            }
            foreach (string rel in GlobalMotionAllowed.Keys)
                Assert.IsTrue(File.Exists(Kit + "/" + rel) && GlobalMotion.IsMatch(File.ReadAllText(Kit + "/" + rel)), rel + ": allowance no longer needed, remove it");
            Assert.IsEmpty(red, string.Join("\n", red));
        }

        [Test]
        public void EveryKitTap_GoesThroughTsTap()
        {
            var red = new List<string>();
            foreach (var (rel, code) in KitFiles())
            {
                if (rel.EndsWith("/TsTap.cs") || ClickAllowed.ContainsKey(rel)) continue;
                if (OwnClick.IsMatch(code)) red.Add(rel + ": own Clickable / ClickEvent (TsTap.Hook)");
                if (ButtonPart.IsMatch(code) && !code.Contains("TsTap.Hook(") && !Regex.IsMatch(code, @":\s*TsPressable\b"))
                    red.Add(rel + ": a Button part off TsPressable without TsTap.Hook");
            }
            foreach (string rel in ClickAllowed.Keys)
                Assert.IsTrue(File.Exists(Kit + "/" + rel), rel + ": allowance for a file that is gone, remove it");
            Assert.IsEmpty(red, string.Join("\n", red));
        }
    }
}
