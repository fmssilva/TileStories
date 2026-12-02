using NUnit.Framework;
using TileStories.Tests;

// Runs once around EVERY test of this EditMode assembly. It sits outside any namespace on
// purpose: an NUnit [SetUpFixture] only covers fixtures in its own namespace and below, and
// this assembly has two (TileStories.Tests and TileStories.Editor.Tests) -- inside one of them
// it silently left the other unguarded.
//  - The visitor's saved state (DeviceStateStore) is a store of the run's own: no test reads or clears the developer's PlayerPrefs
//    (a test that Enters Play Mode loads the wall with it too).
//  - RecordEachTest: the top suite is where a test action reaches every test of the assembly (TestRunRecorder).
//  - No dialog here: every test run is unattended (TestRunBoundary arms EditorAutomation for the whole run, every assembly).
[SetUpFixture, RecordEachTest]
public class EditModeRunSetUp
{
    private IsolatedVisitorState _visitorState;

    [OneTimeSetUp]
    public void IsolateVisitorState() => _visitorState = new IsolatedVisitorState();

    [OneTimeTearDown]
    public void Restore()
    {
        TileStories.Editor.EditorNotice.Clear();
        _visitorState?.Dispose();
        _visitorState = null;
    }
}
