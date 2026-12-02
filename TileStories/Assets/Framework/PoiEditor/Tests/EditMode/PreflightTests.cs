using System;
using NUnit.Framework;
using TileStories.Editor;
using UnityEngine;
using UnityEngine.TestTools;

namespace TileStories.Tests
{
    // Preflight's verdict, one test per branch, and one real call.
    // PreflightRule branch by branch; the real call runs inside a test run, where the true answer is "a test run is active".
    [Category("PoiEditor")]
    public class PreflightTests
    {
        private static readonly DateTime Now = new DateTime(2026, 12, 2, 12, 0, 0, DateTimeKind.Utc);
        private const string Wall = "Assets/Apps/LivingRoom/LivingRoomScene.unity";

        // A ready Editor: the wall's scene open and saved, an empty rig, nothing running
        private static PreflightState Ready() => new PreflightState
        {
            ActiveScenePath = Wall,
            NowUtc = Now,
            WallScenePath = Wall,
            WallSceneExists = true,
        };

        private static PreflightStep Next(PreflightState s, out string reason) => PreflightRule.Next(s, out reason);

        [Test]
        public void ASavedCleanSceneWithAnEmptyRig_IsReady()
        {
            Assert.AreEqual(PreflightStep.Ready, Next(Ready(), out string reason));
            Assert.IsNull(reason);
        }

        [Test]
        public void ACompile_Refuses()
        {
            var s = Ready(); s.Compiling = true;
            Assert.AreEqual(PreflightStep.Refuse, Next(s, out string reason));
            StringAssert.Contains("compile", reason);
        }

        // A run in progress is named before a compile (the stronger reason; the real call below relies on it)
        [Test]
        public void ATestRunAndACompile_NameTheTestRun()
        {
            var s = Ready(); s.Compiling = true; s.TestRunStartedUtc = Now.AddMinutes(-5);
            Assert.AreEqual(PreflightStep.Refuse, Next(s, out string reason));
            StringAssert.Contains("a test run is active", reason);
        }

        [Test]
        public void ATestRunInProgress_Refuses_AStaleFlagDoesNot()
        {
            var s = Ready(); s.TestRunStartedUtc = Now.AddMinutes(-5);
            Assert.AreEqual(PreflightStep.Refuse, Next(s, out string reason));
            StringAssert.Contains("a test run is active", reason);
            Assert.IsFalse(PreflightRule.IsStaleTestRun(s));

            s.TestRunStartedUtc = Now - PreflightRule.StaleTestRun - TimeSpan.FromMinutes(1);
            Assert.IsTrue(PreflightRule.IsStaleTestRun(s), "older than the stale age: a leftover of an aborted run");
            Assert.AreEqual(PreflightStep.Ready, Next(s, out _));
        }

        [Test]
        public void ACleanUntitledScene_OpensTheWallsScene()
        {
            var s = Ready(); s.ActiveScenePath = "";
            Assert.AreEqual(PreflightStep.OpenWallScene, Next(s, out _));
        }

        [Test]
        public void ATestRunsLeftoverScene_OpensTheWallsScene()
        {
            var s = Ready(); s.ActiveScenePath = "Assets/InitTestScene639012345678.unity"; s.ActiveSceneDirty = true;
            Assert.AreEqual(PreflightStep.OpenWallScene, Next(s, out _), "the runner's leftover holds no work");
        }

        [Test]
        public void AnUntitledSceneWithChanges_Refuses_NeverDiscards()
        {
            var s = Ready(); s.ActiveScenePath = ""; s.ActiveSceneDirty = true;
            Assert.AreEqual(PreflightStep.Refuse, Next(s, out string reason));
            StringAssert.Contains("Untitled with unsaved changes", reason);
        }

        [Test]
        public void TheWallsSceneMissing_Refuses()
        {
            var s = Ready(); s.ActiveScenePath = ""; s.WallSceneExists = false;
            Assert.AreEqual(PreflightStep.Refuse, Next(s, out string reason));
            StringAssert.Contains("missing", reason);
        }

        [Test]
        public void ASavedSceneWithUnsavedChanges_Refuses_NamingIt()
        {
            var s = Ready(); s.ActiveSceneDirty = true;
            Assert.AreEqual(PreflightStep.Refuse, Next(s, out string reason));
            StringAssert.Contains(Wall, reason, "names the scene");
            StringAssert.Contains("unsaved changes", reason);
        }

        [Test]
        public void ARigWithMarkers_Refuses_SayingHowMany()
        {
            var s = Ready(); s.RigMarkers = 26;
            Assert.AreEqual(PreflightStep.Refuse, Next(s, out string reason));
            StringAssert.Contains("26 stand-in marker(s)", reason);
        }

        // On the real Editor inside this run the true answer is a refusal naming the run (it never opens or saves a scene then),
        // whatever the compile state: the run's check comes first
        [Test]
        public void TheRealCall_DuringATestRun_RefusesAndNamesIt()
        {
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"^\[Preflight\] refused: a test run is active"));
            string line = EditorAutomation.Preflight();
            StringAssert.StartsWith("[Preflight] refused: a test run is active", line);
        }
    }
}
