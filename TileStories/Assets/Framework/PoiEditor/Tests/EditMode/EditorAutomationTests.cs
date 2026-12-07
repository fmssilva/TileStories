using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Editor;
using TileStories.Editor.Tests;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace TileStories.Tests
{
    // The unattended switch: its sources, the run hook, the chip and file picks.
    // The four sources, the named session's Begin / End in SessionState, the run hook that arms every test run, the POI Editor's
    // chip with its End button (a real window, real clicks) and a file pick that picks nothing.
    [Category("PoiEditor")]
    public class EditorAutomationTests
    {
        private string _begunBefore;
        private string _environmentBefore;
        private PoiEditorWindowHost _window;
        private PathRowHost _pathHost;

        [SetUp]
        public void SetUp()
        {
            _begunBefore = EditorAutomation.BegunBy;
            _environmentBefore = Environment.GetEnvironmentVariable(EditorAutomation.EnvironmentVariable);
            EditorAutomation.End();
        }

        [TearDown]
        public void TearDown()
        {
            EditorAutomationChip.DrawnProbe = null;
            EditorAutomationChip.EndRectProbe = null;
            _window?.Close();
            if (_pathHost != null) _pathHost.Close();
            Environment.SetEnvironmentVariable(EditorAutomation.EnvironmentVariable, _environmentBefore);
            EditorAutomation.End();
            if (_begunBefore != "") EditorAutomation.Begin(_begunBefore);
        }

        // ---------- the four sources ----------

        [Test]
        public void EachSourceAlone_TurnsItOn_NoneLeavesItOff()
        {
            Assert.IsFalse(EditorAutomation.IsUnattended(false, false, "", null), "no source: attended");
            Assert.IsTrue(EditorAutomation.IsUnattended(true, false, "", null), "batch mode");
            Assert.IsTrue(EditorAutomation.IsUnattended(false, true, "", null), "a test run");
            Assert.IsTrue(EditorAutomation.IsUnattended(false, false, "mcp", null), "a named session");
            Assert.IsTrue(EditorAutomation.IsUnattended(false, false, "", "1"), "the environment variable");
            Assert.IsFalse(EditorAutomation.IsUnattended(false, false, "", "0"), "the variable at anything but 1: off");
        }

        // Begin and End write the session to SessionState (a domain reload keeps it; the Editor's end clears it), and so does the run hook
        [Test]
        public void TheSessionAndTheTestRun_LiveInSessionState()
        {
            EditorAutomation.Begin("unit");
            Assert.AreEqual("unit", SessionState.GetString(EditorAutomation.BegunByKey, ""), "Begin stores the session in SessionState");
            CollectionAssert.Contains(EditorAutomation.ActiveSources, "session: unit");

            EditorAutomation.End();
            Assert.AreEqual("", SessionState.GetString(EditorAutomation.BegunByKey, ""), "End turns the session off");
            CollectionAssert.DoesNotContain(EditorAutomation.ActiveSources, "session: unit");
            Assert.AreNotEqual("", SessionState.GetString(EditorAutomation.TestRunStartKey, ""), "the run's flag is in SessionState too");
        }

        [Test]
        public void TheEnvironmentVariable_TurnsItOn()
        {
            Environment.SetEnvironmentVariable(EditorAutomation.EnvironmentVariable, "1");
            CollectionAssert.Contains(EditorAutomation.ActiveSources, EditorAutomation.EnvironmentVariable + "=1");
            Assert.IsTrue(EditorAutomation.ShowsChip, "the variable is shown in the POI Editor");
            Environment.SetEnvironmentVariable(EditorAutomation.EnvironmentVariable, null);
            CollectionAssert.DoesNotContain(EditorAutomation.ActiveSources, EditorAutomation.EnvironmentVariable + "=1");
        }

        // Every test run is unattended: the run's one hook (TestRunBoundary, an assembly PrebuildSetup that runs before Play Mode for
        // every run, every assembly) armed this one; nothing else arms the flag. Disarmed, nothing is left on (planted case)
        [Test]
        public void EveryTestRun_IsArmedByTheRunHook()
        {
            bool isTheHook = typeof(TestRunBoundary).Assembly.CustomAttributes.Any(a => a.AttributeType == typeof(PrebuildSetupAttribute)
                && a.ConstructorArguments.Any(c => c.Value as Type == typeof(TestRunBoundary)));
            Assert.IsTrue(isTheHook, "TestRunBoundary is the run's PrebuildSetup");
            Assert.IsTrue(EditorAutomation.TestRunArmed, "this run was armed by the run hook");
            Assert.IsTrue(EditorAutomation.Unattended);

            Assume.That(!Application.isBatchMode && _environmentBefore != "1", "the planted half needs no other source");
            EditorAutomation.DisarmTestRun();
            try { Assert.IsFalse(EditorAutomation.Unattended, "without the run's flag nothing is on: the hook's flag is what turned it on"); }
            finally { EditorAutomation.ArmTestRun(); }
            Assert.IsTrue(EditorAutomation.Unattended, "re-armed");
        }

        // ---------- the chip ----------

        // A test run alone draws no chip; a named session draws it with End; End turns the session off and the chip goes
        [UnityTest]
        public IEnumerator TheChip_ShowsForASession_AndItsEndButtonEndsIt()
        {
            Assume.That(!Application.isBatchMode && _environmentBefore != "1", "only the session shows the chip here");
            var drawn = new List<Rect>();
            Rect end = default;
            EditorAutomationChip.DrawnProbe = r => drawn.Add(r);
            EditorAutomationChip.EndRectProbe = r => end = r;
            _window = new PoiEditorWindowHost(new WallConfigData(), "_showGlobalMarker");

            yield return _window.WaitForRepaint();
            Assert.IsEmpty(drawn, "a test run alone shows no chip");

            EditorAutomation.Begin("chip-test");
            yield return _window.WaitForRepaint();
            Assert.IsNotEmpty(drawn, "the session draws the chip");
            Assert.Greater(end.width, 0f, "with its End button");

            _window.ClickAt(end.center);
            Assert.AreEqual("", EditorAutomation.BegunBy, "End ended the session");

            drawn.Clear();
            yield return _window.WaitForRepaint();
            Assert.IsEmpty(drawn, "the chip is gone");
        }

        // ---------- a file pick ----------

        // One Scene Configuration path row, drawn by the real DrawPathRow
        private sealed class PathRowHost : EditorWindow
        {
            public string Path = "Assets/Apps/LivingRoom/Data";
            public Rect Browse;
            public int Repaints;

            private void OnGUI()
            {
                POIEditorToolWindow.DrawPathRow("Wall data folder", ref Path, null, out _, out _, out Rect browse);
                // - a Layout event's rects are placeholders: keep the painted one
                if (Event.current.type == EventType.Repaint) { Browse = browse; Repaints++; }
            }
        }

        [Test]
        public void Unattended_APickReturnsNothing_AndLogsIt()
        {
            Assert.IsTrue(EditorAutomation.Unattended, "precondition: unattended, so no OS panel can open");
            LogAssert.Expect(LogType.Log, "[EditorFilePicker] unattended: \"Select folder\" -> nothing picked");
            Assert.IsNull(EditorFilePicker.PickFolder("Select folder", Application.dataPath));
            LogAssert.Expect(LogType.Log, "[EditorFilePicker] unattended: \"Select file\" -> nothing picked");
            Assert.IsNull(EditorFilePicker.PickFile("Select file", Application.dataPath, "prefab"));
        }

        // A real click on a path row's browse button: nothing picked, the field keeps its value
        [UnityTest]
        public IEnumerator Unattended_ABrowseClick_LeavesTheFieldUnchanged()
        {
            Assert.IsTrue(EditorAutomation.Unattended, "precondition: unattended, so no OS panel can open");
            _pathHost = ScriptableObject.CreateInstance<PathRowHost>();
            _pathHost.ShowUtility();
            _pathHost.position = new Rect(80f, 80f, 700f, 60f);
            _pathHost.Focus();
            for (int i = 0; i < 120 && _pathHost.Repaints == 0; i++) { _pathHost.Repaint(); yield return null; }
            Assert.Greater(_pathHost.Browse.width, 10f, "precondition: the browse button was painted");

            LogAssert.Expect(LogType.Log, "[EditorFilePicker] unattended: \"Select Wall data folder\" -> nothing picked");
            _pathHost.Focus();
            _pathHost.SendEvent(new Event { type = EventType.MouseDown, button = 0, clickCount = 1, mousePosition = _pathHost.Browse.center });
            _pathHost.SendEvent(new Event { type = EventType.MouseUp, button = 0, clickCount = 1, mousePosition = _pathHost.Browse.center });

            Assert.AreEqual("Assets/Apps/LivingRoom/Data", _pathHost.Path, "nothing picked: the field is unchanged");
        }
    }
}
