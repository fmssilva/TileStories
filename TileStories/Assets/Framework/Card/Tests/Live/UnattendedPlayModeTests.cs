using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.TestTools;

namespace TileStories.Editor.Tests
{
    // The unattended switch holds across entering and leaving Play Mode.
    // A named session and the run's own flag are both still on after entering and leaving Play. This project enters Play without a domain reload (Enter Play Mode Options), so a reload is held by the flag's home
    // instead: SessionState (EditorAutomationTests.TheSessionAndTheTestRun_LiveInSessionState).
    [Category("Card")]
    public class UnattendedPlayModeTests
    {
        private string _begunBefore;

        [SetUp]
        public void SetUp() => _begunBefore = EditorAutomation.BegunBy;

        // The session as the developer or the agent had it before the test
        [TearDown]
        public void TearDown()
        {
            EditorAutomation.End();
            if (_begunBefore != "") EditorAutomation.Begin(_begunBefore);
        }

        [UnityTest]
        public IEnumerator Unattended_SurvivesADomainReload()
        {
            Assert.IsFalse(EditorApplication.isPlaying, "precondition: Edit Mode");
            EditorAutomation.Begin("live-test");
            Assert.IsTrue(EditorAutomation.TestRunArmed, "precondition: the run hook armed this run");

            yield return new EnterPlayMode(expectDomainReload: false);
            Assert.IsTrue(EditorAutomation.Unattended, "on in Play Mode");
            Assert.AreEqual("live-test", EditorAutomation.BegunBy, "the named session holds in Play Mode");
            yield return new ExitPlayMode();

            Assert.AreEqual("live-test", EditorAutomation.BegunBy, "the named session holds after Play");
            Assert.IsTrue(EditorAutomation.TestRunArmed, "the run's flag holds after Play");
            Assert.IsTrue(EditorAutomation.Unattended);
        }
    }
}
