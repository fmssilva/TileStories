// What a client hands its place to open a panel.
// PlaceWorldGroup.Open(PanelAsk) puts the place in State (On tap; D8: one panel a place), holds Content in its class (cell), names the line's kind and the edge guide's photo and name, plays the entrance once the line is drawn (OT-39/99/102),
// lifts it (PanelLiftRule; Layered: each part's share, its shift handed back to the content, PartsShifted), waves it at rest (Idle: paused under a finger, OT-38) and marks its marker chosen (OT-128); the answer (IWorldPanel) closes it the same way back (OT-124). U-CL-WALL-WORLD.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public readonly struct PanelIdle
    {
        public readonly double AmpPt, TiltDeg, PeriodS, HoldS;

        public PanelIdle(double ampPt, double tiltDeg, double periodS, double holdS) => (AmpPt, TiltDeg, PeriodS, HoldS) = (ampPt, tiltDeg, periodS, holdS);

        public bool Loops => PeriodS > 0;
    }

    public sealed class PanelAsk
    {
        public string Class = WorldClasses.Panel;
        public Func<WorldCell> Cell;
        public UiDocumentContent Content;
        public PlaceState State = PlaceState.OnTap;
        public string Line = "";
        public Texture GuidePhoto;
        public string GuideName = "";
        public string Enter = "";
        public bool EnterAfterLine;
        public string PartsEnter = "";
        public IReadOnlyList<VisualElement> EnterParts = Array.Empty<VisualElement>();
        public Vector2 Pivot = new(0.5f, 1f);
        public PanelLift Lift = PanelLift.Raised;
        public double LiftCapCm = double.MaxValue;
        public double LiftBase = 1;
        public IReadOnlyList<double> PartShares = Array.Empty<double>();
        public Action<IReadOnlyList<float>> PartsShifted;
        public double PartMaxPx;
        public PanelIdle Idle;
        public bool ChoosesMarker = true;
    }

    public interface IWorldPanel
    {
        WallPanelView Panel { get; }
        bool IsOpen { get; }
        event Action SmallTapped;
        event Action Closed;
        void Close(bool seen = true);
    }
}
