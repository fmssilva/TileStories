// The effect director: Wall Life's host on a wall session.
// One per WallSession (Of): reads wall-life.json and the places' on_wall into WallLifePlayer, then each frame its facts: frame time, motion, tier, heat, policy, focus.
// Every use waits while the wall is lost (Lost/Relocalising, U-WC2-8d) or its content hidden; templates by part (Templates); the kit's handles (Life) on the same clock.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    [DisallowMultipleComponent]
    public sealed class EffectDirector : MonoBehaviour
    {
        private WallSession _session;
        private double _focusT0 = -1e9;
        private string _focus = "";

        public WallLifePlayer Player { get; } = new WallLifePlayer();

        public LifeTemplateRegistry Templates { get; } = new LifeTemplateRegistry();

        public LifeClock Life { get; } = new LifeClock();

        public EffectPolicy Policy { get; set; } = new EffectPolicy();

        public WallLifeDocument Document { get; private set; }

        public string Told { get; set; } = "";
        public bool CardOpen { get; set; }
        public int LoopsTaken { get; set; }

        public double? PlantedFrameMs { get; set; }

        public WallLifeFrame LastFrame { get; private set; } = new WallLifeFrame();

        public event Action Stepped;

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
            Life.StopAll();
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

        public void Use(WallLifeDocument document)
        {
            Document = document ?? new WallLifeDocument();
            Player.Use(Document, _session != null && _session.Config != null ? _session.Config.pois : null);
        }

        private void Update() => Step(Frame());

        public WallLifeFrame Frame()
        {
            var ar = _session != null ? _session.GetComponent<WallArSessionHost>() : null;
            var resolved = AppProfile.Service?.Resolved;
            return new WallLifeFrame
            {
                Now = Time.unscaledTimeAsDouble, Dt = Time.unscaledDeltaTime,
                FrameMs = PlantedFrameMs ?? AppDevice.LastFrameMs,
                Motion = resolved != null ? resolved.Motion : default,
                Reduced = UiMotion.UnderReduce,
                Device = AppDevice.State, Thermal = DeviceTierRule.Warning(AppDevice.Thermal), Policy = Policy,
                Suspend = ar != null && (!ar.ContentShown || WallViewRule.IsLoss(ar.State)) ? "the wall is out of view" : "",
                Told = Told, Focus = _focus, FocusT0 = _focusT0, CardOpen = CardOpen, LoopsTaken = LoopsTaken,
            };
        }

        public void Step(WallLifeFrame frame)
        {
            LastFrame = frame;
            Life.Step(frame);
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

    public interface ILifeTemplate
    {
        void Play(EffectUse use, string place, LifeUseState state, ResolvedEffect look);
    }

    public sealed class LifeTemplateRegistry
    {
        private readonly Dictionary<string, ILifeTemplate> _byPart = new Dictionary<string, ILifeTemplate>();

        public int Count => _byPart.Count;

        public void Register(string part, ILifeTemplate template)
        {
            if (!WallLifeLookRule.Parts.Contains(part)) throw new ArgumentException("Wall Life has no part \"" + part + "\"", nameof(part));
            _byPart[part] = template;
        }

        public ILifeTemplate Of(string part) => part != null && _byPart.TryGetValue(part, out var t) ? t : null;
    }
}
