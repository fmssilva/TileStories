// The effect director: Wall Life's host on a wall session, one step a frame
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // One per WallSession, on its object (EffectDirector.Of(session); the session attaches it at Awake). Thin: it reads the wall's
    // wall-life.json (WallRegistrations.Life) and its places' on_wall into WallLifePlayer, then each frame hands it the facts:
    //   - the frame's work time (AppDevice.LastFrameMs: FrameTimingManager's CPU time, captured once by AppShell's AppDeviceHost; the
    //     Editor gives none, so the guard holds) or a dev planted one (PlantedFrameMs, the dev panel's heavy load);
    //   - the visitor's motion (the profile's resolved motion; Under Reduce Motion: ThemeController.ReduceCut), the phone's tier and heat
    //     (AppDevice), App policy's effect policy (Policy: set by AppShell's AppPolicyHost from app/policy.json);
    //   - the AR session: while the wall's content is hidden (WallArSessionHost.ContentShown false) every use waits;
    //   - the focused place (SelectionEventBus: a hinged piece opens on its place's tap).
    // It hands the guard's steps to AppDevice (the tier's headroom drops with them) and each use's state to its part's template
    // (Templates; none registered yet: the templates' views come with the Wall Life skin). Ports set by their domains: WhenFits
    // (WallTime), Told (a tour, M3j), CardOpen (the card), LoopsTaken (On tap's idle).
    [DisallowMultipleComponent]
    public sealed class EffectDirector : MonoBehaviour
    {
        private WallSession _session;
        private double _focusT0 = -1e9;
        private string _focus = "";

        public WallLifePlayer Player { get; } = new WallLifePlayer();

        // The templates by part (the seven kinds' views); a use whose part has none plays nowhere but its state is kept
        public LifeTemplateRegistry Templates { get; } = new LifeTemplateRegistry();

        // App policy's effect policy (app/policy.json's effects; the framework's defaults until AppShell applies the wall's)
        public EffectPolicy Policy { get; set; } = new EffectPolicy();

        // The wall's Wall Life record read last (null: not read yet)
        public WallLifeDocument Document { get; private set; }

        // Ports: the told place (a tour; "" = none), a card open, the loops On tap's idle takes
        public string Told { get; set; } = "";
        public bool CardOpen { get; set; }
        public int LoopsTaken { get; set; }

        // Dev only (the dev panel's heavy load): a planted frame time in ms over the measured one (null: the measured)
        public double? PlantedFrameMs { get; set; }

        // The facts of the last frame (the dev panel and the tests read them)
        public WallLifeFrame LastFrame { get; private set; } = new WallLifeFrame();

        // Raised after each frame's step
        public event Action Stepped;

        // The session's director, attached on first use
        public static EffectDirector Of(WallSession session)
        {
            if (session == null) return null;
            var host = session.GetComponent<EffectDirector>();
            if (host == null) host = session.gameObject.AddComponent<EffectDirector>();
            host.Bind(session);
            return host;
        }

        private void Bind(WallSession session)
        {
            if (_session == session) return;
            _session = session;
            _session.Spawned += Reload;
            SelectionEventBus.OnMarkerSelected += OnSelected;
            SelectionEventBus.OnSelectionCleared += OnCleared;
            Reload();
        }

        private void OnDestroy()
        {
            if (_session != null) _session.Spawned -= Reload;
            SelectionEventBus.OnMarkerSelected -= OnSelected;
            SelectionEventBus.OnSelectionCleared -= OnCleared;
        }

        private void OnSelected(string poiId)
        {
            _focus = poiId ?? "";
            _focusT0 = Time.unscaledTimeAsDouble;
        }

        private void OnCleared() => _focus = "";

        // Read the wall's Wall Life again (a load, a respawn, a live push)
        public void Reload()
        {
            if (_session != null && isActiveAndEnabled) StartCoroutine(Read());
        }

        private IEnumerator Read()
        {
            WallLifeDocument record = null;
            var read = _session.Documents.Read(WallRegistrations.Life, r => record = r);
            while (read.MoveNext()) yield return read.Current;
            Use(record);
        }

        // Use this record now (a read, a live push, a test)
        public void Use(WallLifeDocument document)
        {
            Document = document ?? new WallLifeDocument();
            Player.Use(Document, _session != null && _session.Config != null ? _session.Config.pois : null);
        }

        private void Update() => Step(Frame());

        // This frame's facts from the scene
        public WallLifeFrame Frame()
        {
            var ar = _session != null ? _session.GetComponent<WallArSessionHost>() : null;
            var resolved = AppProfile.Service?.Resolved;
            return new WallLifeFrame
            {
                Now = Time.unscaledTimeAsDouble, Dt = Time.unscaledDeltaTime,
                FrameMs = PlantedFrameMs ?? AppDevice.LastFrameMs,
                Motion = resolved != null ? resolved.Motion : default,
                Reduced = ThemeController.ReduceCut ? ReducedTransition.Cut : ReducedTransition.Fade,
                Device = AppDevice.State, Thermal = DeviceTierRule.Warning(AppDevice.Thermal), Policy = Policy,
                Suspend = ar != null && !ar.ContentShown ? "the wall is out of view" : "",
                Told = Told, Focus = _focus, FocusT0 = _focusT0, CardOpen = CardOpen, LoopsTaken = LoopsTaken,
            };
        }

        // One frame: the player steps, the guard's steps reach the tier, each template plays its uses
        public void Step(WallLifeFrame frame)
        {
            LastFrame = frame;
            var states = Player.Step(frame);
            AppDevice.GuardSteps = Player.Guard.Steps;
            if (Templates.Count > 0)
            {
                var uses = Player.Uses;
                for (int i = 0; i < states.Count; i++)
                {
                    var use = FindUse(uses, states[i].Id);
                    if (use.Use == null) continue;
                    var look = Player.Resolve(use.Use, frame);
                    string part = look != null && look.Knobs.TryGetValue("part", out var p) ? p : "";
                    Templates.Of(part)?.Play(use.Use, use.Place, states[i], look);
                }
            }
            Stepped?.Invoke();
        }

        private static (EffectUse Use, string Place) FindUse(IReadOnlyList<(EffectUse Use, string Place)> uses, string id)
        {
            foreach (var u in uses)
                if (u.Use.id == id) return u;
            return (null, "");
        }
    }

    // One Wall Life part's view (the Lab's lifeRepaint, lifeFlat, lifeHinged, lifeAgent, lifeParticles, lifeGlow, lifeGuest): it plays a
    // use's state on the wall plane (Env 0..1, Run 0..1 or -1, T seconds, Still) with its look's values as they play (M2's resolver);
    // it never reads a look's values itself
    public interface ILifeTemplate
    {
        void Play(EffectUse use, string place, LifeUseState state, ResolvedEffect look);
    }

    // The templates by part, one per Wall Life part (WallLifeLookRule.Parts)
    public sealed class LifeTemplateRegistry
    {
        private readonly Dictionary<string, ILifeTemplate> _byPart = new Dictionary<string, ILifeTemplate>();

        public int Count => _byPart.Count;

        // Register a part's template (a part Wall Life does not draw is an error)
        public void Register(string part, ILifeTemplate template)
        {
            if (!WallLifeLookRule.Parts.Contains(part)) throw new ArgumentException("Wall Life has no part \"" + part + "\"", nameof(part));
            _byPart[part] = template;
        }

        public ILifeTemplate Of(string part) => part != null && _byPart.TryGetValue(part, out var t) ? t : null;
    }
}
