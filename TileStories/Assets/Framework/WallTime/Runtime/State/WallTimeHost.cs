using System;
using System.Collections;
using System.IO;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.WallTime
{
    // WallTime's host on a wall: one per WallSession, on the session's object, owning the wall's ONE TimeState (the kit's README 3).
    // It reads the wall's time.json -- in the Editor the authored Apps/<Wall>/Data/time.json, on a device the copy the build bakes into
    // StreamingAssets/<Wall>/time.json -- and a wall without one gets an empty definition (no axes: no time features). Every surface
    // (the time control, the card's chip) reads State; only the control and the chip's x write it. WallTimeHost.Of(session) reaches it.
    [DisallowMultipleComponent]
    public sealed class WallTimeHost : MonoBehaviour
    {
        public const string TimeFileName = "time.json";

        private WallSession _session;

        // The wall's clock (null until time.json is read)
        public TimeState State { get; private set; }
        public bool IsReady => State != null;
        // Raised once the clock exists (a surface attached later reads IsReady)
        public event Action Ready;

        // The session's time host, attached on first use
        public static WallTimeHost Of(WallSession session)
        {
            if (session == null) return null;
            var host = session.GetComponent<WallTimeHost>();
            if (host == null) host = session.gameObject.AddComponent<WallTimeHost>();
            host.Bind(session);
            return host;
        }

        private void Bind(WallSession session)
        {
            if (_session == session) return;
            _session = session;
            StartCoroutine(Load(session.WallFolder));
        }

        // Use this definition now (a test, or a reload of time.json): positions are stop ids, so a reload never moves the wall
        public void Use(WallTimeDefinition definition, int nowYear, Func<DateTime> utcNow)
        {
            var rule = new TimeRule(definition ?? new WallTimeDefinition(), nowYear);
            if (State == null) State = new TimeState(rule, utcNow);
            else State.UseRule(rule);
            Ready?.Invoke();
        }

        private IEnumerator Load(string wallFolder)
        {
            string json = null;
            if (Application.isEditor)
            {
                string authored = Path.Combine(Path.GetDirectoryName(Application.dataPath), FrameworkPaths.Apps, wallFolder, "Data", TimeFileName);
                if (File.Exists(authored)) json = File.ReadAllText(authored);
            }
            else
            {
                yield return WallConfigLoader.LoadText(wallFolder + "/" + TimeFileName, text => json = text, logMissing: false);
            }

            var definition = string.IsNullOrEmpty(json) ? new WallTimeDefinition() : JsonUtility.FromJson<WallTimeDefinition>(json);
            if (State != null) yield break;   // a test set its own before the file arrived
            Use(definition, DateTime.UtcNow.Year, () => DateTime.UtcNow);
            Debug.Log("[WallTime] " + wallFolder + ": " + (definition.axes?.Count ?? 0) + " axes");
        }
    }
}
