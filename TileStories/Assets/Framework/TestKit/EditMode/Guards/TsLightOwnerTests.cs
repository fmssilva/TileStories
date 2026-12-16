// Only the App tab's light names its materials: the card and the guide ask TsLight, never the materials.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;
using UnityEngine.UIElements;

namespace TileStories.Editor.Tests
{
    // DC-160: TsLight (App tab) owns the RimSweep and SectionGlass materials, moved out of the card. Scanned: the framework's C#, USS,
    // TSS and UXML outside Tests/ folders. Allowed: the light's folder, the Comet effect's folder and this guard; the U-DC12 cost spike (DevTools,
    // never shipped) measures the two materials by name. The card's old owner, CardLight, is named nowhere (word match: the test fixture
    // CardLightSceneTests keeps its name).
    [Category("TestKit")]
    public class TsLightOwnerTests
    {
        private const string LightFolder = "Services/Runtime/Ui/Components/Surfaces/Light/";
        private const string CometFolder = "Services/Runtime/Ui/Effects/Comet/";
        private const string Spike = "DevTools/Spikes/LiveCostSpike.cs";
        // - this guard names both to plant them
        private const string Self = "TestKit/EditMode/Guards/TsLightOwnerTests.cs";
        private static readonly string[] Kinds = { "*.cs", "*.uss", "*.tss", "*.uxml" };
        private static readonly Regex Materials = new(@"\b(RimSweep|SectionGlass)\b");
        private static readonly Regex OldOwner = new(@"\bCardLight\b");

        // The framework's sources outside Tests/, as (path relative to Framework/, text)
        private static List<(string Path, string Source)> Sources()
        {
            string root = FrameworkPaths.Framework + "/";
            return Kinds.SelectMany(k => Directory.GetFiles(FrameworkPaths.Framework, k, SearchOption.AllDirectories)).Select(p => p.Replace('\\', '/'))
                .Where(p => !p.Contains("/Tests/")).Select(p => (p.Substring(root.Length), File.ReadAllText(p))).ToList();
        }

        // "path" for every source matching `pattern`, outside the allowed folders and files
        public static List<string> Hits(IEnumerable<(string Path, string Source)> sources, Regex pattern, ICollection<string> allowed) =>
            sources.Where(s => !allowed.Any(a => s.Path.StartsWith(a)) && pattern.IsMatch(s.Source)).Select(s => s.Path)
                .OrderBy(p => p, System.StringComparer.Ordinal).ToList();

        [Test]
        public void OnlyTsLight_AndTheComet_NameTheLightMaterials_AndCardLightIsGone()
        {
            var sources = Sources();
            Assert.Greater(sources.Count, 300, "precondition: the framework's sources were read");
            Assert.IsTrue(sources.Any(s => s.Path == LightFolder + "TsLight.cs"), "precondition: TsLight.cs lives in " + LightFolder);
            Assert.IsTrue(sources.Any(s => s.Path == Spike), "precondition: the allowed spike exists (delete its line when it goes)");
            Assert.IsTrue(File.Exists(FrameworkPaths.ServicesRoot + "/Runtime/Resources/" + TsLight.SweepMaterialPath + ".mat")
                && File.Exists(FrameworkPaths.ServicesRoot + "/Runtime/Resources/" + TsLight.GlassMaterialPath + ".mat"), "the materials live in Services' Resources");
            CollectionAssert.IsEmpty(Hits(sources, Materials, new[] { LightFolder, CometFolder, Spike, Self }),
                "a light material named outside TsLight: ask TsLight (Glass, Sweep) instead");
            CollectionAssert.IsEmpty(Hits(sources, OldOwner, new[] { Self }), "CardLight is now TsLight (App tab, DC-160)");
        }

        // U-CL K3b: one light per tree -- the parts under an owner (the card's stack, a panel) share its light; another tree has its own
        [Test]
        public void TsLightOf_GivesEveryPartOfATree_ItsOneLight()
        {
            var stack = new VisualElement();
            var panel = new VisualElement();
            var bubble = new VisualElement();
            stack.Add(panel);
            panel.Add(bubble);
            var light = TsLight.Of(stack);
            Assert.AreSame(light, TsLight.Of(bubble), "a part inside finds the tree's light");
            Assert.AreSame(light, TsLight.Of(stack), "asked again: the same light");
            Assert.AreEqual(1, stack.hierarchy.Children().Count(c => c.name == "light"), "one hidden holder");
            Assert.AreNotSame(light, TsLight.Of(new VisualElement()), "another tree: its own light");
        }

        // The check catches what it is for, on planted sources
        [Test]
        public void APlantedName_IsFound_OutsideTheAllowedFolders()
        {
            var planted = new List<(string, string)>
            {
                ("Card/Runtime/X.cs", "new Material(\"RimSweep\")"),
                (LightFolder + "TsLight.cs", "SectionGlass"),
                ("Guide/Runtime/Y.cs", "var light = new CardLight(host);"),
                ("Card/Runtime/Z.cs", "CardLightSceneTests"),
            };
            CollectionAssert.AreEqual(new[] { "Card/Runtime/X.cs" }, Hits(planted, Materials, new[] { LightFolder }));
            CollectionAssert.AreEqual(new[] { "Guide/Runtime/Y.cs" }, Hits(planted, OldOwner, new string[0]));
        }
    }
}
