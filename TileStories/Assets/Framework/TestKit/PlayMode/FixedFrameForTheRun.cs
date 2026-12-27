using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
using TileStories.Tests;

// The whole PlayMode run: one frame, own visitor store, Wall launch.
// No namespace on purpose: a SetUpFixture outside any namespace wraps every test of the assembly (_3.1 [13-fix]).
// Its test actions reach every test: RecordEachTest (TestRunRecorder) and LeaveNothingBehind (FixtureLeakGuard).
[SetUpFixture, RecordEachTest, LeaveNothingBehind]
public class FixedFrameForTheRun
{
    private CardTestInput.FixedGameViewSize _frame;
    private IsolatedVisitorState _visitorState;

    [OneTimeSetUp]
    public void PinTheFrame()
    {
        _frame = new CardTestInput.FixedGameViewSize();
        _visitorState = new IsolatedVisitorState();
        TileStories.AppShell.AppLaunch.Preset = TileStories.AppShell.LaunchPreset.Wall;
        FixtureLeak.TakeBaseline();
    }

    [OneTimeTearDown]
    public void RestoreTheFrame()
    {
        TileStories.AppShell.AppLaunch.Preset = TileStories.AppShell.LaunchPreset.Real;
        _frame?.Dispose();
        _frame = null;
        _visitorState?.Dispose();
        _visitorState = null;
        CardTestInput.LogTheRunsWaits();
    }

    [UnityOneTimeTearDown]
    public IEnumerator CheckTheLastFixture()
    {
        yield return null;
        string leak = FixtureLeak.AtTheEnd();
        if (leak != null) Assert.Fail(leak);
    }
}
