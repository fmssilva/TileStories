using System.Linq;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    // The generated `shown`: the rule on a planted index, then the live registries.
    // render_index.py writes `shown` from the C# sources; EditorShownRule is its twin. The parity test is the proof they agree: each
    // node and each tab of the real index, its stored value against the rule over the live registries.
    [Category("PoiEditor")]
    public class EditorShownRuleTests
    {
        // A built block T; node n holds the parts given (each "id:status[:flag]"), tool = its Unity tool
        private static EditorIndex Planted(string status, string parts, string tool = "", string block = "T") => EditorIndex.Parse(
            "{\"builtBlocks\":[\"T\"],\"tabs\":[{\"id\":\"t\",\"nodes\":[{\"id\":\"n\",\"number\":\"1.1\",\"name\":\"Node\",\"status\":\"" + status + "\",\"block\":\"" + block
            + "\"," + (tool == "" ? "" : "\"unityTool\":\"" + tool + "\",") + "\"parts\":[" + string.Join(",", parts.Split(' ').Select(p =>
            {
                var x = p.Split(':');
                return "{\"id\":\"" + x[0] + "\",\"name\":\"" + x[0] + "\",\"status\":\"" + x[1] + "\"" + (x.Length > 2 ? ",\"flag\":\"" + x[2] + "\"" : "") + "}";
            })) + "],\"rows\":[{\"id\":\"r\",\"name\":\"R\",\"kind\":\"passive\",\"status\":\"decided\",\"part\":\"live\"}]}]}]}");

        private static string State(EditorIndex index, params string[] drawers) =>
            EditorShownRule.Of(index, index.AllNodes().Single(), new EditorShownRule.Drawn(drawers.Contains, id => false, id => false)).ToString();

        [Test]
        public void TheRule_GivesEachOfItsFiveOutcomes_OnAPlantedNode()
        {
            Assert.AreEqual("built", State(Planted("decided", "a:decided b:decided"), "a", "b"), "every unit drawn");
            Assert.AreEqual("built (part) 1 of 2", State(Planted("decided", "a:decided b:decided"), "a"), "some drawn");
            Assert.AreEqual("planned", State(Planted("decided", "a:decided b:decided")), "none drawn");
            Assert.AreEqual("later", State(Planted("later", "a:later")), "none drawn, a later node");
            Assert.AreEqual("LAB", State(Planted("decided", "a:decided", block: "none")), "a Lab node");
            Assert.AreEqual("built", State(Planted("decided", "a:decided b:decided:LAB"), "a"), "a LAB part is no unit");
            Assert.AreEqual("built", State(Planted("decided", "live:decided")), "a live row (a passive line of a built block) draws its part");
            Assert.AreEqual("built", State(Planted("Unity-only", "a:Unity-only", tool: "Scene view")), "a Unity-only part of a tool node is the tool's");
            Assert.AreEqual("planned", State(Planted("decided", "a:decided", tool: "Scene view")), "a decided part of a tool node still needs a drawer");
        }

        [Test]
        public void EveryNodeAndTab_OfTheRealIndex_StoresWhatTheRuleSaysOverTheLiveRegistries()
        {
            var index = EditorIndex.Shared;
            var drawn = EditorShownRule.Live;
            var wrong = index.AllNodes().Where(n => EditorShownRule.Of(index, n, drawn).State != n.Shown)
                .Select(n => n.Number + " " + n.Name + ": stored " + n.Shown + ", the registries say " + EditorShownRule.Of(index, n, drawn)).ToList();
            wrong.AddRange(index.Tabs.Where(t => EditorShownRule.Of(index, t, drawn).State != t.Shown)
                .Select(t => "tab " + t.Number + " " + t.Name + ": stored " + t.Shown + ", the registries say " + EditorShownRule.Of(index, t, drawn)));
            CollectionAssert.IsEmpty(wrong, "run render_index.py: its `shown` follows the sources");
            Assert.GreaterOrEqual(index.AllNodes().Count(n => n.Shown == "built"), 10, "precondition: built nodes were compared");
            foreach (string number in new[] { "app.design-system.looks", "app.design-system.primitives", "app.design-system.ui-components", "app.design-system.motion" })
                Assert.AreEqual("built", index.Find(number).Node.Shown, number + " reads built");
            Assert.AreEqual("built (part)", index.AllNodes().Single(n => n.Id == "app.policy").Shown, "1.5 reads built (part)");
            Assert.AreEqual("built", index.AllNodes().Single(n => n.Id == "publish.content").Shown, "9.2 Content reads built (M3k)");
            Assert.AreEqual("built (part)", index.AllNodes().Single(n => n.Id == "publish.before-a-build").Shown, "9.7 Before a build reads built (part) (U-DC19)");
            Assert.AreEqual("built", index.AllNodes().Single(n => n.Id == "publish.data-checks").Shown, "9.6 Data checks reads built (U-MD16b)");
            Assert.IsTrue(index.TabOf("publish").Nodes.Where(n => n.Number != "9.2" && n.Number != "9.6" && n.Number != "9.7").All(n => n.Shown == "planned"), "tab 9's other nodes read planned");
        }
    }
}
