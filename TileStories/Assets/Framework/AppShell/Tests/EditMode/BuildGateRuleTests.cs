using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Editor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.TestTools;

namespace TileStories.Tests
{
    // The build gates' one policy and the real gates under an unattended run.
    // BuildGateRule, then the real gates: a developer-only switch ON or
    // stand-in markers in the scene fail the build with the reason; -allowDevSwitches warns and builds; attended, the gate asks.
    [Category("AppShell")]
    public class BuildGateRuleTests
    {
        private GameObject _anchor;

        [TearDown]
        public void TearDown()
        {
            EditorDecision.Responder = null;
            if (_anchor != null) Object.DestroyImmediate(_anchor);
        }

        [Test]
        public void DevSwitches_NoneOn_Pass_TheArgument_Warn_Else_Ask()
        {
            Assert.AreEqual(BuildGateStep.Pass, BuildGateRule.DevSwitches(0, false));
            Assert.AreEqual(BuildGateStep.Pass, BuildGateRule.DevSwitches(0, true));
            Assert.AreEqual(BuildGateStep.Warn, BuildGateRule.DevSwitches(2, allowDevSwitches: true), "-allowDevSwitches: warn and build");
            Assert.AreEqual(BuildGateStep.Ask, BuildGateRule.DevSwitches(2, allowDevSwitches: false), "attended: the question; unattended: its Cancel");
        }

        [Test]
        public void Reasons_NameTheSwitch_AndTheCount()
        {
            StringAssert.Contains("LivingRoom: Add effects demo grid is ON", BuildGateRule.DevSwitchFailure(new[] { "LivingRoom: Add effects demo grid is ON" }));
            StringAssert.Contains(BuildGateRule.AllowDevSwitchesArgument, BuildGateRule.DevSwitchFailure(new[] { "x" }), "says how to build anyway");
            StringAssert.Contains("26 POI Editor stand-in marker(s)", BuildGateRule.StandInFailure(26));
            StringAssert.Contains("26 POI Editor stand-in marker(s)", BuildGateRule.PlayStopped(26));
        }

        // Unattended (this run), no Responder: a switch ON fails the build naming it, nothing asked of anyone
        [Test]
        public void Unattended_ASwitchOn_FailsTheBuild_NamingIt()
        {
            Assert.IsTrue(EditorAutomation.Unattended, "precondition: the run hook armed this run");
            var e = Assert.Throws<BuildFailedException>(() =>
                DevFeatureBuildCheck.ConfirmOrStopBuild(new List<string> { "LivingRoom: Add effects demo grid is ON" }, allowDevSwitches: false));
            StringAssert.Contains("Add effects demo grid is ON", e.Message);
        }

        // Unattended, stand-in markers in the scene: the build fails with the count and the rig is left as it was
        [Test]
        public void Unattended_StandInsInTheScene_FailTheBuild_WithTheCount_AndKeepTheRig()
        {
            Assert.IsTrue(EditorAutomation.Unattended, "precondition: the run hook armed this run");
            Assert.IsNull(GameObject.Find("POIEditorRig"), "premise: no rig in the scene");
            _anchor = new GameObject("PlacementCorrectionAnchor");
            var rig = new GameObject("POIEditorRig").transform;
            rig.SetParent(_anchor.transform, false);
            for (int i = 0; i < 3; i++) new GameObject("poi_" + i).transform.SetParent(rig, false);

            var e = Assert.Throws<BuildFailedException>(POIEditorRigBuildCheck.StopIfRigHoldsMarkers);
            StringAssert.Contains("3 POI Editor stand-in marker(s)", e.Message);
            Assert.AreEqual(3, rig.childCount, "a build never clears the rig by itself");
        }

        // With the argument: the switch is logged as a warning and the build goes on
        [Test]
        public void TheArgument_WarnsAndBuilds()
        {
            LogAssert.Expect(LogType.Warning, new Regex(@"\[DevFeatureBuildCheck\] built with -allowDevSwitches: LivingRoom: Add effects demo grid is ON"));
            Assert.DoesNotThrow(() =>
                DevFeatureBuildCheck.ConfirmOrStopBuild(new List<string> { "LivingRoom: Add effects demo grid is ON" }, allowDevSwitches: true));
        }

        // Attended (a Responder clicks): the gate asks the question, as before
        [Test]
        public void Attended_TheGateAsks()
        {
            var asked = new List<DecisionRequest>();
            EditorDecision.Responder = r => { asked.Add(r); return DecisionAnswer.Confirm; };
            DevFeatureBuildCheck.ConfirmOrStopBuild(new List<string> { "LivingRoom: Add effects demo grid is ON" }, allowDevSwitches: false);
            Assert.AreEqual(1, asked.Count, "the question is asked");
            Assert.AreEqual(DevFeatureBuildCheck.DevSwitchBuildQuestion, asked[0].Id);
        }
    }
}
