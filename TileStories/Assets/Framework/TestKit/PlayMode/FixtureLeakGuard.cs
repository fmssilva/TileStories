// No fixture leaves a scene or kept-alive object for the next.
// Left = alive when a fixture has finished (one-time tear-down included), still alive when the next starts or the run ends, not in the
// run's first state, judged a frame on (a Destroy lands) at the next fixture's first test or the run's end: named, failed, cleared.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestRunner;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

[assembly: TestRunCallback(typeof(TileStories.Tests.FixtureLeakCallback))]

namespace TileStories.Tests
{
    public sealed class FixtureLeakLedger
    {
        private HashSet<int> _baseline;
        private HashSet<int> _lastSeen = new HashSet<int>();
        private string _lastFinished;

        public bool Armed => _baseline != null;

        public void Baseline(IEnumerable<int> alive)
        {
            _baseline = new HashSet<int>(alive);
            _lastSeen.Clear();
            _lastFinished = null;
        }

        public void Finished(string fixture, IEnumerable<int> alive)
        {
            if (!Armed) return;
            _lastFinished = fixture;
            _lastSeen = new HashSet<int>(alive);
        }

        public (string by, List<int> left) Left(IEnumerable<int> alive)
        {
            if (!Armed || _lastFinished == null) return (null, new List<int>());
            var left = alive.Where(id => !_baseline.Contains(id) && _lastSeen.Contains(id)).ToList();
            _lastSeen.Clear();
            return (_lastFinished, left);
        }
    }

    public static class FixtureLeak
    {
        public static readonly Dictionary<string, string> Allowed = new Dictionary<string, string>
        {
            ["UiCues"] = "the app's one cue audio source, made at the first cue and kept for the app's life (UiCueService)",
            ["AppDiagnostics"] = "the crash recorder, made once per app run after consent (AppDiagnosticsBoot)",
            ["ResourceManagerCallbacks"] = "Addressables' own updater, made at the first load and kept for the app's life",
            ["DelayedActionManager"] = "Addressables' own delayed calls, made at the first load and kept for the app's life",
        };

        public static readonly FixtureLeakLedger Ledger = new FixtureLeakLedger();
        private static string _judged;

        public static void TakeBaseline()
        {
            _judged = null;
            Ledger.Baseline(Alive().Keys);
        }

        public static void FixtureFinished(string fixture)
        {
            if (Ledger.Armed && Application.isPlaying) Ledger.Finished(fixture, Alive().Keys);
        }

        public static bool IsNewFixture(string fixture) => fixture != null && fixture != _judged;

        public static string CheckAt(string fixture)
        {
            if (!IsNewFixture(fixture)) return null;
            _judged = fixture;
            return Judge();
        }

        public static string AtTheEnd() => Judge();

        private static string Judge()
        {
            if (!Ledger.Armed || !Application.isPlaying) return null;
            var alive = Alive();
            var (by, left) = Ledger.Left(alive.Keys);
            if (left.Count == 0) return null;
            var leaks = left.Select(id => alive[id]).ToList();
            string message = by + " left behind: " + string.Join("; ", leaks.Select(Line));
            Clear(leaks);
            return message;
        }

        private static Dictionary<int, GameObject> Alive() =>
            Roots().Where(r => r != null && !Allowed.ContainsKey(r.name)).GroupBy(r => r.GetInstanceID()).ToDictionary(g => g.Key, g => g.First());

        public static List<GameObject> Roots()
        {
            var roots = new List<GameObject>();
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded) roots.AddRange(scene.GetRootGameObjects());
            }
            var probe = new GameObject("FixtureLeakProbe");
            Object.DontDestroyOnLoad(probe);
            roots.AddRange(probe.scene.GetRootGameObjects().Where(r => r != probe));
            Object.DestroyImmediate(probe);
            return roots;
        }

        public static List<GameObject> Find(ICollection<int> baseline) =>
            Roots().Where(r => r != null && !baseline.Contains(r.GetInstanceID()) && !Allowed.ContainsKey(r.name)).ToList();

        public static string Line(GameObject root)
        {
            string where = root.scene.name == "DontDestroyOnLoad" ? "kept alive" : "scene " + root.scene.name;
            return root.name + " (" + where + (root.GetComponentInChildren<UIDocument>(true) != null ? ", a UIDocument" : "") + ")";
        }

        public static void Clear(IEnumerable<GameObject> leaks)
        {
            foreach (var root in leaks) if (root != null) Object.DestroyImmediate(root);
        }

        public static bool IsFixture(ITest test) =>
            test is NUnit.Framework.Internal.TestFixture && !(test is NUnit.Framework.Internal.SetUpFixture);

        public static string FixtureOf(ITest test)
        {
            for (var t = test; t != null; t = t.Parent)
                if (IsFixture(t)) return t.FullName;
            return null;
        }
    }

    public sealed class FixtureLeakCallback : ITestRunCallback
    {
        public void RunStarted(ITest testsToRun) { }

        public void RunFinished(ITestResult testResults) { }

        public void TestStarted(ITest test) { }

        public void TestFinished(ITestResult result)
        {
            if (FixtureLeak.IsFixture(result.Test)) FixtureLeak.FixtureFinished(result.Test.FullName);
        }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class LeaveNothingBehindAttribute : NUnitAttribute, IOuterUnityTestAction
    {
        IEnumerator IOuterUnityTestAction.BeforeTest(ITest test)
        {
            string fixture = FixtureLeak.FixtureOf(test);
            if (!FixtureLeak.IsNewFixture(fixture)) yield break;
            yield return null;
            string leak = FixtureLeak.CheckAt(fixture);
            if (leak != null) throw new AssertionException(leak);
        }

        IEnumerator IOuterUnityTestAction.AfterTest(ITest test)
        {
            yield break;
        }
    }
}
