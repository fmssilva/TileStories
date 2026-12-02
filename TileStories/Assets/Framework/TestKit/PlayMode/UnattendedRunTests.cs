using System;
using System.Linq;
using NUnit.Framework;

namespace TileStories.Tests
{
    // A PlayMode run is unattended too, armed by the run hook.
    // The run's one hook (TestRunBoundary) armed EditorAutomation before Play Mode, so the Play gate
    // and every Editor question answer Cancel instead of opening a dialog. Read by reflection: a PlayMode assembly cannot reference
    // the Editor assembly.
    [Category("TestKit")]
    public class UnattendedRunTests
    {
        [Test, Category("Core")]
        public void ThePlayModeRun_IsUnattended()
        {
#if UNITY_EDITOR
            var automation = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("TileStories.Editor.EditorAutomation")).FirstOrDefault(t => t != null);
            Assert.IsNotNull(automation, "precondition: TileStories.Editor.EditorAutomation is loaded");
            Assert.IsTrue((bool)automation.GetProperty("TestRunArmed").GetValue(null), "the run hook armed this PlayMode run");
            Assert.IsTrue((bool)automation.GetProperty("Unattended").GetValue(null));
#else
            Assert.Ignore("Editor only");
#endif
        }
    }
}
