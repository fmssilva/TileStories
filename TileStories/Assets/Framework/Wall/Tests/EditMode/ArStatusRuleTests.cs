// ArStatusRule: dot, notice or mark, panel rows, fold, question, found.
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class ArStatusRuleTests
    {
        private static ArStatusInput In(ArSessionState s, double t = 10) => new ArStatusInput { State = s, StateS = t };

        [Test]
        public void TheDot_SaysTheState_TheCameraFirst_ThenThePhoto_ThenTheSession()
        {
            Assert.AreEqual("ok", ArStatusRule.Dot(In(ArSessionState.Tracking)));
            Assert.AreEqual("look", ArStatusRule.Dot(In(ArSessionState.Localising)));
            Assert.AreEqual("look", ArStatusRule.Dot(In(ArSessionState.Relocalising)));
            Assert.AreEqual("limited", ArStatusRule.Dot(In(ArSessionState.Limited)));
            Assert.AreEqual("gone", ArStatusRule.Dot(In(ArSessionState.Lost)));
            Assert.AreEqual("off", ArStatusRule.Dot(new ArStatusInput { State = ArSessionState.Lost, NoAr = true }), "no AR: off, whatever the session");
            Assert.AreEqual("off", ArStatusRule.Dot(new ArStatusInput { OwnPhoto = true }), "the visitor's photo: off");
            Assert.AreEqual("off", ArStatusRule.Dot(new ArStatusInput { CameraOn = false, NoAr = true }), "the camera not on: off");
            Assert.AreEqual("error", ArStatusRule.Dot(new ArStatusInput { CameraOn = false, CameraRefused = true }), "refused: error");
        }

        [Test]
        public void TheWords_AMarkBeforeTheirDelay_ThenTheNotice_NoneWithTheRowOff_TheMarksStay()
        {
            var early = ArStatusRule.NoticeOf(In(ArSessionState.Localising, 1));
            Assert.AreEqual(ArStatusRule.Mark, early.Form, "finding under 3 s: the mark");
            Assert.AreEqual("ar_find", early.Title);
            var late = ArStatusRule.NoticeOf(In(ArSessionState.Localising, ArStatusRule.FindWordsS));
            Assert.AreEqual(ArStatusRule.Notice, late.Form, "at 3 s: the notice");
            Assert.AreEqual("ar_find_line", late.Line);
            Assert.AreEqual(ArStatusRule.Mark, ArStatusRule.NoticeOf(In(ArSessionState.Relocalising, 3.9)).Form, "again under 4 s: the mark");
            Assert.AreEqual("", ArStatusRule.NoticeOf(In(ArSessionState.Lost, 0.5)).Form, "lost under its fade: nothing");
            Assert.AreEqual("main_hint", ArStatusRule.NoticeOf(In(ArSessionState.Lost, 1)).Title, "lost after the fade: point at the wall");
            Assert.AreEqual("ar_fast", ArStatusRule.NoticeOf(In(ArSessionState.Limited, 0)).Title, "limited: at once");
            Assert.AreEqual("", ArStatusRule.NoticeOf(In(ArSessionState.Tracking)).Form, "tracking: nothing unasked");
            Assert.AreEqual("", ArStatusRule.NoticeOf(new ArStatusInput { State = ArSessionState.Lost, StateS = 9, HintsOn = false }).Form, "the row off: none");
            var mark = ArStatusRule.NoticeOf(new ArStatusInput { CameraOn = false, HintsOn = false });
            Assert.AreEqual(ArStatusRule.Mark, mark.Form, "the camera not on: its mark, even with the row off");
            Assert.AreEqual(ArStatusRule.ActCamera, mark.Action, "its Turn on the camera");
        }

        [Test]
        public void TheFold_FiveSeconds_TenWhenAsked_NeverForTheStatesThatStay()
        {
            Assert.AreEqual(5, ArStatusRule.FoldAfterS(ArStatusRule.Limited, false));
            Assert.AreEqual(10, ArStatusRule.FoldAfterS(ArStatusRule.Ok, true));
            Assert.Less(ArStatusRule.FoldAfterS(ArStatusRule.NoWall, false), 0, "lost stays");
            Assert.Less(ArStatusRule.FoldAfterS(ArStatusRule.NoCam, true), 0, "no camera stays");
        }

        [Test]
        public void ThePanel_TheStateTheCameraTheTrackingTheConnection_ThenWhatToDo()
        {
            var p = ArStatusRule.PanelOf(new ArStatusInput { State = ArSessionState.Limited, Slow = true, PackFull = true }, new ArPanelSettings());
            Assert.AreEqual("limited", p.Dot);
            Assert.AreEqual("ar_st_limited", p.State);
            Assert.AreEqual("ar_fast_line", p.Do);
            CollectionAssert.AreEqual(new[] { "ar_row_cam", "ar_row_track", "ar_row_net" }, p.Rows.Select(r => r.Title).ToList());
            Assert.AreEqual("ar_cam_on", p.Rows[0].Value);
            Assert.AreEqual("ar_q_limited", p.Rows[1].Value);
            Assert.AreEqual("ar_net_slow|ar_pack_full", p.Rows[2].Value);
            CollectionAssert.AreEqual(new[] { ArStatusRule.ActPhoto, ArStatusRule.ActSettings }, p.Actions.Select(a => a.Key).ToList(),
                "Use the wall's photo, Settings (Find the wall again waits for its seam)");

            var refused = ArStatusRule.PanelOf(new ArStatusInput { CameraOn = false, CameraRefused = true }, new ArPanelSettings { net = false });
            Assert.AreEqual("ar_cam_open", refused.Rows[0].Button, "refused: the phone's settings");
            Assert.AreEqual(2, refused.Rows.Count, "Connection row off");
            CollectionAssert.AreEqual(new[] { ArStatusRule.ActSettings }, refused.Actions.Select(a => a.Key).ToList(), "no photo choice without the camera");

            var own = ArStatusRule.PanelOf(new ArStatusInput { OwnPhoto = true, CanRelocalise = true }, new ArPanelSettings());
            Assert.AreEqual(ArStatusRule.ActLive, own.Actions[0].Key, "the visitor's photo: Back to AR");
            var again = ArStatusRule.PanelOf(new ArStatusInput { CanRelocalise = true }, new ArPanelSettings());
            Assert.IsTrue(again.Actions.Any(a => a.Key == ArStatusRule.ActAgain), "with its seam: Find the wall again");
            Assert.IsFalse(ArStatusRule.PanelOf(new ArStatusInput { CanRelocalise = true }, new ArPanelSettings { again = false }).Actions.Any(a => a.Key == ArStatusRule.ActAgain), "the row off");
        }

        [Test]
        public void ThePick_OnlyForTroubleStates_WithTheRowOn_AndAR()
        {
            var o = new ArPanelSettings();
            Assert.IsTrue(ArStatusRule.OffersPick(In(ArSessionState.Limited), o));
            Assert.IsFalse(ArStatusRule.OffersPick(In(ArSessionState.Tracking), o), "a good session: no pick");
            Assert.IsFalse(ArStatusRule.OffersPick(In(ArSessionState.Limited), new ArPanelSettings { photo = false }), "Offer the wall's photo off");
            Assert.IsFalse(ArStatusRule.OffersPick(new ArStatusInput { State = ArSessionState.Lost, NoAr = true }, o), "no AR: nothing to offer");
        }

        [Test]
        public void TheQuestion_EyebrowWallLost_TheActionIsTheMessage_ScanIcon()
        {
            var n = ArStatusRule.NoticeOf(new ArStatusInput { State = ArSessionState.Lost, StateS = 3, Asking = true });
            Assert.AreEqual(ArStatusRule.Notice, n.Form);
            Assert.AreEqual("off_wall_title", n.Eyebrow, "small eyebrow «Wall lost»");
            Assert.AreEqual("off_wall_line", n.Title, "the message is the action");
            Assert.AreEqual(TileStories.Services.TsIcons.ArSearching, n.Icon, "the scan icon");
            Assert.IsTrue(n.Ask);
            Assert.IsFalse(n.Ok, "no green");
        }

        [Test]
        public void AfterContinue_TheMarkPointsAtTheWall_WithTheScanIcon()
        {
            var n = ArStatusRule.NoticeOf(new ArStatusInput { State = ArSessionState.Lost, StateS = 0.2, Continuing = true });
            Assert.AreEqual(ArStatusRule.Mark, n.Form, "a pill, not a notice");
            Assert.AreEqual("off_wall_point", n.Title);
            Assert.AreEqual(TileStories.Services.TsIcons.ArSearching, n.Icon);
            Assert.IsTrue(ArStatusRule.Stays(ArStatusRule.Id(new ArStatusInput { State = ArSessionState.Lost, Continuing = true })), "it stays while lost");
        }

        [Test]
        public void Found_GreenWithOk_NoClose_StaysWhileTheFlowShowsIt_OnlyWhenTracking()
        {
            var i = new ArStatusInput { State = ArSessionState.Tracking, Found = true };
            Assert.AreEqual(ArStatusRule.Found, ArStatusRule.Id(i));
            Assert.AreEqual("ok", ArStatusRule.Dot(i));
            var n = ArStatusRule.NoticeOf(i);
            Assert.AreEqual("ar_found", n.Title);
            Assert.AreEqual(ArStatusRule.ActOk, n.Action);
            Assert.IsTrue(n.Ok, "the green status");
            Assert.AreEqual(TileStories.Services.TsIcons.Check, n.Icon);
            Assert.AreEqual(-1, ArStatusRule.FoldAfterS(ArStatusRule.Found, false), "the flow times it (found_s), not the fold");
            Assert.AreEqual(ArStatusRule.NoWall, ArStatusRule.Id(new ArStatusInput { State = ArSessionState.Lost, Found = true }), "lost again: no found");
            Assert.AreEqual(ArStatusRule.Finding, ArStatusRule.Id(new ArStatusInput { State = ArSessionState.Localising }), "start-up: the search, never found");
        }
    }
}
