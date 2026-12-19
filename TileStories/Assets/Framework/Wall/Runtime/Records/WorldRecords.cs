using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Wall
{
    // The world container's records (the V9 study's tokens, the V1f4 mockup, plan domains/world-container/_world-container.md; the Lab's
    // src/world/world.js and wall-panel.js). WorldClasses holds the framework's defaults; app/world.json (AppWorldDocument, 1.2.8) defines
    // the container for the app, a wall's world.json (WorldDocument, 2.5) overrides it, each client's cell its own (WorldClassResolver).

    public enum WorldTurnMode { Plane, Cap, Face, Up, Inherit }

    public enum WorldHide { Hide, Fade, Stay }

    public enum WorldUnit { Px, Percent }

    public readonly struct WorldLimit
    {
        public readonly double Value;
        public readonly WorldUnit Unit;

        public WorldLimit(double value, WorldUnit unit)
        {
            Value = value;
            Unit = unit;
        }

        public double Px(double shortSide) => Unit == WorldUnit.Percent ? Value / 100 * shortSide : Value;
    }

    public sealed class WorldClassEntry
    {
        public readonly string Key;
        public readonly string Name;
        public readonly string Who;
        public readonly WorldTurnMode TurnMode;
        public readonly double? TurnCap;
        public readonly double? Cm;
        public readonly WorldLimit? Min;
        public readonly WorldLimit? Max;
        public readonly WorldHide Hide;
        public readonly double? LineCm;
        public readonly double? OpenCm;
        public readonly double Follow;
        public readonly WorldLimit? PinchMax;

        public WorldClassEntry(string key, string name, string who, WorldTurnMode turnMode, double? turnCap, double? cm, WorldLimit? min,
            WorldLimit? max, WorldHide hide, double? lineCm = null, double? openCm = null, double follow = 1, WorldLimit? pinchMax = null)
        {
            OpenCm = openCm;
            Follow = follow;
            PinchMax = pinchMax;
            Key = key;
            Name = name;
            Who = who;
            TurnMode = turnMode;
            TurnCap = turnCap;
            Cm = cm;
            Min = min;
            Max = max;
            Hide = hide;
            LineCm = lineCm;
        }
    }

    public static class WorldClasses
    {
        public const string Panel = "panel";
        public const string Azu = "azu";
        public const string Marker = "marker";
        public const string Label = "label";
        public const string Line = "line";
        public const string Patch = "patch";
        public const string Object3D = "object3d";

        public static readonly IReadOnlyList<WorldClassEntry> All = new[]
        {
            new WorldClassEntry(Panel, "Wall panel", "On tap, the card on the wall", WorldTurnMode.Cap, 30, 60,
                new WorldLimit(20, WorldUnit.Percent), new WorldLimit(60, WorldUnit.Percent), WorldHide.Hide, 60,
                openCm: 6, follow: 0.5, pinchMax: new WorldLimit(90, WorldUnit.Percent)),
            new WorldClassEntry(Azu, "Azu + balloon", "the tour on the wall", WorldTurnMode.Face, null, 15,
                new WorldLimit(64, WorldUnit.Px), new WorldLimit(96, WorldUnit.Px), WorldHide.Hide),
            new WorldClassEntry(Marker, "Marker", "the places' points", WorldTurnMode.Up, null, null,
                new WorldLimit(44, WorldUnit.Px), null, WorldHide.Hide),
            new WorldClassEntry(Label, "Label", "the places' names", WorldTurnMode.Inherit, null, null, null, null, WorldHide.Hide),
            new WorldClassEntry(Line, "Line", "routes, strings, leader lines", WorldTurnMode.Plane, null, 0.4,
                new WorldLimit(1, WorldUnit.Px), null, WorldHide.Fade),
            new WorldClassEntry(Patch, "Patch", "Time's repaints, scenes", WorldTurnMode.Plane, null, null, null, null, WorldHide.Stay),
            new WorldClassEntry(Object3D, "3D object", "a model placed on the wall (with the 3D media)", WorldTurnMode.Cap, 30, null,
                new WorldLimit(20, WorldUnit.Percent), new WorldLimit(60, WorldUnit.Percent), WorldHide.Hide, 60),
        };

        public static WorldClassEntry Of(string key) => All.FirstOrDefault(c => c.Key == key);
    }

    public sealed class WallPanelState
    {
        public const double ZoomMin = 0.6;
        public const double ZoomMax = 3;

        public string Place = "";
        public string Side;
        public double Dx;
        public double Dy;
        public double Zoom = 1;
        public double S0;

        public bool Moved => Math.Abs(Dx) > 0.5 || Math.Abs(Dy) > 0.5 || Math.Abs(Zoom - 1) > 0.005;

        public static double ClampZoom(double z) => Math.Max(ZoomMin, Math.Min(ZoomMax, z));

        public void Home()
        {
            Dx = 0;
            Dy = 0;
            Zoom = 1;
            S0 = 0;
        }
    }

    public readonly struct WorldOccupant
    {
        public readonly string Class;
        public readonly SpotBox Box;

        public WorldOccupant(string cls, SpotBox box)
        {
            Class = cls;
            Box = box;
        }

        public int Step => PriorityLadder.StepOf(Class);
    }

    public readonly struct SpotPoint
    {
        public readonly double X;
        public readonly double Y;

        public SpotPoint(double x, double y)
        {
            X = x;
            Y = y;
        }
    }

    public readonly struct ScreenPoint
    {
        public readonly double X;
        public readonly double Y;
        public readonly bool Behind;

        public ScreenPoint(double x, double y, bool behind = false)
        {
            X = x;
            Y = y;
            Behind = behind;
        }
    }

    public readonly struct SpotBox
    {
        public readonly double X;
        public readonly double Y;
        public readonly double W;
        public readonly double H;

        public SpotBox(double x, double y, double w, double h)
        {
            X = x;
            Y = y;
            W = w;
            H = h;
        }

        public override string ToString() => X + "," + Y + " " + W + "x" + H;
    }

    public enum SpotPlace { Auto, Above, Below }

    public readonly struct WorldSpotLook
    {
        public readonly SpotPlace Place;
        public readonly double Gap;
        public readonly double Inset;
        public readonly string Only;
        public readonly SpotBox? Near;

        public WorldSpotLook(SpotPlace place = SpotPlace.Auto, double gap = 0, double inset = 0, string only = null, SpotBox? near = null)
        {
            Place = place;
            Gap = gap;
            Inset = inset;
            Only = only;
            Near = near;
        }
    }

    public sealed class WorldSpot
    {
        public readonly SpotBox Box;
        public readonly SpotPoint End;
        public readonly SpotPoint Anchor;
        public readonly double Length;
        public readonly string Side;
        public readonly double Score;

        public WorldSpot(SpotBox box, SpotPoint end, SpotPoint anchor, double length, string side, double score)
        {
            Box = box;
            End = end;
            Anchor = anchor;
            Length = length;
            Side = side;
            Score = score;
        }
    }

    public enum FitTier { All, Hard, Shrink }

    public sealed class WorldFit
    {
        public readonly WorldSpot Spot;
        public readonly double K;
        public readonly FitTier Tier;

        public WorldFit(WorldSpot spot, double k, FitTier tier)
        {
            Spot = spot;
            K = k;
            Tier = tier;
        }
    }
}
