using System;
using System.Collections;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.WallTime
{
    // WallTime's host on a wall: one per WallSession, on the session's object, owning the wall's ONE TimeState (the kit's README 3).
    // It reads the wall's time through the session's documents (WallTimeRegistrations.Time: the authored file in the Editor, the baked
    // copy on a device) -- and a wall without one gets an empty definition (no axes: no time features). Every surface
    // (the time control, the card's chip) reads State; only the control and the chip's x write it. WallTimeHost.Of(session) reaches it.
    [DisallowMultipleComponent]
    public sealed class WallTimeHost : MonoBehaviour
    {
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
            StartCoroutine(Load(session));
        }

        // Use this definition now (a test, or a reload of time.json): positions are stop ids, so a reload never moves the wall
        public void Use(WallTimeDefinition definition, int nowYear, Func<DateTime> utcNow)
        {
            var rule = new TimeRule(definition ?? new WallTimeDefinition(), nowYear);
            if (State == null) State = new TimeState(rule, utcNow);
            else State.UseRule(rule);
            // - Wall's seam: a Wall Life use's When against this clock (Wall never names WallTime)
            if (_session != null)
            {
                var state = State;
                EffectDirector.Of(_session).Player.WhenFits = tags => TimeTagRule.Fits(state.Rule, tags, state);
            }
            Ready?.Invoke();
        }

        private IEnumerator Load(WallSession session)
        {
            WallTimeDefinition definition = null;
            // - stepped by hand: in the Editor the read never waits, so the clock exists before Of() returns
            var read = session.Documents.Read(WallTimeRegistrations.Time, record => definition = record);
            while (read.MoveNext()) yield return read.Current;

            if (State != null) yield break;   // a test set its own before the file arrived
            Use(definition, DateTime.UtcNow.Year, () => DateTime.UtcNow);
            Debug.Log("[WallTime] " + session.WallFolder + ": " + (definition.axes?.Count ?? 0) + " axes");
        }
    }
}
