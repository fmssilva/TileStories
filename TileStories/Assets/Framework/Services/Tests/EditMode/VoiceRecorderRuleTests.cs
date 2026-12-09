// The Voice recorder's rule: tap and hold, cancel and lock lines, paused time never counted, its words and cues.
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // DC-78, DC-84, DC-92: lifted before HoldS is a tap (the tap mode records on); held, lifting sends; slid left past the cancel line
    // lifting deletes (sliding back disarms); slid up past the lock line lifting leaves the tap mode recording. Start, cancel and send
    // each play their cue; nothing else does.
    [Category("Services")]
    public class VoiceRecorderRuleTests
    {
        private const float CancelPx = 88f, LockPx = 66f, Eps = 1e-4f;

        private static RecorderStep Pressed(float t = 1f) => VoiceRecorderRule.Down(RecorderStep.Idle, t);

        [Test]
        public void Down_StartsAtOnce_WithTheStartCue()
        {
            var s = Pressed(1f);
            Assert.AreEqual(RecorderMode.Pressed, s.Mode);
            Assert.AreEqual(VoiceRecorderRule.StartCue, s.Cue, "the start cue");
            Assert.IsTrue(VoiceRecorderRule.IsRecording(s.Mode), "the mic takes sound from the touch");
            Assert.AreEqual(0.5f, VoiceRecorderRule.Elapsed(s, 1.5f), Eps);
            Assert.AreEqual("", VoiceRecorderRule.Down(s, 1.1f).Cue, "a second touch plays nothing");
        }

        [Test]
        public void Tap_LiftedBeforeHoldS_TheTapModeRecordsOn()
        {
            var s = VoiceRecorderRule.Up(Pressed(1f), 1f + VoiceRecorderRule.HoldS * 0.5f);
            Assert.AreEqual(RecorderMode.Recording, s.Mode);
            Assert.AreEqual(RecorderOutcome.None, s.Outcome);
            Assert.AreEqual("", s.Cue, "a tap plays no second cue");
            Assert.AreEqual("tap", VoiceRecorderRule.Plate(s.Mode));
        }

        [Test]
        public void Hold_LiftingSends_WithTheSendCue_AndTheTime()
        {
            var s = VoiceRecorderRule.Tick(Pressed(1f), 1f + VoiceRecorderRule.HoldS);
            Assert.AreEqual(RecorderMode.Holding, s.Mode, "held HoldS: a hold");
            Assert.AreEqual("hold", VoiceRecorderRule.Plate(s.Mode));
            Assert.AreEqual("vrec_let_go_send", VoiceRecorderRule.Hint(s.Mode));
            Assert.AreEqual("vrec_slide_cancel", VoiceRecorderRule.PillWord(s.Mode));
            s = VoiceRecorderRule.Up(s, 4f);
            Assert.AreEqual(RecorderMode.Idle, s.Mode);
            Assert.AreEqual(RecorderOutcome.Sent, s.Outcome);
            Assert.AreEqual(VoiceRecorderRule.SendCue, s.Cue);
            Assert.AreEqual(3f, s.Banked, Eps, "the take's seconds");
        }

        [Test]
        public void SlideLeft_PastTheLine_LiftingCancels_SlidingBackDisarms()
        {
            var s = VoiceRecorderRule.Tick(Pressed(1f), 1.5f);
            Assert.AreEqual(RecorderMode.Holding, VoiceRecorderRule.Move(s, -CancelPx + 1f, 0f, CancelPx, LockPx).Mode, "short of the line");
            s = VoiceRecorderRule.Move(s, -CancelPx, 4f, CancelPx, LockPx);
            Assert.AreEqual(RecorderMode.HoldCancel, s.Mode);
            Assert.AreEqual("vrec_let_go_cancel", VoiceRecorderRule.PillWord(s.Mode), "the one red line");
            Assert.AreEqual(RecorderMode.Holding, VoiceRecorderRule.Move(s, -10f, 0f, CancelPx, LockPx).Mode, "slid back: disarmed");
            s = VoiceRecorderRule.Up(s, 2f);
            Assert.AreEqual(RecorderOutcome.Cancelled, s.Outcome);
            Assert.AreEqual(VoiceRecorderRule.CancelCue, s.Cue);
            Assert.AreEqual(RecorderMode.Idle, s.Mode);
        }

        [Test]
        public void SlideUp_PastTheLine_Locks_LiftingLeavesTheTapModeRecording()
        {
            var s = VoiceRecorderRule.Tick(Pressed(1f), 1.5f);
            s = VoiceRecorderRule.Move(s, -4f, -LockPx, CancelPx, LockPx);
            Assert.AreEqual(RecorderMode.HoldLocked, s.Mode);
            Assert.AreEqual("vrec_locked", VoiceRecorderRule.PillWord(s.Mode));
            Assert.AreEqual(RecorderMode.HoldLocked, VoiceRecorderRule.Move(s, -CancelPx * 2f, 0f, CancelPx, LockPx).Mode, "a lock holds");
            s = VoiceRecorderRule.Up(s, 3f);
            Assert.AreEqual(RecorderMode.Recording, s.Mode);
            Assert.AreEqual(2f, VoiceRecorderRule.Elapsed(s, 3f), Eps, "the time runs on");
        }

        [Test]
        public void Diagonal_UpAndLeft_TheBiggerWins()
        {
            var s = VoiceRecorderRule.Tick(Pressed(1f), 1.5f);
            Assert.AreEqual(RecorderMode.HoldLocked, VoiceRecorderRule.Move(s, -CancelPx, -CancelPx - 1f, CancelPx, LockPx).Mode, "more up: lock");
            Assert.AreEqual(RecorderMode.HoldCancel, VoiceRecorderRule.Move(s, -CancelPx - 30f, -LockPx, CancelPx, LockPx).Mode, "more left: cancel");
        }

        [Test]
        public void Paused_TimeNeverCounted_PlayToggles_ResumeRecordsOn()
        {
            var s = VoiceRecorderRule.Up(Pressed(0f), 0.1f);
            s = VoiceRecorderRule.Pause(s, 5f);
            Assert.AreEqual(RecorderMode.Paused, s.Mode);
            Assert.AreEqual("paused", VoiceRecorderRule.Plate(s.Mode));
            Assert.AreEqual("vrec_paused", VoiceRecorderRule.Title(s.Mode));
            Assert.AreEqual(5f, VoiceRecorderRule.Elapsed(s, 60f), Eps, "paused: the clock stops");
            s = VoiceRecorderRule.Play(s);
            Assert.AreEqual(RecorderMode.Previewing, s.Mode);
            Assert.AreEqual(RecorderMode.Paused, VoiceRecorderRule.Play(s).Mode, "play again: stops");
            s = VoiceRecorderRule.Resume(s, 60f);
            Assert.AreEqual(RecorderMode.Recording, s.Mode);
            Assert.AreEqual(7f, VoiceRecorderRule.Elapsed(s, 62f), Eps, "5 banked + 2 running");
            var sent = VoiceRecorderRule.Send(s, 62f);
            Assert.AreEqual(RecorderOutcome.Sent, sent.Outcome);
            Assert.AreEqual(7f, sent.Banked, Eps);
        }

        [Test]
        public void Delete_InTheTapMode_Cancels_ElsewhereNothing()
        {
            var s = VoiceRecorderRule.Pause(VoiceRecorderRule.Up(Pressed(0f), 0.1f), 2f);
            var d = VoiceRecorderRule.Delete(s, 3f);
            Assert.AreEqual(RecorderOutcome.Cancelled, d.Outcome);
            Assert.AreEqual(VoiceRecorderRule.CancelCue, d.Cue);
            var held = VoiceRecorderRule.Tick(Pressed(0f), 1f);
            Assert.AreEqual(RecorderMode.Holding, VoiceRecorderRule.Delete(held, 2f).Mode, "a hold is not deleted by the button");
            Assert.AreEqual(RecorderMode.Idle, VoiceRecorderRule.Send(RecorderStep.Idle, 1f).Mode);
            Assert.AreEqual(RecorderOutcome.None, VoiceRecorderRule.Send(RecorderStep.Idle, 1f).Outcome, "nothing to send when idle");
        }

        [TestCase(0f, "0:00")]
        [TestCase(7.9f, "0:07")]
        [TestCase(65f, "1:05")]
        [TestCase(-3f, "0:00")]
        public void Clock_MinutesAndTwoDigitSeconds(float seconds, string shown) => Assert.AreEqual(shown, VoiceRecorderRule.Clock(seconds));
    }
}
