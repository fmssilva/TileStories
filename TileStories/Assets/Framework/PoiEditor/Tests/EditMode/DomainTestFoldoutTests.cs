// Every Global Scene domain ends in the same Test sub-foldout
// One TestGuideState per domain: Test open by default, its three guides collapsed; walked by reflection.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    [Category("PoiEditor")]
    public class DomainTestFoldoutTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;

        [Test]
        public void EveryDomainsTestFoldout_OpensByDefault_WithItsThreeGuidesCollapsed()
        {
            var window = ScriptableObject.CreateInstance<POIEditorToolWindow>();
            try
            {
                var stateType = typeof(POIEditorToolWindow).GetNestedType("TestGuideState", BindingFlags.NonPublic);
                Assert.IsNotNull(stateType, "TestGuideState must exist");
                var fields = typeof(POIEditorToolWindow).GetFields(Instance).Where(f => f.FieldType == stateType).ToList();
                CollectionAssert.IsSupersetOf(fields.Select(f => f.Name).ToList(), new[]
                {
                    "_labelsAndFontsTest", "_markerTest", "_orientationTest", "_badgeTest", "_outlineTest", "_effectsTest", "_hierarchyTest",
                    "_lodTest", "_displacementTest"
                }, "every visual domain has its Test sub-foldout state");

                foreach (var field in fields)
                {
                    object state = field.GetValue(window);
                    Assert.IsNotNull(state, field.Name + " must be constructed at field-init time");
                    Assert.IsTrue((bool)stateType.GetField("Open").GetValue(state), field.Name + ": Test foldout defaults open");
                    foreach (string guide in new[] { "Scene", "Playmode", "Device" })
                        Assert.IsFalse((bool)stateType.GetField(guide).GetValue(state), field.Name + ": " + guide + " guide defaults collapsed");
                }
            }
            finally { Object.DestroyImmediate(window); }
        }

        [Test]
        public void TheGuideFoldouts_AreDrawnOnlyByTheSharedHelper()
        {
            string root = Path.GetFullPath(EditorPaths.PoiEditor);
            var offenders = new List<string>();
            string[] files = Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories);
            Assert.Greater(files.Length, 0, "not vacuous: the scan read the POI Editor's sources in " + root);
            foreach (string file in files)
            {
                if (file.EndsWith("POIEditorToolWindow.DomainTest.cs")) continue;
                string src = File.ReadAllText(file);
                if (src.Contains("\"How to Scene Test\"") || src.Contains("DrawTestGuideFoldout("))
                    offenders.Add(Path.GetFileName(file));
            }
            Assert.IsEmpty(offenders, "use DrawDomainTestSubSection instead: " + string.Join(", ", offenders));
        }
    }
}
