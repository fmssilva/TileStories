// MascotPresence (DC-192, DC-199, DC-191): one place holds Azu by the fixed priority, every other slot shows the ✦, how a move looks.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // - priority: recorder › open panel › out on the card › on the wall › show › Mini › floating › bar › home; mascot off: nowhere
    // - each place's slot; the face only on the holder's slot; never two slots with the face in any input (all 2^n inputs)
    // - a move: none when he stays, appears or either end is off the screen; Reduce Motion fades; else the arc with the comet; the
    //   Playful lines only with the motion followed (Calm: comet only)
    [Category("Guide")]
    public class MascotPresenceTests
    {
        private static readonly string[] Slots = { AvatarSlots.Panel, AvatarSlots.Float, AvatarSlots.Bar, AvatarSlots.Mini };

        private static PresenceInput All() => new PresenceInput
        {
            MascotOn = true, RecorderOpen = true, PanelOpen = true, OnCard = true, OnWall = true, Showing = true, MiniShown = true, FloatShown = true, BarShown = true,
        };

        // Each fact in priority order, and the place it gives when it is the highest one on
        private static readonly (string Fact, MascotPlace Place)[] Ladder =
        {
            ("RecorderOpen", MascotPlace.Panel), ("PanelOpen", MascotPlace.Panel), ("OnCard", MascotPlace.Out), ("OnWall", MascotPlace.Wall),
            ("Showing", MascotPlace.Show), ("MiniShown", MascotPlace.Mini), ("FloatShown", MascotPlace.Float), ("BarShown", MascotPlace.Bar),
        };

        private static PresenceInput Set(PresenceInput i, string fact, bool on)
        {
            object boxed = i;
            typeof(PresenceInput).GetField(fact).SetValue(boxed, on);
            return (PresenceInput)boxed;
        }

        [Test]
        public void Priority_EachFactBeatsEveryOneBelowIt()
        {
            for (int k = 0; k < Ladder.Length; k++)
            {
                // - this fact and every lower one on, every higher one off: this fact's place
                var input = All();
                for (int h = 0; h < k; h++) input = Set(input, Ladder[h].Fact, false);
                Assert.AreEqual(Ladder[k].Place, MascotPresence.Holder(input), Ladder[k].Fact + " over everything below it");
                // - and alone
                var alone = new PresenceInput { MascotOn = true };
                alone = Set(alone, Ladder[k].Fact, true);
                Assert.AreEqual(Ladder[k].Place, MascotPresence.Holder(alone), Ladder[k].Fact + " alone");
            }
            Assert.AreEqual(MascotPlace.Home, MascotPresence.Holder(new PresenceInput { MascotOn = true }), "nothing open: home");
        }

        [Test]
        public void TheRecorder_BringsHimToThePanelsHead_EvenOutOnTheCard()
        {
            var i = new PresenceInput { MascotOn = true, OnCard = true, Showing = true, RecorderOpen = true };
            Assert.AreEqual(MascotPlace.Panel, MascotPresence.Holder(i), "DC-199: the visitor speaks, Azu listens from the panel's head");
            Assert.AreEqual(AvatarSlots.Panel, MascotPresence.Slot(MascotPresence.Holder(i)));
        }

        [Test]
        public void MascotOff_NoPlaceHoldsHim_EverySlotShowsTheStar()
        {
            var i = All();
            i.MascotOn = false;
            Assert.AreEqual(MascotPlace.Off, MascotPresence.Holder(i));
            foreach (string slot in Slots) Assert.IsFalse(MascotPresence.Face(MascotPlace.Off, slot), slot + ": the ✦");
        }

        [Test]
        public void Slots_ThePanelAndTheShowAreThePanelsHead_HomeOutWallHaveNoButton()
        {
            Assert.AreEqual(AvatarSlots.Panel, MascotPresence.Slot(MascotPlace.Panel));
            Assert.AreEqual(AvatarSlots.Panel, MascotPresence.Slot(MascotPlace.Show), "the folded panel's head");
            Assert.AreEqual(AvatarSlots.Mini, MascotPresence.Slot(MascotPlace.Mini));
            Assert.AreEqual(AvatarSlots.Float, MascotPresence.Slot(MascotPlace.Float));
            Assert.AreEqual(AvatarSlots.Bar, MascotPresence.Slot(MascotPlace.Bar));
            foreach (var p in new[] { MascotPlace.Home, MascotPlace.Out, MascotPlace.Wall, MascotPlace.Off })
                Assert.IsNull(MascotPresence.Slot(p), p + ": no button wears him");
        }

        [Test]
        public void NeverTwoFaces_InAnyOfTheInputs()
        {
            string[] facts = { "MascotOn", "RecorderOpen", "PanelOpen", "OnCard", "OnWall", "Showing", "MiniShown", "FloatShown", "BarShown" };
            int checkedInputs = 0;
            for (int bits = 0; bits < 1 << facts.Length; bits++)
            {
                var input = new PresenceInput();
                for (int f = 0; f < facts.Length; f++) input = Set(input, facts[f], (bits & (1 << f)) != 0);
                var holder = MascotPresence.Holder(input);
                int faces = 0;
                foreach (string slot in Slots) if (MascotPresence.Face(holder, slot)) faces++;
                Assert.LessOrEqual(faces, 1, "one face at most: " + holder);
                if (holder == MascotPlace.Panel || holder == MascotPlace.Show || holder == MascotPlace.Mini || holder == MascotPlace.Float || holder == MascotPlace.Bar)
                    Assert.AreEqual(1, faces, holder + ": its slot wears the face");
                checkedInputs++;
            }
            Assert.AreEqual(512, checkedInputs);
        }

        [Test]
        public void Moves_NoneWhenHeStaysAppearsOrAnEndIsOffTheScreen_FadeUnderReduceMotion_ElseTheArc()
        {
            Assert.AreEqual(MascotJump.None, MascotPresence.Moves(MascotPlace.Mini, MascotPlace.Mini, true, MotionLevel.Follow), "he stays");
            Assert.AreEqual(MascotJump.None, MascotPresence.Moves(MascotPlace.Off, MascotPlace.Panel, true, MotionLevel.Follow), "switched on: he appears");
            Assert.AreEqual(MascotJump.None, MascotPresence.Moves(MascotPlace.Panel, MascotPlace.Off, true, MotionLevel.Follow), "switched off");
            Assert.AreEqual(MascotJump.None, MascotPresence.Moves(MascotPlace.Panel, MascotPlace.Float, false, MotionLevel.Follow), "a panel scrolled away: no flight");
            Assert.AreEqual(MascotJump.Arc, MascotPresence.Moves(MascotPlace.Home, MascotPlace.Panel, true, MotionLevel.Follow));
            Assert.AreEqual(MascotJump.Arc, MascotPresence.Moves(MascotPlace.Home, MascotPlace.Panel, true, MotionLevel.Calm), "Calm: the arc and the comet");
            Assert.AreEqual(MascotJump.Fade, MascotPresence.Moves(MascotPlace.Home, MascotPlace.Panel, true, MotionLevel.Reduced), "Reduce Motion: a fade");
        }

        [Test]
        public void Trail_CometOnTheArcOnly_LinesOnlyPlayfulWithTheMotionFollowed_TheNumbers()
        {
            Assert.IsTrue(MascotPresence.Comet(MascotJump.Arc));
            Assert.IsFalse(MascotPresence.Comet(MascotJump.Fade), "Reduce Motion: no trail");
            Assert.IsTrue(MascotPresence.Lines(MascotJump.Arc, true, MotionLevel.Follow), "Playful: 3 lines + dust");
            Assert.IsFalse(MascotPresence.Lines(MascotJump.Arc, false, MotionLevel.Follow), "Premium: the comet only");
            Assert.IsFalse(MascotPresence.Lines(MascotJump.Arc, true, MotionLevel.Calm), "Calm: the comet only");
            Assert.IsFalse(MascotPresence.Lines(MascotJump.Fade, true, MotionLevel.Reduced));
            Assert.AreEqual(60f, MascotPresence.TrailPt, "DC-191: at most 60 pt");
            Assert.AreEqual(0.25f, MascotPresence.TrailFadeS, 1e-6f, "gone in 0.25 s");
            Assert.AreEqual(0.2f, MascotPresence.DustS, 1e-6f);
            Assert.AreEqual(3, MascotPresence.MotionLines);
            Assert.AreEqual(0.576f, MascotPresence.Duration(MascotJump.Arc), 1e-6f, "the Lab's --ts-duration-slow x 1.6");
            Assert.AreEqual(0.4f, MascotPresence.Duration(MascotJump.Fade), 1e-6f, "out 0.2 s, in 0.2 s");
        }
    }
}
