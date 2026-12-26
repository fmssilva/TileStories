// On tap piece records: the bunch, ramp, crop, row and exit answers
// TAP_DECL's grouped declarations (the Lab's on-tap-compose.js, rounds L3b-L3e), passive rows on 2.7 global.on-tap;
// OnTapDecl holds the app's (the Lab's values); a test may pass its own.
using System.Collections.Generic;

namespace TileStories.Wall
{

    public sealed class TapLayerK
    {
        public double Pic = 0.35;
        public double Words = 0.65;
        public double Btns = 1;
    }

    public sealed class TapScrimDecl
    {
        public double Min = 0.2;
        public double Max = 0.9;
        public double Step = 0.05;
        public double Target = 4.8;
    }

    public sealed class TapRampDecl
    {
        public string Light = "paper";
        public string Dark = "deep";
        public double PaperLum = 0.82;
        public double DeepLum = 0.022;
        public double Start = 0.42;
        public double Foot = 0.12;
        public int Steps = 8;
        public double MinClearPt = 40;
    }

    public sealed class TapBunchDecl
    {
        public double GapPt = 6;
        public double[] Sizes = { 1.12, 0.96, 1.04, 0.94, 1 };
        public double[] TiePt = { 16, 26, 34, 22, 30 };
        public double TieH = 9;
        public double HandPt = 98;
        public double[] PicAt = { 0.93, 0.04 };
        public double SlotRefPt = 232;
        public double[][] Slots = { new double[] { 134, -112 }, new double[] { 150, -40 }, new double[] { 150, 34 }, new double[] { 136, 106 }, new double[] { 112, 172 } };
        public double[] PicSlot = { -100, -112 };
        public double KnotPt = 44;
        public double RibPt = 13;
        public double TurnDeg = 30;
        public double KindsRPt = 104;
        public double KindsFromDeg = -45;
        public double KindsToDeg = 76;
        public double LandK = 0.6;
        public double LandRK = 1.3;
        public double LandFromDeg = -85;
        public double LandToDeg = 10;
        public double BigFromDeg = -105;
        public double BigToDeg = 15;
    }

    public sealed class TapRowDecl
    {
        public double CompactPt = 72;
        public double PillPt = 150;
        public double PadPt = 24;
    }

    public sealed class TapBunchItem
    {
        public readonly double W;
        public readonly double H;
        public readonly double BallX;
        public readonly double BallY;
        public readonly double BallW;
        public readonly double BallH;
        public readonly bool Media;

        public TapBunchItem(double w, double h, double ballX, double ballY, double ballW, double ballH, bool media = false)
        {
            W = w;
            H = h;
            BallX = ballX;
            BallY = ballY;
            BallW = ballW;
            BallH = ballH;
            Media = media;
        }
    }

    public sealed class TapBunchLayout
    {
        public readonly double W;
        public readonly double H;
        public readonly SpotPoint Core;
        public readonly IReadOnlyList<SpotPoint> Buttons;
        public readonly SpotPoint? Picture;
        public readonly IReadOnlyList<SpotPoint> Kinds;
        public readonly int Hub;
        public readonly IReadOnlyList<int> Gone;

        public TapBunchLayout(double w, double h, SpotPoint core, IReadOnlyList<SpotPoint> buttons, SpotPoint? picture, IReadOnlyList<SpotPoint> kinds, int hub, IReadOnlyList<int> gone)
        {
            W = w;
            H = h;
            Core = core;
            Buttons = buttons;
            Picture = picture;
            Kinds = kinds;
            Hub = hub;
            Gone = gone;
        }
    }

    public readonly struct TapScrim
    {
        public readonly double Alpha;
        public readonly int[] Ground;
        public readonly double WorstRatio;
        public readonly bool Met;

        public TapScrim(double alpha, int[] ground, double worstRatio, bool met)
        {
            Alpha = alpha;
            Ground = ground;
            WorstRatio = worstRatio;
            Met = met;
        }
    }

    public readonly struct TapRampStop
    {
        public readonly double At;
        public readonly double Alpha;

        public TapRampStop(double at, double alpha)
        {
            At = at;
            Alpha = alpha;
        }
    }

    public readonly struct TapCrop
    {
        public readonly double X0;
        public readonly double Y0;
        public readonly double W;
        public readonly double H;
        public readonly double Scale;

        public TapCrop(double x0, double y0, double w, double h, double scale)
        {
            X0 = x0;
            Y0 = y0;
            W = w;
            H = h;
            Scale = scale;
        }
    }

    public enum TapRowFit
    {
        Normal,
        Tight,
        Wrap,
    }
}
