// On tap piece records: the bunch, ramp, depth, crop, row and exit answers
using System.Collections.Generic;

namespace TileStories.Wall
{
    // TAP_DECL's grouped declarations (the Lab's on-tap-compose.js, rounds L3b-L3e), passive rows on 2.7 global.on-tap; OnTapDecl holds
    // the app's (the Lab's values); a test may pass its own.

    // A layered piece's share of the lift (TAP_DECL.layer_k): the picture behind, the words, the buttons in front
    public sealed class TapLayerK
    {
        public double Pic = 0.35;
        public double Words = 0.65;
        public double Btns = 1;
    }

    // The bleed's scrim alpha search (TAP_DECL.scrim): from Min to Max by Step, the least that keeps every ink at Target:1 on the worst sample
    public sealed class TapScrimDecl
    {
        public double Min = 0.2;
        public double Max = 0.9;
        public double Step = 0.05;
        public double Target = 4.8;
    }

    // The bleed's ramp (TAP_DECL.ramp): its tone per Mode (light: "paper" under dark words, dark: "deep" under light words), each tone's
    // luminance, where the ramp starts (a share of the clear picture above the words), what it adds to the foot, its eased steps, and the
    // least clear picture a tall piece keeps (pt)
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

    // The balloon bunch (TAP_DECL.bunch, rounds L3b, L3c, L3e, OT-L): a small balloon's gap, its seeded sizes, each panel tie's point on the
    // main string, the tie's height, the hand (where every string meets the main string, under the tie), the held bunch's picture spot (shares
    // of the core); the open bunch's slots (OT-79: each button balloon's centre from the main balloon's centre, pt on a SlotRefPt-wide main
    // balloon, scaled with it; Guide on top) and the picture balloon's (PicSlot), the small lines' knot along the main line (OT-74), the
    // ribbon's knot under a balloon, a balloon's most turn to its line; Media's kinds blooming on an arc (r, from, to; 0 = outward,
    // 90 = down), and the landscape band's and the large text's own (L3e)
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

    // A row's room (TAP_DECL.row, OT-69): a compact button (icon over word), the Main's wide pill, the panel's side padding (pt)
    public sealed class TapRowDecl
    {
        public double CompactPt = 72;
        public double PillPt = 150;
        public double PadPt = 24;
    }

    // One item of the bunch as the view measured it (px of the float): its box and its ball inside it (the mini balloon, the picture
    // piece, a disc), and whether it is the Media button (the kinds bloom from it)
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

    // The bunch laid out (tcpBunchFit): the bunch's box (W x H, the spot solver's float), the core (the body) in it, each item's corner
    // (the buttons, the picture balloon, Media's kinds), the hub the kinds bloom from (an index of the buttons, Buttons.Count = the picture,
    // -1 none) and the buttons that give way to a kind while Media is open (large text, portrait)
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

    // A bleed's scrim baked at import (OnTapScrimRule.Alpha): the least alpha, the worst ground under the words with it (rgb 0-255), the
    // contrast there, and whether Target was met (false: Max was taken, the importer names it)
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

    // One stop of the ramp: where (px from the picture's top, or its left on a landscape Fan-out) and the scrim's alpha there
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

    // The float's depth (tapDepth): the z the lift wants (px of the flat frame), the z after the band's refits, each piece's z (layered:
    // the picture, the words, the buttons at their share; else all one plane), where the line meets it, the lean toward the phone
    // (degrees; 0 while layered or hinged) and the refits taken
    public readonly struct TapDepth
    {
        public readonly double WantPx;
        public readonly double Z;
        public readonly double PicZ;
        public readonly double WordsZ;
        public readonly double BtnsZ;
        public readonly double JointZ;
        public readonly double LeanDeg;
        public readonly bool Layered;
        public readonly int Refits;

        public TapDepth(double wantPx, double z, double picZ, double wordsZ, double btnsZ, double jointZ, double leanDeg, bool layered, int refits)
        {
            WantPx = wantPx;
            Z = z;
            PicZ = picZ;
            WordsZ = wordsZ;
            BtnsZ = btnsZ;
            JointZ = jointZ;
            LeanDeg = leanDeg;
            Layered = layered;
            Refits = refits;
        }
    }

    // The picture's crop on the wall (tapPictureCrop, wall units): its corner, its size and the scale a frame px shows (frame px per unit):
    // TsMaskedImage's uv rect is (X0 / plane w, Y0 / plane h, W / plane w, H / plane h)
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

    // The piece's row on its edge (tcpFit): as it is, tight (the pill drops its icon), or wrapped (the pill on a line of its own over the discs)
    public enum TapRowFit
    {
        Normal,
        Tight,
        Wrap,
    }
}
