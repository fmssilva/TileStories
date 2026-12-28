// What a client hands its place to open a panel.
// PlaceWorldGroup.Open(PanelAsk) puts the place in State (D8: one panel a place; a second ask on it swaps the content in the same panel: Swapped), holds Content in its class (cell) and its line's (LineCell), names the line's kind and the edge guide's photo and name,
// plays the entrance once the line is drawn, lifts it (PanelLiftRule), waves it at rest and marks its marker chosen; BackOwned: the client's page answers ‹, not the world (U-CL-CARD-WORLD); the answer (IWorldPanel) closes it the same way back; Bare: a plain panel at rest (demos, tests).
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
        public Func<WorldCell> LineCell;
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
        public bool BackOwned;

        public static PanelAsk Bare(UiDocumentContent content, Func<WorldCell> cell = null, string cls = WorldClasses.Panel) =>
            new() { Class = cls, Cell = cell, Content = content, State = PlaceState.Rest, ChoosesMarker = false };
    }

    public interface IWorldPanel
    {
        WallPanelView Panel { get; }
        bool IsOpen { get; }
        bool Swapped { get; }
        event Action SmallTapped;
        event Action Closed;
        void Close(bool seen = true);
    }
}
