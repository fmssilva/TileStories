// The AR button's pure rule: dot, notice, question, found, status panel rows.
// U-WC2-8d: the lost wall's question (eyebrow, the action as its message), the mark after Continue as you are, Found (green, OK; the flow times it).
using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class ArStatusInput
    {
        public ArSessionState State = ArSessionState.Tracking;
        public double StateS;
        public bool NoAr;
        public bool OwnPhoto;
        public bool CameraOn = true;
        public bool CameraRefused;
        public bool HintsOn = true;
        public bool Offline;
        public bool Slow;
        public bool PackFull;
        public bool CanRelocalise;
        public bool Asking;
        public bool Continuing;
        public bool Found;
    }

    public sealed class ArNotice
    {
        public string Form = "";
        public string Icon = "";
        public string Eyebrow = "";
        public string Title = "";
        public string Line = "";
        public string Action = "";
        public bool Pick;
        public bool Ask;
        public bool Warn;
        public bool Ok;
    }

    public sealed class ArPanelRow
    {
        public string Icon = "";
        public string Title = "";
        public string Value = "";
        public string Button = "";
        public string Key = "";
    }

    public sealed class ArStatusPanel
    {
        public string Dot = "";
        public string State = "";
        public string Do = "";
        public readonly List<ArPanelRow> Rows = new List<ArPanelRow>();
        public readonly List<ArPanelRow> Actions = new List<ArPanelRow>();
    }

    public static class ArStatusRule
    {
        public const string FormStatus = "status", FormState = "state";
        public const string Mark = "mark", Notice = "notice";
        public const string Ok = "", Finding = "finding", Again = "reloc", Limited = "limited", NoWall = "nowall", Flat = "flat", NoCam = "nocam", Ask = "ask", Found = "found";
        public const string ActPhoto = "photo", ActLive = "live", ActAgain = "again", ActSettings = "settings", ActCamera = "camera", ActKeep = "keep", ActScreen = "screen", ActContinue = "continue", ActOk = "ok";
        public const double FoldS = 5, FindWordsS = 3, AgainWordsS = 4, LostWordsS = 1;

        public static string Id(ArStatusInput i)
        {
            if (!i.CameraOn || i.CameraRefused) return NoCam;
            if (i.NoAr || i.OwnPhoto) return Flat;
            if (i.Asking) return Ask;
            if (i.Found && (i.State == ArSessionState.Tracking || i.State == ArSessionState.Limited)) return Found;
            switch (i.State)
            {
                case ArSessionState.Localising: return Finding;
                case ArSessionState.Relocalising: return Again;
                case ArSessionState.Limited: return Limited;
                case ArSessionState.Lost: return NoWall;
                default: return Ok;
            }
        }

        public static string Dot(ArStatusInput i)
        {
            switch (Id(i))
            {
                case NoCam: return i.CameraRefused ? "error" : "off";
                case Flat: return "off";
                case Finding:
                case Again: return "look";
                case Limited: return "limited";
                case NoWall:
                case Ask: return "gone";
                default: return "ok";
            }
        }

        public static bool Stays(string id) => id == NoWall || id == NoCam || id == Ask || id == Found;

        public static double FoldAfterS(string id, bool asked) => Stays(id) ? -1 : asked ? FoldS * 2 : FoldS;

        public static ArNotice NoticeOf(ArStatusInput i)
        {
            string id = Id(i);
            switch (id)
            {
                case NoCam: return new ArNotice { Form = Mark, Icon = TsIcons.CameraOff, Title = "ar_nocam", Action = ActCamera };
                case Flat: return i.OwnPhoto ? new ArNotice { Form = Notice, Icon = TsIcons.Media, Title = "main_flat", Action = ActLive } : new ArNotice { Form = Mark, Icon = TsIcons.Media, Title = "main_flat" };
                case Ask: return new ArNotice { Form = Notice, Icon = TsIcons.ArSearching, Eyebrow = "off_wall_title", Title = "off_wall_line", Ask = true };
                case Found: return new ArNotice { Form = Notice, Icon = TsIcons.Check, Title = "ar_found", Action = ActOk, Ok = true };
            }
            if (id == NoWall && i.Continuing) return new ArNotice { Form = Mark, Icon = TsIcons.ArSearching, Title = "off_wall_point" };
            if (!i.HintsOn) return new ArNotice();
            switch (id)
            {
                case Finding: return Words(i, FindWordsS, TsIcons.ArSearching, "ar_find", "ar_find_line");
                case Again: return Words(i, AgainWordsS, TsIcons.ArRelocalising, "ar_again", "ar_again_line");
                case Limited: return Words(i, 0, TsIcons.ArLimited, "ar_fast", "ar_fast_line");
                case NoWall: return i.StateS >= LostWordsS ? Words(i, 0, TsIcons.ArPoint, "main_hint", "main_hint_line") : new ArNotice();
                default: return new ArNotice();
            }
        }

        public static ArStatusPanel PanelOf(ArStatusInput i, ArPanelSettings o)
        {
            o = o ?? new ArPanelSettings();
            string id = Id(i), dot = Dot(i);
            var p = new ArStatusPanel { Dot = dot, State = "ar_st_" + dot, Do = DoOf(id) };
            p.Rows.Add(i.CameraOn && !i.CameraRefused
                ? new ArPanelRow { Icon = TsIcons.Camera, Title = "ar_row_cam", Value = "ar_cam_on" }
                : new ArPanelRow { Icon = TsIcons.Camera, Title = "ar_row_cam", Button = i.CameraRefused ? "ar_cam_open" : "ar_nocam_on", Key = ActCamera });
            p.Rows.Add(new ArPanelRow { Icon = TsIcons.ArFound, Title = "ar_row_track", Value = Quality(dot) });
            if (o.net)
                p.Rows.Add(new ArPanelRow { Icon = i.Offline ? TsIcons.Offline : TsIcons.Cloud, Title = "ar_row_net", Value = (i.Offline ? "ar_net_off" : i.Slow ? "ar_net_slow" : "ar_net_on") + "|" + (i.PackFull ? "ar_pack_full" : "ar_pack_basic") });
            if (i.OwnPhoto) p.Actions.Add(new ArPanelRow { Icon = TsIcons.Ar, Title = "ar_back_on", Key = ActLive });
            else if (id != Flat && id != NoCam && !i.NoAr) p.Actions.Add(new ArPanelRow { Icon = TsIcons.Media, Title = "ar_use_photo", Key = ActPhoto });
            if (o.again && i.CanRelocalise && id != Flat && id != NoCam) p.Actions.Add(new ArPanelRow { Icon = TsIcons.ArRelocalising, Title = "ar_find_again", Key = ActAgain });
            p.Actions.Add(new ArPanelRow { Icon = TsIcons.Settings, Title = "ar_settings_link", Key = ActSettings });
            return p;
        }

        public static bool OffersPick(ArStatusInput i, ArPanelSettings o)
        {
            string id = Id(i);
            return (o == null || o.photo) && !i.NoAr && !i.OwnPhoto && (id == Finding || id == Again || id == Limited || id == NoWall);
        }

        private static ArNotice Words(ArStatusInput i, double afterS, string icon, string title, string line) =>
            i.StateS < afterS
                ? new ArNotice { Form = Mark, Icon = icon, Title = title }
                : new ArNotice { Form = Notice, Icon = icon, Title = title, Line = line, Pick = true };

        private static string DoOf(string id)
        {
            switch (id)
            {
                case Finding: return "ar_find_line";
                case Again: return "ar_again_line";
                case Limited: return "ar_fast_line";
                case NoWall: return "main_hint_line";
                case Ask: return "off_wall_line";
                case Found: return "ar_ok_line";
                case Flat:
                case NoCam: return "ar_do_flat";
                default: return "ar_ok_line";
            }
        }

        private static string Quality(string dot)
        {
            switch (dot)
            {
                case "ok": return "ar_q_good";
                case "look": return "ar_q_look";
                case "limited": return "ar_q_limited";
                case "gone": return "ar_q_lost";
                default: return "ar_q_off";
            }
        }
    }
}
