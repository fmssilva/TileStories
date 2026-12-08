using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Wall
{
    // The world container's records (the V9 study's tokens, the V1f4 mockup, plan domains/world-container/_world-container.md; the Lab's
    // src/world/world.js and wall-panel.js). WorldClasses holds the framework's defaults; app/world.json (AppWorldDocument, 1.2.11) defines
    // the container for the app, a wall's world.json (WorldDocument, 2.5) overrides it, each client's cell its own (WorldClassResolver).

    // How a class turns toward the camera as the phone goes round the wall (the Lab's turn.mode)
    //   Plane: lies on the wall (wall_fixed); Cap: follows the phone's yaw up to a cap in degrees (yaw_capped, the new mode);
    //   Face / Up: all the way (yaw_only / always_facing_camera; Up also keeps the piece upright: the view's job);
    //   Inherit: the piece takes its marker's turn (a label)
    public enum WorldTurnMode { Plane, Cap, Face, Up, Inherit }

    // What a class does under an open control: hides, fades or stays (the Lab's hide)
    public enum WorldHide { Hide, Fade, Stay }

    // A size limit's unit: screen px, or percent of the screen's short side (turning the phone changes nothing, WP-121)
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

        // The limit in px on a screen whose short side is this long
        public double Px(double shortSide) => Unit == WorldUnit.Percent ? Value / 100 * shortSide : Value;
    }

    // One row of the world's class table (App > 1.2.11 In the world > Classes): how a kind of piece put on the wall turns, how big it is, and
    // what it does under a control. A piece declares its class in code and reads this row, never a field of its own
    //   Cm: its size on the real wall (null: the piece brings its own, a marker's level); Min / Max: the screen's limits (null: none);
    //   LineCm: the longest line to its anchor on the real wall (the panel's), null for the others;
    //   OpenCm: a panel opens this wide on the screen (cm, WP-118; null: its Cm on the wall), Follow how much it follows walking after
    //   (0-1, WP-119), PinchMax the visitor's pinch at most (WP-120; null: the class's Max)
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

    // The class table's defaults, in the table's order (the Lab's D.wall.world and WORLD_CLASSES; V9 sections 2 and 5)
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
            // - a model placed on the wall (WP-69, D2): its cm null = the model's own width; its content adapter comes with the 3D media (W10)
            new WorldClassEntry(Object3D, "3D object", "a model placed on the wall (with the 3D media)", WorldTurnMode.Cap, 30, null,
                new WorldLimit(20, WorldUnit.Percent), new WorldLimit(60, WorldUnit.Percent), WorldHide.Hide, 60),
        };

        public static WorldClassEntry Of(string key) => All.FirstOrDefault(c => c.Key == key);
    }

    // The visitor's own mark on a panel (the Lab's ui.cw / wpMoved, wpHome): the side the solver gave it last (kept while it fits), the
    // visitor's drag (px, the phone's frame) and pinch (a factor on the panel's own size); S0 the wall's width seen when it opened (m;
    // 0 = not yet: the next frame takes it). Moved shows "Back to its place" (in the Mini)
    public sealed class WallPanelState
    {
        // The visitor's pinch: at most this much smaller or bigger than the panel's own size (the Lab's WP_ZOOM)
        public const double ZoomMin = 0.6;
        public const double ZoomMax = 3;

        public string Place = "";
        public string Side;
        public double Dx;
        public double Dy;
        public double Zoom = 1;
        public double S0;

        public bool Moved => Math.Abs(Dx) > 0.5 || Math.Abs(Dy) > 0.5 || Math.Abs(Zoom - 1) > 0.005;

        // The pinch's factor kept inside its limits
        public static double ClampZoom(double z) => Math.Max(ZoomMin, Math.Min(ZoomMax, z));

        // Back to its place: the solver's spot, and opened again at the distance now (a double tap, the reset, WP-121)
        public void Home()
        {
            Dx = 0;
            Dy = 0;
            Zoom = 1;
            S0 = 0;
        }
    }

    // A piece standing on the screen, for the ladder: its class and its box (the frame's px)
    public readonly struct WorldOccupant
    {
        public readonly string Class;
        public readonly SpotBox Box;

        public WorldOccupant(string cls, SpotBox box)
        {
            Class = cls;
            Box = box;
        }

        // Its step on the ladder (0 = the open panel; -1 = never moves)
        public int Step => PriorityLadder.StepOf(Class);
    }

    // A point in the flat frame (px)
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

    // A point of the flat frame seen on the screen (px), and whether it is behind the camera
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

    // A box in the flat frame (px): its top-left corner and size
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

    // Where a look's Tag place keeps the solver's sides (the Lab's o.place: auto / above / below)
    public enum SpotPlace { Auto, Above, Below }

    // What a panel asks of the free-side solver beyond its size (the Lab's wpSpotSolve `o`): Place keeps only the sides that hold it; Gap
    // the look's distance from the anchor (px); Inset shrinks the band all round; Only tries one side; Near takes the free fit nearest to a
    // box (the kept spot pushed by the pose: no jump) instead of the first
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

    // The solver's answer: the box, the line's end on it (the nearest point to the anchor), the anchor, the line's length (px), the side
    // taken and its score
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

    // Which step of the fit ladder found the spot (WP-68): every obstacle; the hard ones only (the soft ones give way); the panel shrunk
    public enum FitTier { All, Hard, Shrink }

    // The fit ladder's answer (WorldSpotRule.Fit): the solver's spot at the scale K (1 unless shrunk), and the step that found it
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
